using System;
using UnityEngine;

// Token: 0x0200137F RID: 4991
public class ImageEffect_TurretView : MonoBehaviour
{
	// Token: 0x06009D2B RID: 40235 RVA: 0x003B6F67 File Offset: 0x003B5167
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.material.SetTexture("_BackBuffer", source);
		Graphics.Blit(source, destination, this.material);
	}

	// Token: 0x04007682 RID: 30338
	public Material material;
}
