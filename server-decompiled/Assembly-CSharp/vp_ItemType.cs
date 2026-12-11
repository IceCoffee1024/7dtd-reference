using System;
using UnityEngine;

// Token: 0x020015F1 RID: 5617
[Serializable]
public class vp_ItemType : ScriptableObject
{
	// Token: 0x17001472 RID: 5234
	// (get) Token: 0x0600AF40 RID: 44864 RVA: 0x00416C2E File Offset: 0x00414E2E
	public string DisplayNameFull
	{
		get
		{
			return this.IndefiniteArticle + " " + this.DisplayName;
		}
	}

	// Token: 0x0400826D RID: 33389
	public string IndefiniteArticle = "a";

	// Token: 0x0400826E RID: 33390
	public string DisplayName;

	// Token: 0x0400826F RID: 33391
	public string Description;

	// Token: 0x04008270 RID: 33392
	public Texture2D Icon;

	// Token: 0x04008271 RID: 33393
	public float Space;
}
