using System;
using System.Collections;
using System.Xml.Linq;

// Token: 0x02000D60 RID: 3424
public class WorldGlobalFromXml
{
	// Token: 0x06006797 RID: 26519 RVA: 0x002938D4 File Offset: 0x00291AD4
	public static IEnumerator Load(XmlFile _xmlFile)
	{
		XElement root = _xmlFile.XmlDoc.Root;
		if (!root.HasElements)
		{
			throw new Exception("No element <world> found!");
		}
		foreach (XContainer xcontainer in root.Elements("environment"))
		{
			DynamicProperties dynamicProperties = new DynamicProperties();
			foreach (XElement xelement in xcontainer.Elements("property"))
			{
				dynamicProperties.Add(xelement, false);
			}
			WorldEnvironment.Properties = dynamicProperties;
		}
		WorldEnvironment.OnXMLChanged();
		yield break;
	}

	// Token: 0x06006798 RID: 26520 RVA: 0x002938E3 File Offset: 0x00291AE3
	public static void Reload(XmlFile xmlFile)
	{
		ThreadManager.RunCoroutineSync(WorldGlobalFromXml.Load(xmlFile));
	}
}
