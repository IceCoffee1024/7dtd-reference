using System;
using UnityEngine;

// Token: 0x020011AB RID: 4523
[PublicizedFrom(EAccessModifier.Internal)]
public class XUiUpdateHelper : MonoBehaviour
{
	// Token: 0x060090B1 RID: 37041 RVA: 0x00367EA6 File Offset: 0x003660A6
	[PublicizedFrom(EAccessModifier.Private)]
	public void LateUpdate()
	{
		XUiUpdater.Update();
	}
}
