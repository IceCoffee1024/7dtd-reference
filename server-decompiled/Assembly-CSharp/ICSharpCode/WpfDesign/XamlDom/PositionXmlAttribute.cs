using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x0200165C RID: 5724
	public class PositionXmlAttribute : XmlAttribute, IXmlLineInfo
	{
		// Token: 0x0600B36D RID: 45933 RVA: 0x004306C2 File Offset: 0x0042E8C2
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(prefix, localName, namespaceURI, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B36E RID: 45934 RVA: 0x004306F4 File Offset: 0x0042E8F4
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x0600B36F RID: 45935 RVA: 0x004306FC File Offset: 0x0042E8FC
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x0600B370 RID: 45936 RVA: 0x00430704 File Offset: 0x0042E904
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086B6 RID: 34486
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086B7 RID: 34487
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086B8 RID: 34488
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
