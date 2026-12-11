using System;
using UnityEngine;

// Token: 0x0200061B RID: 1563
[RequireComponent(typeof(Camera))]
public class LocalPlayerCamera : MonoBehaviour
{
	// Token: 0x14000039 RID: 57
	// (add) Token: 0x06003303 RID: 13059 RVA: 0x0014AC54 File Offset: 0x00148E54
	// (remove) Token: 0x06003304 RID: 13060 RVA: 0x0014AC8C File Offset: 0x00148E8C
	public event Action<LocalPlayerCamera> PreCull;

	// Token: 0x1400003A RID: 58
	// (add) Token: 0x06003305 RID: 13061 RVA: 0x0014ACC4 File Offset: 0x00148EC4
	// (remove) Token: 0x06003306 RID: 13062 RVA: 0x0014ACFC File Offset: 0x00148EFC
	public event Action<LocalPlayerCamera> PreRender;

	// Token: 0x06003307 RID: 13063 RVA: 0x0014AD34 File Offset: 0x00148F34
	public static LocalPlayerCamera AddToCamera(Camera camera, LocalPlayerCamera.CameraType camType)
	{
		LocalPlayerCamera localPlayerCamera = camera.gameObject.AddMissingComponent<LocalPlayerCamera>();
		if (camType != LocalPlayerCamera.CameraType.UI)
		{
			localPlayerCamera.Init(camType);
		}
		return localPlayerCamera;
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x0014AD59 File Offset: 0x00148F59
	[PublicizedFrom(EAccessModifier.Private)]
	public void Init(LocalPlayerCamera.CameraType camType)
	{
		this.camera = base.GetComponent<Camera>();
		this.cameraType = camType;
		if (camType != LocalPlayerCamera.CameraType.UI)
		{
			this.camera.allowDynamicResolution = true;
		}
		this.entityPlayerLocal = base.GetComponentInParent<EntityPlayerLocal>();
		this.localPlayer = base.GetComponentInParent<LocalPlayer>();
	}

	// Token: 0x06003309 RID: 13065 RVA: 0x0014AD96 File Offset: 0x00148F96
	public void SetUI(LocalPlayerUI ui)
	{
		this.playerUI = ui;
	}

	// Token: 0x0600330A RID: 13066 RVA: 0x0014AD9F File Offset: 0x00148F9F
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		this.playerUI = base.GetComponentInChildren<LocalPlayerUI>();
		if (this.playerUI)
		{
			this.Init(LocalPlayerCamera.CameraType.UI);
			this.playerUI.UpdateChildCameraIndices();
		}
		LocalPlayerManager.OnLocalPlayersChanged += this.HandleLocalPlayersChanged;
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x0014ADDD File Offset: 0x00148FDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		LocalPlayerManager.OnLocalPlayersChanged -= this.HandleLocalPlayersChanged;
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x0014ADF0 File Offset: 0x00148FF0
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsAttachedToLocalPlayer()
	{
		return this.localPlayer != null;
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x0014ADFE File Offset: 0x00148FFE
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleLocalPlayersChanged()
	{
		this.ModifyCameraProperties();
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x0014AE08 File Offset: 0x00149008
	[PublicizedFrom(EAccessModifier.Private)]
	public void ModifyCameraProperties()
	{
		this.camera.enabled = true;
		if (this.IsAttachedToLocalPlayer())
		{
			this.camera.fieldOfView = (float)Constants.cDefaultCameraFieldOfView * LocalPlayerCamera.splitScreenFOVFactors;
			return;
		}
		UIRect[] componentsInChildren = base.GetComponentsInChildren<UIRect>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].UpdateAnchors();
		}
		this.SetCameraDepth();
	}

	// Token: 0x0600330F RID: 13071 RVA: 0x0014AE64 File Offset: 0x00149064
	public void SetCameraDepth()
	{
		this.camera.depth = 1.01f + (float)this.playerUI.playerIndex * 0.01f + (float)this.uiChildIndex * 0.001f;
	}

	// Token: 0x06003310 RID: 13072 RVA: 0x0014AE98 File Offset: 0x00149098
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPreCull()
	{
		if (this.cameraType == LocalPlayerCamera.CameraType.Main)
		{
			OcclusionManager.Instance.LocalPlayerOnPreCull();
		}
		if (this.PreCull != null)
		{
			this.PreCull(this);
		}
		if (GameRenderManager.dynamicIsEnabled && (this.cameraType == LocalPlayerCamera.CameraType.Main || this.cameraType == LocalPlayerCamera.CameraType.Weapon))
		{
			this.camera.targetTexture = this.entityPlayerLocal.renderManager.GetDynamicRenderTexture();
		}
		if (this.cameraType == LocalPlayerCamera.CameraType.Main)
		{
			this.entityPlayerLocal.renderManager.UpscalingPreCull();
		}
	}

	// Token: 0x06003311 RID: 13073 RVA: 0x0014AF19 File Offset: 0x00149119
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPreRender()
	{
		if (this.PreRender != null)
		{
			this.PreRender(this);
		}
	}

	// Token: 0x04002846 RID: 10310
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static readonly float splitScreenFOVFactors = 1f;

	// Token: 0x04002847 RID: 10311
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Camera camera;

	// Token: 0x04002848 RID: 10312
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LocalPlayerCamera.CameraType cameraType;

	// Token: 0x04002849 RID: 10313
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LocalPlayerUI playerUI;

	// Token: 0x0400284A RID: 10314
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public EntityPlayerLocal entityPlayerLocal;

	// Token: 0x0400284B RID: 10315
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LocalPlayer localPlayer;

	// Token: 0x0400284C RID: 10316
	public int uiChildIndex;

	// Token: 0x0200061C RID: 1564
	public enum CameraType
	{
		// Token: 0x0400284E RID: 10318
		None,
		// Token: 0x0400284F RID: 10319
		Main,
		// Token: 0x04002850 RID: 10320
		Weapon,
		// Token: 0x04002851 RID: 10321
		UI
	}
}
