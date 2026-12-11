using System;
using UnityEngine.Scripting;

// Token: 0x02000DB0 RID: 3504
[Preserve]
public class XUiC_OptionEntryCustom : XUiC_OptionEntryAbs
{
	// Token: 0x17000B71 RID: 2929
	// (get) Token: 0x060069FE RID: 27134 RVA: 0x0029EF52 File Offset: 0x0029D152
	public override bool IsChanged
	{
		get
		{
			Func<bool> isChangedDelegate = this.IsChangedDelegate;
			return isChangedDelegate != null && isChangedDelegate();
		}
	}

	// Token: 0x17000B72 RID: 2930
	// (get) Token: 0x060069FF RID: 27135 RVA: 0x0029EF65 File Offset: 0x0029D165
	public override bool IsDefault
	{
		get
		{
			Func<bool> isDefaultDelegate = this.IsDefaultDelegate;
			return isDefaultDelegate == null || isDefaultDelegate();
		}
	}

	// Token: 0x06006A00 RID: 27136 RVA: 0x0029EF78 File Offset: 0x0029D178
	[XuiBindEvent("OnValueChangedGeneric", "comboGeneric")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnComboValueChanged(XUiController _sender)
	{
		this.SelectionChanged();
	}

	// Token: 0x06006A01 RID: 27137 RVA: 0x0029EF80 File Offset: 0x0029D180
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void initCurrentValue()
	{
		if (this.GetSettingValue == null)
		{
			Log.Error("[XUi] " + base.GetType().Name + ": Can not init current value, delegate not assigned. Hierarchy: " + base.GetXuiHierarchy());
			return;
		}
		this.GetSettingValue();
		XUiC_OptionEntryAbs.DebugLog("GOT CURRENT CUSTOMVALUE FOR ");
	}

	// Token: 0x06006A02 RID: 27138 RVA: 0x0029EFD0 File Offset: 0x0029D1D0
	public override void DiscardCurrentChange()
	{
		Action discardChanges = this.DiscardChanges;
		if (discardChanges != null)
		{
			discardChanges();
		}
		if (base.ApplyImmediately)
		{
			XUiC_OptionEntryCustom.ApplyChangesDelegate applyChanges = this.ApplyChanges;
			if (applyChanges != null)
			{
				applyChanges(true);
			}
		}
		XUiC_OptionEntryAbs.DebugLog("DISCARDED CUSTOMVALUE FOR ");
	}

	// Token: 0x06006A03 RID: 27139 RVA: 0x0029F008 File Offset: 0x0029D208
	public override void ApplySelection()
	{
		if (this.ApplyChanges == null)
		{
			Log.Error("[XUi] " + base.GetType().Name + ": Can not apply changes, delegate not assigned. Hierarchy: " + base.GetXuiHierarchy());
			return;
		}
		this.ApplyChanges(false);
		XUiC_OptionEntryAbs.DebugLog("SAVED CUSTOMVALUE FOR ");
		this.IsDirty = true;
	}

	// Token: 0x06006A04 RID: 27140 RVA: 0x0029F060 File Offset: 0x0029D260
	public override void ResetToDefault()
	{
		if (!base.ApplyDefaults)
		{
			return;
		}
		if (this.ResetDefaults == null)
		{
			Log.Error("[XUi] " + base.GetType().Name + ": Can not reset to defaults, delegate not assigned. Hierarchy: " + base.GetXuiHierarchy());
			return;
		}
		this.ResetDefaults();
		if (base.ApplyImmediately)
		{
			XUiC_OptionEntryCustom.ApplyChangesDelegate applyChanges = this.ApplyChanges;
			if (applyChanges != null)
			{
				applyChanges(true);
			}
		}
		XUiC_OptionEntryAbs.DebugLog("RESET CUSTOMVALUE FOR ");
		base.invokeValueChanged();
	}

	// Token: 0x06006A05 RID: 27141 RVA: 0x0029F0D9 File Offset: 0x0029D2D9
	public void SelectionChanged()
	{
		if (base.ApplyImmediately)
		{
			XUiC_OptionEntryCustom.ApplyChangesDelegate applyChanges = this.ApplyChanges;
			if (applyChanges != null)
			{
				applyChanges(true);
			}
		}
		base.invokeValueChanged();
	}

	// Token: 0x0400518C RID: 20876
	public Func<bool> IsChangedDelegate;

	// Token: 0x0400518D RID: 20877
	public Func<bool> IsDefaultDelegate;

	// Token: 0x0400518E RID: 20878
	public Action GetSettingValue;

	// Token: 0x0400518F RID: 20879
	public Action DiscardChanges;

	// Token: 0x04005190 RID: 20880
	public XUiC_OptionEntryCustom.ApplyChangesDelegate ApplyChanges;

	// Token: 0x04005191 RID: 20881
	public Action ResetDefaults;

	// Token: 0x02000DB1 RID: 3505
	// (Invoke) Token: 0x06006A08 RID: 27144
	public delegate void ApplyChangesDelegate(bool _isImmediateApply);
}
