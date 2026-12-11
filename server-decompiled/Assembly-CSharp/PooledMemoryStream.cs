using System;
using System.IO;

// Token: 0x02000BB9 RID: 3001
public class PooledMemoryStream : MemoryStream, IMemoryPoolableObject
{
	// Token: 0x06005A24 RID: 23076 RVA: 0x0022A810 File Offset: 0x00228A10
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~PooledMemoryStream()
	{
	}

	// Token: 0x06005A25 RID: 23077 RVA: 0x0022A838 File Offset: 0x00228A38
	public void Reset()
	{
		this.SetLength(0L);
	}

	// Token: 0x06005A26 RID: 23078 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x04004600 RID: 17920
	public static int InstanceCount;
}
