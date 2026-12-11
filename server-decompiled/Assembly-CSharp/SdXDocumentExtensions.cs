using System;
using System.IO;
using System.Xml.Linq;

// Token: 0x02000A23 RID: 2595
public static class SdXDocumentExtensions
{
	// Token: 0x06004D7E RID: 19838 RVA: 0x001DDC30 File Offset: 0x001DBE30
	public static void SdSave(this XDocument xmlDoc, string filename)
	{
		using (Stream stream = SdFile.Open(filename, FileMode.Create, FileAccess.Write, FileShare.Read))
		{
			xmlDoc.Save(stream);
		}
	}
}
