using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02000AD1 RID: 2769
public class SignLibrary
{
	// Token: 0x06005296 RID: 21142 RVA: 0x001FA52C File Offset: 0x001F872C
	public void WriteXml(string filePath)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.CreateXmlDeclaration();
		XmlElement xmlElement = xmlDocument.AddXmlElement("signs");
		xmlElement.SetAttribute("version", 2.ToString());
		foreach (KeyValuePair<Guid, SignData> keyValuePair in this.signs)
		{
			keyValuePair.Value.WriteXml(xmlElement);
		}
		xmlDocument.SdSave(filePath);
	}

	// Token: 0x06005297 RID: 21143 RVA: 0x001FA5BC File Offset: 0x001F87BC
	public void ReadXml(XmlFile _xmlFile)
	{
		this.signs.Clear();
		XElement root = _xmlFile.XmlDoc.Root;
		int num = this.ReadVersion(root);
		foreach (XElement xelement in this.MigrateToCurrentVersion(root, num, _xmlFile).Elements(XNames.sign))
		{
			SignData signData = SignData.ReadXML(xelement);
			if (this.signs.ContainsKey(signData.guid))
			{
				Log.Error(string.Format("Duplicate sign guid '{0}' found in sign library: '{1}/{2}'", signData.guid, _xmlFile.Directory, _xmlFile.Filename));
			}
			else
			{
				this.signs[signData.guid] = signData;
			}
		}
		if (num < 2)
		{
			Log.Error("Out-of-date sign library loaded in build: " + _xmlFile.Directory + "/" + _xmlFile.Filename);
		}
	}

	// Token: 0x06005298 RID: 21144 RVA: 0x001FA6A4 File Offset: 0x001F88A4
	[PublicizedFrom(EAccessModifier.Private)]
	public int ReadVersion(XElement root)
	{
		XAttribute xattribute = root.Attribute("version");
		if (xattribute == null)
		{
			Log.Warning("Sign library has no version attribute, assuming legacy format (v0)");
			return 0;
		}
		int num;
		if (!int.TryParse(xattribute.Value, out num))
		{
			Log.Error("Invalid version attribute value: '" + xattribute.Value + "', assuming legacy format (v0)");
			return 0;
		}
		return num;
	}

	// Token: 0x06005299 RID: 21145 RVA: 0x001FA700 File Offset: 0x001F8900
	[PublicizedFrom(EAccessModifier.Private)]
	public XElement MigrateToCurrentVersion(XElement root, int fromVersion, XmlFile xmlFile)
	{
		if (fromVersion == 2)
		{
			return root;
		}
		if (fromVersion > 2)
		{
			Log.Error(string.Concat(new string[]
			{
				string.Format("Sign library version {0} is newer than supported version {1}. ", fromVersion, 2),
				"File: '",
				xmlFile.Directory,
				"/",
				xmlFile.Filename,
				"'. Data loss may occur!"
			}));
			return root;
		}
		Log.Out(string.Format("Migrating sign library from v{0} to v{1}: '{2}/{3}'", new object[] { fromVersion, 2, xmlFile.Directory, xmlFile.Filename }));
		XElement xelement = root;
		for (int i = fromVersion; i < 2; i++)
		{
			xelement = SignLibraryMigrations.Migrate(xelement, i, i + 1);
		}
		return xelement;
	}

	// Token: 0x04004039 RID: 16441
	public const int CurrentVersion = 2;

	// Token: 0x0400403A RID: 16442
	[PublicizedFrom(EAccessModifier.Private)]
	public const string VersionAttributeName = "version";

	// Token: 0x0400403B RID: 16443
	public readonly Dictionary<Guid, SignData> signs = new Dictionary<Guid, SignData>();
}
