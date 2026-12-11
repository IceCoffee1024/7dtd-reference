using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001055 RID: 4181
[Preserve]
public class XUiC_SignInstanceWindow : XUiController, ISignRenderingDataUpdateListener
{
	// Token: 0x06008415 RID: 33813 RVA: 0x003276DC File Offset: 0x003258DC
	public override void Init()
	{
		base.Init();
		this.comboBlendMode = base.GetChildByType<XUiC_ComboBoxEnum<SignCanvas.SignBlendMode>>();
		this.toggleShowOnImposter = base.GetChildById("toggleShowOnImposter") as XUiC_ToggleButton;
		this.cbxRotation = base.GetChildById("cbxRotation").GetChildByType<XUiC_ComboBoxInt>();
		this.cbxRotation.OnValueChangedGeneric += this.HandleRotationChanged;
		this.previewTexture = (XUiV_Texture)base.GetChildById("previewMaterial").ViewComponent;
		XUiController childById = base.GetChildById("previewArea");
		childById.OnDrag += this.HandlePreviewDragged;
		childById.OnScroll += this.HandlePreviewScrolled;
		base.GetChildById("btnToggleLight").OnPress += this.HandleToggleLight;
	}

	// Token: 0x06008416 RID: 33814 RVA: 0x003277A3 File Offset: 0x003259A3
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.previewRefreshPending)
		{
			this.previewRefreshPending = false;
			this.RefreshPreviewRenderers();
		}
		if (this.IsDirty && base.ViewComponent.IsVisible)
		{
			this.IsDirty = false;
		}
	}

	// Token: 0x06008417 RID: 33815 RVA: 0x003277DD File Offset: 0x003259DD
	public override void OnClose()
	{
		base.OnClose();
		this.comboBlendMode.OnValueChanged -= this.ComboBlendMode_OnValueChanged;
		this.toggleShowOnImposter.OnValueChanged -= this.ToggleShowOnImposter_OnValueChanged;
		this.CleanupPreview();
	}

	// Token: 0x06008418 RID: 33816 RVA: 0x0032781C File Offset: 0x00325A1C
	public override void OnOpen()
	{
		base.OnOpen();
		this.comboBlendMode.OnValueChanged -= this.ComboBlendMode_OnValueChanged;
		this.comboBlendMode.OnValueChanged += this.ComboBlendMode_OnValueChanged;
		this.toggleShowOnImposter.OnValueChanged -= this.ToggleShowOnImposter_OnValueChanged;
		this.toggleShowOnImposter.OnValueChanged += this.ToggleShowOnImposter_OnValueChanged;
		base.RefreshBindings();
	}

	// Token: 0x06008419 RID: 33817 RVA: 0x00327894 File Offset: 0x00325A94
	[PublicizedFrom(EAccessModifier.Private)]
	public void ComboBlendMode_OnValueChanged(XUiController _sender, SignCanvas.SignBlendMode _oldValue, SignCanvas.SignBlendMode _newValue)
	{
		TEFeatureCanvas tefeatureCanvas = this.signTileEntity;
		if (((tefeatureCanvas != null) ? tefeatureCanvas.Canvas : null) != null)
		{
			this.signTileEntity.Canvas.BlendMode = _newValue;
			this.RefreshPreviewRenderers();
			Action onSettingsChanged = this.OnSettingsChanged;
			if (onSettingsChanged == null)
			{
				return;
			}
			onSettingsChanged();
		}
	}

	// Token: 0x0600841A RID: 33818 RVA: 0x003278E2 File Offset: 0x00325AE2
	[PublicizedFrom(EAccessModifier.Private)]
	public void ToggleShowOnImposter_OnValueChanged(XUiC_ToggleButton _sender, bool _newValue)
	{
		TEFeatureCanvas tefeatureCanvas = this.signTileEntity;
		if (((tefeatureCanvas != null) ? tefeatureCanvas.Canvas : null) != null)
		{
			this.signTileEntity.Canvas.ShowOnImposter = _newValue;
			Action onSettingsChanged = this.OnSettingsChanged;
			if (onSettingsChanged == null)
			{
				return;
			}
			onSettingsChanged();
		}
	}

	// Token: 0x0600841B RID: 33819 RVA: 0x00327920 File Offset: 0x00325B20
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "blockname")
		{
			value = ((this.signTileEntity != null) ? this.signTileEntity.Parent.block.GetBlockName() : "");
			return true;
		}
		if (bindingName == "showblendmode")
		{
			TEFeatureCanvas tefeatureCanvas = this.signTileEntity;
			value = (((tefeatureCanvas != null) ? tefeatureCanvas.Canvas : null) != null && this.signTileEntity.Canvas.IsDecal).ToString();
			return true;
		}
		if (!(bindingName == "allowedonimposter"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		TEFeatureCanvas tefeatureCanvas2 = this.signTileEntity;
		value = (((tefeatureCanvas2 != null) ? tefeatureCanvas2.Canvas : null) != null && this.signTileEntity.Canvas.AllowedOnImposter).ToString();
		return true;
	}

	// Token: 0x0600841C RID: 33820 RVA: 0x003279FC File Offset: 0x00325BFC
	public void InitialiseTo(TEFeatureCanvas sign)
	{
		this.signTileEntity = sign;
		this.comboBlendMode.OnValueChanged -= this.ComboBlendMode_OnValueChanged;
		this.toggleShowOnImposter.OnValueChanged -= this.ToggleShowOnImposter_OnValueChanged;
		TEFeatureCanvas tefeatureCanvas = this.signTileEntity;
		if (((tefeatureCanvas != null) ? tefeatureCanvas.Canvas : null) != null)
		{
			this.comboBlendMode.Value = sign.Canvas.BlendMode;
			this.cbxRotation.Value = (long)(sign.Canvas.CanvasRotation * (CanvasRotationMode)90);
			this.toggleShowOnImposter.Value = sign.Canvas.ShowOnImposter;
		}
		else
		{
			this.comboBlendMode.Value = SignCanvas.SignBlendMode.Cutout;
			this.cbxRotation.Value = 0L;
			this.toggleShowOnImposter.Value = false;
		}
		this.comboBlendMode.OnValueChanged += this.ComboBlendMode_OnValueChanged;
		this.toggleShowOnImposter.OnValueChanged += this.ToggleShowOnImposter_OnValueChanged;
		base.RefreshBindings();
		this.SetupPreview(sign);
	}

	// Token: 0x0600841D RID: 33821 RVA: 0x00327B00 File Offset: 0x00325D00
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetupPreview(TEFeatureCanvas sign)
	{
		this.CleanupPreview();
		if (sign == null)
		{
			return;
		}
		BlockShapeModelEntity blockShapeModelEntity = sign.Parent.block.shape as BlockShapeModelEntity;
		if (blockShapeModelEntity == null)
		{
			return;
		}
		GameObject gameObject = new GameObject("SignPreviewPivot");
		this.renderTextureSystem = new RenderTextureSystem();
		this.renderTextureSystem.Create("signPreview", gameObject, Vector3.zero, new Vector3(1f, 1.5f, -1f), new Vector2i(this.previewTexture.Size.x, this.previewTexture.Size.y), true, false, 1f);
		Transform transform = blockShapeModelEntity.CloneModel(sign.Parent.blockValue, gameObject.transform);
		Utils.SetLayerRecursively(gameObject, 11);
		Quaternion rotationStatic = BlockShapeNew.GetRotationStatic((int)sign.Parent.blockValue.rotation);
		Vector3 vector = rotationStatic * Vector3.forward;
		if (Mathf.Abs(vector.y) < 0.5f)
		{
			vector.y = 0f;
			float num = Vector3.SignedAngle(vector, Vector3.back, Vector3.up);
			gameObject.transform.rotation = Quaternion.AngleAxis(num, Vector3.up);
		}
		else
		{
			gameObject.transform.rotation = Quaternion.AngleAxis(180f, Vector3.up) * Quaternion.Inverse(rotationStatic);
		}
		transform.GetComponentsInChildren<SignRenderer>(true, this.previewSignRenderers);
		this.renderCamera = this.renderTextureSystem.CameraGO.GetComponent<Camera>();
		this.renderCamera.fieldOfView = 40f;
		this.renderCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
		this.renderCamera.renderingPath = RenderingPath.DeferredShading;
		this.renderCamera.farClipPlane = 32f;
		Bounds bounds = XUiC_SignInstanceWindow.ComputeBounds(gameObject);
		Vector3 center = bounds.center;
		float num2 = this.renderCamera.fieldOfView * 0.5f * 0.017453292f;
		float num3 = (float)this.previewTexture.Size.x / (float)this.previewTexture.Size.y;
		float num4 = Mathf.Max(bounds.extents.x, Mathf.Max(bounds.extents.y, bounds.extents.z));
		this.maxDistance = Mathf.Max(num4 / Mathf.Tan(num2) * 1.2f, 1.5f);
		this.minDistance = this.maxDistance * 0.1f;
		float num5 = bounds.extents.y / Mathf.Tan(num2);
		float num6 = bounds.extents.x / (Mathf.Tan(num2) * num3);
		this.currentDistance = Mathf.Clamp(Mathf.Max(num5, num6) * 1.15f, this.minDistance, this.maxDistance);
		gameObject.transform.position -= center;
		this.renderCamera.transform.position = new Vector3(0.1f, 0.15f, -1f).normalized * this.currentDistance;
		this.renderCamera.transform.LookAt(Vector3.zero);
		if (sign.Canvas.IsDecal)
		{
			if (this.decalBackgroundMesh == null)
			{
				this.InitializeDecalBackgroundMesh();
			}
			this.decalBackgroundMesh.SetActive(true);
			this.decalBackgroundMesh.transform.SetParent(transform.transform);
			this.decalBackgroundMesh.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			this.decalBackgroundMesh.transform.localPosition = new Vector3(0f, 2f, -0.5f);
		}
		else
		{
			GameObject gameObject2 = this.decalBackgroundMesh;
			if (gameObject2 != null)
			{
				gameObject2.SetActive(false);
			}
		}
		Light component = this.renderTextureSystem.LightGO.GetComponent<Light>();
		component.type = LightType.Directional;
		component.intensity = 1f;
		component.color = Color.white;
		this.renderTextureSystem.LightGO.transform.position = this.renderCamera.transform.position;
		this.renderTextureSystem.LightGO.transform.rotation = this.renderCamera.transform.rotation;
		this.previewLight = component;
		this.previewTexture.Texture = this.renderTextureSystem.RenderTex;
		this.RefreshPreviewRenderers();
	}

	// Token: 0x0600841E RID: 33822 RVA: 0x00327F74 File Offset: 0x00326174
	[PublicizedFrom(EAccessModifier.Private)]
	public void InitializeDecalBackgroundMesh()
	{
		this.decalBackgroundMesh = GameObject.CreatePrimitive(PrimitiveType.Quad);
		this.decalBackgroundMesh.name = "SignInstancePreviewBackgroundMesh";
		this.decalBackgroundMesh.layer = 11;
		this.decalBackgroundMesh.transform.localScale = Vector3.one * 32f;
		MeshRenderer component = this.decalBackgroundMesh.GetComponent<MeshRenderer>();
		component.material = Resources.Load<Material>("Materials/SignPreviewBackground");
		component.material.SetVector("_MainTex_ST", new Vector4(4f, 4f, 0f, 0f));
		this.decalBackgroundMesh.GetComponent<Collider>().enabled = false;
	}

	// Token: 0x0600841F RID: 33823 RVA: 0x0032801D File Offset: 0x0032621D
	public void RefreshPreviewRenderers()
	{
		if (this.signTileEntity == null || this.previewSignRenderers.Count == 0)
		{
			return;
		}
		SignDataManager.Instance.RegisterListener(this.signTileEntity.Canvas.DisplaySignId, this, true);
		this.ApplyRenderingDataToPreview();
	}

	// Token: 0x06008420 RID: 33824 RVA: 0x00328057 File Offset: 0x00326257
	public void HandleRenderingDataUpdate()
	{
		this.ApplyRenderingDataToPreview();
	}

	// Token: 0x06008421 RID: 33825 RVA: 0x0032805F File Offset: 0x0032625F
	public void HandleSignDataRemoved()
	{
		this.previewRefreshPending = true;
	}

	// Token: 0x06008422 RID: 33826 RVA: 0x00328068 File Offset: 0x00326268
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplyRenderingDataToPreview()
	{
		if (this.signTileEntity == null || this.previewSignRenderers.Count == 0)
		{
			return;
		}
		SignDataManager.Instance.TryApplyRenderingData(this.signTileEntity.Canvas.DisplaySignId, delegate(MaterialPropertyBlock mpb)
		{
			mpb.SetInteger(SignShaderIDs._UseTexture, 0);
			mpb.SetTexture(SignShaderIDs._BakedTexture, Texture2D.whiteTexture);
			mpb.SetFloat(SignShaderIDs._CanvasRotation, this.signTileEntity.Canvas.CanvasRotationRadians);
		}, this.previewSignRenderers, this.signTileEntity.Canvas.BlendMode, this.renderCamera);
	}

	// Token: 0x06008423 RID: 33827 RVA: 0x003280D0 File Offset: 0x003262D0
	[PublicizedFrom(EAccessModifier.Private)]
	public static Bounds ComputeBounds(GameObject go)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(go.transform.position, Vector3.one);
		}
		TemporaryObject componentInChildren = go.GetComponentInChildren<TemporaryObject>();
		Transform transform = ((componentInChildren != null) ? componentInChildren.transform : null);
		Bounds bounds = componentsInChildren[0].bounds;
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			if (!(transform != null) || !componentsInChildren[i].transform.IsChildOf(transform))
			{
				bounds.Encapsulate(componentsInChildren[i].bounds);
			}
		}
		return bounds;
	}

	// Token: 0x06008424 RID: 33828 RVA: 0x00328154 File Offset: 0x00326354
	[PublicizedFrom(EAccessModifier.Private)]
	public void CleanupPreview()
	{
		SignDataManager.Instance.DeregisterListener(this);
		if (this.decalBackgroundMesh != null)
		{
			this.decalBackgroundMesh.transform.SetParent(base.ViewComponent.UiTransform);
			this.decalBackgroundMesh.SetActive(false);
		}
		this.previewSignRenderers.Clear();
		if (this.renderTextureSystem != null)
		{
			this.renderTextureSystem.Cleanup();
			this.renderTextureSystem = null;
		}
		this.renderCamera = null;
		this.previewLight = null;
		if (this.previewTexture != null)
		{
			this.previewTexture.Texture = null;
		}
	}

	// Token: 0x06008425 RID: 33829 RVA: 0x003281E8 File Offset: 0x003263E8
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandlePreviewDragged(XUiController _sender, EDragType _dragType, Vector2 _mousePositionDelta)
	{
		if (this.renderCamera == null)
		{
			return;
		}
		KeyCode currentKey = UICamera.currentKey;
		if (currentKey == KeyCode.Mouse0)
		{
			this.OrbitCamera(_mousePositionDelta);
			return;
		}
		if (currentKey - KeyCode.Mouse1 > 1)
		{
			return;
		}
		this.ZoomCamera(_mousePositionDelta.y * 0.005f);
	}

	// Token: 0x06008426 RID: 33830 RVA: 0x00328237 File Offset: 0x00326437
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandlePreviewScrolled(XUiController _sender, float _delta)
	{
		this.ZoomCamera(_delta);
	}

	// Token: 0x06008427 RID: 33831 RVA: 0x00328240 File Offset: 0x00326440
	[PublicizedFrom(EAccessModifier.Private)]
	public void OrbitCamera(Vector2 _mousePositionDelta)
	{
		if (Mathf.Abs(_mousePositionDelta.x) > 0.01f)
		{
			this.renderCamera.transform.RotateAround(Vector3.zero, Vector3.up, _mousePositionDelta.x * 0.5f);
		}
		if (Mathf.Abs(_mousePositionDelta.y) > 0.01f)
		{
			this.renderCamera.transform.RotateAround(Vector3.zero, this.renderCamera.transform.right, -_mousePositionDelta.y * 0.5f);
		}
	}

	// Token: 0x06008428 RID: 33832 RVA: 0x003282CC File Offset: 0x003264CC
	[PublicizedFrom(EAccessModifier.Private)]
	public void ZoomCamera(float _zoomDelta)
	{
		if (this.renderCamera == null)
		{
			return;
		}
		this.currentDistance = Mathf.Clamp(this.currentDistance - _zoomDelta * this.maxDistance, this.minDistance, this.maxDistance);
		this.renderCamera.transform.position = this.renderCamera.transform.position.normalized * this.currentDistance;
	}

	// Token: 0x06008429 RID: 33833 RVA: 0x00328341 File Offset: 0x00326541
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleToggleLight(XUiController _sender, int _mouseButton)
	{
		if (this.previewLight != null)
		{
			this.previewLight.enabled = !this.previewLight.enabled;
		}
	}

	// Token: 0x0600842A RID: 33834 RVA: 0x0032836C File Offset: 0x0032656C
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleRotationChanged(XUiController _sender)
	{
		if (this.signTileEntity != null)
		{
			this.signTileEntity.Canvas.CanvasRotation = (CanvasRotationMode)(this.cbxRotation.Value / 90L);
			this.cbxRotation.Value = (long)(this.signTileEntity.Canvas.CanvasRotation * (CanvasRotationMode)90);
			this.RefreshPreviewRenderers();
			Action onSettingsChanged = this.OnSettingsChanged;
			if (onSettingsChanged == null)
			{
				return;
			}
			onSettingsChanged();
		}
	}

	// Token: 0x04006215 RID: 25109
	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureCanvas signTileEntity;

	// Token: 0x04006216 RID: 25110
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxEnum<SignCanvas.SignBlendMode> comboBlendMode;

	// Token: 0x04006217 RID: 25111
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxInt cbxRotation;

	// Token: 0x04006218 RID: 25112
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ToggleButton toggleShowOnImposter;

	// Token: 0x04006219 RID: 25113
	[PublicizedFrom(EAccessModifier.Private)]
	public RenderTextureSystem renderTextureSystem;

	// Token: 0x0400621A RID: 25114
	[PublicizedFrom(EAccessModifier.Private)]
	public Camera renderCamera;

	// Token: 0x0400621B RID: 25115
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture previewTexture;

	// Token: 0x0400621C RID: 25116
	[PublicizedFrom(EAccessModifier.Private)]
	public List<SignRenderer> previewSignRenderers = new List<SignRenderer>();

	// Token: 0x0400621D RID: 25117
	[PublicizedFrom(EAccessModifier.Private)]
	public Light previewLight;

	// Token: 0x0400621E RID: 25118
	[PublicizedFrom(EAccessModifier.Private)]
	public float maxDistance;

	// Token: 0x0400621F RID: 25119
	[PublicizedFrom(EAccessModifier.Private)]
	public float minDistance;

	// Token: 0x04006220 RID: 25120
	[PublicizedFrom(EAccessModifier.Private)]
	public float currentDistance;

	// Token: 0x04006221 RID: 25121
	[PublicizedFrom(EAccessModifier.Private)]
	public GameObject decalBackgroundMesh;

	// Token: 0x04006222 RID: 25122
	public Action OnSettingsChanged;

	// Token: 0x04006223 RID: 25123
	[PublicizedFrom(EAccessModifier.Private)]
	public bool previewRefreshPending;
}
