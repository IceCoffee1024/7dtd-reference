using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001660 RID: 5728
	public class PositionXmlDocumentType : XmlDocumentType, IXmlLineInfo
	{
		// Token: 0x0600B37D RID: 45949 RVA: 0x004307D7 File Offset: 0x0042E9D7
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlDocumentType(string name, string publicId, string systemId, string internalSubset, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(name, publicId, systemId, internalSubset, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B37E RID: 45950 RVA: 0x0043080B File Offset: 0x0042EA0B
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x0600B37F RID: 45951 RVA: 0x00430813 File Offset: 0x0042EA13
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x0600B380 RID: 45952 RVA: 0x0043081B File Offset: 0x0042EA1B
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086C2 RID: 34498
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086C3 RID: 34499
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086C4 RID: 34500
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
