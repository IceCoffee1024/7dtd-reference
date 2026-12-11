using System;

// Token: 0x02000C57 RID: 3159
public class QTDataElement
{
	// Token: 0x06005FA8 RID: 24488 RVA: 0x00260954 File Offset: 0x0025EB54
	public QTDataElement()
	{
		this.Data = null;
		this.Key = 0L;
		this.LLPosX = 0;
		this.LLPosY = 0;
	}

	// Token: 0x06005FA9 RID: 24489 RVA: 0x00260979 File Offset: 0x0025EB79
	public QTDataElement(int _LLPosX, int _LLPosY, byte[] _Data)
	{
		this.LLPosX = _LLPosX;
		this.LLPosY = _LLPosY;
		this.Data = _Data;
	}

	// Token: 0x04004B2F RID: 19247
	public byte[] Data;

	// Token: 0x04004B30 RID: 19248
	public long Key;

	// Token: 0x04004B31 RID: 19249
	public int LLPosX;

	// Token: 0x04004B32 RID: 19250
	public int LLPosY;
}
