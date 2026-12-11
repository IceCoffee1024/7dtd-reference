using System;
using UnityEngine;

// Token: 0x02000445 RID: 1093
public struct AIFocusBody : IFocusTarget
{
	// Token: 0x06002158 RID: 8536 RVA: 0x000C95BF File Offset: 0x000C77BF
	public AIFocusBody(float target)
	{
		this.TargetYaw = target;
		this.TargetYawEntity = null;
		this.HasTargetYaw = true;
		this.ConditionDistance = default(AIFocusConditionDistance);
	}

	// Token: 0x06002159 RID: 8537 RVA: 0x000C95E2 File Offset: 0x000C77E2
	public AIFocusBody(EntityAlive target)
	{
		this.TargetYaw = 0f;
		this.TargetYawEntity = target;
		this.HasTargetYaw = false;
		this.ConditionDistance = default(AIFocusConditionDistance);
	}

	// Token: 0x0600215A RID: 8538 RVA: 0x000C9609 File Offset: 0x000C7809
	public bool TryGetValue(EntityAlive theEntity, out float value)
	{
		if (this.HasTargetYaw)
		{
			value = this.TargetYaw;
			return true;
		}
		if (this.TargetYawEntity != null)
		{
			value = theEntity.YawForTarget(this.TargetYawEntity);
			return true;
		}
		value = 0f;
		return false;
	}

	// Token: 0x0600215B RID: 8539 RVA: 0x000C9643 File Offset: 0x000C7843
	public static bool GetActiveFocusForPriority(EntityAlive theEntity, FocusPriority priority, AIFocus<AIFocusBody> focus, out float focusForPriority)
	{
		return focus.FocusTargets[(int)priority].TryGetValue(theEntity, out focusForPriority);
	}

	// Token: 0x0600215C RID: 8540 RVA: 0x000C9658 File Offset: 0x000C7858
	public static bool GetActiveFocus(EntityAlive theEntity, AIFocus<AIFocusBody> focus, out float activeFocus)
	{
		Vector3 position = theEntity.position;
		for (int i = 0; i < focus.FocusTargets.Length; i++)
		{
			ref AIFocusBody ptr = ref focus.FocusTargets[i];
			float num;
			if (ptr.TryGetValue(theEntity, out num) && !ptr.ConditionDistance.IsFocusDisabled(theEntity))
			{
				activeFocus = num;
				return true;
			}
		}
		activeFocus = 0f;
		return false;
	}

	// Token: 0x040016F8 RID: 5880
	public readonly EntityAlive TargetYawEntity;

	// Token: 0x040016F9 RID: 5881
	public readonly float TargetYaw;

	// Token: 0x040016FA RID: 5882
	public readonly bool HasTargetYaw;

	// Token: 0x040016FB RID: 5883
	public AIFocusConditionDistance ConditionDistance;
}
