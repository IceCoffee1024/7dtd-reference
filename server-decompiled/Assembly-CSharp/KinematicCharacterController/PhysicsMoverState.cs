using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DE3 RID: 7651
	[Serializable]
	public struct PhysicsMoverState
	{
		// Token: 0x0400AAE8 RID: 43752
		public Vector3 Position;

		// Token: 0x0400AAE9 RID: 43753
		public Quaternion Rotation;

		// Token: 0x0400AAEA RID: 43754
		public Vector3 Velocity;

		// Token: 0x0400AAEB RID: 43755
		public Vector3 AngularVelocity;
	}
}
