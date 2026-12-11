using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001662 RID: 5730
	public class PositionXmlProcessingInstruction : XmlProcessingInstruction, IXmlLineInfo
	{
		// Token: 0x0600B385 RID: 45957 RVA: 0x00430867 File Offset: 0x0042EA67
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlProcessingInstruction(string target, string data, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(target, data, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B386 RID: 45958 RVA: 0x00430897 File Offset: 0x0042EA97
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x0600B387 RID: 45959 RVA: 0x0043089F File Offset: 0x0042EA9F
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x0600B388 RID: 45960 RVA: 0x004308A7 File Offset: 0x0042EAA7
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086C8 RID: 34504
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086C9 RID: 34505
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086CA RID: 34506
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
