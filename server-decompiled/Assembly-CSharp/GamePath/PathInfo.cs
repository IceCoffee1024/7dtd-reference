using System;
using Pathfinding;
using UnityEngine;

namespace GamePath
{
	// Token: 0x0200194E RID: 6478
	public abstract class PathInfo
	{
		// Token: 0x0600C759 RID: 51033 RVA: 0x00492AB9 File Offset: 0x00490CB9
		public PathInfo(EntityAlive _entity, bool _canBreakBlocks, float _speed, EAIBase _aiTask)
		{
			this.entity = _entity;
			this.hasStart = false;
			this.canBreakBlocks = _canBreakBlocks;
			this.speed = _speed;
			this.aiTask = _aiTask;
			this.calculatePartial = false;
			this.path = null;
		}

		// Token: 0x0600C75A RID: 51034 RVA: 0x00492AF3 File Offset: 0x00490CF3
		public void SetStartPos(Vector3 _startPos)
		{
			this.startPos = _startPos;
			this.hasStart = true;
		}

		// Token: 0x0600C75B RID: 51035 RVA: 0x00492B03 File Offset: 0x00490D03
		public virtual void ResetPathInfo()
		{
			this.path = null;
		}

		// Token: 0x0400967D RID: 38525
		public EntityAlive entity;

		// Token: 0x0400967E RID: 38526
		public PathInfo.State state;

		// Token: 0x0400967F RID: 38527
		public Vector3 startPos;

		// Token: 0x04009680 RID: 38528
		public bool hasStart;

		// Token: 0x04009681 RID: 38529
		public bool canBreakBlocks;

		// Token: 0x04009682 RID: 38530
		public float speed;

		// Token: 0x04009683 RID: 38531
		public EAIBase aiTask;

		// Token: 0x04009684 RID: 38532
		public bool calculatePartial;

		// Token: 0x04009685 RID: 38533
		public ChunkCache chunkcache;

		// Token: 0x04009686 RID: 38534
		public OnPathDelegate OnPathResult;

		// Token: 0x04009687 RID: 38535
		public PathEntity path;

		// Token: 0x0200194F RID: 6479
		public enum State
		{
			// Token: 0x04009689 RID: 38537
			Queued,
			// Token: 0x0400968A RID: 38538
			Pathing,
			// Token: 0x0400968B RID: 38539
			Done
		}
	}
}
