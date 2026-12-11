using System;

// Token: 0x0200140A RID: 5130
public class DebugWrapperException : Exception
{
	// Token: 0x0600A0B4 RID: 41140 RVA: 0x003CA7B7 File Offset: 0x003C89B7
	public DebugWrapperException()
	{
	}

	// Token: 0x0600A0B5 RID: 41141 RVA: 0x003CA7BF File Offset: 0x003C89BF
	public DebugWrapperException(string message)
		: base(message)
	{
	}

	// Token: 0x0600A0B6 RID: 41142 RVA: 0x003CA7C8 File Offset: 0x003C89C8
	public DebugWrapperException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
