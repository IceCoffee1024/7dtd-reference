using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001664 RID: 5732
	public class PositionXmlText : XmlText, IXmlLineInfo
	{
		// Token: 0x0600B38D RID: 45965 RVA: 0x004308F3 File Offset: 0x0042EAF3
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlText(string text, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(text, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B38E RID: 45966 RVA: 0x0043091F File Offset: 0x0042EB1F
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x0600B38F RID: 45967 RVA: 0x00430927 File Offset: 0x0042EB27
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x0600B390 RID: 45968 RVA: 0x0043092F File Offset: 0x0042EB2F
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086CE RID: 34510
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086CF RID: 34511
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086D0 RID: 34512
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
