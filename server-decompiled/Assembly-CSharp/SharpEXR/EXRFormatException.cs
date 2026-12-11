using System;

namespace SharpEXR
{
	// Token: 0x02001721 RID: 5921
	public class EXRFormatException : Exception
	{
		// Token: 0x0600B8C3 RID: 47299 RVA: 0x003CA7B7 File Offset: 0x003C89B7
		public EXRFormatException()
		{
		}

		// Token: 0x0600B8C4 RID: 47300 RVA: 0x003CA7BF File Offset: 0x003C89BF
		public EXRFormatException(string message)
			: base(message)
		{
		}

		// Token: 0x0600B8C5 RID: 47301 RVA: 0x003CA7C8 File Offset: 0x003C89C8
		public EXRFormatException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
