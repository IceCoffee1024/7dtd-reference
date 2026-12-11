using System;
using UnityEngine;

// Token: 0x020015DB RID: 5595
public class pulsingLightEmissive : LightState
{
	// Token: 0x1700145F RID: 5215
	// (get) Token: 0x0600AE98 RID: 44696 RVA: 0x0014A9C4 File Offset: 0x00148BC4
	public override float Intensity
	{
		get
		{
			return (Mathf.Sin(6.2831855f * this.lightLOD.StateRate * Time.time) + 1f) / 2f;
		}
	}

	// Token: 0x17001460 RID: 5216
	// (get) Token: 0x0600AE99 RID: 44697 RVA: 0x0014A9EE File Offset: 0x00148BEE
	public override float Emissive
	{
		get
		{
			return this.Intensity;
		}
	}
}
