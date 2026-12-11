using System;

// Token: 0x02000065 RID: 101
public class LastAccessHelper
{
	// Token: 0x1700002E RID: 46
	// (get) Token: 0x060001FA RID: 506 RVA: 0x000110EC File Offset: 0x0000F2EC
	public DateTime Time
	{
		get
		{
			object @lock = this.m_lock;
			DateTime dateTime;
			lock (@lock)
			{
				dateTime = ((this.m_numActive > 0) ? DateTime.Now : this.m_time);
			}
			return dateTime;
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00011140 File Offset: 0x0000F340
	public LastAccessHelper.Scope CreateScope()
	{
		return new LastAccessHelper.Scope(this);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00011148 File Offset: 0x0000F348
	[PublicizedFrom(EAccessModifier.Private)]
	public void Increment()
	{
		object @lock = this.m_lock;
		lock (@lock)
		{
			this.m_numActive++;
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00011190 File Offset: 0x0000F390
	[PublicizedFrom(EAccessModifier.Private)]
	public void Decrement()
	{
		object @lock = this.m_lock;
		lock (@lock)
		{
			this.m_numActive--;
			if (this.m_numActive == 0)
			{
				this.m_time = DateTime.Now;
			}
		}
	}

	// Token: 0x040002A9 RID: 681
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly object m_lock = new object();

	// Token: 0x040002AA RID: 682
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_numActive;

	// Token: 0x040002AB RID: 683
	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime m_time = DateTime.Now;

	// Token: 0x02000066 RID: 102
	public struct Scope : IDisposable
	{
		// Token: 0x060001FF RID: 511 RVA: 0x0001120E File Offset: 0x0000F40E
		public Scope(LastAccessHelper parent)
		{
			this.m_parent = parent;
			this.m_parent.Increment();
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00011222 File Offset: 0x0000F422
		public void Dispose()
		{
			LastAccessHelper parent = this.m_parent;
			if (parent != null)
			{
				parent.Decrement();
			}
			this.m_parent = null;
		}

		// Token: 0x040002AC RID: 684
		[PublicizedFrom(EAccessModifier.Private)]
		public LastAccessHelper m_parent;
	}
}
