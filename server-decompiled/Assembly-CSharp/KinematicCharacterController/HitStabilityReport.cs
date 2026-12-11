using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DDF RID: 7647
	public struct HitStabilityReport
	{
		// Token: 0x0400AA71 RID: 43633
		public bool IsStable;

		// Token: 0x0400AA72 RID: 43634
		public Vector3 InnerNormal;

		// Token: 0x0400AA73 RID: 43635
		public Vector3 OuterNormal;

		// Token: 0x0400AA74 RID: 43636
		public bool ValidStepDetected;

		// Token: 0x0400AA75 RID: 43637
		public Collider SteppedCollider;

		// Token: 0x0400AA76 RID: 43638
		public bool LedgeDetected;

		// Token: 0x0400AA77 RID: 43639
		public bool IsOnEmptySideOfLedge;

		// Token: 0x0400AA78 RID: 43640
		public float DistanceFromLedge;

		// Token: 0x0400AA79 RID: 43641
		public bool IsMovingTowardsEmptySideOfLedge;

		// Token: 0x0400AA7A RID: 43642
		public Vector3 LedgeGroundNormal;

		// Token: 0x0400AA7B RID: 43643
		public Vector3 LedgeRightDirection;

		// Token: 0x0400AA7C RID: 43644
		public Vector3 LedgeFacingDirection;
	}
}
