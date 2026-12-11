using System;
using System.IO;
using System.Xml;

// Token: 0x02000A24 RID: 2596
public static class SdXmlDocumentExtensions
{
	// Token: 0x06004D7F RID: 19839 RVA: 0x001DDC6C File Offset: 0x001DBE6C
	public static void SdLoad(this XmlDocument xmlDoc, string filename)
	{
		using (Stream stream = SdFile.OpenRead(filename))
		{
			xmlDoc.Load(stream);
		}
	}

	// Token: 0x06004D80 RID: 19840 RVA: 0x001DDCA4 File Offset: 0x001DBEA4
	public static void SdSave(this XmlDocument xmlDoc, string filename)
	{
		using (Stream stream = SdFile.Open(filename, FileMode.Create, FileAccess.Write, FileShare.Read))
		{
			xmlDoc.Save(stream);
		}
	}
}
