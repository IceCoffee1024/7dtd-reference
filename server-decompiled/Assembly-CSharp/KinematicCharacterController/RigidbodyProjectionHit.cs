using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DE0 RID: 7648
	public struct RigidbodyProjectionHit
	{
		// Token: 0x0400AA7D RID: 43645
		public Rigidbody Rigidbody;

		// Token: 0x0400AA7E RID: 43646
		public Vector3 HitPoint;

		// Token: 0x0400AA7F RID: 43647
		public Vector3 EffectiveHitNormal;

		// Token: 0x0400AA80 RID: 43648
		public Vector3 HitVelocity;

		// Token: 0x0400AA81 RID: 43649
		public bool StableOnHit;
	}
}
