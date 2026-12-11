using System;
using InControl;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E90 RID: 3728
[global::UnityEngine.Scripting.Preserve]
public abstract class XUiC_ComboBoxBase : XUiController
{
	// Token: 0x140000A8 RID: 168
	// (add) Token: 0x0600727B RID: 29307 RVA: 0x002C0CD4 File Offset: 0x002BEED4
	// (remove) Token: 0x0600727C RID: 29308 RVA: 0x002C0D0C File Offset: 0x002BEF0C
	public event XUiC_ComboBoxBase.XUiEvent_GenericValueChanged OnValueChangedGeneric;

	// Token: 0x140000A9 RID: 169
	// (add) Token: 0x0600727D RID: 29309 RVA: 0x002C0D44 File Offset: 0x002BEF44
	// (remove) Token: 0x0600727E RID: 29310 RVA: 0x002C0D7C File Offset: 0x002BEF7C
	public event XUiC_ComboBoxBase.XUiEvent_HoveredStateChanged OnHoveredStateChanged;

	// Token: 0x17000D2D RID: 3373
	// (get) Token: 0x0600727F RID: 29311 RVA: 0x002C0DB1 File Offset: 0x002BEFB1
	// (set) Token: 0x06007280 RID: 29312 RVA: 0x002C0DB9 File Offset: 0x002BEFB9
	[XuiXmlAttribute("combo_enabled", false)]
	[XuiXmlBinding("combo_enabled")]
	public bool Enabled
	{
		get
		{
			return this.enabled;
		}
		set
		{
			if (value == this.enabled)
			{
				return;
			}
			this.enabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D2E RID: 3374
	// (get) Token: 0x06007281 RID: 29313 RVA: 0x002C0DD3 File Offset: 0x002BEFD3
	// (set) Token: 0x06007282 RID: 29314 RVA: 0x002C0DDB File Offset: 0x002BEFDB
	[XuiXmlBinding("show_buttons")]
	public bool ShowButtons
	{
		get
		{
			return this.showButtons;
		}
		set
		{
			if (value == this.showButtons)
			{
				return;
			}
			this.showButtons = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D2F RID: 3375
	// (get) Token: 0x06007283 RID: 29315 RVA: 0x002C0DF5 File Offset: 0x002BEFF5
	// (set) Token: 0x06007284 RID: 29316 RVA: 0x002C0DFD File Offset: 0x002BEFFD
	public Color TextColor
	{
		get
		{
			return this.ColorEnabled;
		}
		set
		{
			if (this.ColorEnabled == value)
			{
				return;
			}
			this.ColorEnabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D30 RID: 3376
	// (get) Token: 0x06007285 RID: 29317
	// (set) Token: 0x06007286 RID: 29318
	public abstract long ValueGeneric { get; set; }

	// Token: 0x17000D31 RID: 3377
	// (get) Token: 0x06007287 RID: 29319
	// (set) Token: 0x06007288 RID: 29320
	public abstract long ValueMinGeneric { get; set; }

	// Token: 0x17000D32 RID: 3378
	// (get) Token: 0x06007289 RID: 29321
	// (set) Token: 0x0600728A RID: 29322
	public abstract long ValueMaxGeneric { get; set; }

	// Token: 0x17000D33 RID: 3379
	// (get) Token: 0x0600728B RID: 29323 RVA: 0x002C0E1C File Offset: 0x002BF01C
	// (set) Token: 0x0600728C RID: 29324 RVA: 0x002C0E24 File Offset: 0x002BF024
	[XuiXmlAttribute("scroll_by_increment", false)]
	public bool ScrollByIncrement
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17000D34 RID: 3380
	// (get) Token: 0x0600728D RID: 29325 RVA: 0x002C0E2D File Offset: 0x002BF02D
	// (set) Token: 0x0600728E RID: 29326 RVA: 0x002C0E35 File Offset: 0x002BF035
	[XuiXmlAttribute("enabled_color", false)]
	public Color ColorEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.colorEnabled;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.colorEnabled == value)
			{
				return;
			}
			this.colorEnabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D35 RID: 3381
	// (get) Token: 0x0600728F RID: 29327 RVA: 0x002C0E54 File Offset: 0x002BF054
	// (set) Token: 0x06007290 RID: 29328 RVA: 0x002C0E5C File Offset: 0x002BF05C
	[XuiXmlAttribute("disabled_color", false)]
	public Color ColorDisabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.colorDisabled;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.colorDisabled == value)
			{
				return;
			}
			this.colorDisabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D36 RID: 3382
	// (get) Token: 0x06007291 RID: 29329 RVA: 0x002C0E7B File Offset: 0x002BF07B
	// (set) Token: 0x06007292 RID: 29330 RVA: 0x002C0E83 File Offset: 0x002BF083
	[XuiXmlAttribute("bg_color", false)]
	[XuiXmlBinding("bgcolor")]
	public Color ColorBg
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.colorBg;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.colorBg == value)
			{
				return;
			}
			this.colorBg = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D37 RID: 3383
	// (get) Token: 0x06007293 RID: 29331 RVA: 0x002C0EA2 File Offset: 0x002BF0A2
	// (set) Token: 0x06007294 RID: 29332 RVA: 0x002C0EAA File Offset: 0x002BF0AA
	[XuiXmlAttribute("enabled_fill_color", false)]
	public Color ColorFillEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.colorFillEnabled;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.colorFillEnabled == value)
			{
				return;
			}
			this.colorFillEnabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D38 RID: 3384
	// (get) Token: 0x06007295 RID: 29333 RVA: 0x002C0EC9 File Offset: 0x002BF0C9
	// (set) Token: 0x06007296 RID: 29334 RVA: 0x002C0ED1 File Offset: 0x002BF0D1
	[XuiXmlAttribute("disabled_fill_color", false)]
	public Color ColorFillDisabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.colorFillDisabled;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.colorFillDisabled == value)
			{
				return;
			}
			this.colorFillDisabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D39 RID: 3385
	// (get) Token: 0x06007297 RID: 29335 RVA: 0x002C0EF0 File Offset: 0x002BF0F0
	// (set) Token: 0x06007298 RID: 29336 RVA: 0x002C0EF8 File Offset: 0x002BF0F8
	[XuiXmlAttribute("index_markers", false)]
	public bool IndexMarkers
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000D3A RID: 3386
	// (get) Token: 0x06007299 RID: 29337
	public abstract int IndexElementCount
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x17000D3B RID: 3387
	// (get) Token: 0x0600729A RID: 29338
	public abstract int IndexMarkerIndex
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x17000D3C RID: 3388
	// (get) Token: 0x0600729B RID: 29339 RVA: 0x002C0F01 File Offset: 0x002BF101
	// (set) Token: 0x0600729C RID: 29340 RVA: 0x002C0F09 File Offset: 0x002BF109
	[XuiXmlAttribute("index_marker_spacing", false)]
	public int IndexMarkerSpacing
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	} = 5;

	// Token: 0x17000D3D RID: 3389
	// (get) Token: 0x0600729D RID: 29341 RVA: 0x002C0F12 File Offset: 0x002BF112
	[XuiXmlBinding("usesmarkers")]
	public virtual bool UsesIndexMarkers
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.IndexMarkers && this.sprFill != null && this.IndexElementCount > 0 && this.IndexElementCount < this.indexMarkerSprites.Length;
		}
	}

	// Token: 0x17000D3E RID: 3390
	// (get) Token: 0x0600729E RID: 29342 RVA: 0x002C0F3F File Offset: 0x002BF13F
	// (set) Token: 0x0600729F RID: 29343 RVA: 0x002C0F47 File Offset: 0x002BF147
	[XuiXmlAttribute("gamepad_default_hover_control", false)]
	public bool GamepadDefaultHoverControl
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000D3F RID: 3391
	// (get) Token: 0x060072A0 RID: 29344 RVA: 0x002C0F50 File Offset: 0x002BF150
	// (set) Token: 0x060072A1 RID: 29345 RVA: 0x002C0F58 File Offset: 0x002BF158
	[XuiXmlAttribute("gamepad_decrease", false)]
	public PlayerAction GamepadDecreaseShortcut
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000D40 RID: 3392
	// (get) Token: 0x060072A2 RID: 29346 RVA: 0x002C0F61 File Offset: 0x002BF161
	// (set) Token: 0x060072A3 RID: 29347 RVA: 0x002C0F69 File Offset: 0x002BF169
	[XuiXmlAttribute("gamepad_increase", false)]
	public PlayerAction GamepadIncreaseShortcut
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000D41 RID: 3393
	// (get) Token: 0x060072A4 RID: 29348 RVA: 0x002C0F72 File Offset: 0x002BF172
	// (set) Token: 0x060072A5 RID: 29349 RVA: 0x002C0F7A File Offset: 0x002BF17A
	[XuiXmlAttribute("gamepad_shortcuts_hoveronly", false)]
	public bool GamepadShortcutsHoverOnly
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000D42 RID: 3394
	// (get) Token: 0x060072A6 RID: 29350 RVA: 0x002C0F83 File Offset: 0x002BF183
	// (set) Token: 0x060072A7 RID: 29351 RVA: 0x002C0F95 File Offset: 0x002BF195
	[XuiXmlBinding("valuetext")]
	public string ValueText
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.valueTextOverride ?? this.valueText;
		}
		[PublicizedFrom(EAccessModifier.Protected)]
		set
		{
			if (this.valueText == value)
			{
				return;
			}
			this.valueText = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D43 RID: 3395
	// (get) Token: 0x060072A8 RID: 29352 RVA: 0x002C0FB4 File Offset: 0x002BF1B4
	// (set) Token: 0x060072A9 RID: 29353 RVA: 0x002C0FBC File Offset: 0x002BF1BC
	public string ValueTextOverride
	{
		get
		{
			return this.valueTextOverride;
		}
		set
		{
			this.valueTextOverride = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D44 RID: 3396
	// (get) Token: 0x060072AA RID: 29354 RVA: 0x002C0FCC File Offset: 0x002BF1CC
	// (set) Token: 0x060072AB RID: 29355 RVA: 0x002C0FDA File Offset: 0x002BF1DA
	[XuiXmlAttribute("segment_count", false)]
	[XuiXmlBinding("segmentcount")]
	public int SegmentedFillCount
	{
		get
		{
			return Mathf.Max(this.segmentedFillCount, 1);
		}
		set
		{
			if (value == this.segmentedFillCount)
			{
				return;
			}
			this.segmentedFillCount = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D45 RID: 3397
	// (get) Token: 0x060072AC RID: 29356 RVA: 0x002C0FF4 File Offset: 0x002BF1F4
	// (set) Token: 0x060072AD RID: 29357 RVA: 0x002C0FFC File Offset: 0x002BF1FC
	[XuiXmlBinding("cbx_is_hovered")]
	public bool IsOver
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.isOver;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.isOver == value)
			{
				return;
			}
			this.isOver = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D46 RID: 3398
	// (get) Token: 0x060072AE RID: 29358
	// (set) Token: 0x060072AF RID: 29359
	[XuiXmlBinding("fillvalue")]
	public abstract double RelativeValue { get; set; }

	// Token: 0x17000D47 RID: 3399
	// (get) Token: 0x060072B0 RID: 29360 RVA: 0x002C1016 File Offset: 0x002BF216
	[XuiXmlBinding("valuecolor")]
	public Color ValueColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!this.Enabled)
			{
				return this.ColorDisabled;
			}
			return this.ColorEnabled;
		}
	}

	// Token: 0x17000D48 RID: 3400
	// (get) Token: 0x060072B1 RID: 29361 RVA: 0x00010C96 File Offset: 0x0000EE96
	[XuiXmlBinding("isnumber")]
	public virtual bool IsNumber
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return false;
		}
	}

	// Token: 0x17000D49 RID: 3401
	// (get) Token: 0x060072B2 RID: 29362 RVA: 0x002C102D File Offset: 0x002BF22D
	[XuiXmlBinding("fillcolor")]
	public Color FillColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!this.Enabled)
			{
				return this.ColorFillDisabled;
			}
			return this.ColorFillEnabled;
		}
	}

	// Token: 0x17000D4A RID: 3402
	// (get) Token: 0x060072B3 RID: 29363 RVA: 0x002C1044 File Offset: 0x002BF244
	[XuiXmlBinding("hascontrollershortcuts")]
	public bool HasControllerShortcuts
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.GamepadIncreaseShortcut != null && this.GamepadDecreaseShortcut != null;
		}
	}

	// Token: 0x17000D4B RID: 3403
	// (get) Token: 0x060072B4 RID: 29364 RVA: 0x002C1059 File Offset: 0x002BF259
	[XuiXmlBinding("can_backward")]
	public bool CanBackward
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.Enabled && !this.isEmpty() && (this.Wrap || !this.isMin());
		}
	}

	// Token: 0x17000D4C RID: 3404
	// (get) Token: 0x060072B5 RID: 29365 RVA: 0x002C1080 File Offset: 0x002BF280
	[XuiXmlBinding("can_forward")]
	public bool CanForward
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.Enabled && !this.isEmpty() && (this.Wrap || !this.isMax());
		}
	}

	// Token: 0x060072B6 RID: 29366 RVA: 0x002C10A8 File Offset: 0x002BF2A8
	public override void Init()
	{
		base.Init();
		base.OnVisiblity += delegate(XUiController _, bool _, bool _visibleInScene)
		{
			if (!_visibleInScene)
			{
				XUiC_Paging.IsOverPagingOverrideElement = false;
			}
		};
		XUiController childById = base.GetChildById("indexMarkers");
		if (childById != null)
		{
			object obj;
			if (childById.CustomAttributes.TryGetValue("active_color", out obj))
			{
				this.colorIndexMarkerActive = StringParsers.ParseColor32(obj.ToString());
			}
			object obj2;
			if (childById.CustomAttributes.TryGetValue("inactive_color", out obj2))
			{
				this.colorIndexMarkerInactive = StringParsers.ParseColor32(obj2.ToString());
			}
			object obj3;
			if (childById.CustomAttributes.TryGetValue("disabled_active_color", out obj3))
			{
				this.colorIndexMarkerDisabledActive = StringParsers.ParseColor32(obj3.ToString());
			}
		}
		if (string.IsNullOrEmpty(this.viewComponent.ToolTip) && base.Parent != null)
		{
			foreach (XUiController xuiController in base.Parent.Children)
			{
				XUiV_Label xuiV_Label = xuiController.ViewComponent as XUiV_Label;
				if (xuiV_Label != null)
				{
					this.viewComponent.ToolTip = xuiV_Label.ToolTip;
					break;
				}
			}
		}
	}

	// Token: 0x060072B7 RID: 29367 RVA: 0x002C11E0 File Offset: 0x002BF3E0
	public override void OnOpen()
	{
		this.IsDirty = true;
		base.OnOpen();
		this.UpdateLabel();
		this.UpdateIndexMarkerPositions();
		this.UpdateIndexMarkerStates();
		base.RefreshBindings();
	}

	// Token: 0x060072B8 RID: 29368 RVA: 0x002C1207 File Offset: 0x002BF407
	public override void OnClose()
	{
		base.OnClose();
		if (this.isOver)
		{
			XUiC_GamepadCalloutWindow calloutWindow = this.xui.CalloutWindow;
			if (calloutWindow == null)
			{
				return;
			}
			calloutWindow.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuComboBox);
		}
	}

	// Token: 0x060072B9 RID: 29369 RVA: 0x002C1230 File Offset: 0x002BF430
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.UsesIndexMarkers && this.indexMarkersSetupBefore != this.IndexElementCount)
		{
			this.UpdateIndexMarkerPositions();
		}
		if (this.Enabled)
		{
			bool flag = this.clickable != null && this.xui.playerUI.CursorController.CurrentTarget == this.clickable.ViewComponent && !this.xui.playerUI.CursorController.Locked && XUiUtils.HotkeysAllowedFor(this.viewComponent, false);
			if (flag && this.GamepadDefaultHoverControl)
			{
				XUi.HandlePaging(this.xui, new Func<bool>(this.PageUpAction), new Func<bool>(this.PageDownAction), false);
			}
			if (this.GamepadDecreaseShortcut != null && this.viewComponent.IsActiveInHierarchy && this.GamepadDecreaseShortcut.WasPressed && (!this.GamepadShortcutsHoverOnly || flag))
			{
				this.PageDownAction();
			}
			if (this.GamepadIncreaseShortcut != null && this.viewComponent.IsActiveInHierarchy && this.GamepadIncreaseShortcut.WasPressed && (!this.GamepadShortcutsHoverOnly || flag))
			{
				this.PageUpAction();
			}
		}
		if (base.handleDirtyUpdateDefault())
		{
			this.UpdateIndexMarkerStates();
		}
	}

	// Token: 0x060072BA RID: 29370 RVA: 0x002C1365 File Offset: 0x002BF565
	[XuiXmlAttribute("value_wrap", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueWrap(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Wrap = StringParsers.ParseBool(_value, 0, -1, true);
		}
	}

	// Token: 0x060072BB RID: 29371
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void UpdateLabel();

	// Token: 0x060072BC RID: 29372 RVA: 0x002C1384 File Offset: 0x002BF584
	[PublicizedFrom(EAccessModifier.Protected)]
	public void UpdateIndexMarkerStates()
	{
		if (!this.UsesIndexMarkers)
		{
			return;
		}
		for (int i = 0; i < this.indexMarkerSprites.Length; i++)
		{
			this.indexMarkerSprites[i].Color = this.colorIndexMarkerInactive;
		}
		if (this.IndexMarkerIndex >= 0 && this.IndexMarkerIndex < this.indexMarkerSprites.Length)
		{
			this.indexMarkerSprites[this.IndexMarkerIndex].Color = (this.Enabled ? this.colorIndexMarkerActive : this.colorIndexMarkerDisabledActive);
		}
	}

	// Token: 0x060072BD RID: 29373 RVA: 0x002C1404 File Offset: 0x002BF604
	[PublicizedFrom(EAccessModifier.Protected)]
	public void UpdateIndexMarkerPositions()
	{
		if (!this.UsesIndexMarkers)
		{
			return;
		}
		this.indexMarkersSetupBefore = this.IndexElementCount;
		float num = (float)(this.sprFill.Size.x + this.IndexMarkerSpacing) / (float)this.IndexElementCount;
		int num2 = Mathf.RoundToInt(num - (float)this.IndexMarkerSpacing);
		for (int i = 0; i < this.indexMarkerSprites.Length; i++)
		{
			if (i >= this.IndexElementCount)
			{
				this.indexMarkerSprites[i].IsVisible = false;
			}
			else
			{
				Vector2i position = this.indexMarkerSprites[i].Position;
				position.x = Mathf.RoundToInt((float)i * num);
				this.indexMarkerSprites[i].Position = position;
				Vector2i size = this.indexMarkerSprites[i].Size;
				size.x = num2;
				if (i == this.IndexElementCount - 1)
				{
					size.x = this.sprFill.Size.x - position.x;
				}
				this.indexMarkerSprites[i].Size = size;
				this.indexMarkerSprites[i].IsVisible = true;
			}
		}
	}

	// Token: 0x060072BE RID: 29374 RVA: 0x002C1514 File Offset: 0x002BF714
	[XuiBindEvent("OnHover", "forwardButton")]
	[XuiBindEvent("OnHover", "backButton")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void Button_OnHover(XUiController _sender, bool _isOver)
	{
		this.isOverAnyPart = _isOver;
		XUiC_ComboBoxBase.XUiEvent_HoveredStateChanged onHoveredStateChanged = this.OnHoveredStateChanged;
		if (onHoveredStateChanged == null)
		{
			return;
		}
		onHoveredStateChanged(this, this.isOver, this.isOverAnyPart);
	}

	// Token: 0x060072BF RID: 29375 RVA: 0x002C153A File Offset: 0x002BF73A
	[XuiBindEvent("OnPress", "backButton")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BackButton_OnPress(XUiController _sender, int _mouseButton)
	{
		this.TryPageDown();
	}

	// Token: 0x060072C0 RID: 29376 RVA: 0x002C1543 File Offset: 0x002BF743
	[XuiBindEvent("OnPress", "forwardButton")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ForwardButton_OnPress(XUiController _sender, int _mouseButton)
	{
		this.TryPageUp();
	}

	// Token: 0x060072C1 RID: 29377 RVA: 0x002C154C File Offset: 0x002BF74C
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool PageUpAction()
	{
		bool flag = this.TryPageUp();
		if (this.xui.playerUI.CursorController.CursorModeActive)
		{
			base.SelectCursorElement(false, true);
		}
		return flag;
	}

	// Token: 0x060072C2 RID: 29378 RVA: 0x002C1574 File Offset: 0x002BF774
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool PageDownAction()
	{
		bool flag = this.TryPageDown();
		if (this.xui.playerUI.CursorController.CursorModeActive)
		{
			base.SelectCursorElement(false, true);
		}
		return flag;
	}

	// Token: 0x060072C3 RID: 29379
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void BackPressed();

	// Token: 0x060072C4 RID: 29380
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void ForwardPressed();

	// Token: 0x060072C5 RID: 29381
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract bool isMax();

	// Token: 0x060072C6 RID: 29382
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract bool isMin();

	// Token: 0x060072C7 RID: 29383
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract bool isEmpty();

	// Token: 0x060072C8 RID: 29384 RVA: 0x002C159C File Offset: 0x002BF79C
	[XuiBindEvent("OnPress", "clickable")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void pressEvent(XUiController _sender, int _mouseButton)
	{
		if (PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard)
		{
			return;
		}
		if (!this.Enabled)
		{
			return;
		}
		ref Vector2i mouseXUiPosition = this.xui.GetMouseXUiPosition();
		Rect xuiRect = this.clickable.ViewComponent.GetXUiRect();
		float num = ((float)mouseXUiPosition.x - xuiRect.min.x) / xuiRect.width;
		this.setRelativeValue(num);
	}

	// Token: 0x060072C9 RID: 29385 RVA: 0x002C1604 File Offset: 0x002BF804
	[XuiBindEvent("OnScroll", "clickable")]
	public void ScrollEvent(XUiController _sender, float _delta)
	{
		if (!InputUtils.ShiftKeyPressed)
		{
			return;
		}
		if (this.Enabled && !this.isEmpty())
		{
			if (this.ScrollByIncrement)
			{
				if (_delta > 0f)
				{
					this.PageUpAction();
					return;
				}
				this.PageDownAction();
				return;
			}
			else
			{
				this.incrementalChangeValue((double)_delta);
			}
		}
	}

	// Token: 0x060072CA RID: 29386 RVA: 0x002C1654 File Offset: 0x002BF854
	[XuiBindEvent("OnHover", "clickable")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void hoverEvent(XUiController _sender, bool _isOver)
	{
		this.IsOver = _isOver;
		this.isOverAnyPart = _isOver;
		XUiC_ComboBoxBase.XUiEvent_HoveredStateChanged onHoveredStateChanged = this.OnHoveredStateChanged;
		if (onHoveredStateChanged != null)
		{
			onHoveredStateChanged(this, this.isOver, this.isOverAnyPart);
		}
		XUiC_Paging.IsOverPagingOverrideElement = this.isOver;
		if (this.isOver && this.GamepadDefaultHoverControl)
		{
			XUiC_GamepadCalloutWindow calloutWindow = this.xui.CalloutWindow;
			if (calloutWindow == null)
			{
				return;
			}
			calloutWindow.EnableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuComboBox, 0f);
			return;
		}
		else
		{
			XUiC_GamepadCalloutWindow calloutWindow2 = this.xui.CalloutWindow;
			if (calloutWindow2 == null)
			{
				return;
			}
			calloutWindow2.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuComboBox);
			return;
		}
	}

	// Token: 0x060072CB RID: 29387 RVA: 0x002C16DA File Offset: 0x002BF8DA
	[XuiBindEvent("OnDrag", "clickable")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void dragEvent(XUiController _sender, EDragType _dragType, Vector2 _mousePositionDelta)
	{
		if (!this.isOver)
		{
			return;
		}
		if (this.Enabled && !this.isEmpty())
		{
			this.pressEvent(_sender, -1);
		}
	}

	// Token: 0x060072CC RID: 29388 RVA: 0x002C16FD File Offset: 0x002BF8FD
	[PublicizedFrom(EAccessModifier.Protected)]
	public void invokeValueChangedGeneric()
	{
		XUiC_ComboBoxBase.XUiEvent_GenericValueChanged onValueChangedGeneric = this.OnValueChangedGeneric;
		if (onValueChangedGeneric == null)
		{
			return;
		}
		onValueChangedGeneric(this);
	}

	// Token: 0x060072CD RID: 29389
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void incrementalChangeValue(double _value);

	// Token: 0x060072CE RID: 29390
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract bool TryPageUp();

	// Token: 0x060072CF RID: 29391
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract bool TryPageDown();

	// Token: 0x060072D0 RID: 29392
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void setRelativeValue(float _value);

	// Token: 0x060072D1 RID: 29393 RVA: 0x002C1710 File Offset: 0x002BF910
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_ComboBoxBase()
	{
	}

	// Token: 0x04005660 RID: 22112
	[PublicizedFrom(EAccessModifier.Private)]
	public bool enabled = true;

	// Token: 0x04005661 RID: 22113
	[PublicizedFrom(EAccessModifier.Private)]
	public bool showButtons = true;

	// Token: 0x04005662 RID: 22114
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool Wrap = true;

	// Token: 0x04005664 RID: 22116
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorIndexMarkerActive = Color.white;

	// Token: 0x04005665 RID: 22117
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorIndexMarkerInactive = Color.grey;

	// Token: 0x04005666 RID: 22118
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorIndexMarkerDisabledActive = Color.white;

	// Token: 0x04005668 RID: 22120
	[XuiBindComponent("indexMarkers.", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Sprite[] indexMarkerSprites;

	// Token: 0x04005669 RID: 22121
	[PublicizedFrom(EAccessModifier.Private)]
	public int indexMarkersSetupBefore;

	// Token: 0x0400566F RID: 22127
	[PublicizedFrom(EAccessModifier.Private)]
	public string valueText = "";

	// Token: 0x04005670 RID: 22128
	[PublicizedFrom(EAccessModifier.Private)]
	public string valueTextOverride;

	// Token: 0x04005671 RID: 22129
	[XuiBindComponent("fill", true)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiV_Sprite sprFill;

	// Token: 0x04005672 RID: 22130
	[PublicizedFrom(EAccessModifier.Private)]
	public int segmentedFillCount = 1;

	// Token: 0x04005673 RID: 22131
	[XuiBindComponent("directvalue", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiController clickable;

	// Token: 0x04005674 RID: 22132
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	// Token: 0x04005675 RID: 22133
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOverAnyPart;

	// Token: 0x04005676 RID: 22134
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDragging;

	// Token: 0x04005677 RID: 22135
	[XuiBindComponent("forward", false)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiController forwardButton;

	// Token: 0x04005678 RID: 22136
	[XuiBindComponent("back", false)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiController backButton;

	// Token: 0x04005679 RID: 22137
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorEnabled;

	// Token: 0x0400567A RID: 22138
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorDisabled;

	// Token: 0x0400567B RID: 22139
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorBg;

	// Token: 0x0400567C RID: 22140
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorFillEnabled;

	// Token: 0x0400567D RID: 22141
	[PublicizedFrom(EAccessModifier.Private)]
	public Color colorFillDisabled;

	// Token: 0x02000E91 RID: 3729
	// (Invoke) Token: 0x060072D3 RID: 29395
	public delegate void XUiEvent_GenericValueChanged(XUiController _sender);

	// Token: 0x02000E92 RID: 3730
	// (Invoke) Token: 0x060072D7 RID: 29399
	public delegate void XUiEvent_HoveredStateChanged(XUiController _sender, bool _isOverMainArea, bool _isOverAnyPart);
}
