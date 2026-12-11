using System;
using UnityEngine;

// Token: 0x0200061D RID: 1565
public class LocalPlayerFinalCamera : MonoBehaviour
{
	// Token: 0x06003314 RID: 13076 RVA: 0x0014AF3B File Offset: 0x0014913B
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPreCull()
	{
		this.entityPlayerLocal.finalCamera.fieldOfView = this.entityPlayerLocal.playerCamera.fieldOfView;
	}

	// Token: 0x06003315 RID: 13077 RVA: 0x0014AF5D File Offset: 0x0014915D
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPreRender()
	{
		this.entityPlayerLocal.renderManager.DynamicResolutionRender();
	}

	// Token: 0x04002852 RID: 10322
	public EntityPlayerLocal entityPlayerLocal;
}
