using System;
using UnityEngine.Scripting;

// Token: 0x020010A9 RID: 4265
[Preserve]
public class XUiC_TipWindow : XUiController
{
	// Token: 0x17000FE9 RID: 4073
	// (get) Token: 0x06008722 RID: 34594 RVA: 0x0033AA4C File Offset: 0x00338C4C
	// (set) Token: 0x06008723 RID: 34595 RVA: 0x0033AA54 File Offset: 0x00338C54
	public string TipText
	{
		get
		{
			return this.tipText;
		}
		set
		{
			this.tipText = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000FEA RID: 4074
	// (get) Token: 0x06008724 RID: 34596 RVA: 0x0033AA64 File Offset: 0x00338C64
	// (set) Token: 0x06008725 RID: 34597 RVA: 0x0033AA6C File Offset: 0x00338C6C
	public string TipTitle
	{
		get
		{
			return this.tipTitle;
		}
		set
		{
			this.tipTitle = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000FEB RID: 4075
	// (get) Token: 0x06008726 RID: 34598 RVA: 0x0033AA7C File Offset: 0x00338C7C
	// (set) Token: 0x06008727 RID: 34599 RVA: 0x0033AA84 File Offset: 0x00338C84
	public ToolTipEvent CloseEvent { get; set; }

	// Token: 0x06008728 RID: 34600 RVA: 0x0033AA8D File Offset: 0x00338C8D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "tiptext")
		{
			value = this.TipText;
			return true;
		}
		if (!(bindingName == "tiptitle"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = this.TipTitle;
		return true;
	}

	// Token: 0x06008729 RID: 34601 RVA: 0x0033AAC7 File Offset: 0x00338CC7
	public override void Init()
	{
		base.Init();
		((XUiV_Button)base.GetChildById("clickable").ViewComponent).Controller.OnPress += this.closeButton_OnPress;
	}

	// Token: 0x0600872A RID: 34602 RVA: 0x002AD889 File Offset: 0x002ABA89
	[PublicizedFrom(EAccessModifier.Private)]
	public void closeButton_OnPress(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
	}

	// Token: 0x0600872B RID: 34603 RVA: 0x0008AD05 File Offset: 0x00088F05
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x0600872C RID: 34604 RVA: 0x0033AAFC File Offset: 0x00338CFC
	public static void ShowTip(string _tip, string _title, EntityPlayerLocal _localPlayer, ToolTipEvent _closeEvent)
	{
		LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(_localPlayer);
		if (uiforPlayer != null && uiforPlayer.xui != null && uiforPlayer.windowManager.IsHUDEnabled())
		{
			XUiC_TipWindow childByType = uiforPlayer.xui.FindWindowGroupByName("tipWindow").GetChildByType<XUiC_TipWindow>();
			childByType.TipText = Localization.Get(_tip, false, null);
			childByType.TipTitle = Localization.Get(_title, false, null);
			childByType.CloseEvent = _closeEvent;
			uiforPlayer.windowManager.Open("tipWindow", true);
			uiforPlayer.windowManager.Close("windowpaging");
			uiforPlayer.windowManager.Close("toolbelt");
		}
	}

	// Token: 0x0600872D RID: 34605 RVA: 0x0033AB9F File Offset: 0x00338D9F
	public override void OnClose()
	{
		base.OnClose();
		if (this.CloseEvent != null)
		{
			this.CloseEvent.HandleEvent();
			this.CloseEvent = null;
		}
	}

	// Token: 0x04006473 RID: 25715
	[PublicizedFrom(EAccessModifier.Private)]
	public string tipText = "";

	// Token: 0x04006474 RID: 25716
	[PublicizedFrom(EAccessModifier.Private)]
	public string tipTitle = "";

	// Token: 0x04006475 RID: 25717
	[PublicizedFrom(EAccessModifier.Private)]
	public string nextTip = "";
}
