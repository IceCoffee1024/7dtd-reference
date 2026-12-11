using System;
using UnityEngine;

// Token: 0x0200005C RID: 92
[AddComponentMenu("NGUI/Examples/Window Auto-Yaw")]
public class WindowAutoYaw : MonoBehaviour
{
	// Token: 0x060001CF RID: 463 RVA: 0x0001096E File Offset: 0x0000EB6E
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		this.mTrans.localRotation = Quaternion.identity;
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00010980 File Offset: 0x0000EB80
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mTrans = base.transform;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x000109B4 File Offset: 0x0000EBB4
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		if (this.uiCamera != null)
		{
			Vector3 vector = this.uiCamera.WorldToViewportPoint(this.mTrans.position);
			this.mTrans.localRotation = Quaternion.Euler(0f, (vector.x * 2f - 1f) * this.yawAmount, 0f);
		}
	}

	// Token: 0x0400027A RID: 634
	public int updateOrder;

	// Token: 0x0400027B RID: 635
	public Camera uiCamera;

	// Token: 0x0400027C RID: 636
	public float yawAmount = 20f;

	// Token: 0x0400027D RID: 637
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform mTrans;
}
