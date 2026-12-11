using System;
using System.Collections;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000E35 RID: 3637
[Preserve]
public abstract class XUiC_NewContinueBase : XUiC_PlayGameDialogBase
{
	// Token: 0x17000C76 RID: 3190
	// (get) Token: 0x06006EF2 RID: 28402 RVA: 0x002B3C35 File Offset: 0x002B1E35
	// (set) Token: 0x06006EF3 RID: 28403 RVA: 0x002B3C3D File Offset: 0x002B1E3D
	[XuiXmlBinding("startable")]
	public bool ValidStartableState
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.validStartableState;
		}
		[PublicizedFrom(EAccessModifier.Protected)]
		set
		{
			if (value == this.validStartableState)
			{
				return;
			}
			this.validStartableState = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000C77 RID: 3191
	// (get) Token: 0x06006EF4 RID: 28404 RVA: 0x0029BC4A File Offset: 0x00299E4A
	[XuiXmlBinding("isroamingoptional")]
	public bool IsRoamingOptional
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return PlatformManager.MultiPlatform.UserDataRoaming.IsRoamingOptional;
		}
	}

	// Token: 0x17000C78 RID: 3192
	// (get) Token: 0x06006EF5 RID: 28405 RVA: 0x002B3C57 File Offset: 0x002B1E57
	// (set) Token: 0x06006EF6 RID: 28406 RVA: 0x002B3C5F File Offset: 0x002B1E5F
	[XuiXmlBinding("showbar")]
	public bool DataManagementBarEnabled
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.dataManagementBarEnabled;
		}
		[PublicizedFrom(EAccessModifier.Protected)]
		set
		{
			if (value == this.dataManagementBarEnabled)
			{
				return;
			}
			this.dataManagementBarEnabled = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000C79 RID: 3193
	// (get) Token: 0x06006EF7 RID: 28407
	public abstract bool PlayIntroMovie
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x17000C7A RID: 3194
	// (get) Token: 0x06006EF8 RID: 28408
	public abstract bool AllowChangingCreativeMode
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x06006EF9 RID: 28409 RVA: 0x002B3C7C File Offset: 0x002B1E7C
	public override void Init()
	{
		base.Init();
		((XUiC_Button)base.GetChildById("btnDataManagement")).OnPress += this.BtnDataManagement_OnPressed;
		this.DataManagementBarEnabled = this.DataManagementBar != null && SaveInfoProvider.DataLimitEnabled;
		this.IsDirty = true;
	}

	// Token: 0x06006EFA RID: 28410 RVA: 0x002B3CCD File Offset: 0x002B1ECD
	public override void OnOpen()
	{
		this.windowGroup.openWindowOnEsc = XUiC_MainMenu.ID;
		this.Settings.ApplyCreativeModeChangeAllowed(this.AllowChangingCreativeMode);
		base.OnOpen();
	}

	// Token: 0x06006EFB RID: 28411 RVA: 0x002B3CF6 File Offset: 0x002B1EF6
	public override void OnClose()
	{
		base.OnClose();
		XUiC_MultiplayerPrivilegeNotification.Close();
	}

	// Token: 0x06006EFC RID: 28412 RVA: 0x002B3D03 File Offset: 0x002B1F03
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.IsDirty = false;
			base.RefreshBindings();
		}
	}

	// Token: 0x06006EFD RID: 28413 RVA: 0x002B3D21 File Offset: 0x002B1F21
	[XuiBindEvent("SettingsChanged", "Settings")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSettingsChanged()
	{
		this.validateStartable();
	}

	// Token: 0x06006EFE RID: 28414 RVA: 0x002B3D29 File Offset: 0x002B1F29
	[XuiBindEvent("OpenSandboxSettingsRequested", "Settings")]
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnOpenSandboxSettingsRequested()
	{
		XUiC_SandboxOptions.Open(this.xui, delegate
		{
			this.Settings.UpdateSandboxPresetGroups();
		});
	}

	// Token: 0x06006EFF RID: 28415 RVA: 0x002B3D42 File Offset: 0x002B1F42
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDataManagement_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_DataManagement.OpenDataManagementWindow(this, new Action(this.OnDataManagementWindowClosed));
	}

	// Token: 0x06006F00 RID: 28416
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void OnDataManagementWindowClosed();

	// Token: 0x06006F01 RID: 28417 RVA: 0x002B3D58 File Offset: 0x002B1F58
	[PublicizedFrom(EAccessModifier.Protected)]
	public void updateBarUsageAndAllowanceValues()
	{
		if (!this.DataManagementBarEnabled)
		{
			return;
		}
		SaveInfoProvider instance = SaveInfoProvider.Instance;
		this.DataManagementBar.SetUsedBytes(instance.TotalUsedBytes);
		this.DataManagementBar.SetAllowanceBytes(instance.TotalAllowanceBytes);
	}

	// Token: 0x06006F02 RID: 28418 RVA: 0x002B3D98 File Offset: 0x002B1F98
	[XuiBindEvent("OnPress", "BtnStart")]
	[PublicizedFrom(EAccessModifier.Protected)]
	public void BtnStart_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.BtnStart.ViewComponent.Enabled)
		{
			return;
		}
		GameManager.Instance.showOpenerMovieOnLoad = this.PlayIntroMovie;
		if (GamePrefs.GetBool(EnumGamePrefs.ServerEnabled))
		{
			EUserPerms perms = EUserPerms.HostMultiplayer;
			if (GamePrefs.GetBool(EnumGamePrefs.ServerAllowCrossplay))
			{
				perms |= EUserPerms.Crossplay;
			}
			XUiC_MultiplayerPrivilegeNotification.ResolvePrivilegesWithDialog(perms, delegate(bool _result)
			{
				bool flag = PermissionsManager.CanHostMultiplayer();
				GamePrefs.Set(EnumGamePrefs.ServerEnabled, flag);
				this.Settings.UpdateServerEnabledState();
				bool flag2 = perms.HasCrossplay() && PermissionsManager.IsCrossplayAllowed();
				GamePrefs.Set(EnumGamePrefs.ServerAllowCrossplay, flag2);
				this.Settings.UpdateCrossplayEnabledState();
				if (!_result)
				{
					return;
				}
				ThreadManager.StartCoroutine(this.startGameCo());
			}, -1f, false, null);
			return;
		}
		ThreadManager.StartCoroutine(this.startGameCo());
	}

	// Token: 0x06006F03 RID: 28419
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract IEnumerator startGameCo();

	// Token: 0x06006F04 RID: 28420
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void validateStartable();

	// Token: 0x06006F05 RID: 28421 RVA: 0x002A7D5C File Offset: 0x002A5F5C
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_NewContinueBase()
	{
	}

	// Token: 0x04005486 RID: 21638
	public static bool LastStartedNewGame;

	// Token: 0x04005487 RID: 21639
	[XuiBindComponent("btnStart", true)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiC_Button BtnStart;

	// Token: 0x04005488 RID: 21640
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiC_NewContinueGameSettings Settings;

	// Token: 0x04005489 RID: 21641
	[PublicizedFrom(EAccessModifier.Private)]
	public bool validStartableState;

	// Token: 0x0400548A RID: 21642
	[XuiBindComponent("data_bar_controller", true)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiC_DataManagementBar DataManagementBar;

	// Token: 0x0400548B RID: 21643
	[PublicizedFrom(EAccessModifier.Private)]
	public bool dataManagementBarEnabled;
}
