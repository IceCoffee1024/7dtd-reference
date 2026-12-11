using System;
using UnityEngine;

namespace GamePath
{
	// Token: 0x02001955 RID: 6485
	public class PathInfoFleeTarget : PathInfoFleeRandom
	{
		// Token: 0x0600C760 RID: 51040 RVA: 0x00492BD1 File Offset: 0x00490DD1
		public PathInfoFleeTarget(EntityAlive _entity, Vector3 _fleeTarget, int _searchLength, Vector3 _aimBias, float _aimStrength, float _speed, EAIBase _aiTask)
			: base(_entity, _searchLength, _aimBias, _aimStrength, _speed, _aiTask)
		{
			this.fleeTarget = _fleeTarget;
		}

		// Token: 0x0400969D RID: 38557
		public Vector3 fleeTarget;
	}
}
