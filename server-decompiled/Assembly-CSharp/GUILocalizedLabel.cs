using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200124A RID: 4682
public class GUILocalizedLabel : MonoBehaviour
{
	// Token: 0x06009516 RID: 38166 RVA: 0x003883A4 File Offset: 0x003865A4
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		Text component = base.GetComponent<Text>();
		if (component)
		{
			component.text = Localization.Get(this.localizationKey, false, null);
		}
	}

	// Token: 0x04006FB4 RID: 28596
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public string localizationKey;
}
