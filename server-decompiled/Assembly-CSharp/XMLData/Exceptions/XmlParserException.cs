using System;

namespace XMLData.Exceptions
{
	// Token: 0x02001696 RID: 5782
	public class XmlParserException : Exception
	{
		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x0600B512 RID: 46354 RVA: 0x0043C9A2 File Offset: 0x0043ABA2
		// (set) Token: 0x0600B513 RID: 46355 RVA: 0x0043C9AA File Offset: 0x0043ABAA
		public int Line
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600B514 RID: 46356 RVA: 0x0043C9B3 File Offset: 0x0043ABB3
		public XmlParserException(string _msg, int _line)
			: base(_msg)
		{
			this.Line = _line;
		}

		// Token: 0x0600B515 RID: 46357 RVA: 0x0043C9C3 File Offset: 0x0043ABC3
		public XmlParserException(string _msg, int _line, Exception _innerException)
			: base(_msg, _innerException)
		{
			this.Line = _line;
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x0600B516 RID: 46358 RVA: 0x0043C9D4 File Offset: 0x0043ABD4
		public override string Message
		{
			get
			{
				return string.Format("{0} (line {1})", base.Message, this.Line);
			}
		}

		// Token: 0x0600B517 RID: 46359 RVA: 0x0043C9F1 File Offset: 0x0043ABF1
		public override string ToString()
		{
			return this.Message;
		}
	}
}
