using System;

// Token: 0x02000A12 RID: 2578
public readonly struct SaveDataSizes
{
	// Token: 0x06004C66 RID: 19558 RVA: 0x001DB830 File Offset: 0x001D9A30
	public SaveDataSizes(long total, long remaining)
	{
		this.m_total = total;
		this.m_remaining = remaining;
	}

	// Token: 0x17000849 RID: 2121
	// (get) Token: 0x06004C67 RID: 19559 RVA: 0x001DB840 File Offset: 0x001D9A40
	public long Total
	{
		get
		{
			return this.m_total;
		}
	}

	// Token: 0x1700084A RID: 2122
	// (get) Token: 0x06004C68 RID: 19560 RVA: 0x001DB848 File Offset: 0x001D9A48
	public long Used
	{
		get
		{
			return this.m_total - this.m_remaining;
		}
	}

	// Token: 0x1700084B RID: 2123
	// (get) Token: 0x06004C69 RID: 19561 RVA: 0x001DB857 File Offset: 0x001D9A57
	public long Remaining
	{
		get
		{
			return this.m_remaining;
		}
	}

	// Token: 0x04003C23 RID: 15395
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly long m_total;

	// Token: 0x04003C24 RID: 15396
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly long m_remaining;
}
