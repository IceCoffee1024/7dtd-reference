using System;

namespace XMLData.Exceptions
{
	// Token: 0x02001691 RID: 5777
	public class IncorrectAttributeOccurrenceException : XmlParserException
	{
		// Token: 0x0600B50C RID: 46348 RVA: 0x0043C98D File Offset: 0x0043AB8D
		public IncorrectAttributeOccurrenceException(string _msg, int _line)
			: base(_msg, _line)
		{
		}
	}
}
