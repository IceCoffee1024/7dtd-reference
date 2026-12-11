using System;
using UnityEngine;

// Token: 0x02000447 RID: 1095
public readonly struct AIFocusAim : IFocusTarget
{
	// Token: 0x0600215D RID: 8541 RVA: 0x000C96B2 File Offset: 0x000C78B2
	public AIFocusAim(Entity target, AIAimFocusOffset targetOffset)
	{
		this.Target = target;
		this.TargetOffset = targetOffset;
		this.ConditionDistance = default(AIFocusConditionDistance);
	}

	// Token: 0x0600215E RID: 8542 RVA: 0x000C96D0 File Offset: 0x000C78D0
	public static bool GetActiveFocus(Entity theEntity, AIFocus<AIFocusAim> focus, out Vector3 activeFocus)
	{
		Vector3 position = theEntity.position;
		for (int i = 0; i < focus.FocusTargets.Length; i++)
		{
			Entity target = focus.FocusTargets[i].Target;
			if (target && !focus.FocusTargets[i].ConditionDistance.IsFocusDisabled(theEntity))
			{
				Vector3 vector = target.position;
				switch (focus.FocusTargets[i].TargetOffset)
				{
				case AIAimFocusOffset.Belly:
					vector = target.getBellyPosition();
					goto IL_00A7;
				case AIAimFocusOffset.Chest:
					vector = target.getChestPosition();
					goto IL_00A7;
				case AIAimFocusOffset.Head:
					vector = target.getHeadPosition();
					goto IL_00A7;
				}
				vector = focus.FocusTargets[i].Target.position;
				IL_00A7:
				activeFocus = vector;
				return true;
			}
		}
		activeFocus = default(Vector3);
		return false;
	}

	// Token: 0x04001701 RID: 5889
	public readonly Entity Target;

	// Token: 0x04001702 RID: 5890
	public readonly AIAimFocusOffset TargetOffset;

	// Token: 0x04001703 RID: 5891
	public readonly AIFocusConditionDistance ConditionDistance;
}
