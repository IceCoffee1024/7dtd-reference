using System;

namespace XMLData.Exceptions
{
	// Token: 0x02001693 RID: 5779
	public class MissingAttributeException : XmlParserException
	{
		// Token: 0x0600B50F RID: 46351 RVA: 0x0043C98D File Offset: 0x0043AB8D
		public MissingAttributeException(string _msg, int _line)
			: base(_msg, _line)
		{
		}
	}
}
