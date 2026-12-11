using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200051E RID: 1310
[Preserve]
public class EModelPlayer : EModelBase
{
	// Token: 0x06002AEA RID: 10986 RVA: 0x001102E4 File Offset: 0x0010E4E4
	public override void SetSkinTexture(string _textureName)
	{
		base.SetSkinTexture(_textureName);
		Transform transform = this.modelTransformParent.Find(this.modelTransformParent.GetChild(0).name);
		Transform transform2;
		if (transform != null && (transform2 = transform.Find("body")) != null)
		{
			Texture2D texture2D = DataLoader.LoadAsset<Texture2D>(DataLoader.IsInResources(_textureName) ? ("Entities/" + _textureName) : _textureName, false);
			transform2.GetComponent<Renderer>().material.mainTexture = texture2D;
		}
	}
}
