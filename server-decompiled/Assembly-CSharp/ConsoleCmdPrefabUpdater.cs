using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine.Scripting;

// Token: 0x0200026E RID: 622
[Preserve]
public class ConsoleCmdPrefabUpdater : ConsoleCmdAbstract
{
	// Token: 0x06001261 RID: 4705 RVA: 0x0007315A File Offset: 0x0007135A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "prefabupdater" };
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06001262 RID: 4706 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x00032197 File Offset: 0x00030397
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "";
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x0007316A File Offset: 0x0007136A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Update prefabs for newer game builds.\r\nUsage:\r\n   1. prefabupdater loadxml <xmlfile>\r\n   2. prefabupdater clearxml\r\n   3. prefabupdater createmapping <prefabname>\r\n   4. prefabupdater loadtable [nametablefile]\r\n   5. prefabupdater unloadtables\r\n   6. prefabupdater updateblocks\r\n\r\n1. Load a blocks.xml that has the information about the prefabs to be\r\n   updated. If you have a modded XML first load that modded XML and\r\n   afterwards load the XML provided with the game for legacy prefabs.\r\n   The xmlfile-parameter can either be relative to the game's base\r\n   directory or an absolute path (for pre-Alpha 17 prefabs).\r\n2. Unload the data loaded with loadxml.\r\n3. Create a block mapping file for the given prefab(s). Accepts '*' as\r\n   wildcard (for pre-Alpha 17 prefabs).\r\n4. Load a block name mapping file. File path is relative to the game\r\n   directory if not specified as absolute path. If no file is given the\r\n   default file supplied with the game is loaded (BlockUpdates.csv). \r\n5. Unload the data loaded with loadtable.\r\n6. Update the block mappings in prefabs with the block name mapping table loaded by 4.";
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x00073174 File Offset: 0x00071374
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count < 1)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Command requires parameters");
			return;
		}
		if (_params[0].EqualsCaseInsensitive("loadxml"))
		{
			if (_params.Count < 2)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("'loadxml' requires 1 argument");
				return;
			}
			if (!SdFile.Exists(_params[1]))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Specified XML file does not exist");
				return;
			}
			this.loadLegacyBlocksXml(_params[1]);
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Loaded block XML data from " + _params[1]);
			return;
		}
		else
		{
			if (_params[0].EqualsCaseInsensitive("clearxml"))
			{
				this.idMapping = new NameIdMapping(null, Block.MAX_BLOCKS);
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Cleared block XML data");
				return;
			}
			if (_params[0].EqualsCaseInsensitive("createmapping"))
			{
				if (_params.Count < 2)
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("'createmapping' requires 1 argument");
					return;
				}
				MicroStopwatch microStopwatch = new MicroStopwatch(true);
				int num = 0;
				foreach (PathAbstractions.AbstractedLocation abstractedLocation in PathAbstractions.PrefabsSearchPaths.GetAvailablePathsList(null, false, null))
				{
					if (this.createMapping(abstractedLocation))
					{
						num++;
					}
				}
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[]
				{
					"Creating ",
					num.ToString(),
					" block mappings took ",
					microStopwatch.ElapsedMilliseconds.ToString(),
					" ms"
				}));
				return;
			}
			else if (_params[0].EqualsCaseInsensitive("loadtable"))
			{
				string text;
				if (_params.Count < 2)
				{
					text = GameIO.GetGameDir("Data/Config") + "/BlockUpdates.csv";
				}
				else
				{
					text = _params[1];
				}
				if (!SdFile.Exists(text))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Specified file '" + text + "' does not exist");
					return;
				}
				this.loadMappingTable(text);
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Loaded block update table from " + text);
				return;
			}
			else
			{
				if (_params[0].EqualsCaseInsensitive("unloadtables"))
				{
					this.mappingTable.Clear();
					return;
				}
				if (_params[0].EqualsCaseInsensitive("updateblocks"))
				{
					this.updateMappings();
					return;
				}
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Unknown subcommand '" + _params[0] + "'");
				return;
			}
		}
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x000733FC File Offset: 0x000715FC
	[PublicizedFrom(EAccessModifier.Private)]
	public bool createMapping(PathAbstractions.AbstractedLocation _location)
	{
		string text = _location.FullPathNoExtension + ".blocks.nim";
		if (SdFile.Exists(text))
		{
			Log.Warning("Mapping for " + _location.Name + " already exists, skipping");
			return false;
		}
		Log.Out("Creating block mapping for " + _location.Name);
		Prefab prefab = new Prefab();
		if (!prefab.Load(_location, false, false, false, false))
		{
			Log.Error("Failed loading prefab '" + _location.Name + "'");
			return false;
		}
		NameIdMapping nameIdMapping = new NameIdMapping(text, Block.MAX_BLOCKS);
		int blockCount = prefab.GetBlockCount();
		for (int i = 0; i < blockCount; i++)
		{
			BlockValue blockNoDamage = prefab.GetBlockNoDamage(i);
			string nameForId = this.idMapping.GetNameForId(blockNoDamage.type);
			if (nameForId == null)
			{
				Log.Error("Creating block mapping for prefab failed: Block " + blockNoDamage.type.ToString() + " used in prefab not found in loaded XMLs.");
				return false;
			}
			nameIdMapping.AddMapping(blockNoDamage.type, nameForId, false);
		}
		nameIdMapping.WriteToFile();
		return true;
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x00073508 File Offset: 0x00071708
	[PublicizedFrom(EAccessModifier.Private)]
	public void loadLegacyBlocksXml(string _filename)
	{
		try
		{
			if (!SdFile.Exists(_filename))
			{
				Log.Error("Specified XML file does not exist (" + _filename + ")");
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.XmlResolver = null;
				xmlDocument.SdLoad(_filename);
				XmlElement documentElement = xmlDocument.DocumentElement;
				if (documentElement == null || documentElement.ChildNodes.Count == 0)
				{
					throw new Exception("No element <blocks> found!");
				}
				foreach (object obj in documentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name.Equals("block"))
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						string attribute = xmlElement.GetAttribute("name");
						int num = int.Parse(xmlElement.GetAttribute("id"));
						this.idMapping.AddMapping(num, attribute, true);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat(new string[] { "Loading and parsing '", _filename, "' (", ex.Message, ")" }));
			Log.Error("Loading of legacy blocks.xml aborted due to errors!");
			Log.Error(ex.StackTrace);
		}
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x00073660 File Offset: 0x00071860
	[PublicizedFrom(EAccessModifier.Private)]
	public void loadMappingTable(string _file)
	{
		ByteReader byteReader = new ByteReader(SdFile.ReadAllBytes(_file));
		BetterList<string> betterList = byteReader.ReadCSV();
		if (betterList.size < 4)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Block update table file does not match the expected format.");
			return;
		}
		if (betterList.buffer[0].IndexOf("old", StringComparison.OrdinalIgnoreCase) < 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Invalid block update table file. The first column header is expected to contain 'old'.");
			return;
		}
		int num = 0;
		BetterList<string> betterList2;
		while ((betterList2 = byteReader.ReadCSV()) != null)
		{
			if (betterList2.size >= 4)
			{
				string text = betterList2.buffer[0];
				string text2 = betterList2.buffer[1];
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					this.mappingTable.Add(new ValueTuple<string, string>(text, text2));
					num++;
				}
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Loaded {0} block mappings.", num));
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x00073730 File Offset: 0x00071930
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateMappings()
	{
		MicroStopwatch microStopwatch = new MicroStopwatch(true);
		int num = 0;
		int num2 = 0;
		foreach (PathAbstractions.AbstractedLocation abstractedLocation in PathAbstractions.PrefabsSearchPaths.GetAvailablePathsList(null, false, null))
		{
			string text = abstractedLocation.FullPathNoExtension + ".blocks.nim";
			if (!SdFile.Exists(text))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Loading block mapping file for prefab \"" + abstractedLocation.Name + "\" failed: Block name to ID mapping file missing.");
			}
			else
			{
				using (NameIdMapping nameIdMapping = MemoryPools.poolNameIdMapping.AllocSync(true))
				{
					nameIdMapping.InitMapping(text, Block.MAX_BLOCKS);
					if (!nameIdMapping.LoadFromFile())
					{
						SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Loading block mapping file for prefab \"" + abstractedLocation.Name + "\" failed.");
						continue;
					}
					int num3 = nameIdMapping.ReplaceNames(this.mappingTable);
					if (num3 > 0)
					{
						SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Updated {0} names for prefab \"{1}\"", num3, abstractedLocation.Name));
					}
					nameIdMapping.SaveIfDirty(false);
					num2 += num3;
				}
				num++;
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Updating {0} block mappings took {1} ms. Replaced a total of {2} entries.", num, microStopwatch.ElapsedMilliseconds, num2));
	}

	// Token: 0x04000D35 RID: 3381
	[PublicizedFrom(EAccessModifier.Private)]
	public NameIdMapping idMapping = new NameIdMapping(null, Block.MAX_BLOCKS);

	// Token: 0x04000D36 RID: 3382
	[TupleElementNames(new string[] { "oldName", "newName" })]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<ValueTuple<string, string>> mappingTable = new List<ValueTuple<string, string>>();

	// Token: 0x04000D37 RID: 3383
	[PublicizedFrom(EAccessModifier.Private)]
	public const string DefaultMappingFile = "BlockUpdates.csv";
}
