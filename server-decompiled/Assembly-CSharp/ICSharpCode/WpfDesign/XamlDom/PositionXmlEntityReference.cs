using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x02001661 RID: 5729
	public class PositionXmlEntityReference : XmlEntityReference, IXmlLineInfo
	{
		// Token: 0x0600B381 RID: 45953 RVA: 0x00430823 File Offset: 0x0042EA23
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlEntityReference(string name, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(name, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B382 RID: 45954 RVA: 0x0043084F File Offset: 0x0042EA4F
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x0600B383 RID: 45955 RVA: 0x00430857 File Offset: 0x0042EA57
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x0600B384 RID: 45956 RVA: 0x0043085F File Offset: 0x0042EA5F
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086C5 RID: 34501
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086C6 RID: 34502
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086C7 RID: 34503
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
