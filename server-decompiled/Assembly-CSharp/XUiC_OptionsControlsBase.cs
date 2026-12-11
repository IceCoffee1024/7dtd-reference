using System;
using System.Collections;
using System.Collections.Generic;
using InControl;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000DC0 RID: 3520
[global::UnityEngine.Scripting.Preserve]
public abstract class XUiC_OptionsControlsBase : XUiC_OptionsDialogBase
{
	// Token: 0x14000094 RID: 148
	// (add) Token: 0x06006AD8 RID: 27352 RVA: 0x002A17C4 File Offset: 0x0029F9C4
	// (remove) Token: 0x06006AD9 RID: 27353 RVA: 0x002A17F8 File Offset: 0x0029F9F8
	public static event Action OnSettingsChanged;

	// Token: 0x06006ADA RID: 27354 RVA: 0x002A182C File Offset: 0x0029FA2C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void doResetToDefaultsInternal()
	{
		XUiC_OptionsControlsBase.XUiC_BindingEntry[] childControllers = this.TabSelector.SelectedTab.GetChildControllers<XUiC_OptionsControlsBase.XUiC_BindingEntry>("", null);
		for (int i = 0; i < childControllers.Length; i++)
		{
			childControllers[i].ResetToDefault();
		}
	}

	// Token: 0x06006ADB RID: 27355
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void createControlsEntries();

	// Token: 0x06006ADC RID: 27356 RVA: 0x002A1866 File Offset: 0x0029FA66
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void afterChangesSaved()
	{
		base.afterChangesSaved();
		PlayerMoveController.UpdateControlsOptions();
		this.storeCurrentBindings();
		GameOptionsControls.Save();
		Action onSettingsChanged = XUiC_OptionsControlsBase.OnSettingsChanged;
		if (onSettingsChanged == null)
		{
			return;
		}
		onSettingsChanged();
	}

	// Token: 0x06006ADD RID: 27357 RVA: 0x002A1890 File Offset: 0x0029FA90
	[PublicizedFrom(EAccessModifier.Protected)]
	public void storeCurrentBindings()
	{
		this.actionBindingsOnOpen.Clear();
		foreach (PlayerActionsBase playerActionsBase in PlatformManager.NativePlatform.Input.ActionSets)
		{
			this.actionBindingsOnOpen.Add(playerActionsBase.Save());
		}
	}

	// Token: 0x06006ADE RID: 27358 RVA: 0x002A18FC File Offset: 0x0029FAFC
	public override void OnOpen()
	{
		if (!this.initialized)
		{
			this.createControlsEntries();
			this.initialized = true;
		}
		ThreadManager.StartCoroutine(this.storeBindingsLater());
		base.OnOpen();
	}

	// Token: 0x06006ADF RID: 27359 RVA: 0x002A1925 File Offset: 0x0029FB25
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator storeBindingsLater()
	{
		yield return null;
		yield return null;
		this.storeCurrentBindings();
		yield break;
	}

	// Token: 0x06006AE0 RID: 27360 RVA: 0x002A1934 File Offset: 0x0029FB34
	public override void OnClose()
	{
		base.OnClose();
		PlatformManager.NativePlatform.Input.LoadActionSetsFromStrings(this.actionBindingsOnOpen);
	}

	// Token: 0x06006AE1 RID: 27361 RVA: 0x002A1951 File Offset: 0x0029FB51
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_OptionsControlsBase()
	{
	}

	// Token: 0x040051C8 RID: 20936
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool initialized;

	// Token: 0x040051C9 RID: 20937
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly List<string> actionBindingsOnOpen = new List<string>();

	// Token: 0x02000DC1 RID: 3521
	[global::UnityEngine.Scripting.Preserve]
	public class XUiC_BindingEntry : XUiController
	{
		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06006AE2 RID: 27362 RVA: 0x002A1964 File Offset: 0x0029FB64
		// (set) Token: 0x06006AE3 RID: 27363 RVA: 0x002A196C File Offset: 0x0029FB6C
		public PlayerAction Action
		{
			get
			{
				return this.action;
			}
			set
			{
				if (this.action == value)
				{
					return;
				}
				if (this.action != null)
				{
					this.action.OnBindingsChanged -= this.actionBindingsChanged;
				}
				this.action = value;
				this.actionData = (PlayerActionData.ActionUserData)((value != null) ? value.UserData : null);
				if (this.action != null)
				{
					this.action.OnBindingsChanged += this.actionBindingsChanged;
				}
				this.IsDirty = true;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06006AE4 RID: 27364 RVA: 0x002A19E6 File Offset: 0x0029FBE6
		// (set) Token: 0x06006AE5 RID: 27365 RVA: 0x002A19EE File Offset: 0x0029FBEE
		[XuiXmlAttribute("for_controller", false)]
		public bool IsControllerBinding
		{
			get
			{
				return this.isControllerBinding;
			}
			set
			{
				if (value == this.isControllerBinding)
				{
					return;
				}
				this.isControllerBinding = value;
				this.IsDirty = true;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06006AE6 RID: 27366 RVA: 0x002A1A08 File Offset: 0x0029FC08
		[XuiXmlBinding("has_action")]
		public bool HasAction
		{
			get
			{
				return this.action != null;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06006AE7 RID: 27367 RVA: 0x002A1A13 File Offset: 0x0029FC13
		[XuiXmlBinding("allow_rebind")]
		public bool AllowRebind
		{
			get
			{
				PlayerActionData.ActionUserData actionUserData = this.actionData;
				return actionUserData != null && actionUserData.allowRebind;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06006AE8 RID: 27368 RVA: 0x002A1A26 File Offset: 0x0029FC26
		[XuiXmlBinding("action_label")]
		public string ActionLabel
		{
			get
			{
				PlayerActionData.ActionUserData actionUserData = this.actionData;
				return ((actionUserData != null) ? actionUserData.LocalizedName : null) ?? "";
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06006AE9 RID: 27369 RVA: 0x002A1A43 File Offset: 0x0029FC43
		[XuiXmlBinding("action_description")]
		public string ActionDescription
		{
			get
			{
				PlayerActionData.ActionUserData actionUserData = this.actionData;
				return ((actionUserData != null) ? actionUserData.LocalizedDescription : null) ?? "";
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06006AEA RID: 27370 RVA: 0x002A1A60 File Offset: 0x0029FC60
		[XuiXmlBinding("action_binding")]
		public string ActionBinding
		{
			get
			{
				return this.bindingString ?? "";
			}
		}

		// Token: 0x06006AEB RID: 27371 RVA: 0x002A1A71 File Offset: 0x0029FC71
		public override void Init()
		{
			base.Init();
			base.registerForInputStyleChanges();
		}

		// Token: 0x06006AEC RID: 27372 RVA: 0x002A1A7F File Offset: 0x0029FC7F
		public override void OnOpen()
		{
			base.OnOpen();
			this.frameOpened = Time.frameCount;
		}

		// Token: 0x06006AED RID: 27373 RVA: 0x002A1A94 File Offset: 0x0029FC94
		public override void Update(float _dt)
		{
			base.Update(_dt);
			if (this.IsDirty)
			{
				this.IsDirty = false;
				this.bindingString = this.action.GetBindingString(this.isControllerBinding, PlatformManager.NativePlatform.Input.CurrentControllerInputStyle, XUiUtils.EmptyBindingStyle.LocalizedNone, XUiUtils.DisplayStyle.Plain, false, null);
				base.RefreshBindings();
			}
		}

		// Token: 0x06006AEE RID: 27374 RVA: 0x002A1AE7 File Offset: 0x0029FCE7
		public override void Cleanup()
		{
			base.Cleanup();
			if (this.action != null)
			{
				this.action.OnBindingsChanged -= this.actionBindingsChanged;
			}
		}

		// Token: 0x06006AEF RID: 27375 RVA: 0x002A1B0E File Offset: 0x0029FD0E
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void inputStyleChanged(PlayerInputManager.InputStyle _oldStyle, PlayerInputManager.InputStyle _newStyle)
		{
			base.inputStyleChanged(_oldStyle, _newStyle);
			this.IsDirty = true;
		}

		// Token: 0x06006AF0 RID: 27376 RVA: 0x002A1B1F File Offset: 0x0029FD1F
		[PublicizedFrom(EAccessModifier.Private)]
		public void actionBindingsChanged()
		{
			if (Time.frameCount < this.frameOpened + 2)
			{
				return;
			}
			this.IsDirty = true;
			this.parentControls.SetChanged();
		}

		// Token: 0x06006AF1 RID: 27377 RVA: 0x002A1B43 File Offset: 0x0029FD43
		public void ResetToDefault()
		{
			PlayerAction playerAction = this.action;
			if (playerAction == null)
			{
				return;
			}
			playerAction.ResetBindings();
		}

		// Token: 0x06006AF2 RID: 27378 RVA: 0x002A1B55 File Offset: 0x0029FD55
		[XuiBindEvent("OnPress", "button")]
		[PublicizedFrom(EAccessModifier.Private)]
		public void newBindingClick(XUiController _sender, int _mouseButton)
		{
			if (!this.HasAction || !this.actionData.allowRebind)
			{
				return;
			}
			XUiC_OptionsControlsNewBinding.GetNewBinding(this.xui, this.action, this.isControllerBinding);
		}

		// Token: 0x06006AF3 RID: 27379 RVA: 0x002A1B84 File Offset: 0x0029FD84
		[XuiBindEvent("OnPress", "unbind")]
		[PublicizedFrom(EAccessModifier.Private)]
		public void unbindButtonClick(XUiController _sender, int _mouseButton)
		{
			if (!this.HasAction || !this.actionData.allowRebind)
			{
				return;
			}
			this.action.UnbindBindingsOfType(this.isControllerBinding);
		}

		// Token: 0x040051CA RID: 20938
		[XuiBindParent(true)]
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_OptionsDialogBase parentControls;

		// Token: 0x040051CB RID: 20939
		[PublicizedFrom(EAccessModifier.Private)]
		public PlayerAction action;

		// Token: 0x040051CC RID: 20940
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isControllerBinding;

		// Token: 0x040051CD RID: 20941
		[PublicizedFrom(EAccessModifier.Private)]
		public int frameOpened;

		// Token: 0x040051CE RID: 20942
		[PublicizedFrom(EAccessModifier.Private)]
		public PlayerActionData.ActionUserData actionData;

		// Token: 0x040051CF RID: 20943
		[PublicizedFrom(EAccessModifier.Private)]
		public string bindingString;

		// Token: 0x040051D0 RID: 20944
		[XuiBindComponent("unbind", true)]
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_Button unbind;

		// Token: 0x040051D1 RID: 20945
		[XuiBindComponent("background", true)]
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly XUiC_Button button;
	}
}
