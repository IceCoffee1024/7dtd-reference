using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x0200165D RID: 5725
	public class PositionXmlCDataSection : XmlCDataSection, IXmlLineInfo
	{
		// Token: 0x0600B371 RID: 45937 RVA: 0x0043070C File Offset: 0x0042E90C
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlCDataSection(string data, XmlDocument doc, IXmlLineInfo lineInfo)
			: base(data, doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B372 RID: 45938 RVA: 0x00430738 File Offset: 0x0042E938
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x0600B373 RID: 45939 RVA: 0x00430740 File Offset: 0x0042E940
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x0600B374 RID: 45940 RVA: 0x00430748 File Offset: 0x0042E948
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086B9 RID: 34489
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086BA RID: 34490
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086BB RID: 34491
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
