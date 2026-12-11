using System;
using KinematicCharacterController;
using UnityEngine;

// Token: 0x02000508 RID: 1288
public class CC : ICharacterController
{
	// Token: 0x06002A07 RID: 10759 RVA: 0x001087F0 File Offset: 0x001069F0
	public void Move()
	{
		this.collisionFlags = CollisionFlags.None;
		this.hadWallOverlap = false;
		this.tickCount++;
		this.motor.UpdatePhase1(0.05f);
		this.motor.UpdatePhase2(0.05f);
		this.motor.Transform.SetPositionAndRotation(this.motor.TransientPosition, this.motor.TransientRotation);
	}

	// Token: 0x06002A08 RID: 10760 RVA: 0x000027FC File Offset: 0x000009FC
	public void BeforeCharacterUpdate(float deltaTime)
	{
	}

	// Token: 0x06002A09 RID: 10761 RVA: 0x00108860 File Offset: 0x00106A60
	public bool OnCollisionOverlap(int nbOverlaps, Collider[] _colliders)
	{
		Vector3 position = this.motor.Transform.position;
		bool flag;
		do
		{
			flag = false;
			for (int i = 0; i < nbOverlaps - 1; i++)
			{
				Collider collider = _colliders[i];
				Collider collider2 = _colliders[i + 1];
				if (collider.gameObject.layer == 15)
				{
					if (collider2.gameObject.layer != 15)
					{
						_colliders[i] = collider2;
						_colliders[i + 1] = collider;
						flag = true;
					}
					else
					{
						float sqrMagnitude = (collider.transform.position - position).sqrMagnitude;
						if ((collider2.transform.position - position).sqrMagnitude < sqrMagnitude)
						{
							_colliders[i] = collider2;
							_colliders[i + 1] = collider;
							flag = true;
						}
					}
				}
			}
		}
		while (flag);
		if (_colliders[0].gameObject.layer != 15)
		{
			this.hadWallOverlap = true;
		}
		else if (this.hadWallOverlap)
		{
			return false;
		}
		return true;
	}

	// Token: 0x06002A0A RID: 10762 RVA: 0x00108940 File Offset: 0x00106B40
	public float GetCollisionOverlapScale(Transform overlappedTransform)
	{
		if (overlappedTransform.gameObject.layer != 15)
		{
			return 1f;
		}
		if (((this.entity.entityId + this.tickCount) & 15) != 0)
		{
			return 0.1f;
		}
		return 0.5f;
	}

	// Token: 0x06002A0B RID: 10763 RVA: 0x000027FC File Offset: 0x000009FC
	public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
	{
	}

	// Token: 0x06002A0C RID: 10764 RVA: 0x0010897C File Offset: 0x00106B7C
	public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
	{
		if (this.vel.y <= 0.001f)
		{
			if (this.motor.GroundingStatus.IsStableOnGround)
			{
				Vector3 groundNormal = this.motor.GroundingStatus.GroundNormal;
				this.vel.y = 0f;
				float magnitude = this.vel.magnitude;
				Vector3 vector = Vector3.Cross(this.vel, this.motor.CharacterUp);
				this.vel = Vector3.Cross(groundNormal, vector).normalized * magnitude;
				this.vel = this.vel * 0.5f + currentVelocity * 0.5f;
			}
			else
			{
				this.vel = this.vel * 0.5f + currentVelocity * 0.5f;
			}
		}
		currentVelocity = this.vel;
	}

	// Token: 0x06002A0D RID: 10765 RVA: 0x000027FC File Offset: 0x000009FC
	public void AfterCharacterUpdate(float deltaTime)
	{
	}

	// Token: 0x06002A0E RID: 10766 RVA: 0x0001FF61 File Offset: 0x0001E161
	public bool IsColliderValidForCollisions(Collider coll)
	{
		return true;
	}

	// Token: 0x06002A0F RID: 10767 RVA: 0x000027FC File Offset: 0x000009FC
	public void OnDiscreteCollisionDetected(Collider hitCollider)
	{
	}

	// Token: 0x06002A10 RID: 10768 RVA: 0x000027FC File Offset: 0x000009FC
	public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
	}

	// Token: 0x06002A11 RID: 10769 RVA: 0x00108A76 File Offset: 0x00106C76
	public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (hitNormal.y >= 0.64f)
		{
			this.collisionFlags |= CollisionFlags.Below;
			return;
		}
		if (hitNormal.y > -0.5f)
		{
			this.collisionFlags |= CollisionFlags.Sides;
		}
	}

	// Token: 0x06002A12 RID: 10770 RVA: 0x000027FC File Offset: 0x000009FC
	public void PostGroundingUpdate(float deltaTime)
	{
	}

	// Token: 0x06002A13 RID: 10771 RVA: 0x000027FC File Offset: 0x000009FC
	public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
	{
	}

	// Token: 0x04002005 RID: 8197
	public Entity entity;

	// Token: 0x04002006 RID: 8198
	public KinematicCharacterMotor motor;

	// Token: 0x04002007 RID: 8199
	public CollisionFlags collisionFlags;

	// Token: 0x04002008 RID: 8200
	public Vector3 vel;

	// Token: 0x04002009 RID: 8201
	[PublicizedFrom(EAccessModifier.Private)]
	public int tickCount;

	// Token: 0x0400200A RID: 8202
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hadWallOverlap;
}
