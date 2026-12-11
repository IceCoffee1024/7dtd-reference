using System;
using UnityEngine;

// Token: 0x02000509 RID: 1289
public class CharacterControllerUnity : CharacterControllerAbstract
{
	// Token: 0x06002A15 RID: 10773 RVA: 0x00108AAF File Offset: 0x00106CAF
	public CharacterControllerUnity(CharacterController _cc)
	{
		this.cc = _cc;
	}

	// Token: 0x06002A16 RID: 10774 RVA: 0x00108ABE File Offset: 0x00106CBE
	public override void Enable(bool isEnabled)
	{
		this.cc.enabled = isEnabled;
	}

	// Token: 0x06002A17 RID: 10775 RVA: 0x00108ACC File Offset: 0x00106CCC
	public override void SetStepOffset(float _stepOffset)
	{
		this.cc.stepOffset = _stepOffset;
	}

	// Token: 0x06002A18 RID: 10776 RVA: 0x00108ADA File Offset: 0x00106CDA
	public override float GetStepOffset()
	{
		return this.cc.stepOffset;
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x00108AE7 File Offset: 0x00106CE7
	public override void SetSize(Vector3 _center, float _height, float _radius)
	{
		this.cc.center = _center;
		this.cc.height = _height;
		this.cc.radius = _radius;
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x00108B0D File Offset: 0x00106D0D
	public override void SetCenter(Vector3 _center)
	{
		this.cc.center = _center;
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x00108B1B File Offset: 0x00106D1B
	public override Vector3 GetCenter()
	{
		return this.cc.center;
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x00108B28 File Offset: 0x00106D28
	public override void SetRadius(float _radius)
	{
		this.cc.radius = _radius;
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x00108B36 File Offset: 0x00106D36
	public override float GetRadius()
	{
		return this.cc.radius;
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x00108B43 File Offset: 0x00106D43
	public override void SetSkinWidth(float _width)
	{
		this.cc.skinWidth = _width;
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x00108B51 File Offset: 0x00106D51
	public override float GetSkinWidth()
	{
		return this.cc.skinWidth;
	}

	// Token: 0x06002A20 RID: 10784 RVA: 0x00108B5E File Offset: 0x00106D5E
	public override void SetHeight(float _height)
	{
		this.cc.height = _height;
	}

	// Token: 0x06002A21 RID: 10785 RVA: 0x00108B6C File Offset: 0x00106D6C
	public override float GetHeight()
	{
		return this.cc.height;
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x00108B79 File Offset: 0x00106D79
	public override bool IsGrounded()
	{
		return this.cc.isGrounded;
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x00108B86 File Offset: 0x00106D86
	public override CollisionFlags Move(Vector3 _dir)
	{
		return this.cc.Move(_dir);
	}

	// Token: 0x06002A24 RID: 10788 RVA: 0x000027FC File Offset: 0x000009FC
	public override void Rotate(Quaternion _dir)
	{
	}

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x06002A25 RID: 10789 RVA: 0x00108B94 File Offset: 0x00106D94
	// (set) Token: 0x06002A26 RID: 10790 RVA: 0x00108BA1 File Offset: 0x00106DA1
	public override bool enableOverlapRecovery
	{
		get
		{
			return this.cc.enableOverlapRecovery;
		}
		set
		{
			this.cc.enableOverlapRecovery = value;
		}
	}

	// Token: 0x0400200B RID: 8203
	[PublicizedFrom(EAccessModifier.Private)]
	public CharacterController cc;
}
