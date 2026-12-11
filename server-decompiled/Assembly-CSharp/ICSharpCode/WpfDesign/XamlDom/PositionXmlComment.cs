using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x0200165E RID: 5726
	public class PositionXmlComment : XmlComment, IXmlLineInfo
	{
		// Token: 0x0600B375 RID: 45941 RVA: 0x00430750 File Offset: 0x0042E950
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlComment(string data, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(data, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B376 RID: 45942 RVA: 0x0043077C File Offset: 0x0042E97C
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x0600B377 RID: 45943 RVA: 0x00430784 File Offset: 0x0042E984
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x0600B378 RID: 45944 RVA: 0x0043078C File Offset: 0x0042E98C
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086BC RID: 34492
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086BD RID: 34493
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086BE RID: 34494
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
