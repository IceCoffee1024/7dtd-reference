using System;
using System.IO;
using UnityEngine;

// Token: 0x02000AD7 RID: 2775
public sealed class SignTextureExporter
{
	// Token: 0x17000915 RID: 2325
	// (get) Token: 0x060052B9 RID: 21177 RVA: 0x001FB084 File Offset: 0x001F9284
	public static SignTextureExporter Instance
	{
		get
		{
			return SignTextureExporter.m_instance;
		}
	}

	// Token: 0x060052BA RID: 21178 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public SignTextureExporter()
	{
	}

	// Token: 0x060052BB RID: 21179 RVA: 0x001FB08C File Offset: 0x001F928C
	[PublicizedFrom(EAccessModifier.Private)]
	public void Initialize()
	{
		this.shader = GlobalAssets.FindShader("Game/SignTech/UI");
		if (this.shader == null)
		{
			throw new InvalidOperationException("Shader not found: Game/SignTech/UI");
		}
		this.material = new Material(this.shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.rt = new RenderTexture(4096, 4096, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
		{
			name = "SignTextureExporter_RT",
			useMipMap = false,
			autoGenerateMips = false,
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear,
			antiAliasing = 1
		};
		this.rt.Create();
		this.readback = new Texture2D(4096, 4096, TextureFormat.RGBA32, false, false);
		this.readback.name = "SignTextureExporter_Readback";
		this.initialized = true;
	}

	// Token: 0x060052BC RID: 21180 RVA: 0x001FB15C File Offset: 0x001F935C
	public void Cleanup()
	{
		this.initialized = false;
		if (this.material != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.material);
		}
		if (this.rt != null)
		{
			if (this.rt.IsCreated())
			{
				this.rt.Release();
			}
			global::UnityEngine.Object.DestroyImmediate(this.rt);
		}
		if (this.readback != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.readback);
		}
		this.shader = null;
		this.material = null;
		this.rt = null;
		this.readback = null;
	}

	// Token: 0x060052BD RID: 21181 RVA: 0x001FB1F0 File Offset: 0x001F93F0
	public string ExportSignToTexture(string signName, GlobalSignId signId)
	{
		if (!this.initialized)
		{
			this.Initialize();
		}
		SignDataManager.Instance.TryApplyRenderingData(signId, 1f, this.material, null, SignUIStyle.Standard);
		RenderTexture active = RenderTexture.active;
		string text3;
		try
		{
			RenderTexture.active = this.rt;
			GL.Clear(true, true, Color.clear);
			Graphics.Blit(null, this.rt, this.material);
			this.readback.ReadPixels(new Rect(0f, 0f, 4096f, 4096f), 0, 0, false);
			this.readback.Apply(false, false);
			byte[] array = this.readback.EncodeToPNG();
			if (string.IsNullOrEmpty(signName))
			{
				signName = "Unnamed Sign";
			}
			string text = string.Format("{0}_{1:yyyyMMdd_HHmmss}.png", signName, DateTime.Now);
			string text2 = Path.Combine(Application.dataPath + "/../", text);
			File.WriteAllBytes(text2, array);
			text3 = text2;
		}
		finally
		{
			RenderTexture.active = active;
		}
		return text3;
	}

	// Token: 0x0400404A RID: 16458
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly SignTextureExporter m_instance = new SignTextureExporter();

	// Token: 0x0400404B RID: 16459
	[PublicizedFrom(EAccessModifier.Private)]
	public const int kResolutionMultiplier = 4;

	// Token: 0x0400404C RID: 16460
	[PublicizedFrom(EAccessModifier.Private)]
	public const int kWidth = 4096;

	// Token: 0x0400404D RID: 16461
	[PublicizedFrom(EAccessModifier.Private)]
	public const int kHeight = 4096;

	// Token: 0x0400404E RID: 16462
	[PublicizedFrom(EAccessModifier.Private)]
	public const string kShaderName = "Game/SignTech/UI";

	// Token: 0x0400404F RID: 16463
	[PublicizedFrom(EAccessModifier.Private)]
	public Shader shader;

	// Token: 0x04004050 RID: 16464
	[PublicizedFrom(EAccessModifier.Private)]
	public Material material;

	// Token: 0x04004051 RID: 16465
	[PublicizedFrom(EAccessModifier.Private)]
	public RenderTexture rt;

	// Token: 0x04004052 RID: 16466
	[PublicizedFrom(EAccessModifier.Private)]
	public Texture2D readback;

	// Token: 0x04004053 RID: 16467
	[PublicizedFrom(EAccessModifier.Private)]
	public bool initialized;
}
