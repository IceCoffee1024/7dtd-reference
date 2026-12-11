using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EEA RID: 3818
[Preserve]
public class XUiC_CameraWindow : XUiController
{
	// Token: 0x17000E1D RID: 3613
	// (get) Token: 0x060076F8 RID: 30456 RVA: 0x002CEEAA File Offset: 0x002CD0AA
	// (set) Token: 0x060076F9 RID: 30457 RVA: 0x002CEEB2 File Offset: 0x002CD0B2
	public XUiController Owner { get; set; }

	// Token: 0x060076FA RID: 30458 RVA: 0x002CEEBC File Offset: 0x002CD0BC
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("camera");
		if (childById != null)
		{
			this.cameraView = (XUiV_Texture)childById.ViewComponent;
		}
		XUiController childById2 = base.GetChildById("cameraDrag");
		if (childById2 != null)
		{
			this.cameraDrag = childById2.ViewComponent;
		}
		XUiController childById3 = base.GetChildById("cameraClick");
		if (childById3 != null)
		{
			this.cameraClick = childById3.ViewComponent;
		}
	}

	// Token: 0x060076FB RID: 30459 RVA: 0x002CEF28 File Offset: 0x002CD128
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.TileEntity == null)
		{
			return;
		}
		EntityPlayerLocal entityPlayerLocal = this.xui.playerUI.localPlayer.entityPlayerLocal;
		this.maximizedWindow = XUiC_CameraWindow.hackyIsOpeningMaximizedWindow;
		XUiC_CameraWindow.hackyIsOpeningMaximizedWindow = false;
		if (!this.maximizedWindow && XUiC_CameraWindow.firstPass)
		{
			XUiC_CameraWindow.firstPass = false;
		}
		if (this.cameraClick != null)
		{
			this.cameraClick.Controller.OnPress += this.OnPreviewClicked;
		}
		if (!(this.TileEntity.BlockTransform != null))
		{
			this.OnClose();
			return;
		}
		this.cameraController = this.TileEntity.BlockTransform.GetComponent<IPowerSystemCamera>();
		if (this.cameraController == null)
		{
			this.OnClose();
			return;
		}
		GameManager.Instance.StartCoroutine(this.xui.playerUI.localPlayer.entityPlayerLocal.CancelInventoryActions(delegate
		{
			Color white = Color.white;
			white.a = 0f;
			this.cameraController.SetConeColor(white);
			this.cameraController.SetConeActive(true);
			this.cameraController.SetLaserActive(true);
			if (this.cameraDrag != null)
			{
				this.TileEntity.SetUserAccessing(true);
				this.TileEntity.SetModified();
				this.xui.playerUI.CursorController.SetCursorHidden(true);
			}
			EntityPlayerLocal entityPlayerLocal2 = this.xui.playerUI.localPlayer.entityPlayerLocal;
			entityPlayerLocal2.SetFirstPersonView(false, true);
			this.cameraParentTransform = this.TileEntity.BlockTransform.FindInChilds("camera", false);
			this.myRenderTexture = new RenderTexture(this.cameraView.Size.x, this.cameraView.Size.y, 24);
			this.cameraController.SetUserAccessing(entityPlayerLocal2.entityId);
			OcclusionManager.Instance.SetMultipleCameras(true);
		}, false));
	}

	// Token: 0x060076FC RID: 30460 RVA: 0x002CF018 File Offset: 0x002CD218
	public override void OnClose()
	{
		base.OnClose();
		OcclusionManager.Instance.SetMultipleCameras(false);
		if (!XUiC_CameraWindow.hackyIsOpeningMaximizedWindow && !this.maximizedWindow)
		{
			XUiC_CameraWindow.firstPass = false;
			if (this.xui != null && this.xui.playerUI != null && this.xui.playerUI.entityPlayer != null && this.xui.playerUI.entityPlayer.emodel != null)
			{
				this.xui.playerUI.entityPlayer.SwitchToPreferredCameraMode(true);
			}
		}
		if (this.cameraController != null)
		{
			this.cameraController.SetConeActive(false);
			this.cameraController.SetLaserActive(false);
			this.cameraController.SetConeColor(this.cameraController.GetOriginalConeColor());
			this.cameraController.SetUserAccessing(-1);
			this.cameraController = null;
		}
		this.DestroyCamera();
		RenderTexture renderTexture = this.myRenderTexture;
		if (renderTexture != null)
		{
			renderTexture.Release();
		}
		this.myRenderTexture = null;
		this.cameraView.Texture = null;
		if (this.cameraClick != null)
		{
			this.cameraClick.Controller.OnPress -= this.OnPreviewClicked;
		}
		if (this.TileEntity == null)
		{
			return;
		}
		if (this.cameraDrag != null)
		{
			this.TileEntity.SetUserAccessing(false);
			this.TileEntity.SetModified();
			if (this.xui != null && this.xui.playerUI != null && this.xui.playerUI.uiCamera != null && this.xui.playerUI.CursorController != null)
			{
				this.xui.playerUI.CursorController.SetCursorHidden(false);
			}
		}
		if (WireManager.Instance != null)
		{
			WireManager.Instance.RefreshPulseObjects();
		}
		this.xui.playerUI.CursorController.Locked = false;
	}

	// Token: 0x060076FD RID: 30461 RVA: 0x002CF204 File Offset: 0x002CD404
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.cameraParentTransform == null && this.TileEntity != null)
		{
			if (this.TileEntity.BlockTransform == null)
			{
				this.xui.playerUI.windowManager.CloseAllOpenModalWindows(null, false);
				return;
			}
			this.cameraParentTransform = this.TileEntity.BlockTransform.FindInChilds("camera", false);
		}
		if (this.sensorCamera == null && this.cameraParentTransform != null)
		{
			this.CreateCamera();
		}
		if (this.sensorCamera != null)
		{
			this.sensorCamera.backgroundColor = GameManager.Instance.World.m_WorldEnvironment.GetAmbientColor();
		}
		Vector3i vector3i = this.TileEntity.ToWorldPos();
		vector3i.y++;
		this.isBuried = GameManager.Instance.World.GetBlock(vector3i).Block.shape.IsTerrain();
		if (this.sensorCamera != null)
		{
			bool flag = this.TileEntity.IsPowered && !this.isBuried;
			this.sensorCamera.gameObject.SetActive(flag);
			this.cameraView.IsVisible = flag;
		}
		if (this.cameraDrag != null)
		{
			Vector2 vector = this.xui.playerUI.entityPlayer.MoveController.GetCameraInputSensitivity() * 2f;
			float num;
			float num2;
			if (PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
			{
				num = this.xui.playerUI.playerInput.Look.X;
				num2 = this.xui.playerUI.playerInput.Look.Y;
			}
			else
			{
				num = this.xui.playerUI.playerInput.GUIActions.Look.X;
				num2 = this.xui.playerUI.playerInput.GUIActions.Look.Y;
			}
			num *= vector.x;
			num2 *= -1f * vector.y;
			if (this.cameraController is MotionSensorController || this.cameraController is SpotlightController)
			{
				this.TileEntity.CenteredYaw = Mathf.Clamp(this.TileEntity.CenteredYaw + num, -90f, 90f);
				this.TileEntity.CenteredPitch = Mathf.Clamp(this.TileEntity.CenteredPitch + num2, -80f, 80f);
			}
			else
			{
				this.TileEntity.CenteredYaw = this.TileEntity.CenteredYaw + num;
				this.TileEntity.CenteredPitch = Mathf.Clamp(this.TileEntity.CenteredPitch + num2, -80f, 80f);
			}
			PlayerActionsLocal playerInput = this.xui.playerUI.playerInput;
			PlayerActionsGUI guiactions = playerInput.GUIActions;
			AutoTurretController autoTurretController = this.cameraController as AutoTurretController;
			if (autoTurretController != null)
			{
				autoTurretController.FireController.PlayerFire(guiactions.Submit.IsPressed || playerInput.Primary.IsPressed);
			}
		}
		if (Time.realtimeSinceStartup > this.nextModifiedTime)
		{
			this.TileEntity.SetModified();
			this.nextModifiedTime = Time.realtimeSinceStartup + 1f;
		}
	}

	// Token: 0x060076FE RID: 30462 RVA: 0x002CF550 File Offset: 0x002CD750
	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateCamera()
	{
		GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefabs/ElectricityCamera"), this.cameraParentTransform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		this.sensorCamera = gameObject.GetComponent<Camera>();
		this.sensorCamera.nearClipPlane = 0.01f;
		this.sensorCamera.depth = -10f;
		this.sensorCamera.farClipPlane = 1000f;
		this.sensorCamera.fieldOfView = 80f;
		this.sensorCamera.cullingMask &= -513;
		this.sensorCamera.renderingPath = RenderingPath.DeferredShading;
		this.sensorCamera.clearFlags = CameraClearFlags.Color;
		this.sensorCamera.targetTexture = this.myRenderTexture;
		if (SystemInfo.graphicsDeviceVersion.Contains("OpenGL"))
		{
			this.cameraView.Flip = UIBasicSprite.Flip.Vertically;
		}
		this.cameraView.Texture = this.sensorCamera.targetTexture;
	}

	// Token: 0x060076FF RID: 30463 RVA: 0x002CF657 File Offset: 0x002CD857
	[PublicizedFrom(EAccessModifier.Private)]
	public void DestroyCamera()
	{
		if (this.sensorCamera != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.sensorCamera.gameObject);
		}
	}

	// Token: 0x06007700 RID: 30464 RVA: 0x002CF678 File Offset: 0x002CD878
	public void OnPreviewClicked(XUiController _sender, int _mouseButton)
	{
		if (this.TileEntity.IsPowered && !this.isBuried)
		{
			XUiC_CameraWindow.hackyIsOpeningMaximizedWindow = true;
			XUiC_CameraWindow.lastWindowGroup = this.windowGroup.Id;
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
			XUiC_PowerCameraWindowGroup xuiC_PowerCameraWindowGroup = (XUiC_PowerCameraWindowGroup)((XUiWindowGroup)this.xui.playerUI.windowManager.GetWindow("powercamera")).Controller;
			xuiC_PowerCameraWindowGroup.TileEntity = this.TileEntity;
			xuiC_PowerCameraWindowGroup.UseEdgeDetection = this.UseEdgeDetection;
			this.xui.playerUI.windowManager.Open("powercamera", true);
			this.xui.playerUI.entityPlayer.PlayOneShot("motion_sensor_trigger", false, false, false, null, 1f);
			return;
		}
		EntityPlayerLocal entityPlayer = this.xui.playerUI.entityPlayer;
		string text = (this.TileEntity.IsPowered ? "ttTurretIsBuried" : "ttRequiresPowerForCamera");
		GameManager.ShowTooltip(entityPlayer, text, string.Empty, "ui_denied", null, false, false, 0f);
	}

	// Token: 0x0400582E RID: 22574
	public TileEntityPowered TileEntity;

	// Token: 0x0400582F RID: 22575
	public bool UseEdgeDetection = true;

	// Token: 0x04005830 RID: 22576
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture cameraView;

	// Token: 0x04005831 RID: 22577
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView cameraDrag;

	// Token: 0x04005832 RID: 22578
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView cameraClick;

	// Token: 0x04005833 RID: 22579
	[PublicizedFrom(EAccessModifier.Private)]
	public IPowerSystemCamera cameraController;

	// Token: 0x04005834 RID: 22580
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform cameraParentTransform;

	// Token: 0x04005835 RID: 22581
	[PublicizedFrom(EAccessModifier.Private)]
	public Camera sensorCamera;

	// Token: 0x04005836 RID: 22582
	[PublicizedFrom(EAccessModifier.Private)]
	public RenderTexture myRenderTexture;

	// Token: 0x04005837 RID: 22583
	public static bool hackyIsOpeningMaximizedWindow;

	// Token: 0x04005838 RID: 22584
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool firstPass = true;

	// Token: 0x04005839 RID: 22585
	[PublicizedFrom(EAccessModifier.Private)]
	public float nextModifiedTime;

	// Token: 0x0400583A RID: 22586
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isBuried;

	// Token: 0x0400583B RID: 22587
	[PublicizedFrom(EAccessModifier.Private)]
	public bool maximizedWindow;

	// Token: 0x0400583C RID: 22588
	public static string lastWindowGroup;

	// Token: 0x0400583D RID: 22589
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDraggingCamera;
}
