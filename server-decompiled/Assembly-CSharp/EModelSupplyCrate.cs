using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000521 RID: 1313
[Preserve]
public class EModelSupplyCrate : EModelBase
{
	// Token: 0x06002B02 RID: 11010 RVA: 0x0011092E File Offset: 0x0010EB2E
	public override void Init(World _world, Entity _entity, EModelInstanceAssets _assets)
	{
		base.Init(_world, _entity, _assets);
		this.parachute = base.transform.FindInChilds("parachute_supplies", false);
	}

	// Token: 0x06002B03 RID: 11011 RVA: 0x00110950 File Offset: 0x0010EB50
	public override void SetSkinTexture(string _texture)
	{
		base.SetSkinTexture(_texture);
		if (_texture == null || _texture.Length == 0)
		{
			return;
		}
		for (int i = 0; i < this.modelTransformParent.childCount; i++)
		{
			Transform child = this.modelTransformParent.GetChild(i);
			if (child != this.parachute)
			{
				child.GetComponent<Renderer>().material.mainTexture = DataLoader.LoadAsset<Texture2D>(DataLoader.IsInResources(_texture) ? ("Entities/" + _texture) : _texture, false);
				return;
			}
		}
	}

	// Token: 0x040020EF RID: 8431
	public Transform parachute;
}
