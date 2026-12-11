using System;

namespace XMLData.Exceptions
{
	// Token: 0x02001692 RID: 5778
	public class InvalidValueException : XmlParserException
	{
		// Token: 0x0600B50D RID: 46349 RVA: 0x0043C98D File Offset: 0x0043AB8D
		public InvalidValueException(string _msg, int _line)
			: base(_msg, _line)
		{
		}

		// Token: 0x0600B50E RID: 46350 RVA: 0x0043C997 File Offset: 0x0043AB97
		public InvalidValueException(string _msg, int _line, Exception _innerException)
			: base(_msg, _line, _innerException)
		{
		}
	}
}
