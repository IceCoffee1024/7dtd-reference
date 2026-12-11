using System;
using UnityEngine;

// Token: 0x020012DA RID: 4826
public class OriginParticles : MonoBehaviour
{
	// Token: 0x060098BC RID: 39100 RVA: 0x0039AF0C File Offset: 0x0039910C
	public void OnEnable()
	{
		Origin.particleSystemTs.Add(base.transform);
	}

	// Token: 0x060098BD RID: 39101 RVA: 0x0039AF1E File Offset: 0x0039911E
	public void OnDisable()
	{
		Origin.particleSystemTs.Remove(base.transform);
	}
}
