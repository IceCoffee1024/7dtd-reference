using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class CharacterShaderLODControl : MonoBehaviour
{
	// Token: 0x060000FF RID: 255 RVA: 0x0000B7D4 File Offset: 0x000099D4
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>();
		this.materials = new List<Material>();
		Renderer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (Material material in array[i].materials)
			{
				if (material.shader.name.Contains("Game/SDCS/"))
				{
					this.materials.Add(material);
				}
			}
		}
	}

	// Token: 0x06000100 RID: 256 RVA: 0x0000B844 File Offset: 0x00009A44
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		if (Camera.main == null)
		{
			return;
		}
		int num;
		if (Vector3.Distance(Camera.main.transform.position, base.transform.position) <= this.transitionDistance)
		{
			num = 200;
		}
		else
		{
			num = 100;
		}
		foreach (Material material in this.materials)
		{
			material.shader.maximumLOD = num;
		}
	}

	// Token: 0x04000113 RID: 275
	public float transitionDistance = 5f;

	// Token: 0x04000114 RID: 276
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<Material> materials;
}
