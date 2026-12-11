using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000AD5 RID: 2773
public class SignRenderer : MonoBehaviour
{
	// Token: 0x17000913 RID: 2323
	// (get) Token: 0x060052A9 RID: 21161 RVA: 0x001FAA17 File Offset: 0x001F8C17
	public Renderer Renderer
	{
		get
		{
			return this.renderer;
		}
	}

	// Token: 0x17000914 RID: 2324
	// (get) Token: 0x060052AA RID: 21162 RVA: 0x001FAA1F File Offset: 0x001F8C1F
	public bool IsDecal
	{
		get
		{
			return this.isDecal;
		}
	}

	// Token: 0x060052AB RID: 21163 RVA: 0x001FAA27 File Offset: 0x001F8C27
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		if (this.isDecal && this.signBlendMode == SignCanvas.SignBlendMode.AlphaBlend && this.InitializeAlphaBlendDecal())
		{
			this.BuildDecalCommandBuffer();
		}
	}

	// Token: 0x060052AC RID: 21164 RVA: 0x001FAA48 File Offset: 0x001F8C48
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		if (this.isDecal && this.signBlendMode == SignCanvas.SignBlendMode.AlphaBlend)
		{
			this.TeardownDecalIfNeeded();
		}
	}

	// Token: 0x060052AD RID: 21165 RVA: 0x001FAA64 File Offset: 0x001F8C64
	[PublicizedFrom(EAccessModifier.Private)]
	public bool InitializeAlphaBlendDecal()
	{
		Camera camera;
		if (!(this.alphaBlendCamera == null))
		{
			camera = this.alphaBlendCamera;
		}
		else
		{
			EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
			camera = ((primaryPlayer != null) ? primaryPlayer.playerCamera : null);
		}
		this.targetCamera = camera;
		if (this.signMaterial == null)
		{
			this.signMaterial = DataLoader.LoadAsset<Material>("@:Entities/Crafting/Materials/sign_decal.mat", false);
		}
		if (this.targetCamera == null || this.renderer == null || this.signMaterial == null)
		{
			Debug.LogError("[SignRenderer] Alpha blended rendering mode enabled but references are missing.", this);
			return false;
		}
		this.renderer.enabled = false;
		return true;
	}

	// Token: 0x060052AE RID: 21166 RVA: 0x001FAB0B File Offset: 0x001F8D0B
	[PublicizedFrom(EAccessModifier.Private)]
	public void TeardownDecalIfNeeded()
	{
		this.renderer.enabled = true;
		this.RemoveDecalCommandBuffer();
	}

	// Token: 0x060052AF RID: 21167 RVA: 0x001FAB20 File Offset: 0x001F8D20
	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildDecalCommandBuffer()
	{
		this.decalCommandBuffer = new CommandBuffer
		{
			name = "SignAlphaBlendedDecal: " + base.gameObject.name
		};
		RenderTargetIdentifier[] array = new RenderTargetIdentifier[]
		{
			BuiltinRenderTextureType.GBuffer0,
			BuiltinRenderTextureType.GBuffer1,
			BuiltinRenderTextureType.CameraTarget
		};
		this.decalCommandBuffer.SetRenderTarget(array, BuiltinRenderTextureType.CameraTarget);
		this.decalCommandBuffer.SetGlobalTexture("_DecalNormalBuffer", BuiltinRenderTextureType.GBuffer2);
		this.decalCommandBuffer.DrawRenderer(this.renderer, this.signMaterial, 0, 0);
		this.targetCamera.AddCommandBuffer(CameraEvent.BeforeLighting, this.decalCommandBuffer);
	}

	// Token: 0x060052B0 RID: 21168 RVA: 0x001FABD8 File Offset: 0x001F8DD8
	[PublicizedFrom(EAccessModifier.Private)]
	public void RemoveDecalCommandBuffer()
	{
		if (this.targetCamera != null && this.decalCommandBuffer != null)
		{
			this.targetCamera.RemoveCommandBuffer(CameraEvent.BeforeLighting, this.decalCommandBuffer);
		}
		CommandBuffer commandBuffer = this.decalCommandBuffer;
		if (commandBuffer != null)
		{
			commandBuffer.Dispose();
		}
		this.decalCommandBuffer = null;
	}

	// Token: 0x060052B1 RID: 21169 RVA: 0x001FAC25 File Offset: 0x001F8E25
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetRenderingOn()
	{
		if (this.isDecal && this.signBlendMode == SignCanvas.SignBlendMode.AlphaBlend)
		{
			this.renderer.enabled = false;
		}
	}

	// Token: 0x060052B2 RID: 21170 RVA: 0x001FAC44 File Offset: 0x001F8E44
	public void SetRenderParameters(MaterialPropertyBlock mpb, SignCanvas.SignBlendMode blendMode = SignCanvas.SignBlendMode.Cutout, Camera alphaBlendCamera = null)
	{
		this.renderer.SetPropertyBlock(mpb);
		if (this.IsDecal)
		{
			this.signBlendMode = blendMode;
			this.alphaBlendCamera = alphaBlendCamera;
			if (blendMode == SignCanvas.SignBlendMode.Cutout)
			{
				this.TeardownDecalIfNeeded();
				return;
			}
			if (blendMode != SignCanvas.SignBlendMode.AlphaBlend)
			{
				return;
			}
			if (this.InitializeAlphaBlendDecal())
			{
				this.RemoveDecalCommandBuffer();
				this.BuildDecalCommandBuffer();
			}
		}
	}

	// Token: 0x0400403F RID: 16447
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public MeshRenderer renderer;

	// Token: 0x04004040 RID: 16448
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Camera targetCamera;

	// Token: 0x04004041 RID: 16449
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public SignCanvas.SignBlendMode signBlendMode;

	// Token: 0x04004042 RID: 16450
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public CommandBuffer decalCommandBuffer;

	// Token: 0x04004043 RID: 16451
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Material signMaterial;

	// Token: 0x04004044 RID: 16452
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDecal;

	// Token: 0x04004045 RID: 16453
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const string cAlphaBlendedSignMaterialPath = "@:Entities/Crafting/Materials/sign_decal.mat";

	// Token: 0x04004046 RID: 16454
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const CameraEvent cTargetEvent = CameraEvent.BeforeLighting;

	// Token: 0x04004047 RID: 16455
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Camera alphaBlendCamera;
}
