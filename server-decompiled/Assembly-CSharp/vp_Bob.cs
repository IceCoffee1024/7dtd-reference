using System;
using UnityEngine;

// Token: 0x020015AE RID: 5550
public class vp_Bob : MonoBehaviour
{
	// Token: 0x0600AD32 RID: 44338 RVA: 0x0040A00D File Offset: 0x0040820D
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Transform = base.transform;
		this.m_InitialPosition = this.m_Transform.position;
	}

	// Token: 0x0600AD33 RID: 44339 RVA: 0x0040A02C File Offset: 0x0040822C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		this.m_Transform.position = this.m_InitialPosition;
		if (this.RandomizeBobOffset)
		{
			this.BobOffset = global::UnityEngine.Random.value;
		}
	}

	// Token: 0x0600AD34 RID: 44340 RVA: 0x0040A054 File Offset: 0x00408254
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Update()
	{
		if (this.BobRate.x != 0f && this.BobAmp.x != 0f)
		{
			this.m_Offset.x = vp_MathUtility.Sinus(this.BobRate.x, this.BobAmp.x, this.BobOffset);
		}
		if (this.BobRate.y != 0f && this.BobAmp.y != 0f)
		{
			this.m_Offset.y = vp_MathUtility.Sinus(this.BobRate.y, this.BobAmp.y, this.BobOffset);
		}
		if (this.BobRate.z != 0f && this.BobAmp.z != 0f)
		{
			this.m_Offset.z = vp_MathUtility.Sinus(this.BobRate.z, this.BobAmp.z, this.BobOffset);
		}
		if (!this.LocalMotion)
		{
			this.m_Transform.position = this.m_InitialPosition + this.m_Offset + Vector3.up * this.GroundOffset;
			return;
		}
		this.m_Transform.position = this.m_InitialPosition + Vector3.up * this.GroundOffset;
		this.m_Transform.localPosition += this.m_Transform.TransformDirection(this.m_Offset);
	}

	// Token: 0x0400801A RID: 32794
	public Vector3 BobAmp = new Vector3(0f, 0.1f, 0f);

	// Token: 0x0400801B RID: 32795
	public Vector3 BobRate = new Vector3(0f, 4f, 0f);

	// Token: 0x0400801C RID: 32796
	public float BobOffset;

	// Token: 0x0400801D RID: 32797
	public float GroundOffset;

	// Token: 0x0400801E RID: 32798
	public bool RandomizeBobOffset;

	// Token: 0x0400801F RID: 32799
	public bool LocalMotion;

	// Token: 0x04008020 RID: 32800
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Transform m_Transform;

	// Token: 0x04008021 RID: 32801
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Vector3 m_InitialPosition;

	// Token: 0x04008022 RID: 32802
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Vector3 m_Offset;
}
