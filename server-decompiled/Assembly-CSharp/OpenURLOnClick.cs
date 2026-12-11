using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class OpenURLOnClick : MonoBehaviour
{
	// Token: 0x060001B6 RID: 438 RVA: 0x000101C0 File Offset: 0x0000E3C0
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnClick()
	{
		UILabel component = base.GetComponent<UILabel>();
		if (component != null)
		{
			string urlAtPosition = component.GetUrlAtPosition(UICamera.lastWorldPosition);
			if (!string.IsNullOrEmpty(urlAtPosition))
			{
				Application.OpenURL(urlAtPosition);
			}
		}
	}
}
