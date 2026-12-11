using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DDD RID: 7645
	public struct CharacterGroundingReport
	{
		// Token: 0x0600E13E RID: 57662 RVA: 0x00502F60 File Offset: 0x00501160
		public void CopyFrom(CharacterTransientGroundingReport transientGroundingReport)
		{
			this.FoundAnyGround = transientGroundingReport.FoundAnyGround;
			this.IsStableOnGround = transientGroundingReport.IsStableOnGround;
			this.SnappingPrevented = transientGroundingReport.SnappingPrevented;
			this.GroundNormal = transientGroundingReport.GroundNormal;
			this.InnerGroundNormal = transientGroundingReport.InnerGroundNormal;
			this.OuterGroundNormal = transientGroundingReport.OuterGroundNormal;
			this.GroundCollider = null;
			this.GroundPoint = Vector3.zero;
		}

		// Token: 0x0400AA63 RID: 43619
		public bool FoundAnyGround;

		// Token: 0x0400AA64 RID: 43620
		public bool IsStableOnGround;

		// Token: 0x0400AA65 RID: 43621
		public bool SnappingPrevented;

		// Token: 0x0400AA66 RID: 43622
		public Vector3 GroundNormal;

		// Token: 0x0400AA67 RID: 43623
		public Vector3 InnerGroundNormal;

		// Token: 0x0400AA68 RID: 43624
		public Vector3 OuterGroundNormal;

		// Token: 0x0400AA69 RID: 43625
		public Collider GroundCollider;

		// Token: 0x0400AA6A RID: 43626
		public Vector3 GroundPoint;
	}
}
