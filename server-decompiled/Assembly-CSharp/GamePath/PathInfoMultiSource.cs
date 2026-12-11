using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace GamePath
{
	// Token: 0x02001953 RID: 6483
	public class PathInfoMultiSource : PathInfo
	{
		// Token: 0x0600C75E RID: 51038 RVA: 0x00492B84 File Offset: 0x00490D84
		public PathInfoMultiSource(EntityAlive _entity, List<Vector3> _sourcePositions, bool _canBreakBlocks, float _speed, EAIBase _aiTask)
			: base(_entity, _canBreakBlocks, _speed, _aiTask)
		{
			this.sourcePositions = _sourcePositions ?? new List<Vector3>();
		}

		// Token: 0x04009697 RID: 38551
		public readonly List<Vector3> sourcePositions;

		// Token: 0x04009698 RID: 38552
		public OnPathDelegate[] OnTargetPathFinished;

		// Token: 0x04009699 RID: 38553
		public List<Vector3>[] vectorPaths;
	}
}
