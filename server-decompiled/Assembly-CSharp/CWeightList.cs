using System;
using System.Collections;
using UnityEngine;

// Token: 0x02001301 RID: 4865
[PublicizedFrom(EAccessModifier.Internal)]
public class CWeightList
{
	// Token: 0x060099B6 RID: 39350 RVA: 0x003A7618 File Offset: 0x003A5818
	public CWeightList()
	{
		this.weights = new ArrayList();
	}

	// Token: 0x0400738E RID: 29582
	public Transform transform;

	// Token: 0x0400738F RID: 29583
	public ArrayList weights;
}
