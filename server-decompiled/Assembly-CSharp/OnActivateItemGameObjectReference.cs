using System;
using UnityEngine;

// Token: 0x02001492 RID: 5266
public class OnActivateItemGameObjectReference : MonoBehaviour
{
	// Token: 0x0600A4CD RID: 42189 RVA: 0x003DAB5C File Offset: 0x003D8D5C
	public void ActivateItem(bool _activate)
	{
		if (this.ActivateGameObjectTransform != null)
		{
			this.ActivateGameObjectTransform.gameObject.SetActive(_activate);
		}
	}

	// Token: 0x0600A4CE RID: 42190 RVA: 0x003DAB7D File Offset: 0x003D8D7D
	public bool IsActivated()
	{
		return this.ActivateGameObjectTransform != null && this.ActivateGameObjectTransform.gameObject.activeSelf;
	}

	// Token: 0x04007B66 RID: 31590
	public Transform ActivateGameObjectTransform;
}
