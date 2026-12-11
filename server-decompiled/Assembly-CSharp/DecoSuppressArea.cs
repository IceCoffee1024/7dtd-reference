using System;
using UnityEngine;

// Token: 0x02000936 RID: 2358
public class DecoSuppressArea : IDesignatedArea
{
	// Token: 0x17000762 RID: 1890
	// (get) Token: 0x060043E9 RID: 17385 RVA: 0x001A9F84 File Offset: 0x001A8184
	// (set) Token: 0x060043EA RID: 17386 RVA: 0x001A9F8C File Offset: 0x001A818C
	public BoundsInt AreaBounds
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060043EB RID: 17387 RVA: 0x001A9F95 File Offset: 0x001A8195
	public DecoSuppressArea(Vector3i _position, Vector3i _size)
	{
		this.AreaBounds = new BoundsInt(_position, _size);
	}
}
