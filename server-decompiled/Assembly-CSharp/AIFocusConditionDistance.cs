using System;
using UnityEngine;

// Token: 0x02000443 RID: 1091
public readonly struct AIFocusConditionDistance
{
	// Token: 0x06002154 RID: 8532 RVA: 0x000C94B9 File Offset: 0x000C76B9
	public AIFocusConditionDistance(float distance, EntityAlive entityTransform)
	{
		this.ConditionalDistanceSq = distance * distance;
		this.EntityTransform = entityTransform;
		this.DistanceTransform = null;
		this.DistancePosition = Vector3.zero;
		this.HasDistancePosition = false;
	}

	// Token: 0x06002155 RID: 8533 RVA: 0x000C94E4 File Offset: 0x000C76E4
	public AIFocusConditionDistance(float distance, Transform distanceTransform)
	{
		this.ConditionalDistanceSq = distance * distance;
		this.EntityTransform = null;
		this.DistanceTransform = distanceTransform;
		this.DistancePosition = Vector3.zero;
		this.HasDistancePosition = false;
	}

	// Token: 0x06002156 RID: 8534 RVA: 0x000C950F File Offset: 0x000C770F
	public AIFocusConditionDistance(float distance, Vector3 distancePosition)
	{
		this.ConditionalDistanceSq = distance * distance;
		this.EntityTransform = null;
		this.DistanceTransform = null;
		this.DistancePosition = distancePosition;
		this.HasDistancePosition = true;
	}

	// Token: 0x06002157 RID: 8535 RVA: 0x000C9538 File Offset: 0x000C7738
	public bool IsFocusDisabled(Entity theEntity)
	{
		if (this.ConditionalDistanceSq > 0f)
		{
			Vector3 vector = Vector3.zero;
			if (this.HasDistancePosition)
			{
				vector = this.DistancePosition;
			}
			else if (this.EntityTransform)
			{
				vector = this.EntityTransform.position;
			}
			else
			{
				if (!this.DistanceTransform)
				{
					return false;
				}
				vector = this.DistanceTransform.position;
			}
			Vector3 position = theEntity.position;
			if (Vector3.SqrMagnitude(vector - position) > this.ConditionalDistanceSq)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040016F3 RID: 5875
	public readonly float ConditionalDistanceSq;

	// Token: 0x040016F4 RID: 5876
	public readonly EntityAlive EntityTransform;

	// Token: 0x040016F5 RID: 5877
	public readonly Transform DistanceTransform;

	// Token: 0x040016F6 RID: 5878
	public readonly Vector3 DistancePosition;

	// Token: 0x040016F7 RID: 5879
	public readonly bool HasDistancePosition;
}
