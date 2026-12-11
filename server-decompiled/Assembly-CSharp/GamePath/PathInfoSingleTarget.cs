using System;
using Pathfinding;
using UnityEngine;

namespace GamePath
{
	// Token: 0x02001950 RID: 6480
	public class PathInfoSingleTarget : PathInfo
	{
		// Token: 0x0600C75C RID: 51036 RVA: 0x00492B0C File Offset: 0x00490D0C
		public PathInfoSingleTarget(EntityAlive _entity, Vector3 _targetPos, bool _canBreakBlocks, float _speed, EAIBase _aiTask)
			: base(_entity, _canBreakBlocks, _speed, _aiTask)
		{
			this.entity = _entity;
			this.hasStart = false;
			this.targetPos = _targetPos;
			this.canBreakBlocks = _canBreakBlocks;
			this.speed = _speed;
			this.aiTask = _aiTask;
			this.path = null;
			this.calculatePartial = true;
		}

		// Token: 0x0400968C RID: 38540
		public Vector3 targetPos;

		// Token: 0x0400968D RID: 38541
		public PathEndingCondition endingCondition;
	}
}
