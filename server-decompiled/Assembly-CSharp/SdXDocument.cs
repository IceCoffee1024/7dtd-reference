using System;
using System.IO;
using System.Xml.Linq;

// Token: 0x02000A22 RID: 2594
public static class SdXDocument
{
	// Token: 0x06004D7D RID: 19837 RVA: 0x001DDBF8 File Offset: 0x001DBDF8
	public static XDocument Load(string filename)
	{
		XDocument xdocument;
		using (Stream stream = SdFile.OpenRead(filename))
		{
			xdocument = XDocument.Load(stream);
		}
		return xdocument;
	}
}
