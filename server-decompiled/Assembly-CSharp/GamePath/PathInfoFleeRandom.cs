using System;
using UnityEngine;

namespace GamePath
{
	// Token: 0x02001954 RID: 6484
	public class PathInfoFleeRandom : PathInfo
	{
		// Token: 0x0600C75F RID: 51039 RVA: 0x00492BA2 File Offset: 0x00490DA2
		public PathInfoFleeRandom(EntityAlive _entity, int _searchLength, Vector3 _aimBias, float _aimStrength, float _speed, EAIBase _aiTask)
			: base(_entity, false, _speed, _aiTask)
		{
			this.searchLength = _searchLength;
			this.aimBias = _aimBias;
			this.aimStrength = _aimStrength;
		}

		// Token: 0x0400969A RID: 38554
		public int searchLength;

		// Token: 0x0400969B RID: 38555
		public Vector3 aimBias = Vector3.zero;

		// Token: 0x0400969C RID: 38556
		public float aimStrength;
	}
}
