using System;
using System.Collections;
using System.Runtime.CompilerServices;
using InControl;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000D62 RID: 3426
[global::UnityEngine.Scripting.Preserve]
public class XUiC_MessageBoxWindowGroup : XUiController
{
	// Token: 0x17000B08 RID: 2824
	// (get) Token: 0x060067A0 RID: 26528 RVA: 0x002939E8 File Offset: 0x00291BE8
	// (set) Token: 0x060067A1 RID: 26529 RVA: 0x002939F0 File Offset: 0x00291BF0
	[XuiXmlBinding("msgTitle")]
	public string Title
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000B09 RID: 2825
	// (get) Token: 0x060067A2 RID: 26530 RVA: 0x002939F9 File Offset: 0x00291BF9
	// (set) Token: 0x060067A3 RID: 26531 RVA: 0x00293A01 File Offset: 0x00291C01
	[XuiXmlBinding("msgText")]
	public string Text
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000B0A RID: 2826
	// (get) Token: 0x060067A4 RID: 26532 RVA: 0x00293A0A File Offset: 0x00291C0A
	// (set) Token: 0x060067A5 RID: 26533 RVA: 0x00293A12 File Offset: 0x00291C12
	[XuiXmlBinding("msgIcon")]
	public string Icon
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = "";

	// Token: 0x17000B0B RID: 2827
	// (get) Token: 0x060067A6 RID: 26534 RVA: 0x00293A1B File Offset: 0x00291C1B
	public XUiC_MessageBoxWindowGroup.MessageButton[] Buttons
	{
		get
		{
			return this.buttons;
		}
	}

	// Token: 0x060067A7 RID: 26535 RVA: 0x00293A23 File Offset: 0x00291C23
	public override void Init()
	{
		base.Init();
		XUiC_MessageBoxWindowGroup.id = base.WindowGroup.Id;
	}

	// Token: 0x060067A8 RID: 26536 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x060067A9 RID: 26537 RVA: 0x00293A4C File Offset: 0x00291C4C
	public override void OnOpen()
	{
		base.OnOpen();
		this.isClosingByAction = false;
		this.windowGroup.isEscClosable = false;
		this.xui.playerUI.CursorController.Locked = false;
		this.xui.playerUI.CursorController.SetCursorHidden(false);
	}

	// Token: 0x060067AA RID: 26538 RVA: 0x00293AA0 File Offset: 0x00291CA0
	public override void OnClose()
	{
		base.OnClose();
		if (!this.isClosingByAction && this.pressButtonOnExternalClose >= 0 && this.pressButtonOnExternalClose < this.buttons.Length)
		{
			XUiC_MessageBoxWindowGroup.MessageButton messageButton = this.buttons[this.pressButtonOnExternalClose];
			if (!messageButton.IsUsed || !messageButton.Enabled)
			{
				return;
			}
			messageButton.Execute();
		}
		if (!this.openMainMenuOnClose && this.windowGroupEscCloseableBefore)
		{
			GUIWindow modalWindow = this.xui.playerUI.windowManager.GetModalWindow();
			if (modalWindow != null)
			{
				modalWindow.isEscClosable = true;
			}
		}
		if (GameManager.Instance.World == null && this.openMainMenuOnClose)
		{
			ThreadManager.StartCoroutine(PlatformApplicationManager.CheckRestartCoroutine(false));
			this.xui.playerUI.windowManager.Open(XUiC_MainMenu.ID, true);
		}
	}

	// Token: 0x060067AB RID: 26539 RVA: 0x00293B64 File Offset: 0x00291D64
	[XuiBindEvent("OnPress", "fullScreenCollider")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void FullScreenCollider_OnPress(XUiController _sender, int _mouseButton)
	{
		if (this.pressButtonOnOutsideClick < 0 || this.pressButtonOnOutsideClick >= this.buttons.Length)
		{
			return;
		}
		XUiC_MessageBoxWindowGroup.MessageButton messageButton = this.buttons[this.pressButtonOnOutsideClick];
		if (!messageButton.IsUsed || !messageButton.Enabled)
		{
			return;
		}
		messageButton.Execute();
	}

	// Token: 0x060067AC RID: 26540 RVA: 0x00293BB0 File Offset: 0x00291DB0
	[PublicizedFrom(EAccessModifier.Private)]
	public void showMessage(string _title, string _text, string _icon = "", bool _openMainMenuOnClose = true, bool _modal = true, int _buttonOnOutsideClick = -1, int _buttonOnExternalClose = -1)
	{
		this.Text = _text;
		this.Title = _title;
		this.Icon = _icon ?? "";
		this.pressButtonOnOutsideClick = _buttonOnOutsideClick;
		this.pressButtonOnExternalClose = _buttonOnExternalClose;
		this.openMainMenuOnClose = _openMainMenuOnClose;
		GUIWindow modalWindow = this.xui.playerUI.windowManager.GetModalWindow();
		if (modalWindow != null)
		{
			this.windowGroupEscCloseableBefore = modalWindow.isEscClosable;
			modalWindow.isEscClosable = false;
		}
		if (this.windowGroup.isShowing)
		{
			this.OnOpen();
			return;
		}
		this.xui.playerUI.windowManager.Open(base.WindowGroup, _modal);
	}

	// Token: 0x060067AD RID: 26541 RVA: 0x00293C50 File Offset: 0x00291E50
	[PublicizedFrom(EAccessModifier.Private)]
	public void openPage()
	{
		this.urlBoxData.Item1 = null;
		Func<string, bool> item = this.urlBoxData.Item3;
		if (item == null)
		{
			return;
		}
		item(this.urlBoxData.Item2);
	}

	// Token: 0x060067AE RID: 26542 RVA: 0x00293C7F File Offset: 0x00291E7F
	[PublicizedFrom(EAccessModifier.Private)]
	public void cancelOpenPage()
	{
		this.urlBoxData.Item1 = null;
	}

	// Token: 0x060067AF RID: 26543 RVA: 0x00293C90 File Offset: 0x00291E90
	public static void ShowCustom(XUi _xuiInstance, string _title, string _text, string _icon, Action<XUiC_MessageBoxWindowGroup> _setupCallback, bool _openMainMenuOnClose = true, bool _modal = true, int _buttonOnOutsideClick = -1, int _buttonOnExternalClose = -1)
	{
		XUiC_MessageBoxWindowGroup xuiC_MessageBoxWindowGroup = (XUiC_MessageBoxWindowGroup)_xuiInstance.FindWindowGroupByName(XUiC_MessageBoxWindowGroup.id);
		for (int i = 0; i < xuiC_MessageBoxWindowGroup.buttons.Length; i++)
		{
			xuiC_MessageBoxWindowGroup.buttons[i].Clear();
		}
		if (_setupCallback != null)
		{
			_setupCallback(xuiC_MessageBoxWindowGroup);
		}
		xuiC_MessageBoxWindowGroup.showMessage(_title, _text, _icon, _openMainMenuOnClose, _modal, _buttonOnOutsideClick, _buttonOnExternalClose);
	}

	// Token: 0x060067B0 RID: 26544 RVA: 0x00293CEC File Offset: 0x00291EEC
	public static void ShowOk(XUi _xuiInstance, string _title, string _text, string _icon = "", Action _onOk = null, bool _openMainMenuOnClose = true, bool _modal = true, bool _confirmOnOutsideClick = false)
	{
		XUiC_MessageBoxWindowGroup xuiC_MessageBoxWindowGroup = (XUiC_MessageBoxWindowGroup)_xuiInstance.FindWindowGroupByName(XUiC_MessageBoxWindowGroup.id);
		for (int i = 0; i < xuiC_MessageBoxWindowGroup.buttons.Length; i++)
		{
			xuiC_MessageBoxWindowGroup.buttons[i].Clear();
		}
		xuiC_MessageBoxWindowGroup.buttons[0].DefaultConfirm("xuiOk", _onOk, true, 0f, 0f, false);
		xuiC_MessageBoxWindowGroup.showMessage(_title, _text, _icon, _openMainMenuOnClose, _modal, _confirmOnOutsideClick ? 0 : (-1), 0);
	}

	// Token: 0x060067B1 RID: 26545 RVA: 0x00293D60 File Offset: 0x00291F60
	public static void ShowOkCancel(XUi _xuiInstance, string _title, string _text, string _icon = "", Action _onOk = null, Action _onCancel = null, bool _openMainMenuOnClose = true, bool _modal = true, bool _cancelOnOutsideClick = false)
	{
		XUiC_MessageBoxWindowGroup xuiC_MessageBoxWindowGroup = (XUiC_MessageBoxWindowGroup)_xuiInstance.FindWindowGroupByName(XUiC_MessageBoxWindowGroup.id);
		for (int i = 0; i < xuiC_MessageBoxWindowGroup.buttons.Length; i++)
		{
			xuiC_MessageBoxWindowGroup.buttons[i].Clear();
		}
		xuiC_MessageBoxWindowGroup.buttons[0].DefaultConfirm("xuiOk", _onOk, true, 0f, 0f, false);
		xuiC_MessageBoxWindowGroup.buttons[2].DefaultCancel("xuiCancel", _onCancel, true, 0f, 0f, false);
		xuiC_MessageBoxWindowGroup.showMessage(_title, _text, _icon, _openMainMenuOnClose, _modal, _cancelOnOutsideClick ? 2 : (-1), 2);
	}

	// Token: 0x060067B2 RID: 26546 RVA: 0x00293DF4 File Offset: 0x00291FF4
	public static void ShowConfirmCancel(XUi _xuiInstance, string _title, string _text, string _icon = "", Action _onConfirm = null, Action _onCancel = null, float _confirmHoldTime = 0f, bool _openMainMenuOnClose = true, bool _modal = true, bool _cancelOnOutsideClick = false)
	{
		XUiC_MessageBoxWindowGroup xuiC_MessageBoxWindowGroup = (XUiC_MessageBoxWindowGroup)_xuiInstance.FindWindowGroupByName(XUiC_MessageBoxWindowGroup.id);
		for (int i = 0; i < xuiC_MessageBoxWindowGroup.buttons.Length; i++)
		{
			xuiC_MessageBoxWindowGroup.buttons[i].Clear();
		}
		xuiC_MessageBoxWindowGroup.buttons[0].DefaultConfirm("btnConfirm", _onConfirm, true, 0f, _confirmHoldTime, false);
		xuiC_MessageBoxWindowGroup.buttons[2].DefaultCancel("xuiCancel", _onCancel, true, 0f, 0f, false);
		xuiC_MessageBoxWindowGroup.showMessage(_title, _text, _icon, _openMainMenuOnClose, _modal, _cancelOnOutsideClick ? 2 : (-1), 2);
	}

	// Token: 0x060067B3 RID: 26547 RVA: 0x00293E88 File Offset: 0x00292088
	public static void ShowUrlConfirmationDialog(XUi _xuiInstance, string _url, bool _modal = false, Func<string, bool> _browserOpenMethod = null, string _title = null, string _text = null, string _icon = "", string _displayUrl = null, bool _cancelOnOutsideClick = false)
	{
		XUiC_MessageBoxWindowGroup xuiC_MessageBoxWindowGroup = (XUiC_MessageBoxWindowGroup)_xuiInstance.FindWindowGroupByName(XUiC_MessageBoxWindowGroup.id);
		if (string.IsNullOrEmpty(_url))
		{
			return;
		}
		if (!Utils.IsValidWebUrl(ref _url))
		{
			return;
		}
		if (_displayUrl == null)
		{
			_displayUrl = _url;
		}
		xuiC_MessageBoxWindowGroup.urlBoxData.Item2 = _url;
		xuiC_MessageBoxWindowGroup.urlBoxData.Item3 = _browserOpenMethod ?? ((PlatformManager.NativePlatform.Utils != null) ? new Func<string, bool>(PlatformManager.NativePlatform.Utils.OpenBrowser) : null);
		for (int i = 0; i < xuiC_MessageBoxWindowGroup.buttons.Length; i++)
		{
			xuiC_MessageBoxWindowGroup.buttons[i].Clear();
		}
		xuiC_MessageBoxWindowGroup.buttons[0].DefaultConfirm("lblContextActionOpen", new Action(xuiC_MessageBoxWindowGroup.openPage), true, 0f, 0f, false);
		xuiC_MessageBoxWindowGroup.buttons[2].DefaultCancel("xuiCancel", new Action(xuiC_MessageBoxWindowGroup.cancelOpenPage), true, 0f, 0f, false);
		if (_title == null)
		{
			_title = Localization.Get("xuiOpenUrlConfirmationTitle", false, null);
		}
		if (_text == null)
		{
			_text = Localization.Get("xuiOpenUrlConfirmationText", false, null);
		}
		_text = string.Format(_text, _displayUrl);
		bool flag = false;
		if (xuiC_MessageBoxWindowGroup.windowGroup.isShowing)
		{
			_modal = xuiC_MessageBoxWindowGroup.windowGroup.isModal;
			flag = xuiC_MessageBoxWindowGroup.openMainMenuOnClose;
		}
		xuiC_MessageBoxWindowGroup.showMessage(_title, _text, _icon, flag, _modal, _cancelOnOutsideClick ? 2 : (-1), 2);
	}

	// Token: 0x060067B4 RID: 26548 RVA: 0x00293FE0 File Offset: 0x002921E0
	public static void ShowNetworkError(XUi _xuiInstance, NetworkConnectionError _error, bool _confirmOnOutsideClick = false)
	{
		string text = _error.ToStringCached<NetworkConnectionError>();
		switch (_error)
		{
		case NetworkConnectionError.InternalDirectConnectFailed:
		case NetworkConnectionError.EmptyConnectTarget:
		case NetworkConnectionError.IncorrectParameters:
		case NetworkConnectionError.AlreadyConnectedToAnotherServer:
			break;
		case NetworkConnectionError.CreateSocketOrThreadFailure:
			text = string.Format(Localization.Get("mmLblErrorSocketFailure", false, null), SingletonMonoBehaviour<ConnectionManager>.Instance.GetRequiredPortsString());
			goto IL_00D1;
		default:
			switch (_error)
			{
			case NetworkConnectionError.ConnectionFailed:
			case NetworkConnectionError.AlreadyConnectedToServer:
			case (NetworkConnectionError)17:
			case NetworkConnectionError.TooManyConnectedPlayers:
			case (NetworkConnectionError)19:
			case (NetworkConnectionError)20:
			case NetworkConnectionError.RSAPublicKeyMismatch:
			case NetworkConnectionError.ConnectionBanned:
				break;
			case NetworkConnectionError.InvalidPassword:
				text = Localization.Get("mmLblErrorWrongPassword", false, null);
				goto IL_00D1;
			default:
				switch (_error)
				{
				case NetworkConnectionError.RestartRequired:
					text = string.Format(Localization.Get("app_restartRequired", false, null), Array.Empty<object>());
					goto IL_00D1;
				}
				break;
			}
			break;
		}
		text = string.Format(Localization.Get("mmLblErrorUnknown", false, null), text);
		IL_00D1:
		XUiC_MessageBoxWindowGroup.ShowOk(_xuiInstance, Localization.Get("mmLblErrorServerInit", false, null), text, "", null, true, true, _confirmOnOutsideClick);
	}

	// Token: 0x060067B5 RID: 26549 RVA: 0x002940DA File Offset: 0x002922DA
	public static void Close(XUi _xuiInstance)
	{
		_xuiInstance.playerUI.windowManager.Close(XUiC_MessageBoxWindowGroup.id);
	}

	// Token: 0x060067B6 RID: 26550 RVA: 0x002940F1 File Offset: 0x002922F1
	public static bool IsShowing(XUi _xuiInstance)
	{
		return _xuiInstance.playerUI.windowManager.IsWindowOpen(XUiC_MessageBoxWindowGroup.id);
	}

	// Token: 0x04005012 RID: 20498
	[PublicizedFrom(EAccessModifier.Private)]
	public static string id = "";

	// Token: 0x04005016 RID: 20502
	[XuiBindComponent("buttons.", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_MessageBoxWindowGroup.MessageButton[] buttons;

	// Token: 0x04005017 RID: 20503
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_FullScreenCollider fullScreenCollider;

	// Token: 0x04005018 RID: 20504
	[PublicizedFrom(EAccessModifier.Private)]
	public int pressButtonOnOutsideClick = -1;

	// Token: 0x04005019 RID: 20505
	[PublicizedFrom(EAccessModifier.Private)]
	public int pressButtonOnExternalClose = -1;

	// Token: 0x0400501A RID: 20506
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isClosingByAction;

	// Token: 0x0400501B RID: 20507
	[PublicizedFrom(EAccessModifier.Private)]
	public bool openMainMenuOnClose;

	// Token: 0x0400501C RID: 20508
	[PublicizedFrom(EAccessModifier.Private)]
	public bool windowGroupEscCloseableBefore;

	// Token: 0x0400501D RID: 20509
	[TupleElementNames(new string[] { "prevModalWindow", "url", "browserOpenMethod" })]
	[PublicizedFrom(EAccessModifier.Private)]
	public ValueTuple<GUIWindow, string, Func<string, bool>> urlBoxData;

	// Token: 0x02000D63 RID: 3427
	[global::UnityEngine.Scripting.Preserve]
	public class MessageButton : XUiController
	{
		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060067B9 RID: 26553 RVA: 0x0029414B File Offset: 0x0029234B
		[XuiXmlBinding("msg_btn_used")]
		public bool IsUsed
		{
			get
			{
				return !string.IsNullOrEmpty(this.Caption);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060067BA RID: 26554 RVA: 0x0029415B File Offset: 0x0029235B
		// (set) Token: 0x060067BB RID: 26555 RVA: 0x0029416C File Offset: 0x0029236C
		[XuiXmlBinding("msg_btn_caption_raw")]
		public string Caption
		{
			get
			{
				return this.caption ?? "";
			}
			set
			{
				if (this.caption == value)
				{
					return;
				}
				this.caption = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060067BC RID: 26556 RVA: 0x0029418B File Offset: 0x0029238B
		[XuiXmlBinding("msg_btn_caption")]
		public string CaptionWithSuffix
		{
			get
			{
				return this.Caption + (this.HoldToConfirm ? (" (" + Localization.Get("xuiHoldButton", false, null) + ")") : string.Empty);
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060067BD RID: 26557 RVA: 0x002941C2 File Offset: 0x002923C2
		// (set) Token: 0x060067BE RID: 26558 RVA: 0x002941CA File Offset: 0x002923CA
		public PlayerAction Hotkey
		{
			get
			{
				return this.hotkey;
			}
			set
			{
				if (this.hotkey == value)
				{
					return;
				}
				this.hotkey = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060067BF RID: 26559 RVA: 0x002941E4 File Offset: 0x002923E4
		[XuiXmlBinding("msg_btn_action")]
		public string HotkeyAction
		{
			get
			{
				PlayerAction playerAction = this.hotkey;
				return ((playerAction != null) ? playerAction.Name : null) ?? "";
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060067C0 RID: 26560 RVA: 0x00294201 File Offset: 0x00292401
		[XuiXmlBinding("msg_btn_hashotkey")]
		public bool HasHotkey
		{
			get
			{
				return this.hotkey != null;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060067C1 RID: 26561 RVA: 0x0029420C File Offset: 0x0029240C
		// (set) Token: 0x060067C2 RID: 26562 RVA: 0x00294214 File Offset: 0x00292414
		public Action Callback
		{
			get
			{
				return this.callback;
			}
			set
			{
				this.callback = value;
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060067C3 RID: 26563 RVA: 0x0029421D File Offset: 0x0029241D
		// (set) Token: 0x060067C4 RID: 26564 RVA: 0x00294225 File Offset: 0x00292425
		[XuiXmlBinding("msg_btn_enabled")]
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				if (this.enabled == value)
				{
					return;
				}
				this.enabled = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060067C5 RID: 26565 RVA: 0x0029423F File Offset: 0x0029243F
		// (set) Token: 0x060067C6 RID: 26566 RVA: 0x00294247 File Offset: 0x00292447
		[XuiXmlBinding("msg_btn_enableddelay")]
		public float EnabledDelay
		{
			get
			{
				return this.enabledDelay;
			}
			set
			{
				if (Mathf.Approximately(this.enabledDelay, value))
				{
					return;
				}
				this.enabledDelay = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060067C7 RID: 26567 RVA: 0x00294266 File Offset: 0x00292466
		// (set) Token: 0x060067C8 RID: 26568 RVA: 0x0029426E File Offset: 0x0029246E
		[XuiXmlBinding("msg_btn_hold_time")]
		public float HoldTime
		{
			get
			{
				return this.holdTime;
			}
			set
			{
				if (Mathf.Approximately(this.holdTime, value))
				{
					return;
				}
				this.holdTime = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060067C9 RID: 26569 RVA: 0x0029428D File Offset: 0x0029248D
		public bool HoldToConfirm
		{
			get
			{
				return this.HoldTime > 0f;
			}
		}

		// Token: 0x060067CA RID: 26570 RVA: 0x0029429C File Offset: 0x0029249C
		public void Clear()
		{
			this.Caption = "";
			this.Hotkey = null;
			this.Callback = null;
			this.Enabled = false;
			this.EnabledDelay = 0f;
			this.HoldTime = 0f;
		}

		// Token: 0x060067CB RID: 26571 RVA: 0x002942D4 File Offset: 0x002924D4
		public void DefaultConfirm(string _captionKey, Action _callback, bool _enabled = true, float _enabledDelay = 0f, float _holdTime = 0f, bool _holdTimeOnKbdMouse = false)
		{
			this.Set(_captionKey, this.xui.playerUI.playerInput.GUIActions.Submit, _callback, _enabled, _enabledDelay, _holdTime, _holdTimeOnKbdMouse);
		}

		// Token: 0x060067CC RID: 26572 RVA: 0x002942FF File Offset: 0x002924FF
		public void DefaultCancel(string _captionKey, Action _callback, bool _enabled = true, float _enabledDelay = 0f, float _holdTime = 0f, bool _holdTimeOnKbdMouse = false)
		{
			this.Set(_captionKey, this.xui.playerUI.playerInput.GUIActions.Cancel, _callback, _enabled, _enabledDelay, _holdTime, _holdTimeOnKbdMouse);
		}

		// Token: 0x060067CD RID: 26573 RVA: 0x0029432C File Offset: 0x0029252C
		public void Set(string _captionKey, PlayerAction _hotkey, Action _callback, bool _enabled = true, float _enabledDelay = 0f, float _holdTime = 0f, bool _holdTimeOnKbdMouse = false)
		{
			this.Caption = Localization.Get(_captionKey, false, null);
			this.Hotkey = _hotkey;
			this.Callback = _callback;
			this.Enabled = _enabled;
			this.EnabledDelay = _enabledDelay;
			if (!_holdTimeOnKbdMouse && PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
			{
				this.HoldTime = 0f;
				return;
			}
			this.HoldTime = _holdTime;
		}

		// Token: 0x060067CE RID: 26574 RVA: 0x0029438F File Offset: 0x0029258F
		[XuiBindEvent("OnPress", "button")]
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnButtonPressed(XUiController _sender, int _mouseButton)
		{
			if (this.wasPressedThisFrame)
			{
				return;
			}
			this.wasPressedThisFrame = true;
			this.Execute();
		}

		// Token: 0x060067CF RID: 26575 RVA: 0x002943A8 File Offset: 0x002925A8
		public override void Update(float _dt)
		{
			base.Update(_dt);
			if (this.EnabledDelay > 0f)
			{
				this.EnabledDelay -= _dt;
				if (this.EnabledDelay <= 0f)
				{
					this.Enabled = true;
				}
			}
			base.handleDirtyUpdateDefault();
			if (this.hotkey == null || !this.Enabled)
			{
				return;
			}
			if (this.hotkey.WasPressed)
			{
				this.button.MouseUpDown(true);
			}
			if (this.hotkey.WasReleased)
			{
				this.button.MouseUpDown(false);
				this.button.Pressed(-1);
			}
			this.wasPressedThisFrame = false;
		}

		// Token: 0x060067D0 RID: 26576 RVA: 0x00294448 File Offset: 0x00292648
		public void Execute()
		{
			ThreadManager.StartCoroutine(this.executeCallbackLater(this.Callback));
		}

		// Token: 0x060067D1 RID: 26577 RVA: 0x0029445C File Offset: 0x0029265C
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator executeCallbackLater(Action _callback)
		{
			yield return null;
			this.owner.isClosingByAction = true;
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
			if (_callback != null)
			{
				_callback();
			}
			yield break;
		}

		// Token: 0x0400501E RID: 20510
		[XuiBindParent(true)]
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_MessageBoxWindowGroup owner;

		// Token: 0x0400501F RID: 20511
		[XuiBindComponent(true)]
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_Button button;

		// Token: 0x04005020 RID: 20512
		[PublicizedFrom(EAccessModifier.Private)]
		public string caption;

		// Token: 0x04005021 RID: 20513
		[PublicizedFrom(EAccessModifier.Private)]
		public PlayerAction hotkey;

		// Token: 0x04005022 RID: 20514
		[PublicizedFrom(EAccessModifier.Private)]
		public Action callback;

		// Token: 0x04005023 RID: 20515
		[PublicizedFrom(EAccessModifier.Private)]
		public bool enabled;

		// Token: 0x04005024 RID: 20516
		[PublicizedFrom(EAccessModifier.Private)]
		public float enabledDelay;

		// Token: 0x04005025 RID: 20517
		[PublicizedFrom(EAccessModifier.Private)]
		public float holdTime;

		// Token: 0x04005026 RID: 20518
		[PublicizedFrom(EAccessModifier.Private)]
		public bool wasPressedThisFrame;
	}
}
