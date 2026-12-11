using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x0200165B RID: 5723
	public class PositionXmlElement : XmlElement, IXmlLineInfo
	{
		// Token: 0x0600B369 RID: 45929 RVA: 0x00430678 File Offset: 0x0042E878
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlElement(string prefix, string localName, string namespaceURI, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(prefix, localName, namespaceURI, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B36A RID: 45930 RVA: 0x004306AA File Offset: 0x0042E8AA
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x0600B36B RID: 45931 RVA: 0x004306B2 File Offset: 0x0042E8B2
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x0600B36C RID: 45932 RVA: 0x004306BA File Offset: 0x0042E8BA
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086B3 RID: 34483
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086B4 RID: 34484
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086B5 RID: 34485
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
