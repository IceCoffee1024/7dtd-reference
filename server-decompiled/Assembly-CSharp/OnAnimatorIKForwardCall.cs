using System;
using UnityEngine;

// Token: 0x02001494 RID: 5268
public class OnAnimatorIKForwardCall : MonoBehaviour
{
	// Token: 0x0600A4D1 RID: 42193 RVA: 0x003DAB9F File Offset: 0x003D8D9F
	public void OnAnimatorIK(int layerIndex)
	{
		if (this.Callback != null)
		{
			this.Callback.OnAnimatorIK(layerIndex);
		}
	}

	// Token: 0x04007B67 RID: 31591
	public IOnAnimatorIKCallback Callback;
}
