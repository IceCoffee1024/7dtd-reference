using System;
using UnityEngine;

// Token: 0x02001393 RID: 5011
public class Polarizer : MonoBehaviour
{
	// Token: 0x06009D89 RID: 40329 RVA: 0x003B950C File Offset: 0x003B770C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Start()
	{
		Shader shader = GlobalAssets.FindShader("Custom/DebugView");
		if (shader != null)
		{
			this.material = new Material(shader);
		}
	}

	// Token: 0x06009D8A RID: 40330 RVA: 0x003B9539 File Offset: 0x003B7739
	public static void SetDebugView(Polarizer.ViewEnums view)
	{
		Polarizer.currDebugView = view;
	}

	// Token: 0x06009D8B RID: 40331 RVA: 0x003B9541 File Offset: 0x003B7741
	public static Polarizer.ViewEnums GetDebugView()
	{
		return Polarizer.currDebugView;
	}

	// Token: 0x06009D8C RID: 40332 RVA: 0x000027FC File Offset: 0x000009FC
	public void OnPreRender()
	{
	}

	// Token: 0x06009D8D RID: 40333 RVA: 0x000027FC File Offset: 0x000009FC
	public void OnPostRender()
	{
	}

	// Token: 0x040076E7 RID: 30439
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Material material;

	// Token: 0x040076E8 RID: 30440
	public static Polarizer.ViewEnums currDebugView;

	// Token: 0x02001394 RID: 5012
	public enum ViewEnums
	{
		// Token: 0x040076EA RID: 30442
		None,
		// Token: 0x040076EB RID: 30443
		Normals,
		// Token: 0x040076EC RID: 30444
		Albedo,
		// Token: 0x040076ED RID: 30445
		Specular
	}
}
