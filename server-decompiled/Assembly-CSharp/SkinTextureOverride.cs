using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

// Token: 0x02000A77 RID: 2679
public class SkinTextureOverride : MonoBehaviour
{
	// Token: 0x06005073 RID: 20595 RVA: 0x001EBA68 File Offset: 0x001E9C68
	public void ApplyOverrides()
	{
		Texture2D texture2D = this.skinAlbedo.LoadAssetAsync<Texture2D>().WaitForCompletion();
		Texture2D texture2D2 = this.skinNormal.LoadAssetAsync<Texture2D>().WaitForCompletion();
		Texture2D texture2D3 = this.skinRMOE.LoadAssetAsync<Texture2D>().WaitForCompletion();
		SkinnedMeshRenderer component = base.transform.GetComponent<SkinnedMeshRenderer>();
		Material[] materials = component.materials;
		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i] != null && (materials[i].shader.name == "Game/SDCS/Skin" || materials[i].shader.name == "Game/SDCS/Skin_ClipFPV"))
			{
				string name = materials[i].name;
				if (name.Contains("_Body") || name.Contains("_Head") || name.Contains("_Hand"))
				{
					materials[i] = new Material(materials[i]);
					materials[i].SetTexture("_Albedo", texture2D);
					materials[i].SetTexture("_NormalMap", texture2D2);
					materials[i].SetTexture("_Masks", texture2D3);
				}
			}
		}
		component.materials = materials;
	}

	// Token: 0x04003E05 RID: 15877
	public AssetReference skinAlbedo;

	// Token: 0x04003E06 RID: 15878
	public AssetReference skinNormal;

	// Token: 0x04003E07 RID: 15879
	public AssetReference skinRMOE;
}
