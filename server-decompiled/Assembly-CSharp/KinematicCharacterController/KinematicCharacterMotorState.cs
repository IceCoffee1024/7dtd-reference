using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DDB RID: 7643
	[Serializable]
	public struct KinematicCharacterMotorState
	{
		// Token: 0x0400AA58 RID: 43608
		public Vector3 Position;

		// Token: 0x0400AA59 RID: 43609
		public Quaternion Rotation;

		// Token: 0x0400AA5A RID: 43610
		public Vector3 BaseVelocity;

		// Token: 0x0400AA5B RID: 43611
		public bool MustUnground;

		// Token: 0x0400AA5C RID: 43612
		public float MustUngroundTime;

		// Token: 0x0400AA5D RID: 43613
		public bool LastMovementIterationFoundAnyGround;

		// Token: 0x0400AA5E RID: 43614
		public CharacterTransientGroundingReport GroundingStatus;

		// Token: 0x0400AA5F RID: 43615
		public Rigidbody AttachedRigidbody;

		// Token: 0x0400AA60 RID: 43616
		public Vector3 AttachedRigidbodyVelocity;
	}
}
