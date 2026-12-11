using System;
using KinematicCharacterController;
using UnityEngine;

// Token: 0x02000507 RID: 1287
public class CharacterControllerKinematic : CharacterControllerAbstract
{
	// Token: 0x060029F3 RID: 10739 RVA: 0x00108590 File Offset: 0x00106790
	public CharacterControllerKinematic(Entity _entity)
	{
		GameObject gameObject = _entity.PhysicsTransform.gameObject;
		KinematicCharacterSystem.EnsureCreation();
		this.cs = KinematicCharacterSystem.GetInstance();
		KinematicCharacterSystem.AutoSimulation = false;
		KinematicCharacterSystem.Interpolate = false;
		this.motor = gameObject.AddComponent<KinematicCharacterMotor>();
		this.motor.StepHandling = StepHandlingMethod.Extra;
		this.motor.AllowSteppingWithoutStableGrounding = true;
		this.motor.InteractiveRigidbodyHandling = false;
		this.motor.LedgeAndDenivelationHandling = false;
		this.motor.MaxStableSlopeAngle = 63.8f;
		this.cc = new CC();
		this.cc.entity = _entity;
		this.cc.motor = this.motor;
		this.motor.CharacterController = this.cc;
		this.motor.ForceUnground(0.1f);
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x00108660 File Offset: 0x00106860
	public override void Enable(bool isEnabled)
	{
		this.motor.enabled = isEnabled;
	}

	// Token: 0x060029F5 RID: 10741 RVA: 0x0010866E File Offset: 0x0010686E
	public override void SetStepOffset(float _stepOffset)
	{
		this.motor.MaxStepHeight = _stepOffset + 0.01f;
	}

	// Token: 0x060029F6 RID: 10742 RVA: 0x00108682 File Offset: 0x00106882
	public override float GetStepOffset()
	{
		return this.motor.MaxStepHeight;
	}

	// Token: 0x060029F7 RID: 10743 RVA: 0x0010868F File Offset: 0x0010688F
	public override void SetSize(Vector3 _center, float _height, float _radius)
	{
		this.motor.SetCapsuleDimensions(_radius, _height, _center.y);
	}

	// Token: 0x060029F8 RID: 10744 RVA: 0x001086A4 File Offset: 0x001068A4
	public override void SetCenter(Vector3 _center)
	{
		this.motor.SetCapsuleDimensions(this.GetRadius(), this.GetHeight(), _center.y);
	}

	// Token: 0x060029F9 RID: 10745 RVA: 0x001086C3 File Offset: 0x001068C3
	public override Vector3 GetCenter()
	{
		return this.motor.CharacterTransformToCapsuleCenter;
	}

	// Token: 0x060029FA RID: 10746 RVA: 0x001086D0 File Offset: 0x001068D0
	public override void SetRadius(float _radius)
	{
		this.motor.SetCapsuleDimensions(_radius, this.GetHeight(), this.GetCenter().y);
	}

	// Token: 0x060029FB RID: 10747 RVA: 0x001086EF File Offset: 0x001068EF
	public override float GetRadius()
	{
		return this.motor.Capsule.radius;
	}

	// Token: 0x060029FC RID: 10748 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetSkinWidth(float _width)
	{
	}

	// Token: 0x060029FD RID: 10749 RVA: 0x00108701 File Offset: 0x00106901
	public override float GetSkinWidth()
	{
		return 0.08f;
	}

	// Token: 0x060029FE RID: 10750 RVA: 0x00108708 File Offset: 0x00106908
	public override void SetHeight(float _height)
	{
		float radius = this.GetRadius();
		_height = Utils.FastMax(_height, radius * 2f);
		this.motor.SetCapsuleDimensions(radius, _height, _height * 0.5f);
	}

	// Token: 0x060029FF RID: 10751 RVA: 0x0010873F File Offset: 0x0010693F
	public override float GetHeight()
	{
		return this.motor.Capsule.height;
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x00108751 File Offset: 0x00106951
	public override bool IsGrounded()
	{
		return (this.cc.collisionFlags & CollisionFlags.Below) > CollisionFlags.None;
	}

	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x06002A01 RID: 10753 RVA: 0x00108763 File Offset: 0x00106963
	public override Vector3 GroundNormal
	{
		get
		{
			return this.motor.GroundingStatus.GroundNormal;
		}
	}

	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x06002A02 RID: 10754 RVA: 0x000883A8 File Offset: 0x000865A8
	// (set) Token: 0x06002A03 RID: 10755 RVA: 0x000883A8 File Offset: 0x000865A8
	public override bool enableOverlapRecovery
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x06002A04 RID: 10756 RVA: 0x00108775 File Offset: 0x00106975
	public override CollisionFlags Move(Vector3 _dir)
	{
		if (_dir.y >= 0.011f)
		{
			this.motor.ForceUnground(0.11f);
		}
		this.cc.vel = _dir / 0.05f;
		return this.Update();
	}

	// Token: 0x06002A05 RID: 10757 RVA: 0x001087B0 File Offset: 0x001069B0
	public override CollisionFlags Update()
	{
		this.cc.Move();
		if (this.motor.GroundingStatus.FoundAnyGround)
		{
			this.cc.collisionFlags |= CollisionFlags.Below;
		}
		return this.cc.collisionFlags;
	}

	// Token: 0x06002A06 RID: 10758 RVA: 0x000027FC File Offset: 0x000009FC
	public override void Rotate(Quaternion _dir)
	{
	}

	// Token: 0x04002002 RID: 8194
	[PublicizedFrom(EAccessModifier.Private)]
	public KinematicCharacterSystem cs;

	// Token: 0x04002003 RID: 8195
	[PublicizedFrom(EAccessModifier.Private)]
	public KinematicCharacterMotor motor;

	// Token: 0x04002004 RID: 8196
	[PublicizedFrom(EAccessModifier.Private)]
	public CC cc;
}
