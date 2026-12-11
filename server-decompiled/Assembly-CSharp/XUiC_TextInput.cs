using System;
using System.Collections;
using System.Collections.Generic;
using InControl;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EBF RID: 3775
[global::UnityEngine.Scripting.Preserve]
public class XUiC_TextInput : XUiController
{
	// Token: 0x140000B7 RID: 183
	// (add) Token: 0x060074DD RID: 29917 RVA: 0x002C6408 File Offset: 0x002C4608
	// (remove) Token: 0x060074DE RID: 29918 RVA: 0x002C6440 File Offset: 0x002C4640
	public event XUiEvent_InputOnSubmitEventHandler OnSubmitHandler;

	// Token: 0x140000B8 RID: 184
	// (add) Token: 0x060074DF RID: 29919 RVA: 0x002C6478 File Offset: 0x002C4678
	// (remove) Token: 0x060074E0 RID: 29920 RVA: 0x002C64B0 File Offset: 0x002C46B0
	public event XUiEvent_InputOnChangedEventHandler OnChangeHandler;

	// Token: 0x140000B9 RID: 185
	// (add) Token: 0x060074E1 RID: 29921 RVA: 0x002C64E8 File Offset: 0x002C46E8
	// (remove) Token: 0x060074E2 RID: 29922 RVA: 0x002C6520 File Offset: 0x002C4720
	public event XUiEvent_InputOnAbortedEventHandler OnInputAbortedHandler;

	// Token: 0x140000BA RID: 186
	// (add) Token: 0x060074E3 RID: 29923 RVA: 0x002C6558 File Offset: 0x002C4758
	// (remove) Token: 0x060074E4 RID: 29924 RVA: 0x002C6590 File Offset: 0x002C4790
	public event XUiEvent_InputOnSelectedEventHandler OnInputSelectedHandler;

	// Token: 0x140000BB RID: 187
	// (add) Token: 0x060074E5 RID: 29925 RVA: 0x002C65C8 File Offset: 0x002C47C8
	// (remove) Token: 0x060074E6 RID: 29926 RVA: 0x002C6600 File Offset: 0x002C4800
	public event XUiEvent_InputOnErrorEventHandler OnInputErrorHandler;

	// Token: 0x140000BC RID: 188
	// (add) Token: 0x060074E7 RID: 29927 RVA: 0x002C6638 File Offset: 0x002C4838
	// (remove) Token: 0x060074E8 RID: 29928 RVA: 0x002C6670 File Offset: 0x002C4870
	public event UIInput.OnClipboard OnClipboardHandler;

	// Token: 0x17000DCA RID: 3530
	// (get) Token: 0x060074E9 RID: 29929 RVA: 0x002C66A5 File Offset: 0x002C48A5
	// (set) Token: 0x060074EA RID: 29930 RVA: 0x002C66AD File Offset: 0x002C48AD
	[XuiXmlAttribute("value", false)]
	public string InitialValue
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DCB RID: 3531
	// (get) Token: 0x060074EB RID: 29931 RVA: 0x002C66B6 File Offset: 0x002C48B6
	// (set) Token: 0x060074EC RID: 29932 RVA: 0x002C66BE File Offset: 0x002C48BE
	[XuiXmlAttribute("caret_color", false)]
	public Color CaretColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DCC RID: 3532
	// (get) Token: 0x060074ED RID: 29933 RVA: 0x002C66C7 File Offset: 0x002C48C7
	// (set) Token: 0x060074EE RID: 29934 RVA: 0x002C66CF File Offset: 0x002C48CF
	[XuiXmlAttribute("selection_color", false)]
	public Color SelectionColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DCD RID: 3533
	// (get) Token: 0x060074EF RID: 29935 RVA: 0x002C66D8 File Offset: 0x002C48D8
	// (set) Token: 0x060074F0 RID: 29936 RVA: 0x002C66E0 File Offset: 0x002C48E0
	[XuiXmlAttribute("validation", false)]
	public UIInput.Validation Validation
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DCE RID: 3534
	// (get) Token: 0x060074F1 RID: 29937 RVA: 0x002C66E9 File Offset: 0x002C48E9
	// (set) Token: 0x060074F2 RID: 29938 RVA: 0x002C66F1 File Offset: 0x002C48F1
	[XuiXmlAttribute("hide_input", false)]
	public bool HideInput
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DCF RID: 3535
	// (get) Token: 0x060074F3 RID: 29939 RVA: 0x002C66FA File Offset: 0x002C48FA
	// (set) Token: 0x060074F4 RID: 29940 RVA: 0x002C6702 File Offset: 0x002C4902
	[XuiXmlAttribute("on_return", false)]
	public UIInput.OnReturnKey OnReturnKey
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = UIInput.OnReturnKey.Submit;

	// Token: 0x17000DD0 RID: 3536
	// (get) Token: 0x060074F5 RID: 29941 RVA: 0x002C670B File Offset: 0x002C490B
	// (set) Token: 0x060074F6 RID: 29942 RVA: 0x002C6713 File Offset: 0x002C4913
	[XuiXmlAttribute("character_limit", false)]
	public int CharacterLimit
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD1 RID: 3537
	// (get) Token: 0x060074F7 RID: 29943 RVA: 0x002C671C File Offset: 0x002C491C
	// (set) Token: 0x060074F8 RID: 29944 RVA: 0x002C6724 File Offset: 0x002C4924
	[XuiXmlAttribute("input_type", false)]
	public UIInput.KeyboardType InputType
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD2 RID: 3538
	// (get) Token: 0x060074F9 RID: 29945 RVA: 0x002C672D File Offset: 0x002C492D
	// (set) Token: 0x060074FA RID: 29946 RVA: 0x002C6735 File Offset: 0x002C4935
	[XuiXmlAttribute("ignore_up_down_keys", false)]
	public bool IgnoreUpDownKeys
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD3 RID: 3539
	// (get) Token: 0x060074FB RID: 29947 RVA: 0x002C673E File Offset: 0x002C493E
	// (set) Token: 0x060074FC RID: 29948 RVA: 0x002C6746 File Offset: 0x002C4946
	[XuiXmlAttribute("search_field", false)]
	public bool IsSearchField
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD4 RID: 3540
	// (get) Token: 0x060074FD RID: 29949 RVA: 0x002C674F File Offset: 0x002C494F
	// (set) Token: 0x060074FE RID: 29950 RVA: 0x002C6757 File Offset: 0x002C4957
	[XuiXmlAttribute("clear_button", false)]
	[XuiXmlBinding("clearbutton")]
	public bool HasClearButton
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD5 RID: 3541
	// (get) Token: 0x060074FF RID: 29951 RVA: 0x002C6760 File Offset: 0x002C4960
	// (set) Token: 0x06007500 RID: 29952 RVA: 0x002C6768 File Offset: 0x002C4968
	[XuiXmlAttribute("password_field", false)]
	[XuiXmlBinding("passwordfield")]
	public bool IsPasswordField
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD6 RID: 3542
	// (get) Token: 0x06007501 RID: 29953 RVA: 0x002C6771 File Offset: 0x002C4971
	// (set) Token: 0x06007502 RID: 29954 RVA: 0x002C6779 File Offset: 0x002C4979
	[XuiXmlAttribute("focus_on_open", false)]
	public bool FocusOnOpen
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD7 RID: 3543
	// (get) Token: 0x06007503 RID: 29955 RVA: 0x002C6782 File Offset: 0x002C4982
	// (set) Token: 0x06007504 RID: 29956 RVA: 0x002C678A File Offset: 0x002C498A
	[XuiXmlAttribute("open_vk_on_open", false)]
	public bool OpenVkOnOpen
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD8 RID: 3544
	// (get) Token: 0x06007505 RID: 29957 RVA: 0x002C6793 File Offset: 0x002C4993
	// (set) Token: 0x06007506 RID: 29958 RVA: 0x002C679B File Offset: 0x002C499B
	[XuiXmlAttribute("clear_on_open", false)]
	public bool ClearOnOpen
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000DD9 RID: 3545
	// (get) Token: 0x06007507 RID: 29959 RVA: 0x002C67A4 File Offset: 0x002C49A4
	// (set) Token: 0x06007508 RID: 29960 RVA: 0x002C67AC File Offset: 0x002C49AC
	[XuiXmlAttribute("vk_propagates_events", false)]
	public bool VkPropagatesEvents
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = true;

	// Token: 0x17000DDA RID: 3546
	// (get) Token: 0x06007509 RID: 29961 RVA: 0x002C67B5 File Offset: 0x002C49B5
	// (set) Token: 0x0600750A RID: 29962 RVA: 0x002C67BD File Offset: 0x002C49BD
	[XuiXmlAttribute("close_group_on_tab", false)]
	public bool CloseGroupOnTab
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x0600750B RID: 29963 RVA: 0x002C67C6 File Offset: 0x002C49C6
	public static void SelectCurrentSearchField(LocalPlayerUI _playerUi)
	{
		if (XUiC_TextInput.currentSearchField != null && !_playerUi.windowManager.IsInputActive() && XUiC_TextInput.currentSearchField.viewComponent.IsActiveInHierarchy)
		{
			XUiC_TextInput.currentSearchField.SetSelected(true, false);
		}
	}

	// Token: 0x17000DDB RID: 3547
	// (get) Token: 0x0600750C RID: 29964 RVA: 0x002C67F9 File Offset: 0x002C49F9
	public UIInput UIInput
	{
		get
		{
			return this.uiInput;
		}
	}

	// Token: 0x17000DDC RID: 3548
	// (get) Token: 0x0600750D RID: 29965 RVA: 0x002C6801 File Offset: 0x002C4A01
	public XUiController UIInputController
	{
		get
		{
			return this.uiInputController;
		}
	}

	// Token: 0x17000DDD RID: 3549
	// (get) Token: 0x0600750E RID: 29966 RVA: 0x002C6809 File Offset: 0x002C4A09
	// (set) Token: 0x0600750F RID: 29967 RVA: 0x002C6826 File Offset: 0x002C4A26
	public string Text
	{
		get
		{
			UIInput uiinput = this.uiInput;
			return ((uiinput != null) ? uiinput.value : null) ?? "";
		}
		set
		{
			this.textChangeFromCode = true;
			this.uiInput.value = value;
			this.textChangeFromCode = false;
			this.uiInput.UpdateLabel();
		}
	}

	// Token: 0x17000DDE RID: 3550
	// (get) Token: 0x06007510 RID: 29968 RVA: 0x002C684D File Offset: 0x002C4A4D
	// (set) Token: 0x06007511 RID: 29969 RVA: 0x002C6858 File Offset: 0x002C4A58
	public XUiC_TextInput SelectOnTab
	{
		get
		{
			return this.selectOnTab;
		}
		set
		{
			if (this.selectOnTab == value)
			{
				return;
			}
			this.selectOnTab = value;
			if (value != null)
			{
				UIKeyNavigation uikeyNavigation = this.uiInputController.ViewComponent.UiTransform.gameObject.AddMissingComponent<UIKeyNavigation>();
				uikeyNavigation.constraint = UIKeyNavigation.Constraint.Explicit;
				uikeyNavigation.onTab = value.uiInput.gameObject;
				return;
			}
			UIKeyNavigation component = this.uiInputController.ViewComponent.UiTransform.gameObject.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				global::UnityEngine.Object.Destroy(component);
			}
		}
	}

	// Token: 0x17000DDF RID: 3551
	// (get) Token: 0x06007512 RID: 29970 RVA: 0x002C68D5 File Offset: 0x002C4AD5
	// (set) Token: 0x06007513 RID: 29971 RVA: 0x002C68DD File Offset: 0x002C4ADD
	[XuiXmlAttribute("active_text_color", false)]
	public Color ActiveTextColor
	{
		get
		{
			return this.activeTextColor;
		}
		set
		{
			if (value == this.activeTextColor)
			{
				return;
			}
			this.activeTextColor = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DE0 RID: 3552
	// (get) Token: 0x06007514 RID: 29972 RVA: 0x002C68FC File Offset: 0x002C4AFC
	// (set) Token: 0x06007515 RID: 29973 RVA: 0x002C6904 File Offset: 0x002C4B04
	[XuiXmlAttribute("input_enabled", false)]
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

	// Token: 0x17000DE1 RID: 3553
	// (get) Token: 0x06007516 RID: 29974 RVA: 0x002C691E File Offset: 0x002C4B1E
	// (set) Token: 0x06007517 RID: 29975 RVA: 0x002C692B File Offset: 0x002C4B2B
	public bool SupportBbCode
	{
		get
		{
			return this.label.SupportBbCode;
		}
		set
		{
			this.label.SupportBbCode = value;
		}
	}

	// Token: 0x17000DE2 RID: 3554
	// (get) Token: 0x06007518 RID: 29976 RVA: 0x002C6939 File Offset: 0x002C4B39
	public bool IsSelected
	{
		get
		{
			return this.uiInput.isSelected;
		}
	}

	// Token: 0x17000DE3 RID: 3555
	// (get) Token: 0x06007519 RID: 29977 RVA: 0x002C6946 File Offset: 0x002C4B46
	[XuiXmlBinding("showpassword")]
	public bool ShowPassword
	{
		get
		{
			return this.displayType == UIInput.InputType.Standard;
		}
	}

	// Token: 0x0600751A RID: 29978 RVA: 0x002C6951 File Offset: 0x002C4B51
	[XuiXmlAttribute("virtual_keyboard_prompt", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeVirtualKeyboardPrompt(string _value)
	{
		this.virtKeyboardPrompt = Localization.Get(_value, false, null);
	}

	// Token: 0x17000DE4 RID: 3556
	// (get) Token: 0x0600751B RID: 29979 RVA: 0x002C6961 File Offset: 0x002C4B61
	[XuiXmlBinding("txt_empty")]
	public bool IsEmpty
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.Text.Length == 0;
		}
	}

	// Token: 0x0600751C RID: 29980 RVA: 0x002C6971 File Offset: 0x002C4B71
	[XuiXmlAttribute("select_on_tab", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeSelectOnTab(string _value)
	{
		if (string.IsNullOrEmpty(_value))
		{
			return;
		}
		this.selectOnTabString = _value;
		this.selectOnTabSetFromXML = true;
		this.IsDirty = true;
	}

	// Token: 0x0600751D RID: 29981 RVA: 0x002C6994 File Offset: 0x002C4B94
	public override void Init()
	{
		base.Init();
		this.uiInputController = this.label.Controller;
		this.uiInput = this.uiInputController.ViewComponent.UiTransform.gameObject.AddComponent<UIInput>();
		if (this.IgnoreUpDownKeys)
		{
			this.uiInput.onDownArrow = delegate
			{
			};
			this.uiInput.onUpArrow = delegate
			{
			};
		}
		XUiController childById = base.GetChildById("btnShowPassword");
		if (childById != null)
		{
			childById.OnPress += this.BtnShowPassword_OnPress;
		}
		XUiController childById2 = base.GetChildById("btnClearInput");
		if (childById2 != null)
		{
			childById2.OnPress += this.BtnClearInput_OnPress;
		}
		EventDelegate.Add(this.uiInput.onSubmit, new EventDelegate.Callback(this.OnSubmit));
		EventDelegate.Add(this.uiInput.onChange, new EventDelegate.Callback(this.OnChange));
		this.uiInput.onClipboard += this.OnClipboard;
		this.label.BindToUiInput(this.uiInput);
		this.uiInput.value = this.InitialValue ?? "";
		this.uiInput.activeTextColor = this.activeTextColor;
		this.uiInput.caretColor = this.CaretColor;
		this.uiInput.selectionColor = this.SelectionColor;
		this.uiInput.inputType = this.displayType;
		this.uiInput.validation = this.Validation;
		this.uiInput.hideInput = this.HideInput;
		this.uiInput.onReturnKey = this.OnReturnKey;
		this.uiInput.characterLimit = this.CharacterLimit;
		this.uiInput.keyboardType = this.InputType;
		this.uiInputController.OnSelect += this.inputFieldSelected;
	}

	// Token: 0x0600751E RID: 29982 RVA: 0x002C6BA4 File Offset: 0x002C4DA4
	[XuiBindEvent("OnPress", "scrollArea")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ScrollArea_OnPress(XUiController _sender, int _mouseButton)
	{
		this.SelectOrVirtualKeyboard(true);
	}

	// Token: 0x0600751F RID: 29983 RVA: 0x002C6BAD File Offset: 0x002C4DAD
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnShowPassword_OnPress(XUiController _sender, int _mouseButton)
	{
		this.displayType = ((this.displayType == UIInput.InputType.Password) ? UIInput.InputType.Standard : UIInput.InputType.Password);
		this.IsDirty = true;
	}

	// Token: 0x06007520 RID: 29984 RVA: 0x002C6BC9 File Offset: 0x002C4DC9
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnClearInput_OnPress(XUiController _sender, int _mouseButton)
	{
		this.Text = "";
		this.IsDirty = true;
	}

	// Token: 0x06007521 RID: 29985 RVA: 0x002C6BE0 File Offset: 0x002C4DE0
	[PublicizedFrom(EAccessModifier.Private)]
	public void showVirtualKeyboard()
	{
		if (!this.Enabled)
		{
			return;
		}
		IVirtualKeyboard virtualKeyboard = PlatformManager.NativePlatform.VirtualKeyboard;
		string text;
		if (virtualKeyboard == null)
		{
			text = Localization.Get("ttPlatformHasNoVirtualKeyboard", false, null);
		}
		else
		{
			uint num = (uint)((this.CharacterLimit <= 0) ? 200 : this.CharacterLimit);
			text = virtualKeyboard.Open(this.virtKeyboardPrompt, this.uiInput.value, new Action<bool, string>(this.OnTextReceived), this.displayType, this.OnReturnKey == UIInput.OnReturnKey.NewLine, num);
		}
		if (text == null)
		{
			return;
		}
		GameManager instance = GameManager.Instance;
		EntityPlayerLocal entityPlayerLocal;
		if (instance == null)
		{
			entityPlayerLocal = null;
		}
		else
		{
			World world = instance.World;
			entityPlayerLocal = ((world != null) ? world.GetPrimaryPlayer() : null);
		}
		GameManager.ShowTooltip(entityPlayerLocal, "[BB0000]" + text, false, false, 0f);
		XUiEvent_InputOnErrorEventHandler onInputErrorHandler = this.OnInputErrorHandler;
		if (onInputErrorHandler == null)
		{
			return;
		}
		onInputErrorHandler(this, text);
	}

	// Token: 0x06007522 RID: 29986 RVA: 0x002C6CA8 File Offset: 0x002C4EA8
	[PublicizedFrom(EAccessModifier.Private)]
	public void inputFieldSelected(XUiController _sender, bool _selected)
	{
		if (_selected)
		{
			ThreadManager.StartCoroutine(this.removeSelection());
			return;
		}
		XUiEvent_InputOnSelectedEventHandler onInputSelectedHandler = this.OnInputSelectedHandler;
		if (onInputSelectedHandler == null)
		{
			return;
		}
		onInputSelectedHandler(this, false);
	}

	// Token: 0x06007523 RID: 29987 RVA: 0x002C6CCC File Offset: 0x002C4ECC
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator removeSelection()
	{
		yield return null;
		if (PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard)
		{
			this.SetSelected(false, false);
			this.showVirtualKeyboard();
		}
		XUiEvent_InputOnSelectedEventHandler onInputSelectedHandler = this.OnInputSelectedHandler;
		if (onInputSelectedHandler != null)
		{
			onInputSelectedHandler(this, true);
		}
		yield break;
	}

	// Token: 0x06007524 RID: 29988 RVA: 0x002C6CDC File Offset: 0x002C4EDC
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnTextReceived(bool _success, string _text)
	{
		if (!this.isOpen)
		{
			return;
		}
		this.Text = _text;
		if (this.VkPropagatesEvents)
		{
			if (_success)
			{
				if (this.OnSubmitHandler != null)
				{
					this.OnSubmitHandler(this, _text);
				}
				else if (this.OnChangeHandler != null)
				{
					this.OnChangeHandler(this, _text, false);
				}
			}
			else if (this.OnInputAbortedHandler != null)
			{
				this.OnInputAbortedHandler(this);
			}
		}
		this.uiInput.RemoveFocus();
	}

	// Token: 0x06007525 RID: 29989 RVA: 0x002C6D54 File Offset: 0x002C4F54
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnSubmit()
	{
		string value = UIInput.current.value;
		this.uiInput.RemoveFocus();
		if (this.OnSubmitHandler != null)
		{
			ThreadManager.StartCoroutine(this.delaySubmitHandler(value));
		}
	}

	// Token: 0x06007526 RID: 29990 RVA: 0x002C6D8C File Offset: 0x002C4F8C
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator delaySubmitHandler(string _input)
	{
		yield return null;
		XUiEvent_InputOnSubmitEventHandler onSubmitHandler = this.OnSubmitHandler;
		if (onSubmitHandler != null)
		{
			onSubmitHandler(this, _input);
		}
		yield break;
	}

	// Token: 0x06007527 RID: 29991 RVA: 0x002C6DA2 File Offset: 0x002C4FA2
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnChange()
	{
		if (this.windowGroup.isShowing)
		{
			this.updateScrollPositionToCaret();
		}
		this.IsDirty = true;
		XUiEvent_InputOnChangedEventHandler onChangeHandler = this.OnChangeHandler;
		if (onChangeHandler == null)
		{
			return;
		}
		onChangeHandler(this, UIInput.current.value, this.textChangeFromCode);
	}

	// Token: 0x06007528 RID: 29992 RVA: 0x002C6DE0 File Offset: 0x002C4FE0
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateScrollPositionToCaret()
	{
		if (this.scrollView == null)
		{
			return;
		}
		UITexture caret = this.uiInput.caret;
		if (!(caret == null) && caret.enabled)
		{
			List<Vector3> verts = caret.geometry.verts;
			for (int i = 0; i < verts.Count; i++)
			{
				if (i >= this.caretWorldCorners.Count)
				{
					this.caretWorldCorners.Add(Vector3.zero);
				}
				this.caretWorldCorners[i] = caret.transform.TransformPoint(verts[i]);
			}
			this.scrollView.MakeVisible(this.caretWorldCorners);
			return;
		}
		XUiV_ScrollView xuiV_ScrollView = this.scrollView;
		if (xuiV_ScrollView == null)
		{
			return;
		}
		xuiV_ScrollView.UpdatePosition();
	}

	// Token: 0x06007529 RID: 29993 RVA: 0x002C6E8E File Offset: 0x002C508E
	public void TriggerOnChangeHandler(bool _changeFromCode = false)
	{
		XUiEvent_InputOnChangedEventHandler onChangeHandler = this.OnChangeHandler;
		if (onChangeHandler == null)
		{
			return;
		}
		onChangeHandler(this, this.uiInput.value, _changeFromCode);
	}

	// Token: 0x0600752A RID: 29994 RVA: 0x002C6EAD File Offset: 0x002C50AD
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnClipboard(UIInput.ClipboardAction _actionType, string _oldText, int _selStart, int _selEnd, string _actionResultText)
	{
		UIInput.OnClipboard onClipboardHandler = this.OnClipboardHandler;
		if (onClipboardHandler == null)
		{
			return;
		}
		onClipboardHandler(_actionType, _oldText, _selStart, _selEnd, _actionResultText);
	}

	// Token: 0x0600752B RID: 29995 RVA: 0x002C6EC8 File Offset: 0x002C50C8
	public override void OnOpen()
	{
		base.OnOpen();
		this.label.Text = this.uiInput.value;
		this.IsDirty = true;
		this.isOpen = true;
		this.openCompleted = false;
		this.removeFocusOnOpen = true;
		if (this.IsPasswordField)
		{
			this.displayType = UIInput.InputType.Password;
			this.uiInput.UpdateLabel();
		}
		if (this.IsSearchField)
		{
			XUiC_TextInput.currentSearchField = this;
		}
		if (this.ClearOnOpen)
		{
			this.Text = "";
		}
		if (this.FocusOnOpen)
		{
			this.SetSelected(true, true);
		}
		if (this.OpenVkOnOpen)
		{
			this.SelectOrVirtualKeyboard(true);
		}
	}

	// Token: 0x0600752C RID: 29996 RVA: 0x002C6F67 File Offset: 0x002C5167
	public override void OnClose()
	{
		this.SetSelected(false, false);
		base.OnClose();
		this.isOpen = false;
		if (XUiC_TextInput.currentSearchField == this)
		{
			XUiC_TextInput.currentSearchField = null;
		}
	}

	// Token: 0x0600752D RID: 29997 RVA: 0x002C6F8C File Offset: 0x002C518C
	[XuiBindEvent("OnVisiblity", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void visibilityChanged(XUiController _sender, bool _visibleSelf, bool _visibleInScene)
	{
		if (!_visibleInScene)
		{
			this.SetSelected(false, false);
			GameObject selectedObject = UICamera.selectedObject;
		}
	}

	// Token: 0x0600752E RID: 29998 RVA: 0x002C6FA0 File Offset: 0x002C51A0
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.xui.playerUI.CursorController.GetMouseButton(UICamera.MouseButton.LeftButton) && this.uiInput.isSelected && !this.uiInputController.ViewComponent.UiTransformIsHovered)
		{
			this.uiInput.isSelected = false;
		}
		if (this.CloseGroupOnTab && this.uiInput.isSelected && this.selectOnTab == null)
		{
			PlayerAction inventory = this.xui.playerUI.playerInput.PermanentActions.Inventory;
			KeyBindingSource keyBindingSource = inventory.GetBindingOfType(false) as KeyBindingSource;
			if (inventory.WasPressed && keyBindingSource != null && keyBindingSource.Control == XUiC_TextInput.tabCombo)
			{
				ThreadManager.StartCoroutine(this.closeOnTabLater());
			}
		}
		if (this.IsDirty)
		{
			if (!this.Enabled)
			{
				this.uiInput.isSelected = false;
			}
			this.uiInput.enabled = this.Enabled;
			this.uiInput.inputType = this.displayType;
			this.uiInput.activeTextColor = this.activeTextColor;
			this.uiInput.UpdateLabel();
			if (!this.openCompleted && this.removeFocusOnOpen)
			{
				this.uiInput.RemoveFocus();
			}
			this.parseSelectOnTabName();
			this.IsDirty = false;
			base.RefreshBindings();
			if (!this.openCompleted)
			{
				this.openCompleted = true;
			}
		}
	}

	// Token: 0x0600752F RID: 29999 RVA: 0x002C7103 File Offset: 0x002C5303
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator closeOnTabLater()
	{
		PlayerAction inventoryAction = this.xui.playerUI.playerInput.PermanentActions.Inventory;
		KeyBindingSource keyBindingSource = inventoryAction.GetBindingOfType(false) as KeyBindingSource;
		if (keyBindingSource == null || keyBindingSource.Control != XUiC_TextInput.tabCombo)
		{
			yield break;
		}
		while (inventoryAction.IsPressed)
		{
			yield return null;
		}
		if (this.CloseGroupOnTab && this.uiInput.isSelected && this.selectOnTab == null)
		{
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		}
		yield break;
	}

	// Token: 0x06007530 RID: 30000 RVA: 0x002C7112 File Offset: 0x002C5312
	public void SetSelected(bool _selected = true, bool _delayed = false)
	{
		ThreadManager.StartCoroutine(this.setSelectedDelayed(_selected, _delayed));
	}

	// Token: 0x06007531 RID: 30001 RVA: 0x002C7122 File Offset: 0x002C5322
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator setSelectedDelayed(bool _selected, bool _delayed)
	{
		if (_delayed)
		{
			yield return null;
		}
		if (!_selected || PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
		{
			this.uiInput.isSelected = _selected;
			if (!this.openCompleted)
			{
				this.removeFocusOnOpen = false;
			}
		}
		yield break;
	}

	// Token: 0x06007532 RID: 30002 RVA: 0x002C713F File Offset: 0x002C533F
	public void SelectOrVirtualKeyboard(bool _delayed = false)
	{
		if (PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
		{
			this.SetSelected(true, _delayed);
			return;
		}
		this.showVirtualKeyboard();
	}

	// Token: 0x06007533 RID: 30003 RVA: 0x002C7164 File Offset: 0x002C5364
	[PublicizedFrom(EAccessModifier.Protected)]
	public void parseSelectOnTabName()
	{
		if (!this.selectOnTabSetFromXML)
		{
			return;
		}
		XUiC_TextInput xuiC_TextInput = this.selectOnTab;
		if (((xuiC_TextInput != null) ? xuiC_TextInput.ViewComponent.ID : null) == this.selectOnTabString)
		{
			return;
		}
		XUiView xuiView = XUiUtils.FindHierarchyClosestView(this, this.selectOnTabString);
		XUiC_TextInput xuiC_TextInput2 = ((xuiView != null) ? xuiView.Controller : null) as XUiC_TextInput;
		if (xuiC_TextInput2 != null)
		{
			this.SelectOnTab = xuiC_TextInput2;
		}
	}

	// Token: 0x04005718 RID: 22296
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label label;

	// Token: 0x04005719 RID: 22297
	[XuiBindComponent("scrollarea", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiController scrollArea;

	// Token: 0x0400571A RID: 22298
	[XuiBindComponent(false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_ScrollView scrollView;

	// Token: 0x0400571B RID: 22299
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiController uiInputController;

	// Token: 0x0400571C RID: 22300
	[PublicizedFrom(EAccessModifier.Private)]
	public UIInput uiInput;

	// Token: 0x0400571D RID: 22301
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput selectOnTab;

	// Token: 0x0400571E RID: 22302
	[PublicizedFrom(EAccessModifier.Private)]
	public string selectOnTabString;

	// Token: 0x0400571F RID: 22303
	[PublicizedFrom(EAccessModifier.Private)]
	public bool selectOnTabSetFromXML;

	// Token: 0x04005721 RID: 22305
	[PublicizedFrom(EAccessModifier.Private)]
	public Color activeTextColor;

	// Token: 0x04005724 RID: 22308
	[PublicizedFrom(EAccessModifier.Private)]
	public UIInput.InputType displayType;

	// Token: 0x0400572B RID: 22315
	[PublicizedFrom(EAccessModifier.Private)]
	public string virtKeyboardPrompt = "";

	// Token: 0x0400572C RID: 22316
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOpen;

	// Token: 0x0400572D RID: 22317
	[PublicizedFrom(EAccessModifier.Private)]
	public bool openCompleted;

	// Token: 0x0400572E RID: 22318
	[PublicizedFrom(EAccessModifier.Private)]
	public bool removeFocusOnOpen = true;

	// Token: 0x04005736 RID: 22326
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly KeyCombo tabCombo = new KeyCombo(new Key[] { Key.Tab });

	// Token: 0x04005738 RID: 22328
	[PublicizedFrom(EAccessModifier.Private)]
	public bool textChangeFromCode;

	// Token: 0x04005739 RID: 22329
	[PublicizedFrom(EAccessModifier.Private)]
	public static XUiC_TextInput currentSearchField;

	// Token: 0x0400573A RID: 22330
	[PublicizedFrom(EAccessModifier.Private)]
	public bool enabled = true;

	// Token: 0x0400573B RID: 22331
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<Vector3> caretWorldCorners = new List<Vector3>(4);
}
