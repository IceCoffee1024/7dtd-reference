using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200105A RID: 4186
[Preserve]
public class XUiC_SignLayer : XUiC_SignGridEntry
{
	// Token: 0x17000F91 RID: 3985
	// (get) Token: 0x06008465 RID: 33893 RVA: 0x003296FF File Offset: 0x003278FF
	// (set) Token: 0x06008466 RID: 33894 RVA: 0x00329707 File Offset: 0x00327907
	public GlobalSignId signId
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F92 RID: 3986
	// (get) Token: 0x06008467 RID: 33895 RVA: 0x00329710 File Offset: 0x00327910
	// (set) Token: 0x06008468 RID: 33896 RVA: 0x00329718 File Offset: 0x00327918
	public SignData.SignLayer layer
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F93 RID: 3987
	// (get) Token: 0x06008469 RID: 33897 RVA: 0x00329721 File Offset: 0x00327921
	// (set) Token: 0x0600846A RID: 33898 RVA: 0x00329729 File Offset: 0x00327929
	public int index
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F94 RID: 3988
	// (get) Token: 0x0600846B RID: 33899 RVA: 0x00329734 File Offset: 0x00327934
	public override bool IsSelectable
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			GlobalSignId signId = this.signId;
			return this.signId.IsValid || this.IsPlaceholder;
		}
	}

	// Token: 0x17000F95 RID: 3989
	// (get) Token: 0x0600846C RID: 33900 RVA: 0x00329760 File Offset: 0x00327960
	public override Color32 BackgroundColor
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (this.parentGrind == null || !this.parentGrind.MultiSelectedLayerIndices.Contains(this.index))
			{
				return XUiC_SignGridEntry.backgroundColor;
			}
			return this.multiSelectColor;
		}
	}

	// Token: 0x17000F96 RID: 3990
	// (get) Token: 0x0600846D RID: 33901 RVA: 0x0032978E File Offset: 0x0032798E
	public bool LayerValid
	{
		get
		{
			return this.layerValid;
		}
	}

	// Token: 0x17000F97 RID: 3991
	// (get) Token: 0x0600846E RID: 33902 RVA: 0x00329796 File Offset: 0x00327996
	// (set) Token: 0x0600846F RID: 33903 RVA: 0x0032979E File Offset: 0x0032799E
	public bool IsPlaceholder
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F98 RID: 3992
	// (get) Token: 0x06008470 RID: 33904 RVA: 0x003297A7 File Offset: 0x003279A7
	public float LeftInsertX
	{
		get
		{
			return this.leftInsertPoint.ViewComponent.UiTransform.position.x;
		}
	}

	// Token: 0x17000F99 RID: 3993
	// (get) Token: 0x06008471 RID: 33905 RVA: 0x003297C3 File Offset: 0x003279C3
	public float RightInsertX
	{
		get
		{
			return this.rightInsertPoint.ViewComponent.UiTransform.position.x;
		}
	}

	// Token: 0x06008472 RID: 33906 RVA: 0x003297E0 File Offset: 0x003279E0
	public override void Init()
	{
		base.Init();
		this.signMaterial = base.GetChildById("signMaterial").ViewComponent as XUiV_Texture;
		this.parentGrind = base.GetParentByType<XUiC_SignLayerGrid>();
		this.editorWindow = base.GetParentByType<XUiC_SignEditorWindow>();
		this.signMaterial.CreateMaterial("Game/SignTech/UI");
		XUiV_Texture xuiV_Texture = this.signMaterial;
		xuiV_Texture.OnRenderTexture = (UIDrawCall.OnRenderCallback)Delegate.Combine(xuiV_Texture.OnRenderTexture, new UIDrawCall.OnRenderCallback(this.OnWillRender));
		this.signMaterial.Texture = Texture2D.whiteTexture;
		XUiC_SignEditorWindow xuiC_SignEditorWindow = this.editorWindow;
		xuiC_SignEditorWindow.OnRefreshed = (Action)Delegate.Combine(xuiC_SignEditorWindow.OnRefreshed, new Action(this.RefreshLayerValidity));
		this.rightInsertPoint = base.GetChildById("rightInsertPoint");
		this.leftInsertPoint = base.GetChildById("leftInsertPoint");
	}

	// Token: 0x06008473 RID: 33907 RVA: 0x003298B6 File Offset: 0x00327AB6
	[PublicizedFrom(EAccessModifier.Private)]
	public void RefreshLayerValidity()
	{
		this.layerValid = this.<RefreshLayerValidity>g__IsLayerValid|36_0(this.layer);
	}

	// Token: 0x06008474 RID: 33908 RVA: 0x003298CC File Offset: 0x00327ACC
	public void SetAsPlaceholder(GlobalSignId signId, int index)
	{
		this.IsPlaceholder = true;
		this.signId = signId;
		this.layer = null;
		this.index = index;
		this.signMaterial.IsVisible = signId.IsValid;
		base.ViewComponent.Enabled = signId.IsValid;
		this.viewComponent.ToolTip = Localization.Get("lblSignAddLayer", false, null);
		base.RefreshBindings();
	}

	// Token: 0x06008475 RID: 33909 RVA: 0x00329938 File Offset: 0x00327B38
	public void SetLayer(GlobalSignId signId, SignData.SignLayer layer, int index)
	{
		this.IsPlaceholder = false;
		this.signId = signId;
		this.layer = layer;
		this.index = index;
		this.signMaterial.IsVisible = signId.IsValid;
		base.ViewComponent.Enabled = signId.IsValid;
		this.RefreshTooltip();
		base.RefreshBindings();
		this.RefreshLayerValidity();
	}

	// Token: 0x06008476 RID: 33910 RVA: 0x00329998 File Offset: 0x00327B98
	public void RefreshTooltip()
	{
		if (!this.signId.IsValid)
		{
			this.viewComponent.ToolTip = string.Empty;
			return;
		}
		if (string.IsNullOrEmpty(this.layer.name))
		{
			this.viewComponent.ToolTip = string.Format("{0} {1}", Localization.Get("xuiPaintLayer", false, null), (this.index + 1).ToString("00"));
			return;
		}
		this.viewComponent.ToolTip = this.layer.name;
	}

	// Token: 0x06008477 RID: 33911 RVA: 0x00329A25 File Offset: 0x00327C25
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleClick()
	{
		if (this.IsPlaceholder)
		{
			return;
		}
		Action<XUiC_SignLayer> onClicked = this.OnClicked;
		if (onClicked == null)
		{
			return;
		}
		onClicked(this);
	}

	// Token: 0x06008478 RID: 33912 RVA: 0x00329A41 File Offset: 0x00327C41
	public override void OnCursorSelected(bool _isActualElement)
	{
		base.OnCursorSelected(_isActualElement);
		Action<XUiC_SignLayer> onBecameCursorSelected = this.OnBecameCursorSelected;
		if (onBecameCursorSelected == null)
		{
			return;
		}
		onBecameCursorSelected(this);
	}

	// Token: 0x06008479 RID: 33913 RVA: 0x00329A5C File Offset: 0x00327C5C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnWillRender(Material mat)
	{
		if (this.IsPlaceholder)
		{
			SignDataManager.Instance.TryApplyRenderingData(this.signId, 1f, mat, null, SignUIStyle.AddLayer);
			return;
		}
		if (this.layer != null)
		{
			bool flag = this.layer.renderSettings.mode == SignData.SignRenderSettings.Mode.ColorOnly || this.layer.renderSettings.mode == SignData.SignRenderSettings.Mode.ColorAndMask;
			SignUIStyle signUIStyle;
			if (this.layerValid)
			{
				signUIStyle = (flag ? SignUIStyle.LayerThumbnail : SignUIStyle.MaskThumbnail);
			}
			else
			{
				signUIStyle = (flag ? SignUIStyle.LayerThumbnailInvalid : SignUIStyle.MaskThumbnailInvalid);
			}
			SignDataManager.Instance.TryApplyRenderingData(this.signId, 1f, mat, this.layer, signUIStyle);
		}
	}

	// Token: 0x0600847A RID: 33914 RVA: 0x00329AF4 File Offset: 0x00327CF4
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetItemNameText(string name)
	{
		this.viewComponent.ToolTip = name;
	}

	// Token: 0x0600847B RID: 33915 RVA: 0x00329B04 File Offset: 0x00327D04
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (base.GetBindingValueInternal(ref value, bindingName))
		{
			return true;
		}
		if (bindingName == "layernumber")
		{
			value = (this.signId.IsValid ? (this.index + 1).ToString("00") : string.Empty);
			return true;
		}
		if (!(bindingName == "maskicon"))
		{
			if (!(bindingName == "showmaskicon"))
			{
				return false;
			}
			if (!this.signId.IsValid || this.layer == null)
			{
				value = false.ToString();
				return true;
			}
			value = (this.layer.renderSettings.mode > SignData.SignRenderSettings.Mode.ColorOnly).ToString();
			return true;
		}
		else
		{
			if (!this.signId.IsValid || this.layer == null)
			{
				value = "ui_game_symbol_lock";
				return true;
			}
			switch (this.layer.renderSettings.mode)
			{
			case SignData.SignRenderSettings.Mode.ColorOnly:
				value = "ui_game_symbol_lock";
				return true;
			case SignData.SignRenderSettings.Mode.ColorAndMask:
				value = "ui_game_symbol_signs_color_and_mask";
				return true;
			case SignData.SignRenderSettings.Mode.MaskOnly:
				value = "ui_game_symbol_signs_mask_only";
				return true;
			case SignData.SignRenderSettings.Mode.PunchOut:
				value = "ui_game_symbol_signs_punch_out";
				return true;
			default:
				return false;
			}
		}
	}

	// Token: 0x0600847C RID: 33916 RVA: 0x00329C31 File Offset: 0x00327E31
	public override bool ParseAttribute(string name, string value)
	{
		if (base.ParseAttribute(name, value))
		{
			return true;
		}
		if (name == "multi_select_color")
		{
			this.multiSelectColor = StringParsers.ParseColor32(value);
			return true;
		}
		return false;
	}

	// Token: 0x0600847E RID: 33918 RVA: 0x00329C70 File Offset: 0x00327E70
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public bool <RefreshLayerValidity>g__IsLayerValid|36_0(SignData.SignLayer layer)
	{
		LayerComplexityInfo layerComplexityInfo;
		return layer != null && this.editorWindow.signComplexityInfo.IsValid && this.editorWindow.signComplexityInfo.TryGetLayerComplexityInfo(layer, out layerComplexityInfo) && layerComplexityInfo.MaxCompStackIndex <= 7 && layerComplexityInfo.MaxUVStackIndex <= 7;
	}

	// Token: 0x04006249 RID: 25161
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture signMaterial;

	// Token: 0x0400624A RID: 25162
	public Action<XUiC_SignLayer> OnBecameCursorSelected;

	// Token: 0x0400624B RID: 25163
	public Action<XUiC_SignLayer> OnClicked;

	// Token: 0x0400624F RID: 25167
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color32 multiSelectColor;

	// Token: 0x04006250 RID: 25168
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignLayerGrid parentGrind;

	// Token: 0x04006251 RID: 25169
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignEditorWindow editorWindow;

	// Token: 0x04006252 RID: 25170
	[PublicizedFrom(EAccessModifier.Private)]
	public bool layerValid = true;

	// Token: 0x04006254 RID: 25172
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiController leftInsertPoint;

	// Token: 0x04006255 RID: 25173
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiController rightInsertPoint;
}
