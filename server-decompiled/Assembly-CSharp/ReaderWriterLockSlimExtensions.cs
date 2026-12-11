using System;
using System.Threading;

// Token: 0x020014BC RID: 5308
public static class ReaderWriterLockSlimExtensions
{
	// Token: 0x0600A63C RID: 42556 RVA: 0x003E0199 File Offset: 0x003DE399
	public static ReaderWriterLockSlimExtensions.ReadScope ReadLockScope(this ReaderWriterLockSlim lockSlim)
	{
		return new ReaderWriterLockSlimExtensions.ReadScope(lockSlim);
	}

	// Token: 0x0600A63D RID: 42557 RVA: 0x003E01A1 File Offset: 0x003DE3A1
	public static ReaderWriterLockSlimExtensions.WriteScope WriteLockScope(this ReaderWriterLockSlim lockSlim)
	{
		return new ReaderWriterLockSlimExtensions.WriteScope(lockSlim);
	}

	// Token: 0x0600A63E RID: 42558 RVA: 0x003E01A9 File Offset: 0x003DE3A9
	public static ReaderWriterLockSlimExtensions.UpgradeableReadScope UpgradableReadLockScope(this ReaderWriterLockSlim lockSlim)
	{
		return new ReaderWriterLockSlimExtensions.UpgradeableReadScope(lockSlim);
	}

	// Token: 0x020014BD RID: 5309
	public readonly struct ReadScope : IDisposable
	{
		// Token: 0x0600A63F RID: 42559 RVA: 0x003E01B1 File Offset: 0x003DE3B1
		public ReadScope(ReaderWriterLockSlim lockSlim)
		{
			this.m_lockSlim = lockSlim;
			this.m_lockSlim.EnterReadLock();
		}

		// Token: 0x0600A640 RID: 42560 RVA: 0x003E01C5 File Offset: 0x003DE3C5
		public void Dispose()
		{
			this.m_lockSlim.ExitReadLock();
		}

		// Token: 0x04007BEA RID: 31722
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly ReaderWriterLockSlim m_lockSlim;
	}

	// Token: 0x020014BE RID: 5310
	public readonly struct WriteScope : IDisposable
	{
		// Token: 0x0600A641 RID: 42561 RVA: 0x003E01D2 File Offset: 0x003DE3D2
		public WriteScope(ReaderWriterLockSlim lockSlim)
		{
			this.m_lockSlim = lockSlim;
			this.m_lockSlim.EnterWriteLock();
		}

		// Token: 0x0600A642 RID: 42562 RVA: 0x003E01E6 File Offset: 0x003DE3E6
		public void Dispose()
		{
			this.m_lockSlim.ExitWriteLock();
		}

		// Token: 0x04007BEB RID: 31723
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly ReaderWriterLockSlim m_lockSlim;
	}

	// Token: 0x020014BF RID: 5311
	public readonly struct UpgradeableReadScope : IDisposable
	{
		// Token: 0x0600A643 RID: 42563 RVA: 0x003E01F3 File Offset: 0x003DE3F3
		public UpgradeableReadScope(ReaderWriterLockSlim lockSlim)
		{
			this.m_lockSlim = lockSlim;
			this.m_lockSlim.EnterUpgradeableReadLock();
		}

		// Token: 0x0600A644 RID: 42564 RVA: 0x003E0207 File Offset: 0x003DE407
		public void Dispose()
		{
			this.m_lockSlim.ExitUpgradeableReadLock();
		}

		// Token: 0x04007BEC RID: 31724
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly ReaderWriterLockSlim m_lockSlim;
	}
}
