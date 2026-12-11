using System;

namespace XMLData.Exceptions
{
	// Token: 0x02001694 RID: 5780
	public class RedefinedElementException : XmlParserException
	{
		// Token: 0x0600B510 RID: 46352 RVA: 0x0043C98D File Offset: 0x0043AB8D
		public RedefinedElementException(string _msg, int _line)
			: base(_msg, _line)
		{
		}
	}
}
