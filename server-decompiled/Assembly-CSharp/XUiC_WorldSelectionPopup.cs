using System;
using UnityEngine.Scripting;

// Token: 0x02000E84 RID: 3716
[Preserve]
public class XUiC_WorldSelectionPopup : XUiController
{
	// Token: 0x17000D10 RID: 3344
	// (get) Token: 0x060071E6 RID: 29158 RVA: 0x002BF20C File Offset: 0x002BD40C
	// (set) Token: 0x060071E7 RID: 29159 RVA: 0x002BF214 File Offset: 0x002BD414
	[XuiXmlBinding("msgTitle")]
	public string MsgTitle
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = string.Empty;

	// Token: 0x060071E8 RID: 29160 RVA: 0x002BF21D File Offset: 0x002BD41D
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnCancelButtonPressed(XUiController _sender, int _mouseButton)
	{
		this.cancel();
	}

	// Token: 0x060071E9 RID: 29161 RVA: 0x002BF225 File Offset: 0x002BD425
	[XuiBindEvent("OnPress", "btnConfirm")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnConfirmButtonPressed(XUiController _sender, int _mouseButton)
	{
		this.confirm();
	}

	// Token: 0x17000D11 RID: 3345
	// (get) Token: 0x060071EA RID: 29162 RVA: 0x002BF22D File Offset: 0x002BD42D
	[XuiXmlBinding("isWorldSelected")]
	public bool IsWorldSelected
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_WorldSelectionList xuiC_WorldSelectionList = this.worldList;
			return xuiC_WorldSelectionList != null && xuiC_WorldSelectionList.HasSelection;
		}
	}

	// Token: 0x060071EB RID: 29163 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[XuiBindEvent("SelectionChanged", "worldList")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void WorldList_SelectionChanged(XUiC_List<XUiC_WorldSelectionList.Entry> _list, XUiC_WorldSelectionList.Entry _previousEntry, XUiC_WorldSelectionList.Entry _newEntry)
	{
		this.IsDirty = true;
	}

	// Token: 0x060071EC RID: 29164 RVA: 0x002BF240 File Offset: 0x002BD440
	public override void Init()
	{
		base.Init();
		XUiC_WorldSelectionPopup.id = this.windowGroup.Id;
	}

	// Token: 0x060071ED RID: 29165 RVA: 0x002BF258 File Offset: 0x002BD458
	[PublicizedFrom(EAccessModifier.Private)]
	public void open(string _titleCaptionKey, string _worldName, Action _onCancel, Action<PathAbstractions.AbstractedLocation> _onConfirm)
	{
		this.MsgTitle = _titleCaptionKey;
		this.onCancel = _onCancel;
		this.onConfirm = _onConfirm;
		this.worldList.SetFilter(_worldName);
		if (this.worldList.EntryCount == 1)
		{
			if (_onConfirm != null)
			{
				_onConfirm(this.worldList.GetEntry(0).Location);
			}
			return;
		}
		this.xui.playerUI.windowManager.Open(this.windowGroup, false);
	}

	// Token: 0x060071EE RID: 29166 RVA: 0x002BF2CE File Offset: 0x002BD4CE
	public static void Open(XUi _xui, string _titleCaptionKey, string _worldName, Action _onCancel, Action<PathAbstractions.AbstractedLocation> _onConfirm)
	{
		((XUiC_WorldSelectionPopup)_xui.FindWindowGroupByName(XUiC_WorldSelectionPopup.id)).open(_titleCaptionKey, _worldName, _onCancel, _onConfirm);
	}

	// Token: 0x060071EF RID: 29167 RVA: 0x002BF2EC File Offset: 0x002BD4EC
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent ?? this.children[0].ViewComponent, false))
		{
			if (this.xui.playerUI.playerInput.GUIActions.Cancel.WasReleased)
			{
				this.cancel();
				return;
			}
			if (this.xui.playerUI.playerInput.GUIActions.Apply.WasPressed)
			{
				this.confirm();
				return;
			}
		}
		if (this.IsDirty)
		{
			base.RefreshBindings();
		}
	}

	// Token: 0x060071F0 RID: 29168 RVA: 0x002BF381 File Offset: 0x002BD581
	[PublicizedFrom(EAccessModifier.Private)]
	public void cancel()
	{
		Action action = this.onCancel;
		if (action != null)
		{
			action();
		}
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x060071F1 RID: 29169 RVA: 0x002BF3B0 File Offset: 0x002BD5B0
	[PublicizedFrom(EAccessModifier.Private)]
	public void confirm()
	{
		if (!this.worldList.HasSelection)
		{
			return;
		}
		Action<PathAbstractions.AbstractedLocation> action = this.onConfirm;
		if (action != null)
		{
			action(this.worldList.SelectedEntryData.Location);
		}
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x060071F2 RID: 29170 RVA: 0x002BF408 File Offset: 0x002BD608
	public override void OnClose()
	{
		base.OnClose();
		this.onCancel = null;
		this.onConfirm = null;
	}

	// Token: 0x04005610 RID: 22032
	[PublicizedFrom(EAccessModifier.Private)]
	public static string id;

	// Token: 0x04005612 RID: 22034
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x04005613 RID: 22035
	[PublicizedFrom(EAccessModifier.Private)]
	public Action onCancel;

	// Token: 0x04005614 RID: 22036
	[XuiBindComponent("btnConfirm", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnConfirm;

	// Token: 0x04005615 RID: 22037
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<PathAbstractions.AbstractedLocation> onConfirm;

	// Token: 0x04005616 RID: 22038
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_WorldSelectionList worldList;
}
