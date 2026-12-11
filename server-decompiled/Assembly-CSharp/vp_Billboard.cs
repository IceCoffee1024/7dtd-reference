using System;
using UnityEngine;

// Token: 0x020015AD RID: 5549
public class vp_Billboard : MonoBehaviour
{
	// Token: 0x0600AD2F RID: 44335 RVA: 0x00409F90 File Offset: 0x00408190
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Start()
	{
		this.m_Transform = base.transform;
		if (this.m_CameraTransform == null)
		{
			this.m_CameraTransform = Camera.main.transform;
		}
	}

	// Token: 0x0600AD30 RID: 44336 RVA: 0x00409FBC File Offset: 0x004081BC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Update()
	{
		if (this.m_CameraTransform != null)
		{
			this.m_Transform.localEulerAngles = this.m_CameraTransform.eulerAngles;
		}
		this.m_Transform.localEulerAngles = this.m_Transform.localEulerAngles;
	}

	// Token: 0x04008018 RID: 32792
	public Transform m_CameraTransform;

	// Token: 0x04008019 RID: 32793
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform m_Transform;
}
