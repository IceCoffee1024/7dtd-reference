using System;
using UnityEngine;

// Token: 0x020015E0 RID: 5600
public class vp_PulsingLight : MonoBehaviour
{
	// Token: 0x0600AEB9 RID: 44729 RVA: 0x004143AF File Offset: 0x004125AF
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		this.m_Light = base.GetComponent<Light>();
	}

	// Token: 0x0600AEBA RID: 44730 RVA: 0x004143C0 File Offset: 0x004125C0
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		if (this.m_Light == null)
		{
			return;
		}
		this.m_Light.intensity = this.m_MinIntensity + Mathf.Abs(Mathf.Cos(Time.time * this.m_Rate) * (this.m_MaxIntensity - this.m_MinIntensity));
	}

	// Token: 0x040081DC RID: 33244
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Light m_Light;

	// Token: 0x040081DD RID: 33245
	public float m_MinIntensity = 2f;

	// Token: 0x040081DE RID: 33246
	public float m_MaxIntensity = 5f;

	// Token: 0x040081DF RID: 33247
	public float m_Rate = 1f;
}
