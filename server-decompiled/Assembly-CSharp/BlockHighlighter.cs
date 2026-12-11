using System;
using UnityEngine;

// Token: 0x0200092D RID: 2349
public static class BlockHighlighter
{
	// Token: 0x0600436F RID: 17263 RVA: 0x001A66FB File Offset: 0x001A48FB
	public static void AddBlock(Vector3i _pos)
	{
		BlockHighlighter.EnforceGo();
		BlockHighlighter.EnforceTemplateLoaded();
		global::UnityEngine.Object.Instantiate<GameObject>(BlockHighlighter.blockPrefab, BlockHighlighter.topGameObject.transform).transform.position = _pos.ToVector3() + BlockHighlighter.halfBlockOffset;
	}

	// Token: 0x06004370 RID: 17264 RVA: 0x001A6736 File Offset: 0x001A4936
	[PublicizedFrom(EAccessModifier.Private)]
	public static void EnforceGo()
	{
		if (BlockHighlighter.topGameObject != null)
		{
			return;
		}
		BlockHighlighter.topGameObject = new GameObject("BlockHighlighter");
	}

	// Token: 0x06004371 RID: 17265 RVA: 0x001A6755 File Offset: 0x001A4955
	[PublicizedFrom(EAccessModifier.Private)]
	public static void EnforceTemplateLoaded()
	{
		if (BlockHighlighter.blockPrefab != null)
		{
			return;
		}
		BlockHighlighter.blockPrefab = DataLoader.LoadAsset<GameObject>("@:Entities/Misc/block_highlightPrefab.prefab", false);
	}

	// Token: 0x06004372 RID: 17266 RVA: 0x001A6775 File Offset: 0x001A4975
	public static void Cleanup()
	{
		if (BlockHighlighter.topGameObject != null)
		{
			global::UnityEngine.Object.Destroy(BlockHighlighter.topGameObject);
			BlockHighlighter.topGameObject = null;
		}
	}

	// Token: 0x040036C9 RID: 14025
	[PublicizedFrom(EAccessModifier.Private)]
	public const string TemplatePath = "@:Entities/Misc/block_highlightPrefab.prefab";

	// Token: 0x040036CA RID: 14026
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Vector3 halfBlockOffset = new Vector3(0.5f, 0.5f, 0.5f);

	// Token: 0x040036CB RID: 14027
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameObject topGameObject;

	// Token: 0x040036CC RID: 14028
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameObject blockPrefab;
}
