using System;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom
{
	// Token: 0x0200165F RID: 5727
	public class PositionXmlDocumentFragment : XmlDocumentFragment, IXmlLineInfo
	{
		// Token: 0x0600B379 RID: 45945 RVA: 0x00430794 File Offset: 0x0042E994
		[PublicizedFrom(EAccessModifier.Internal)]
		public PositionXmlDocumentFragment(XmlDocument doc, IXmlLineInfo lineInfo)
			: base(doc)
		{
			if (lineInfo != null)
			{
				this.lineNumber = lineInfo.LineNumber;
				this.linePosition = lineInfo.LinePosition;
				this.hasLineInfo = true;
			}
		}

		// Token: 0x0600B37A RID: 45946 RVA: 0x004307BF File Offset: 0x0042E9BF
		public bool HasLineInfo()
		{
			return this.hasLineInfo;
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x0600B37B RID: 45947 RVA: 0x004307C7 File Offset: 0x0042E9C7
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x0600B37C RID: 45948 RVA: 0x004307CF File Offset: 0x0042E9CF
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x040086BF RID: 34495
		[PublicizedFrom(EAccessModifier.Private)]
		public int lineNumber;

		// Token: 0x040086C0 RID: 34496
		[PublicizedFrom(EAccessModifier.Private)]
		public int linePosition;

		// Token: 0x040086C1 RID: 34497
		[PublicizedFrom(EAccessModifier.Private)]
		public bool hasLineInfo;
	}
}
