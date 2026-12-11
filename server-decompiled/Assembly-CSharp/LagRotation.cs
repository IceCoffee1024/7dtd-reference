using System;
using UnityEngine;

// Token: 0x02000050 RID: 80
[AddComponentMenu("NGUI/Examples/Lag Rotation")]
public class LagRotation : MonoBehaviour
{
	// Token: 0x060001AC RID: 428 RVA: 0x00010033 File Offset: 0x0000E233
	public void OnRepositionEnd()
	{
		this.Interpolate(1000f);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00010040 File Offset: 0x0000E240
	[PublicizedFrom(EAccessModifier.Private)]
	public void Interpolate(float delta)
	{
		if (this.mTrans != null)
		{
			Transform parent = this.mTrans.parent;
			if (parent != null)
			{
				this.mAbsolute = Quaternion.Slerp(this.mAbsolute, parent.rotation * this.mRelative, delta * this.speed);
				this.mTrans.rotation = this.mAbsolute;
			}
		}
	}

	// Token: 0x060001AE RID: 430 RVA: 0x000100AB File Offset: 0x0000E2AB
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localRotation;
		this.mAbsolute = this.mTrans.rotation;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x000100DB File Offset: 0x0000E2DB
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		this.Interpolate(this.ignoreTimeScale ? RealTime.deltaTime : Time.deltaTime);
	}

	// Token: 0x04000259 RID: 601
	public float speed = 10f;

	// Token: 0x0400025A RID: 602
	public bool ignoreTimeScale;

	// Token: 0x0400025B RID: 603
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform mTrans;

	// Token: 0x0400025C RID: 604
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Quaternion mRelative;

	// Token: 0x0400025D RID: 605
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Quaternion mAbsolute;
}
