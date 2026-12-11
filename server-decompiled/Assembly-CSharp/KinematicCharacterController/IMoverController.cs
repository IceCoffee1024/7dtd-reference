using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DD7 RID: 7639
	public interface IMoverController
	{
		// Token: 0x0600E13C RID: 57660
		void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime);
	}
}
