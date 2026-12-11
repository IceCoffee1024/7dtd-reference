using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001666 RID: 5734
	public class PositionXmlDeclaration : XmlDeclaration, IXmlLineInfo
	{
		// Token: 0x0600B395 RID: 45973 RVA: 0x0043097B File Offset: 0x0042EB7B
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlDeclaration(string version, string encoding, string standalone, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(version, encoding, standalone, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B396 RID: 45974 RVA: 0x004309AD File Offset: 0x0042EBAD
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x0600B397 RID: 45975 RVA: 0x004309B5 File Offset: 0x0042EBB5
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x0600B398 RID: 45976 RVA: 0x004309BD File Offset: 0x0042EBBD
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086D4 RID: 34516
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086D5 RID: 34517
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086D6 RID: 34518
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
