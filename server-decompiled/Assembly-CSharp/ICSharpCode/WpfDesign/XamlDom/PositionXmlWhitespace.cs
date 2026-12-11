using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001665 RID: 5733
	public class PositionXmlWhitespace : XmlWhitespace, IXmlLineInfo
	{
		// Token: 0x0600B391 RID: 45969 RVA: 0x00430937 File Offset: 0x0042EB37
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlWhitespace(string text, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(text, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B392 RID: 45970 RVA: 0x00430963 File Offset: 0x0042EB63
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x0600B393 RID: 45971 RVA: 0x0043096B File Offset: 0x0042EB6B
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x0600B394 RID: 45972 RVA: 0x00430973 File Offset: 0x0042EB73
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086D1 RID: 34513
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086D2 RID: 34514
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086D3 RID: 34515
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
