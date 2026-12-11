using System;

// Token: 0x02001485 RID: 5253
public struct SNetPackageInfo
{
	// Token: 0x0600A47D RID: 42109 RVA: 0x003D9A15 File Offset: 0x003D7C15
	public SNetPackageInfo(int _id, int _size)
	{
		this.Tick = GameTimer.Instance.ticks;
		this.Id = _id;
		this.Size = _size;
	}

	// Token: 0x04007B28 RID: 31528
	public readonly ulong Tick;

	// Token: 0x04007B29 RID: 31529
	public readonly int Id;

	// Token: 0x04007B2A RID: 31530
	public readonly int Size;
}
