using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200045B RID: 1115
[Preserve]
public class EAISetNearestEntityAsTargetSorter : IComparer<Entity>
{
	// Token: 0x060021E7 RID: 8679 RVA: 0x000CD799 File Offset: 0x000CB999
	public EAISetNearestEntityAsTargetSorter(Entity _entity)
	{
		this.theEntity = _entity;
	}

	// Token: 0x060021E8 RID: 8680 RVA: 0x000CD7A8 File Offset: 0x000CB9A8
	public int Compare(Entity _e, Entity _e2)
	{
		float distanceSq = this.theEntity.GetDistanceSq(_e);
		float distanceSq2 = this.theEntity.GetDistanceSq(_e2);
		if (distanceSq < distanceSq2)
		{
			return -1;
		}
		if (distanceSq > distanceSq2)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0400177A RID: 6010
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Entity theEntity;
}
