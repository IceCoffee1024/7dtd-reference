using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000618 RID: 1560
[Preserve]
public class Pulsing : LightState
{
	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x060032EC RID: 13036 RVA: 0x0014A54C File Offset: 0x0014874C
	public override float LODThreshold
	{
		get
		{
			return 0.75f;
		}
	}

	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x060032ED RID: 13037 RVA: 0x0014A9C4 File Offset: 0x00148BC4
	public override float Intensity
	{
		get
		{
			return (Mathf.Sin(6.2831855f * this.lightLOD.StateRate * Time.time) + 1f) / 2f;
		}
	}

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x060032EE RID: 13038 RVA: 0x0014A9EE File Offset: 0x00148BEE
	public override float Emissive
	{
		get
		{
			return this.Intensity;
		}
	}
}
