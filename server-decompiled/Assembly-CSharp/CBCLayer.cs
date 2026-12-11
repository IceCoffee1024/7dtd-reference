using System;

// Token: 0x02000B29 RID: 2857
public class CBCLayer : IMemoryPoolableObject
{
	// Token: 0x06005575 RID: 21877 RVA: 0x0020DB54 File Offset: 0x0020BD54
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~CBCLayer()
	{
	}

	// Token: 0x06005576 RID: 21878 RVA: 0x000027FC File Offset: 0x000009FC
	public void Reset()
	{
	}

	// Token: 0x06005577 RID: 21879 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x06005578 RID: 21880 RVA: 0x0020DB7C File Offset: 0x0020BD7C
	public void CopyFrom(CBCLayer _other)
	{
		Array.Copy(_other.data, this.data, this.data.Length);
	}

	// Token: 0x0400429B RID: 17051
	public readonly byte[] data = new byte[1024];

	// Token: 0x0400429C RID: 17052
	public static int InstanceCount;
}
