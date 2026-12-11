using System;
using System.Threading;

// Token: 0x02001402 RID: 5122
public sealed class AtomicCounter
{
	// Token: 0x17001323 RID: 4899
	// (get) Token: 0x0600A087 RID: 41095 RVA: 0x003CA0F9 File Offset: 0x003C82F9
	public int Value
	{
		get
		{
			return this.m_counter;
		}
	}

	// Token: 0x0600A088 RID: 41096 RVA: 0x003CA101 File Offset: 0x003C8301
	public int Increment()
	{
		return Interlocked.Increment(ref this.m_counter);
	}

	// Token: 0x0600A089 RID: 41097 RVA: 0x003CA10E File Offset: 0x003C830E
	public int Decrement()
	{
		return Interlocked.Decrement(ref this.m_counter);
	}

	// Token: 0x040079A2 RID: 31138
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_counter;
}
