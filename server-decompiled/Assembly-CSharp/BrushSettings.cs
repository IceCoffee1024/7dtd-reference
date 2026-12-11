using System;
using UnityEngine;

// Token: 0x02001370 RID: 4976
[Serializable]
public class BrushSettings
{
	// Token: 0x170012C7 RID: 4807
	// (get) Token: 0x06009CA5 RID: 40101 RVA: 0x003B39A1 File Offset: 0x003B1BA1
	// (set) Token: 0x06009CA6 RID: 40102 RVA: 0x003B39A9 File Offset: 0x003B1BA9
	public string MainTexName { get; set; } = "_MainTex";

	// Token: 0x170012C8 RID: 4808
	// (get) Token: 0x06009CA7 RID: 40103 RVA: 0x003B39B2 File Offset: 0x003B1BB2
	// (set) Token: 0x06009CA8 RID: 40104 RVA: 0x003B39BA File Offset: 0x003B1BBA
	public string DirectionMapName { get; set; } = "_DirectionMap";

	// Token: 0x170012C9 RID: 4809
	// (get) Token: 0x06009CA9 RID: 40105 RVA: 0x003B39C3 File Offset: 0x003B1BC3
	// (set) Token: 0x06009CAA RID: 40106 RVA: 0x003B39CB File Offset: 0x003B1BCB
	public string RMOLMapName { get; set; } = "_RMOL";

	// Token: 0x170012CA RID: 4810
	// (get) Token: 0x06009CAB RID: 40107 RVA: 0x003B39D4 File Offset: 0x003B1BD4
	// (set) Token: 0x06009CAC RID: 40108 RVA: 0x003B39DC File Offset: 0x003B1BDC
	public float Size
	{
		get
		{
			return this.size;
		}
		set
		{
			this.UpdateBrushPreview();
			this.size = Mathf.Max(1f, value);
		}
	}

	// Token: 0x170012CB RID: 4811
	// (get) Token: 0x06009CAD RID: 40109 RVA: 0x003B39F5 File Offset: 0x003B1BF5
	// (set) Token: 0x06009CAE RID: 40110 RVA: 0x003B39FD File Offset: 0x003B1BFD
	public float Strength
	{
		get
		{
			return this.strength;
		}
		set
		{
			this.isDirty = true;
			this.strength = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012CC RID: 4812
	// (get) Token: 0x06009CAF RID: 40111 RVA: 0x003B3A12 File Offset: 0x003B1C12
	// (set) Token: 0x06009CB0 RID: 40112 RVA: 0x003B3A1A File Offset: 0x003B1C1A
	public float Falloff
	{
		get
		{
			return this.falloff;
		}
		set
		{
			this.isDirty = true;
			this.falloff = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012CD RID: 4813
	// (get) Token: 0x06009CB1 RID: 40113 RVA: 0x003B3A2F File Offset: 0x003B1C2F
	// (set) Token: 0x06009CB2 RID: 40114 RVA: 0x003B3A37 File Offset: 0x003B1C37
	public float Matting
	{
		get
		{
			return this.matting;
		}
		set
		{
			this.matting = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012CE RID: 4814
	// (get) Token: 0x06009CB3 RID: 40115 RVA: 0x003B3A45 File Offset: 0x003B1C45
	// (set) Token: 0x06009CB4 RID: 40116 RVA: 0x003B3A4D File Offset: 0x003B1C4D
	public float Length
	{
		get
		{
			return this.length;
		}
		set
		{
			this.length = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012CF RID: 4815
	// (get) Token: 0x06009CB5 RID: 40117 RVA: 0x003B3A5B File Offset: 0x003B1C5B
	// (set) Token: 0x06009CB6 RID: 40118 RVA: 0x003B3A63 File Offset: 0x003B1C63
	public float Roughness
	{
		get
		{
			return this.roughness;
		}
		set
		{
			this.roughness = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012D0 RID: 4816
	// (get) Token: 0x06009CB7 RID: 40119 RVA: 0x003B3A71 File Offset: 0x003B1C71
	// (set) Token: 0x06009CB8 RID: 40120 RVA: 0x003B3A79 File Offset: 0x003B1C79
	public float Metallic
	{
		get
		{
			return this.metallic;
		}
		set
		{
			this.metallic = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012D1 RID: 4817
	// (get) Token: 0x06009CB9 RID: 40121 RVA: 0x003B3A87 File Offset: 0x003B1C87
	// (set) Token: 0x06009CBA RID: 40122 RVA: 0x003B3A8F File Offset: 0x003B1C8F
	public float Occlusion
	{
		get
		{
			return this.occlusion;
		}
		set
		{
			this.occlusion = Mathf.Clamp01(value);
		}
	}

	// Token: 0x170012D2 RID: 4818
	// (get) Token: 0x06009CBB RID: 40123 RVA: 0x003B3A9D File Offset: 0x003B1C9D
	// (set) Token: 0x06009CBC RID: 40124 RVA: 0x003B3AA5 File Offset: 0x003B1CA5
	public Color Color
	{
		get
		{
			return this.color;
		}
		set
		{
			this.color = value;
		}
	}

	// Token: 0x170012D3 RID: 4819
	// (get) Token: 0x06009CBD RID: 40125 RVA: 0x003B3AAE File Offset: 0x003B1CAE
	// (set) Token: 0x06009CBE RID: 40126 RVA: 0x003B3ABC File Offset: 0x003B1CBC
	public Texture2D BrushPreview
	{
		get
		{
			this.UpdateBrushPreview();
			return this.brushPreview;
		}
		set
		{
			this.brushPreview = value;
		}
	}

	// Token: 0x06009CBF RID: 40127 RVA: 0x003B3AC8 File Offset: 0x003B1CC8
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateBrushPreview()
	{
		if (!this.isDirty)
		{
			return;
		}
		this.isDirty = false;
		if (this.brushPreview == null)
		{
			this.brushPreview = new Texture2D(100, 100);
		}
		Color[] array = new Color[this.brushPreview.width * this.brushPreview.height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Color.clear;
		}
		int num = Mathf.FloorToInt(this.size * 0.5f);
		for (int j = 0; j < 100; j++)
		{
			for (int k = 0; k < 100; k++)
			{
				Vector2 vector = new Vector2((float)j, (float)k) - new Vector2(50f, 50f);
				float num2 = Vector3.Dot(vector, vector);
				if (num2 <= (float)(num * num))
				{
					float num3 = Mathf.Pow(Mathf.Clamp01(1f - MathF.Sqrt(num2) / (float)num), this.falloff * 4f) * this.strength;
					array[k * this.brushPreview.width + j] = new Color(num3, num3, num3, 1f);
				}
				else
				{
					array[k * this.brushPreview.width + j] = Color.black;
				}
			}
		}
		this.brushPreview.SetPixels(array);
		this.brushPreview.Apply();
	}

	// Token: 0x04007608 RID: 30216
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Texture2D brushPreview;

	// Token: 0x04007609 RID: 30217
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float size = 100f;

	// Token: 0x0400760A RID: 30218
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float strength = 0.5f;

	// Token: 0x0400760B RID: 30219
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float falloff = 0.5f;

	// Token: 0x0400760C RID: 30220
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float matting = 1f;

	// Token: 0x0400760D RID: 30221
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float length = 1f;

	// Token: 0x0400760E RID: 30222
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float roughness = 0.5f;

	// Token: 0x0400760F RID: 30223
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float metallic = 0.5f;

	// Token: 0x04007610 RID: 30224
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float occlusion = 1f;

	// Token: 0x04007611 RID: 30225
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Color color = Color.white;

	// Token: 0x04007612 RID: 30226
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool isDirty = true;
}
