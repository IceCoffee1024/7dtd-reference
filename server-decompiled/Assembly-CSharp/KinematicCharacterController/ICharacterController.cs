using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DD6 RID: 7638
	public interface ICharacterController
	{
		// Token: 0x0600E130 RID: 57648
		void UpdateRotation(ref Quaternion currentRotation, float deltaTime);

		// Token: 0x0600E131 RID: 57649
		void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime);

		// Token: 0x0600E132 RID: 57650
		void BeforeCharacterUpdate(float deltaTime);

		// Token: 0x0600E133 RID: 57651
		void PostGroundingUpdate(float deltaTime);

		// Token: 0x0600E134 RID: 57652
		void AfterCharacterUpdate(float deltaTime);

		// Token: 0x0600E135 RID: 57653
		bool IsColliderValidForCollisions(Collider coll);

		// Token: 0x0600E136 RID: 57654
		void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport);

		// Token: 0x0600E137 RID: 57655
		void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport);

		// Token: 0x0600E138 RID: 57656
		void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport);

		// Token: 0x0600E139 RID: 57657
		void OnDiscreteCollisionDetected(Collider hitCollider);

		// Token: 0x0600E13A RID: 57658
		bool OnCollisionOverlap(int nbOverlaps, Collider[] _internalProbedColliders);

		// Token: 0x0600E13B RID: 57659
		float GetCollisionOverlapScale(Transform overlappedTransform);
	}
}
