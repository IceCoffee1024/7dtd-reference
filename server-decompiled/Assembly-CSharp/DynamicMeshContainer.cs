using System;
using UnityEngine;

// Token: 0x0200037B RID: 891
public abstract class DynamicMeshContainer
{
	// Token: 0x06001A50 RID: 6736 RVA: 0x0009B575 File Offset: 0x00099775
	public string ToDebugLocation()
	{
		return this.WorldPosition.x.ToString() + " " + this.WorldPosition.z.ToString();
	}

	// Token: 0x06001A51 RID: 6737
	public abstract GameObject GetGameObject();

	// Token: 0x06001A52 RID: 6738 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public DynamicMeshContainer()
	{
	}

	// Token: 0x040010CF RID: 4303
	public Vector3i WorldPosition;

	// Token: 0x040010D0 RID: 4304
	public long Key;
}
