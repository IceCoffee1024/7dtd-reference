using System;
using UnityEngine;

// Token: 0x02000912 RID: 2322
public class PhysicsBodyNullCollider : PhysicsBodyColliderBase
{
	// Token: 0x060042A6 RID: 17062 RVA: 0x001A2E64 File Offset: 0x001A1064
	public PhysicsBodyNullCollider(Transform _transform, PhysicsBodyColliderConfiguration _config)
		: base(_transform, _config)
	{
	}

	// Token: 0x1700072C RID: 1836
	// (set) Token: 0x060042A7 RID: 17063 RVA: 0x000027FC File Offset: 0x000009FC
	public override EnumColliderMode ColliderMode
	{
		set
		{
		}
	}
}
