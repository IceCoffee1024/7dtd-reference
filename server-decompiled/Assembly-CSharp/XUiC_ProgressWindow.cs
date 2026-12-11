using System;
using UnityEngine.Scripting;

// Token: 0x02000D6B RID: 3435
[Preserve]
public class XUiC_ProgressWindow : XUiController
{
	// Token: 0x17000B25 RID: 2853
	// (set) Token: 0x0600680A RID: 26634 RVA: 0x00294CC4 File Offset: 0x00292EC4
	public string ProgressText
	{
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.lblProgress.Text = value;
		}
	}

	// Token: 0x17000B26 RID: 2854
	// (get) Token: 0x0600680B RID: 26635 RVA: 0x00294CD2 File Offset: 0x00292ED2
	// (set) Token: 0x0600680C RID: 26636 RVA: 0x00294CDA File Offset: 0x00292EDA
	[XuiXmlBinding("use_shadow")]
	public bool UseShadow
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.useShadow;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.useShadow == value)
			{
				return;
			}
			this.IsDirty = true;
			this.useShadow = value;
		}
	}

	// Token: 0x0600680D RID: 26637 RVA: 0x00294CF4 File Offset: 0x00292EF4
	public override void Init()
	{
		base.Init();
		XUiC_ProgressWindow.ID = base.WindowGroup.Id;
	}

	// Token: 0x0600680E RID: 26638 RVA: 0x00294D0C File Offset: 0x00292F0C
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.escapeDelegate != null && this.xui.playerUI.playerInput != null && (this.xui.playerUI.playerInput.Menu.WasPressed || this.xui.playerUI.playerInput.PermanentActions.Cancel.WasPressed))
		{
			this.escapeDelegate();
		}
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x0600680F RID: 26639 RVA: 0x00294D98 File Offset: 0x00292F98
	public override void OnOpen()
	{
		base.OnOpen();
		((XUiV_Window)base.ViewComponent).ForceVisible(1f);
		this.xui.playerUI.CursorController.SetNavigationTarget(null);
		this.xui.playerUI.CursorController.Locked = true;
	}

	// Token: 0x06006810 RID: 26640 RVA: 0x00294DEC File Offset: 0x00292FEC
	public override void OnClose()
	{
		base.OnClose();
		this.escapeDelegate = null;
		this.xui.playerUI.CursorController.Locked = false;
	}

	// Token: 0x06006811 RID: 26641 RVA: 0x00294E14 File Offset: 0x00293014
	public static bool IsWindowOpen()
	{
		XUiC_ProgressWindow childByType = LocalPlayerUI.primaryUI.xui.FindWindowGroupByName(XUiC_ProgressWindow.ID).GetChildByType<XUiC_ProgressWindow>();
		return childByType != null && childByType.IsOpen;
	}

	// Token: 0x06006812 RID: 26642 RVA: 0x00294E48 File Offset: 0x00293048
	public static void Open(LocalPlayerUI _playerUi, string _text, Action _escDelegate = null, bool _modal = true, bool _notEscClosable = true, bool _useShadow = false)
	{
		if (_playerUi != null && _playerUi.xui != null)
		{
			XUiC_ProgressWindow childByType = _playerUi.xui.FindWindowGroupByName(XUiC_ProgressWindow.ID).GetChildByType<XUiC_ProgressWindow>();
			childByType.ProgressText = _text;
			_playerUi.windowManager.Open(XUiC_ProgressWindow.ID, _modal, _notEscClosable);
			childByType.escapeDelegate = _escDelegate;
			childByType.UseShadow = _useShadow;
		}
	}

	// Token: 0x06006813 RID: 26643 RVA: 0x00294EA9 File Offset: 0x002930A9
	public static void Close(LocalPlayerUI _playerUi)
	{
		if (_playerUi != null && _playerUi.xui != null)
		{
			_playerUi.windowManager.Close(XUiC_ProgressWindow.ID);
		}
	}

	// Token: 0x06006814 RID: 26644 RVA: 0x00294ED4 File Offset: 0x002930D4
	public static void SetText(LocalPlayerUI _playerUi, string _text, bool _clearEscDelegate = true)
	{
		if (_playerUi != null && _playerUi.xui != null)
		{
			XUiC_ProgressWindow childByType = _playerUi.xui.FindWindowGroupByName(XUiC_ProgressWindow.ID).GetChildByType<XUiC_ProgressWindow>();
			childByType.ProgressText = _text;
			if (_clearEscDelegate)
			{
				childByType.escapeDelegate = null;
			}
		}
	}

	// Token: 0x06006815 RID: 26645 RVA: 0x00294F1F File Offset: 0x0029311F
	public static void SetEscDelegate(LocalPlayerUI _playerUi, Action _escapeDelegate)
	{
		_playerUi.xui.FindWindowGroupByName(XUiC_ProgressWindow.ID).GetChildByType<XUiC_ProgressWindow>().escapeDelegate = _escapeDelegate;
	}

	// Token: 0x04005047 RID: 20551
	public static string ID = "";

	// Token: 0x04005048 RID: 20552
	[PublicizedFrom(EAccessModifier.Private)]
	public bool useShadow;

	// Token: 0x04005049 RID: 20553
	[PublicizedFrom(EAccessModifier.Private)]
	public Action escapeDelegate;

	// Token: 0x0400504A RID: 20554
	[XuiBindComponent("lblProgress", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label lblProgress;
}
