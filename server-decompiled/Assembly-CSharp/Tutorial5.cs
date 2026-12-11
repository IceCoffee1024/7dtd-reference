using System;
using UnityEngine;

// Token: 0x0200005A RID: 90
public class Tutorial5 : MonoBehaviour
{
	// Token: 0x060001CA RID: 458 RVA: 0x000107D8 File Offset: 0x0000E9D8
	public void SetDurationToCurrentProgress()
	{
		UITweener[] componentsInChildren = base.GetComponentsInChildren<UITweener>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].duration = Mathf.Lerp(2f, 0.5f, UIProgressBar.current.value);
		}
	}
}
