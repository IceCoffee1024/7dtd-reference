using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Platform;
using Services.Analytics;
using UnityEngine;

// Token: 0x02000731 RID: 1841
[JsonObject(MemberSerialization.OptIn)]
public class Mod
{
	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x060037C4 RID: 14276 RVA: 0x0016F6B5 File Offset: 0x0016D8B5
	// (set) Token: 0x060037C5 RID: 14277 RVA: 0x0016F6BD File Offset: 0x0016D8BD
	public Mod.EModLoadState LoadState
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x060037C6 RID: 14278 RVA: 0x0016F6C6 File Offset: 0x0016D8C6
	// (set) Token: 0x060037C7 RID: 14279 RVA: 0x0016F6CE File Offset: 0x0016D8CE
	public string Path
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700059A RID: 1434
	// (get) Token: 0x060037C8 RID: 14280 RVA: 0x0016F6D7 File Offset: 0x0016D8D7
	// (set) Token: 0x060037C9 RID: 14281 RVA: 0x0016F6DF File Offset: 0x0016D8DF
	public string FolderName
	{
		[UsedImplicitly]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700059B RID: 1435
	// (get) Token: 0x060037CA RID: 14282 RVA: 0x0016F6E8 File Offset: 0x0016D8E8
	// (set) Token: 0x060037CB RID: 14283 RVA: 0x0016F6F0 File Offset: 0x0016D8F0
	[JsonProperty]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	public string Name
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700059C RID: 1436
	// (get) Token: 0x060037CC RID: 14284 RVA: 0x0016F6F9 File Offset: 0x0016D8F9
	// (set) Token: 0x060037CD RID: 14285 RVA: 0x0016F701 File Offset: 0x0016D901
	[JsonProperty]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	public string DisplayName
	{
		[UsedImplicitly]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x060037CE RID: 14286 RVA: 0x0016F70A File Offset: 0x0016D90A
	// (set) Token: 0x060037CF RID: 14287 RVA: 0x0016F712 File Offset: 0x0016D912
	[DefaultValue("")]
	[JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	public string Description
	{
		[UsedImplicitly]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x060037D0 RID: 14288 RVA: 0x0016F71B File Offset: 0x0016D91B
	// (set) Token: 0x060037D1 RID: 14289 RVA: 0x0016F723 File Offset: 0x0016D923
	public string Author
	{
		[UsedImplicitly]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x060037D2 RID: 14290 RVA: 0x0016F72C File Offset: 0x0016D92C
	// (set) Token: 0x060037D3 RID: 14291 RVA: 0x0016F734 File Offset: 0x0016D934
	public Version Version
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170005A0 RID: 1440
	// (get) Token: 0x060037D4 RID: 14292 RVA: 0x0016F73D File Offset: 0x0016D93D
	// (set) Token: 0x060037D5 RID: 14293 RVA: 0x0016F745 File Offset: 0x0016D945
	public string VersionString
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170005A1 RID: 1441
	// (get) Token: 0x060037D6 RID: 14294 RVA: 0x0016F74E File Offset: 0x0016D94E
	// (set) Token: 0x060037D7 RID: 14295 RVA: 0x0016F756 File Offset: 0x0016D956
	[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	public string Website
	{
		[UsedImplicitly]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x060037D8 RID: 14296 RVA: 0x0016F75F File Offset: 0x0016D95F
	// (set) Token: 0x060037D9 RID: 14297 RVA: 0x0016F767 File Offset: 0x0016D967
	public bool SkipLoadingWithAntiCheat
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x060037DA RID: 14298 RVA: 0x0016F770 File Offset: 0x0016D970
	// (set) Token: 0x060037DB RID: 14299 RVA: 0x0016F778 File Offset: 0x0016D978
	public bool AntiCheatCompatible
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x060037DC RID: 14300 RVA: 0x0016F781 File Offset: 0x0016D981
	// (set) Token: 0x060037DD RID: 14301 RVA: 0x0016F789 File Offset: 0x0016D989
	public bool GameConfigMod
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060037DE RID: 14302 RVA: 0x0016F792 File Offset: 0x0016D992
	[PublicizedFrom(EAccessModifier.Private)]
	public Mod()
	{
		this.AllAssemblies = new ReadOnlyCollection<Assembly>(this.allAssemblies);
	}

	// Token: 0x060037DF RID: 14303 RVA: 0x0016F7B8 File Offset: 0x0016D9B8
	public bool LoadMod()
	{
		this.LoadState = Mod.EModLoadState.Failed;
		if (ModManager.ModLoaded(this.Name))
		{
			Log.Warning("[MODS]     Mod with same name (" + this.Name + ") already loaded, ignoring");
			this.LoadState = Mod.EModLoadState.DuplicateModName;
			return false;
		}
		Mod.EModLoadState emodLoadState = this.LoadAssemblies();
		if (emodLoadState != Mod.EModLoadState.Success)
		{
			this.LoadState = emodLoadState;
			return false;
		}
		this.DetectContents();
		Log.Out(string.Concat(new string[]
		{
			"[MODS]     Loaded Mod: ",
			this.Name,
			" (",
			this.VersionString ?? "<unknown version>",
			")"
		}));
		this.LoadState = Mod.EModLoadState.Success;
		return this.LoadState == Mod.EModLoadState.Success;
	}

	// Token: 0x060037E0 RID: 14304 RVA: 0x0016F86C File Offset: 0x0016DA6C
	[PublicizedFrom(EAccessModifier.Private)]
	public Mod.EModLoadState LoadAssemblies()
	{
		string[] files = SdDirectory.GetFiles(this.Path);
		if (files.Length == 0)
		{
			return Mod.EModLoadState.Success;
		}
		foreach (string text in files)
		{
			if (text.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
			{
				if (!GameManager.IsDedicatedServer)
				{
					IAntiCheatClient antiCheatClient = PlatformManager.MultiPlatform.AntiCheatClient;
					if (antiCheatClient != null && antiCheatClient.ClientAntiCheatEnabled())
					{
						if (this.SkipLoadingWithAntiCheat)
						{
							Log.Out("[MODS]     AntiCheat enabled, mod skipped because it is set not to load");
							return Mod.EModLoadState.SkippedDueToAntiCheat;
						}
						if (!this.AntiCheatCompatible)
						{
							Log.Warning("[MODS]     Mod contains custom code, AntiCheat needs to be disabled to load it!");
							return Mod.EModLoadState.NotAntiCheatCompatible;
						}
					}
				}
				try
				{
					Assembly assembly = Mod.loadAssembly(text);
					this.allAssemblies.Add(assembly);
					Log.Out("[MODS]     Loaded assembly " + ReflectionHelpers.GetAssemblyNameWithLocation(assembly, text));
				}
				catch (Exception ex)
				{
					Log.Exception(ex, "     Failed loading DLL " + text, "MODS", new SdtdErrorCodes?(SdtdErrorCodes.AssemblyLoadError));
					return Mod.EModLoadState.FailedLoadingAssembly;
				}
			}
		}
		return Mod.EModLoadState.Success;
	}

	// Token: 0x060037E1 RID: 14305 RVA: 0x0016F964 File Offset: 0x0016DB64
	[PublicizedFrom(EAccessModifier.Private)]
	public static Assembly loadAssembly(string _path)
	{
		if (GameManager.IsDedicatedServer)
		{
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.WindowsServer || platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsEditor)
			{
				return Assembly.Load(SdFile.ReadAllBytes(_path));
			}
		}
		return Assembly.LoadFrom(_path);
	}

	// Token: 0x060037E2 RID: 14306 RVA: 0x0016F9A0 File Offset: 0x0016DBA0
	public bool InitModCode()
	{
		if (this.allAssemblies.Count > 0)
		{
			Log.Out("[MODS]   Initializing mod " + this.Name);
			bool flag = false;
			Type typeFromHandle = typeof(IModApi);
			foreach (Assembly assembly in this.allAssemblies)
			{
				try
				{
					foreach (Type type in assembly.GetTypes())
					{
						if (typeFromHandle.IsAssignableFrom(type))
						{
							Log.Out("[MODS]     Found ModAPI in assembly " + ReflectionHelpers.GetAssemblyNameWithLocation(assembly, null) + ", creating instance");
							IModApi modApi = (IModApi)Activator.CreateInstance(type);
							try
							{
								modApi.InitMod(this);
								Log.Out("[MODS]     Initialized code in mod '" + this.Name + "' in assembly " + ReflectionHelpers.GetAssemblyNameWithLocation(assembly, null));
							}
							catch (Exception ex)
							{
								Log.Exception(ex, "     Failed initializing ModAPI instance on mod '" + this.Name + " in assembly " + ReflectionHelpers.GetAssemblyNameWithLocation(assembly, null), "MODS", new SdtdErrorCodes?(SdtdErrorCodes.ModInitializationError));
							}
							flag = true;
						}
					}
				}
				catch (ReflectionTypeLoadException)
				{
					Log.Warning("[MODS]     Failed iterating types in assembly " + ReflectionHelpers.GetAssemblyNameWithLocation(assembly, null));
				}
				catch (Exception ex2)
				{
					Log.Exception(ex2, "     Failed creating ModAPI instance from assembly " + ReflectionHelpers.GetAssemblyNameWithLocation(assembly, null), "MODS", new SdtdErrorCodes?(SdtdErrorCodes.ModInitializationError));
					return false;
				}
			}
			if (!flag)
			{
				Log.Out("[MODS]     No ModAPI found in mod DLLs");
				return true;
			}
			return true;
		}
		return true;
	}

	// Token: 0x060037E3 RID: 14307 RVA: 0x0016FB8C File Offset: 0x0016DD8C
	public bool ContainsAssembly(Assembly _assembly)
	{
		return this.allAssemblies.Contains(_assembly);
	}

	// Token: 0x060037E4 RID: 14308 RVA: 0x0016FB9C File Offset: 0x0016DD9C
	[PublicizedFrom(EAccessModifier.Private)]
	public void DetectContents()
	{
		string text = this.Path + "/Config";
		if (!SdDirectory.Exists(text))
		{
			return;
		}
		string[] fileSystemEntries = SdDirectory.GetFileSystemEntries(text);
		for (int i = 0; i < fileSystemEntries.Length; i++)
		{
			string fileName = global::System.IO.Path.GetFileName(fileSystemEntries[i]);
			if (!fileName.EqualsCaseInsensitive("XUi_Menu") && !fileName.EqualsCaseInsensitive("loadingscreen.xml") && !fileName.EqualsCaseInsensitive("Localization.csv"))
			{
				this.GameConfigMod = true;
				return;
			}
		}
	}

	// Token: 0x060037E5 RID: 14309 RVA: 0x0016FC10 File Offset: 0x0016DE10
	public static Mod LoadDefinitionFromFolder(string _path)
	{
		string text = _path + "/ModInfo.xml";
		string fileName = global::System.IO.Path.GetFileName(_path);
		if (!SdFile.Exists(text))
		{
			Log.Warning("[MODS]     Folder " + fileName + " does not contain a ModInfo.xml, ignoring");
			return null;
		}
		XmlFile xmlFile = new XmlFile(_path, "ModInfo.xml", false, false);
		XElement root = xmlFile.XmlDoc.Root;
		if (root == null)
		{
			Log.Error("[MODS]     " + fileName + "/ModInfo.xml does not have a root element, ignoring");
			return null;
		}
		Mod mod = ((root.Element("ModInfo") != null) ? Mod.parseModInfoV1(_path, fileName, text, xmlFile) : Mod.parseModInfoV2(_path, fileName, root));
		if (mod == null)
		{
			Log.Error("[MODS]     Could not parse " + fileName + "/ModInfo.xml, ignoring");
			return null;
		}
		return mod;
	}

	// Token: 0x060037E6 RID: 14310 RVA: 0x0016FCC8 File Offset: 0x0016DEC8
	[PublicizedFrom(EAccessModifier.Private)]
	public static Mod parseModInfoV2(string _modPath, string _folderName, XElement _xmlRoot)
	{
		string elementAttributeValue = Mod.getElementAttributeValue(_folderName, _xmlRoot, "Name", true);
		if (elementAttributeValue == null)
		{
			return null;
		}
		if (elementAttributeValue.Length == 0)
		{
			Log.Error("[MODS]     " + _folderName + "/ModInfo.xml does not specify a non-empty Name, ignoring");
			return null;
		}
		if (!Mod.nameValidationRegex.IsMatch(elementAttributeValue))
		{
			Log.Error(string.Format("[MODS]     {0}/ModInfo.xml does not define a valid non-empty Name ({1}), ignoring", _folderName, Mod.nameValidationRegex));
			return null;
		}
		Version version = null;
		string text = Mod.getElementAttributeValue(_folderName, _xmlRoot, "Version", true);
		if (text != null)
		{
			if (text.Length == 0)
			{
				text = null;
			}
			else
			{
				Version.TryParse(text, out version);
			}
		}
		if (version == null)
		{
			Log.Warning("[MODS]     " + _folderName + "/ModInfo.xml does not define a valid Version. Please consider updating it for future compatibility.");
		}
		string elementAttributeValue2 = Mod.getElementAttributeValue(_folderName, _xmlRoot, "DisplayName", false);
		if (string.IsNullOrEmpty(elementAttributeValue2))
		{
			Log.Error("[MODS]     " + _folderName + "/ModInfo.xml does not define a non-empty DisplayName, ignoring");
			return null;
		}
		string elementAttributeValue3 = Mod.getElementAttributeValue(_folderName, _xmlRoot, "Description", false);
		string elementAttributeValue4 = Mod.getElementAttributeValue(_folderName, _xmlRoot, "Author", false);
		string elementAttributeValue5 = Mod.getElementAttributeValue(_folderName, _xmlRoot, "Website", false);
		string elementAttributeValue6 = Mod.getElementAttributeValue(_folderName, _xmlRoot, "SkipWithAntiCheat", false);
		bool flag = false;
		if (!string.IsNullOrEmpty(elementAttributeValue6) && !StringParsers.TryParseBool(elementAttributeValue6, out flag))
		{
			Log.Warning("[MODS]     " + _folderName + "/ModInfo.xml does have a SkipWithAntiCheat, but its value is not a valid boolean. Assuming 'false'");
			flag = false;
		}
		return new Mod
		{
			Path = _modPath,
			FolderName = _folderName,
			Name = elementAttributeValue,
			DisplayName = elementAttributeValue2,
			Description = elementAttributeValue3,
			Author = elementAttributeValue4,
			Version = version,
			VersionString = text,
			Website = elementAttributeValue5,
			SkipLoadingWithAntiCheat = flag
		};
	}

	// Token: 0x060037E7 RID: 14311 RVA: 0x0016FE58 File Offset: 0x0016E058
	[PublicizedFrom(EAccessModifier.Private)]
	public static string getElementAttributeValue(string _folderName, XElement _xmlParent, string _elementName, bool _logNonExisting = true)
	{
		List<XElement> list = _xmlParent.Elements(_elementName).ToList<XElement>();
		if (list.Count != 1)
		{
			if (_logNonExisting)
			{
				Log.Error(string.Concat(new string[] { "[MODS] ", _folderName, "/ModInfo.xml does not have exactly one '", _elementName, "' element, ignoring" }));
			}
			return null;
		}
		XAttribute xattribute = list[0].Attribute("value");
		if (xattribute == null)
		{
			Log.Error(string.Concat(new string[] { "[MODS] ", _folderName, "/ModInfo.xml '", _elementName, "' element does not have a 'value' attribute, ignoring" }));
			return null;
		}
		return xattribute.Value;
	}

	// Token: 0x060037E8 RID: 14312 RVA: 0x0016FF07 File Offset: 0x0016E107
	[PublicizedFrom(EAccessModifier.Private)]
	public static Mod parseModInfoV1(string _modPath, string _folderName, string _modInfoFilename, XmlFile _xml)
	{
		Log.Error("[MODS]     " + _folderName + "/ModInfo.xml in legacy format. V2 required to load mod");
		return null;
	}

	// Token: 0x060037E9 RID: 14313 RVA: 0x0016FF1F File Offset: 0x0016E11F
	public override string ToString()
	{
		return this.DisplayName;
	}

	// Token: 0x04002D74 RID: 11636
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<Assembly> allAssemblies = new List<Assembly>();

	// Token: 0x04002D75 RID: 11637
	public readonly ReadOnlyCollection<Assembly> AllAssemblies;

	// Token: 0x04002D77 RID: 11639
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex nameValidationRegex = new Regex("^[0-9a-zA-Z_\\-]+$", RegexOptions.Compiled);

	// Token: 0x02000732 RID: 1842
	public enum EModLoadState
	{
		// Token: 0x04002D79 RID: 11641
		LoadNotRequested,
		// Token: 0x04002D7A RID: 11642
		Success,
		// Token: 0x04002D7B RID: 11643
		NotAntiCheatCompatible,
		// Token: 0x04002D7C RID: 11644
		SkippedDueToAntiCheat,
		// Token: 0x04002D7D RID: 11645
		DuplicateModName,
		// Token: 0x04002D7E RID: 11646
		FailedLoadingAssembly,
		// Token: 0x04002D7F RID: 11647
		Failed
	}
}
