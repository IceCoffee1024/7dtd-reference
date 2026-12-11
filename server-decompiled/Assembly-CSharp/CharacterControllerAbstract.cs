using System;
using UnityEngine;

// Token: 0x02000506 RID: 1286
public abstract class CharacterControllerAbstract
{
	// Token: 0x060029DF RID: 10719
	public abstract void Enable(bool isEnabled);

	// Token: 0x060029E0 RID: 10720
	public abstract void SetStepOffset(float _stepOffset);

	// Token: 0x060029E1 RID: 10721
	public abstract float GetStepOffset();

	// Token: 0x060029E2 RID: 10722
	public abstract void SetSize(Vector3 _center, float _height, float _radius);

	// Token: 0x060029E3 RID: 10723
	public abstract void SetCenter(Vector3 _center);

	// Token: 0x060029E4 RID: 10724
	public abstract Vector3 GetCenter();

	// Token: 0x060029E5 RID: 10725
	public abstract void SetRadius(float _radius);

	// Token: 0x060029E6 RID: 10726
	public abstract float GetRadius();

	// Token: 0x060029E7 RID: 10727
	public abstract void SetSkinWidth(float _width);

	// Token: 0x060029E8 RID: 10728
	public abstract float GetSkinWidth();

	// Token: 0x060029E9 RID: 10729
	public abstract void SetHeight(float _height);

	// Token: 0x060029EA RID: 10730
	public abstract float GetHeight();

	// Token: 0x060029EB RID: 10731
	public abstract bool IsGrounded();

	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x060029EC RID: 10732 RVA: 0x00108586 File Offset: 0x00106786
	public virtual Vector3 GroundNormal
	{
		get
		{
			return Vector3.up;
		}
	}

	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x060029ED RID: 10733
	// (set) Token: 0x060029EE RID: 10734
	public abstract bool enableOverlapRecovery { get; set; }

	// Token: 0x060029EF RID: 10735
	public abstract CollisionFlags Move(Vector3 _dir);

	// Token: 0x060029F0 RID: 10736 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual CollisionFlags Update()
	{
		return CollisionFlags.None;
	}

	// Token: 0x060029F1 RID: 10737
	public abstract void Rotate(Quaternion _dir);

	// Token: 0x060029F2 RID: 10738 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public CharacterControllerAbstract()
	{
	}
}
