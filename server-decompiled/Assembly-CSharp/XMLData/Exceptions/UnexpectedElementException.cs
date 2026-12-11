using System;

namespace XMLData.Exceptions
{
	// Token: 0x02001695 RID: 5781
	public class UnexpectedElementException : XmlParserException
	{
		// Token: 0x0600B511 RID: 46353 RVA: 0x0043C98D File Offset: 0x0043AB8D
		public UnexpectedElementException(string _msg, int _line)
			: base(_msg, _line)
		{
		}
	}
}
