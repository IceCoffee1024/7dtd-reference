using System;
using UnityEngine;

// Token: 0x02001378 RID: 4984
[CreateAssetMenu(fileName = "HairColorSwatch", menuName = "Hair Color Management/Hair Color Swatch", order = 1)]
public class HairColorSwatch : ScriptableObject
{
	// Token: 0x06009D03 RID: 40195 RVA: 0x003B5F3C File Offset: 0x003B413C
	public void ApplyToMaterial(Material material)
	{
		if (material.GetFloat("_HoldColor") > 0.5f)
		{
			return;
		}
		material.SetColor("_Tint1", this.tint1);
		material.SetColor("_Tint2", this.tint2);
		material.SetColor("_Tint3", this.tint3);
		material.SetFloat("_TintSharpness", this.tintSharpness);
		material.SetFloat("_IDMapStrength", this.idMapStrength);
		material.SetFloat("_RootDarkening", this.rootDarkening);
		material.SetFloat("_Metallic", this.metallic);
		material.SetColor("_CuticleSpecularColor", this.cuticleSpecularColor);
		material.SetColor("_CortexSpecularColor", this.cortexSpecularColor);
		material.SetFloat("_SmoothnessMultiplier", this.smoothnessMultiplier);
		material.SetColor("_SubsurfaceAmbient", this.subsurfaceAmbient);
		material.SetColor("_SubsurfaceColor", this.subsurfaceColor);
	}

	// Token: 0x06009D04 RID: 40196 RVA: 0x003B6028 File Offset: 0x003B4228
	public void ApplySwatchToGameObject(GameObject targetGameObject)
	{
		Shader shader = Shader.Find("Game/SDCS/Hair");
		if (targetGameObject != null)
		{
			foreach (Renderer renderer in targetGameObject.GetComponentsInChildren<Renderer>(true))
			{
				Material[] array;
				if (Application.isPlaying)
				{
					array = renderer.materials;
				}
				else
				{
					array = renderer.sharedMaterials;
				}
				foreach (Material material in array)
				{
					if (material.shader == shader)
					{
						this.ApplyToMaterial(material);
					}
				}
			}
			return;
		}
		Debug.LogWarning("No target GameObject selected.");
	}

	// Token: 0x0400765E RID: 30302
	[ColorUsage(false, false)]
	public Color tint1 = Color.red;

	// Token: 0x0400765F RID: 30303
	[ColorUsage(false, false)]
	public Color tint2 = Color.green;

	// Token: 0x04007660 RID: 30304
	[ColorUsage(false, false)]
	public Color tint3 = Color.blue;

	// Token: 0x04007661 RID: 30305
	[Range(0f, 1f)]
	public float tintSharpness = 0.5f;

	// Token: 0x04007662 RID: 30306
	[Range(0f, 1f)]
	public float idMapStrength;

	// Token: 0x04007663 RID: 30307
	[Range(0f, 1f)]
	public float rootDarkening;

	// Token: 0x04007664 RID: 30308
	[Range(0f, 1f)]
	public float metallic;

	// Token: 0x04007665 RID: 30309
	[ColorUsage(false, true)]
	public Color cuticleSpecularColor = Color.white;

	// Token: 0x04007666 RID: 30310
	[ColorUsage(false, true)]
	public Color cortexSpecularColor = Color.white;

	// Token: 0x04007667 RID: 30311
	[Range(0f, 10f)]
	public float smoothnessMultiplier = 1f;

	// Token: 0x04007668 RID: 30312
	[ColorUsage(false, false)]
	public Color subsurfaceAmbient = Color.white;

	// Token: 0x04007669 RID: 30313
	[ColorUsage(false, false)]
	public Color subsurfaceColor = Color.white;
}
