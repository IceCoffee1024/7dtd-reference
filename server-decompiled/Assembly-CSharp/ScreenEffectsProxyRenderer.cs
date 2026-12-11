using System;
using System.Collections.Generic;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020013A1 RID: 5025
public sealed class ScreenEffectsProxyRenderer : PostProcessEffectRendererProxy<ScreenEffectsProxy>
{
	// Token: 0x06009DC9 RID: 40393 RVA: 0x003BB0D4 File Offset: 0x003B92D4
	public override void AddSubRenderersTo(List<PostProcessEffectRenderer> renderList)
	{
		foreach (ScreenEffects.ScreenEffect screenEffect in ScreenEffects.Instance.activeEffects)
		{
			renderList.Add(screenEffect);
		}
	}
}
