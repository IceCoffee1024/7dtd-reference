using System;
using UnityEngine;

// Token: 0x020012C6 RID: 4806
public class NGuiHUDRoot : MonoBehaviour
{
	// Token: 0x06009832 RID: 38962 RVA: 0x00395313 File Offset: 0x00393513
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Awake()
	{
		NGuiHUDRoot.go = base.gameObject;
	}

	// Token: 0x040071DC RID: 29148
	public static GameObject go;
}
