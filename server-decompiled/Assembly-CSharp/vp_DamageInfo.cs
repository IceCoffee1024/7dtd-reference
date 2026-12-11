using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020015E6 RID: 5606
[Preserve]
public class vp_DamageInfo
{
	// Token: 0x0600AEF1 RID: 44785 RVA: 0x0041548C File Offset: 0x0041368C
	public vp_DamageInfo(float damage, Transform source)
	{
		this.Damage = damage;
		this.Source = source;
		this.OriginalSource = source;
	}

	// Token: 0x0600AEF2 RID: 44786 RVA: 0x004154A9 File Offset: 0x004136A9
	public vp_DamageInfo(float damage, Transform source, Transform originalSource)
	{
		this.Damage = damage;
		this.Source = source;
		this.OriginalSource = originalSource;
	}

	// Token: 0x04008210 RID: 33296
	public float Damage;

	// Token: 0x04008211 RID: 33297
	public Transform Source;

	// Token: 0x04008212 RID: 33298
	public Transform OriginalSource;
}
