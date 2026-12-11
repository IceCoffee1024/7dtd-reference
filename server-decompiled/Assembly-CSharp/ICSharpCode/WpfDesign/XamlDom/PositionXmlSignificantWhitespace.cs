using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001663 RID: 5731
	public class PositionXmlSignificantWhitespace : XmlSignificantWhitespace, IXmlLineInfo
	{
		// Token: 0x0600B389 RID: 45961 RVA: 0x004308AF File Offset: 0x0042EAAF
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlSignificantWhitespace(string text, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(text, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B38A RID: 45962 RVA: 0x004308DB File Offset: 0x0042EADB
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x0600B38B RID: 45963 RVA: 0x004308E3 File Offset: 0x0042EAE3
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x0600B38C RID: 45964 RVA: 0x004308EB File Offset: 0x0042EAEB
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086CB RID: 34507
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086CC RID: 34508
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086CD RID: 34509
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
