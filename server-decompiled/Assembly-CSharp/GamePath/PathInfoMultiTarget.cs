using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace GamePath
{
	// Token: 0x02001952 RID: 6482
	public class PathInfoMultiTarget : PathInfo
	{
		// Token: 0x0600C75D RID: 51037 RVA: 0x00492B5F File Offset: 0x00490D5F
		public PathInfoMultiTarget(EntityAlive _entity, List<Vector3> _targetPositions, bool _canBreakBlocks, float _speed, EAIBase _aiTask)
			: base(_entity, _canBreakBlocks, _speed, _aiTask)
		{
			this.targetPositions = _targetPositions ?? new List<Vector3>();
		}

		// Token: 0x04009692 RID: 38546
		public readonly List<Vector3> targetPositions;

		// Token: 0x04009693 RID: 38547
		public bool pathsForAll;

		// Token: 0x04009694 RID: 38548
		public OnPathDelegate[] OnTargetPathFinished;

		// Token: 0x04009695 RID: 38549
		public MultiTargetPathSelection pathSelection = MultiTargetPathSelection.Closest;

		// Token: 0x04009696 RID: 38550
		public List<Vector3>[] vectorPaths;
	}
}
