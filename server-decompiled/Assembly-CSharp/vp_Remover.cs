using System;
using UnityEngine;

// Token: 0x0200160B RID: 5643
public class vp_Remover : MonoBehaviour
{
	// Token: 0x0600AFC7 RID: 44999 RVA: 0x0041A135 File Offset: 0x00418335
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		vp_Timer.In(Mathf.Max(this.LifeTime, 0.1f), delegate
		{
			vp_Utility.Destroy(base.gameObject);
		}, this.m_DestroyTimer);
	}

	// Token: 0x0600AFC8 RID: 45000 RVA: 0x0041A15E File Offset: 0x0041835E
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		this.m_DestroyTimer.Cancel();
	}

	// Token: 0x04008302 RID: 33538
	public float LifeTime = 10f;

	// Token: 0x04008303 RID: 33539
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_Timer.Handle m_DestroyTimer = new vp_Timer.Handle();
}
