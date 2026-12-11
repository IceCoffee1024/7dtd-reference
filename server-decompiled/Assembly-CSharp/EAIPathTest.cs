using System;
using GamePath;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000450 RID: 1104
[Preserve]
public class EAIPathTest : EAIBase
{
	// Token: 0x0600219C RID: 8604 RVA: 0x000CB77B File Offset: 0x000C997B
	public override void Init(EntityAlive _theEntity)
	{
		base.Init(_theEntity);
		this.MutexBits = 1;
		this.banditEntity = _theEntity as EntityBandit;
	}

	// Token: 0x0600219D RID: 8605 RVA: 0x000CB797 File Offset: 0x000C9997
	public void SetTargetMove(Vector3 _targetWorld, EntityAlive _targetYaw, bool _canBreakBlocks)
	{
		if (this.banditEntity != null)
		{
			this.targetWorldPosition = _targetWorld;
			this.targetYaw = _targetYaw;
			this.newTarget = true;
			this.cancel = false;
			this.canBreakBlocks = _canBreakBlocks;
		}
	}

	// Token: 0x0600219E RID: 8606 RVA: 0x000CB7CA File Offset: 0x000C99CA
	public void CancelTargetMove()
	{
		this.targetWorldPosition = Vector3.zero;
		this.newTarget = false;
		this.cancel = true;
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x000CB7E5 File Offset: 0x000C99E5
	public override bool CanExecute()
	{
		return this.newTarget;
	}

	// Token: 0x060021A0 RID: 8608 RVA: 0x000CB7ED File Offset: 0x000C99ED
	public override bool Continue()
	{
		return !this.cancel;
	}

	// Token: 0x060021A1 RID: 8609 RVA: 0x000CB7F8 File Offset: 0x000C99F8
	public override void Update()
	{
		base.Update();
		if (this.newTarget)
		{
			this.newTarget = false;
			PathInfoSingleTarget pathInfoSingleTarget = new PathInfoSingleTarget(this.theEntity, this.targetWorldPosition, this.canBreakBlocks, this.theEntity.GetMoveSpeed(), null);
			PathFinderThread.Instance.FindPath(pathInfoSingleTarget);
			if (this.banditEntity != null)
			{
				this.banditEntity.focusBody.SetFocus(FocusPriority.Highest, new AIFocusBody(this.targetYaw)
				{
					ConditionDistance = new AIFocusConditionDistance(5f, this.targetWorldPosition)
				});
			}
		}
		Vector3 vector = this.targetWorldPosition - Origin.position;
		Debug.DrawLine(vector, vector + Vector3.up * 2f, Color.blue);
		PathEntity path = this.theEntity.navigator.getPath();
		if (path != null)
		{
			for (int i = 0; i < path.getCurrentPathLength() - 1; i++)
			{
				Vector3 vector2 = path.getPathPointFromIndex(i).projectedLocation - Origin.position;
				Color color = new Color(1f, 1f, 0.1f);
				if (i < path.getCurrentPathIndex())
				{
					color = new Color(0.3f, 0.3f, 0f);
				}
				Utils.DrawLine(vector2, path.getPathPointFromIndex(i + 1).projectedLocation - Origin.position, color, color * 0.5f, 3, 0.1f);
			}
		}
	}

	// Token: 0x04001737 RID: 5943
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityBandit banditEntity;

	// Token: 0x04001738 RID: 5944
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 targetWorldPosition;

	// Token: 0x04001739 RID: 5945
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityAlive targetYaw;

	// Token: 0x0400173A RID: 5946
	[PublicizedFrom(EAccessModifier.Private)]
	public bool newTarget;

	// Token: 0x0400173B RID: 5947
	[PublicizedFrom(EAccessModifier.Private)]
	public bool cancel;

	// Token: 0x0400173C RID: 5948
	[PublicizedFrom(EAccessModifier.Private)]
	public bool canBreakBlocks;
}
