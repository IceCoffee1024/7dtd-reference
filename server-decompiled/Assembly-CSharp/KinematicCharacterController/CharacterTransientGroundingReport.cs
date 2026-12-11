using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DDE RID: 7646
	public struct CharacterTransientGroundingReport
	{
		// Token: 0x0600E13F RID: 57663 RVA: 0x00502FC8 File Offset: 0x005011C8
		public void CopyFrom(CharacterGroundingReport groundingReport)
		{
			this.FoundAnyGround = groundingReport.FoundAnyGround;
			this.IsStableOnGround = groundingReport.IsStableOnGround;
			this.SnappingPrevented = groundingReport.SnappingPrevented;
			this.GroundNormal = groundingReport.GroundNormal;
			this.InnerGroundNormal = groundingReport.InnerGroundNormal;
			this.OuterGroundNormal = groundingReport.OuterGroundNormal;
		}

		// Token: 0x0400AA6B RID: 43627
		public bool FoundAnyGround;

		// Token: 0x0400AA6C RID: 43628
		public bool IsStableOnGround;

		// Token: 0x0400AA6D RID: 43629
		public bool SnappingPrevented;

		// Token: 0x0400AA6E RID: 43630
		public Vector3 GroundNormal;

		// Token: 0x0400AA6F RID: 43631
		public Vector3 InnerGroundNormal;

		// Token: 0x0400AA70 RID: 43632
		public Vector3 OuterGroundNormal;
	}
}
