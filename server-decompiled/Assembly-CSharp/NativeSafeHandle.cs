using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

// Token: 0x02000CDB RID: 3291
[NativeContainer]
public struct NativeSafeHandle<T> : IDisposable where T : struct, IDisposable
{
	// Token: 0x17000A94 RID: 2708
	// (get) Token: 0x0600648D RID: 25741 RVA: 0x00279F9E File Offset: 0x0027819E
	public T Target
	{
		get
		{
			return this.target;
		}
	}

	// Token: 0x0600648E RID: 25742 RVA: 0x00279FA6 File Offset: 0x002781A6
	public NativeSafeHandle(ref T _target, Allocator allocator)
	{
		this.target = _target;
	}

	// Token: 0x0600648F RID: 25743 RVA: 0x00279FB4 File Offset: 0x002781B4
	public void Dispose()
	{
		this.target.Dispose();
	}

	// Token: 0x04004E82 RID: 20098
	[PublicizedFrom(EAccessModifier.Private)]
	public T target;
}
