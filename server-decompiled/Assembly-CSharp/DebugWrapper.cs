using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02001404 RID: 5124
public abstract class DebugWrapper
{
	// Token: 0x0600A094 RID: 41108 RVA: 0x003CA28C File Offset: 0x003C848C
	[PublicizedFrom(EAccessModifier.Protected)]
	public DebugWrapper(DebugWrapper parent)
	{
		this.m_readCounter = ((parent != null) ? parent.m_readCounter : null) ?? new AtomicCounter();
		this.m_writeCounter = ((parent != null) ? parent.m_writeCounter : null) ?? new AtomicCounter();
		this.DebugNonMainThreadAccess = parent != null && parent.DebugNonMainThreadAccess;
		this.DebugConcurrentModifications = parent != null && parent.DebugConcurrentModifications;
	}

	// Token: 0x17001326 RID: 4902
	// (get) Token: 0x0600A095 RID: 41109 RVA: 0x003CA2F9 File Offset: 0x003C84F9
	// (set) Token: 0x0600A096 RID: 41110 RVA: 0x003CA301 File Offset: 0x003C8501
	public bool DebugNonMainThreadAccess { get; set; }

	// Token: 0x17001327 RID: 4903
	// (get) Token: 0x0600A097 RID: 41111 RVA: 0x003CA30A File Offset: 0x003C850A
	// (set) Token: 0x0600A098 RID: 41112 RVA: 0x003CA312 File Offset: 0x003C8512
	public bool DebugConcurrentModifications { get; set; }

	// Token: 0x17001328 RID: 4904
	// (get) Token: 0x0600A099 RID: 41113 RVA: 0x003CA31B File Offset: 0x003C851B
	public bool NeedsScope
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.DebugConcurrentModifications;
		}
	}

	// Token: 0x0600A09A RID: 41114 RVA: 0x003CA324 File Offset: 0x003C8524
	[PublicizedFrom(EAccessModifier.Protected)]
	public IDisposable DebugReadScope()
	{
		if (this.DebugNonMainThreadAccess && !ThreadManager.IsMainThread())
		{
			Log.Exception(new DebugWrapperException("A read is being issued outside of the main thread."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.NonMainThreadException));
		}
		if (!this.NeedsScope)
		{
			return DebugWrapper.DummyScope.Instance;
		}
		return new DebugWrapper.ReadScope(this);
	}

	// Token: 0x0600A09B RID: 41115 RVA: 0x003CA374 File Offset: 0x003C8574
	[PublicizedFrom(EAccessModifier.Protected)]
	public IDisposable DebugReadWriteScope()
	{
		if (this.DebugNonMainThreadAccess && !ThreadManager.IsMainThread())
		{
			Log.Exception(new DebugWrapperException("A read/write is being issued outside of the main thread."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.NonMainThreadException));
		}
		if (!this.NeedsScope)
		{
			return DebugWrapper.DummyScope.Instance;
		}
		return new DebugWrapper.ReadWriteScope(this);
	}

	// Token: 0x0600A09C RID: 41116 RVA: 0x003CA3C3 File Offset: 0x003C85C3
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator<T> DebugEnumerator<T>(IEnumerator<T> enumerator)
	{
		return new DebugWrapper.Enumerator<T>(this.DebugReadScope(), enumerator);
	}

	// Token: 0x0600A09D RID: 41117 RVA: 0x003CA3D1 File Offset: 0x003C85D1
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator DebugEnumerator(IEnumerator enumerator)
	{
		return new DebugWrapper.Enumerator(this.DebugReadScope(), enumerator);
	}

	// Token: 0x040079A4 RID: 31140
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly AtomicCounter m_readCounter;

	// Token: 0x040079A5 RID: 31141
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly AtomicCounter m_writeCounter;

	// Token: 0x02001405 RID: 5125
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class DummyScope : IDisposable
	{
		// Token: 0x0600A09E RID: 41118 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Private)]
		public DummyScope()
		{
		}

		// Token: 0x0600A09F RID: 41119 RVA: 0x000027FC File Offset: 0x000009FC
		public void Dispose()
		{
		}

		// Token: 0x040079A8 RID: 31144
		public static readonly DebugWrapper.DummyScope Instance = new DebugWrapper.DummyScope();
	}

	// Token: 0x02001406 RID: 5126
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class ReadScope : IDisposable
	{
		// Token: 0x0600A0A1 RID: 41121 RVA: 0x003CA3EC File Offset: 0x003C85EC
		public ReadScope(DebugWrapper wrapper)
		{
			this.m_wrapper = wrapper;
			if (this.m_wrapper.DebugConcurrentModifications && this.m_wrapper.m_writeCounter.Value > 0)
			{
				Log.Exception(new DebugWrapperException("A read is being issued while there are active writers."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.ConcurrentModificationError));
				this.m_concurrentModificationNotified = true;
			}
			this.m_wrapper.m_readCounter.Increment();
		}

		// Token: 0x0600A0A2 RID: 41122 RVA: 0x003CA460 File Offset: 0x003C8660
		[PublicizedFrom(EAccessModifier.Protected)]
		public ~ReadScope()
		{
			this.Dispose(false);
		}

		// Token: 0x0600A0A3 RID: 41123 RVA: 0x003CA490 File Offset: 0x003C8690
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600A0A4 RID: 41124 RVA: 0x003CA4A0 File Offset: 0x003C86A0
		[PublicizedFrom(EAccessModifier.Private)]
		public void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			this.m_disposed = true;
			if (!disposing)
			{
				Log.Error("DebugWrapper.ReadScope was not disposed of correctly.");
			}
			this.m_wrapper.m_readCounter.Decrement();
			if (!this.m_concurrentModificationNotified && this.m_wrapper.DebugConcurrentModifications && this.m_wrapper.m_writeCounter.Value > 0)
			{
				Log.Exception(new DebugWrapperException("A read was issued while there were active writers."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.ConcurrentModificationError));
			}
		}

		// Token: 0x040079A9 RID: 31145
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly DebugWrapper m_wrapper;

		// Token: 0x040079AA RID: 31146
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly bool m_concurrentModificationNotified;

		// Token: 0x040079AB RID: 31147
		[PublicizedFrom(EAccessModifier.Private)]
		public bool m_disposed;
	}

	// Token: 0x02001407 RID: 5127
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class ReadWriteScope : IDisposable
	{
		// Token: 0x0600A0A5 RID: 41125 RVA: 0x003CA524 File Offset: 0x003C8724
		public ReadWriteScope(DebugWrapper wrapper)
		{
			this.m_wrapper = wrapper;
			if (this.m_wrapper.DebugConcurrentModifications && this.m_wrapper.m_writeCounter.Value > 0)
			{
				if (this.m_wrapper.m_writeCounter.Value > 0)
				{
					Log.Exception(new DebugWrapperException("A read/write is being issued while there are active writers."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.ConcurrentModificationError));
				}
				else if (this.m_wrapper.m_readCounter.Value > 0)
				{
					Log.Exception(new DebugWrapperException("A read/write is being issued while there are active readers."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.ConcurrentModificationError));
				}
				this.m_concurrentModificationNotified = true;
			}
			this.m_wrapper.m_readCounter.Increment();
			this.m_wrapper.m_writeCounter.Increment();
		}

		// Token: 0x0600A0A6 RID: 41126 RVA: 0x003CA5F0 File Offset: 0x003C87F0
		[PublicizedFrom(EAccessModifier.Protected)]
		public ~ReadWriteScope()
		{
			this.Dispose(false);
		}

		// Token: 0x0600A0A7 RID: 41127 RVA: 0x003CA620 File Offset: 0x003C8820
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600A0A8 RID: 41128 RVA: 0x003CA630 File Offset: 0x003C8830
		[PublicizedFrom(EAccessModifier.Private)]
		public void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			this.m_disposed = true;
			if (!disposing)
			{
				Log.Error("DebugWrapper.ReadWriteScope was not disposed of correctly.");
			}
			this.m_wrapper.m_writeCounter.Decrement();
			this.m_wrapper.m_readCounter.Decrement();
			if (!this.m_concurrentModificationNotified && this.m_wrapper.DebugConcurrentModifications)
			{
				if (this.m_wrapper.m_writeCounter.Value > 0)
				{
					Log.Exception(new DebugWrapperException("A read/write was issued while there were active writers."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.ConcurrentModificationError));
					return;
				}
				if (this.m_wrapper.m_readCounter.Value > 0)
				{
					Log.Exception(new DebugWrapperException("A read/write was issued while there are active readers."), null, "DebugWrapper", new SdtdErrorCodes?(SdtdErrorCodes.ConcurrentModificationError));
				}
			}
		}

		// Token: 0x040079AC RID: 31148
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly DebugWrapper m_wrapper;

		// Token: 0x040079AD RID: 31149
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly bool m_concurrentModificationNotified;

		// Token: 0x040079AE RID: 31150
		[PublicizedFrom(EAccessModifier.Private)]
		public bool m_disposed;
	}

	// Token: 0x02001408 RID: 5128
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class Enumerator : IEnumerator, IDisposable
	{
		// Token: 0x0600A0A9 RID: 41129 RVA: 0x003CA6F6 File Offset: 0x003C88F6
		public Enumerator(IDisposable scope, IEnumerator enumerator)
		{
			this.m_scope = scope;
			this.m_enumerator = enumerator;
		}

		// Token: 0x0600A0AA RID: 41130 RVA: 0x003CA70C File Offset: 0x003C890C
		public void Dispose()
		{
			this.m_scope.Dispose();
			IDisposable disposable = this.m_enumerator as IDisposable;
			if (disposable == null)
			{
				return;
			}
			disposable.Dispose();
		}

		// Token: 0x0600A0AB RID: 41131 RVA: 0x003CA72E File Offset: 0x003C892E
		public bool MoveNext()
		{
			return this.m_enumerator.MoveNext();
		}

		// Token: 0x0600A0AC RID: 41132 RVA: 0x003CA73B File Offset: 0x003C893B
		public void Reset()
		{
			this.m_enumerator.Reset();
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x0600A0AD RID: 41133 RVA: 0x003CA748 File Offset: 0x003C8948
		public object Current
		{
			get
			{
				return this.m_enumerator.Current;
			}
		}

		// Token: 0x040079AF RID: 31151
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly IDisposable m_scope;

		// Token: 0x040079B0 RID: 31152
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly IEnumerator m_enumerator;
	}

	// Token: 0x02001409 RID: 5129
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class Enumerator<T> : IEnumerator<T>, IEnumerator, IDisposable
	{
		// Token: 0x0600A0AE RID: 41134 RVA: 0x003CA755 File Offset: 0x003C8955
		public Enumerator(IDisposable scope, IEnumerator<T> enumerator)
		{
			this.m_scope = scope;
			this.m_enumerator = enumerator;
		}

		// Token: 0x0600A0AF RID: 41135 RVA: 0x003CA76B File Offset: 0x003C896B
		public void Dispose()
		{
			this.m_scope.Dispose();
			this.m_enumerator.Dispose();
		}

		// Token: 0x0600A0B0 RID: 41136 RVA: 0x003CA783 File Offset: 0x003C8983
		public bool MoveNext()
		{
			return this.m_enumerator.MoveNext();
		}

		// Token: 0x0600A0B1 RID: 41137 RVA: 0x003CA790 File Offset: 0x003C8990
		public void Reset()
		{
			this.m_enumerator.Reset();
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x0600A0B2 RID: 41138 RVA: 0x003CA79D File Offset: 0x003C899D
		public T Current
		{
			get
			{
				return this.m_enumerator.Current;
			}
		}

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x0600A0B3 RID: 41139 RVA: 0x003CA7AA File Offset: 0x003C89AA
		public object System.Collections.IEnumerator.Current
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.m_enumerator.Current;
			}
		}

		// Token: 0x040079B1 RID: 31153
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly IDisposable m_scope;

		// Token: 0x040079B2 RID: 31154
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly IEnumerator<T> m_enumerator;
	}
}
