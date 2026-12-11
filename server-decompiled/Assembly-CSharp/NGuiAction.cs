using System;
using InControl;

// Token: 0x020012B8 RID: 4792
public class NGuiAction
{
	// Token: 0x060097EA RID: 38890 RVA: 0x00395060 File Offset: 0x00393260
	public NGuiAction()
	{
	}

	// Token: 0x060097EB RID: 38891 RVA: 0x0039506F File Offset: 0x0039326F
	public NGuiAction(string _text, PlayerAction _hotkey)
		: this(_text, null, false)
	{
		this.hotkey = _hotkey;
	}

	// Token: 0x060097EC RID: 38892 RVA: 0x00395081 File Offset: 0x00393281
	public NGuiAction(string _text, string _icon, bool _isToggle)
		: this(_text, _icon, null, _isToggle, null)
	{
	}

	// Token: 0x060097ED RID: 38893 RVA: 0x0039508E File Offset: 0x0039328E
	public NGuiAction(string _text, string _icon, string _description, bool _isToggle, PlayerAction _hotkey)
	{
		this.text = _text;
		this.icon = _icon;
		this.description = _description;
		this.hotkey = _hotkey;
		this.bToggle = _isToggle;
		this.bEnabled = true;
	}

	// Token: 0x060097EE RID: 38894 RVA: 0x003950C9 File Offset: 0x003932C9
	public virtual void OnClick()
	{
		if (this.IsEnabled() && this.clickActionDelegate != null)
		{
			this.clickActionDelegate();
		}
		this.UpdateUI();
	}

	// Token: 0x060097EF RID: 38895 RVA: 0x003950EC File Offset: 0x003932EC
	public virtual void OnRelease()
	{
		if (this.IsEnabled() && this.releaseActionDelegate != null)
		{
			this.releaseActionDelegate();
		}
		this.UpdateUI();
	}

	// Token: 0x060097F0 RID: 38896 RVA: 0x0039510F File Offset: 0x0039330F
	public virtual void OnDoubleClick()
	{
		if (this.IsEnabled() && this.doubleClickActionDelegate != null)
		{
			this.doubleClickActionDelegate();
		}
		this.UpdateUI();
	}

	// Token: 0x060097F1 RID: 38897 RVA: 0x00395132 File Offset: 0x00393332
	public virtual void OnSelect(bool _bSelected)
	{
		if (this.IsEnabled())
		{
			if (this.IsToggle())
			{
				this.SetChecked(_bSelected);
			}
			if (this.selectActionDelegate != null)
			{
				this.selectActionDelegate(_bSelected);
			}
		}
		this.UpdateUI();
	}

	// Token: 0x060097F2 RID: 38898 RVA: 0x00395165 File Offset: 0x00393365
	public virtual bool IsActive()
	{
		return this.isVisibleDelegate == null || this.isVisibleDelegate();
	}

	// Token: 0x060097F3 RID: 38899 RVA: 0x0039517C File Offset: 0x0039337C
	public virtual string GetIcon()
	{
		return this.icon;
	}

	// Token: 0x060097F4 RID: 38900 RVA: 0x00395184 File Offset: 0x00393384
	public virtual string GetText()
	{
		return this.text;
	}

	// Token: 0x060097F5 RID: 38901 RVA: 0x0039518C File Offset: 0x0039338C
	public void SetText(string _text)
	{
		this.text = _text;
		this.UpdateUI();
	}

	// Token: 0x060097F6 RID: 38902 RVA: 0x0039519B File Offset: 0x0039339B
	public virtual string GetTooltip()
	{
		return this.tooltip;
	}

	// Token: 0x060097F7 RID: 38903 RVA: 0x003951A3 File Offset: 0x003933A3
	public NGuiAction SetTooltip(string _tooltip)
	{
		this.tooltip = (string.IsNullOrEmpty(_tooltip) ? null : Localization.Get(_tooltip, false, null));
		return this;
	}

	// Token: 0x060097F8 RID: 38904 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual int GetColumnCount()
	{
		return 0;
	}

	// Token: 0x060097F9 RID: 38905 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual string GetColumnIcon(int _col)
	{
		return null;
	}

	// Token: 0x060097FA RID: 38906 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual string GetColumnText(int _col)
	{
		return null;
	}

	// Token: 0x060097FB RID: 38907 RVA: 0x003951BF File Offset: 0x003933BF
	public virtual string GetDescription()
	{
		return this.description;
	}

	// Token: 0x060097FC RID: 38908 RVA: 0x003951C7 File Offset: 0x003933C7
	public virtual NGuiAction SetDescription(string _desc)
	{
		this.description = _desc;
		return this;
	}

	// Token: 0x060097FD RID: 38909 RVA: 0x003951D1 File Offset: 0x003933D1
	public virtual PlayerAction GetHotkey()
	{
		return this.hotkey;
	}

	// Token: 0x060097FE RID: 38910 RVA: 0x003951D9 File Offset: 0x003933D9
	public virtual NGuiAction SetEnabled(bool _bEnabled)
	{
		this.bEnabled = _bEnabled;
		this.UpdateUI();
		return this;
	}

	// Token: 0x060097FF RID: 38911 RVA: 0x003951E9 File Offset: 0x003933E9
	public virtual bool IsEnabled()
	{
		if (this.isEnabledDelegate != null)
		{
			return this.isEnabledDelegate();
		}
		return this.bEnabled;
	}

	// Token: 0x06009800 RID: 38912 RVA: 0x00395205 File Offset: 0x00393405
	public virtual bool IsToggle()
	{
		return this.bToggle;
	}

	// Token: 0x06009801 RID: 38913 RVA: 0x0039520D File Offset: 0x0039340D
	public virtual void SetChecked(bool _bChecked)
	{
		this.bChecked = _bChecked;
		this.UpdateUI();
	}

	// Token: 0x06009802 RID: 38914 RVA: 0x0039521C File Offset: 0x0039341C
	public virtual bool IsChecked()
	{
		if (this.isCheckedDelegate != null)
		{
			return this.isCheckedDelegate();
		}
		return this.bChecked;
	}

	// Token: 0x06009803 RID: 38915 RVA: 0x00395238 File Offset: 0x00393438
	public virtual NGuiAction SetIsCheckedDelegate(NGuiAction.IsCheckedDelegate _checkedDelegate)
	{
		this.isCheckedDelegate = _checkedDelegate;
		return this;
	}

	// Token: 0x06009804 RID: 38916 RVA: 0x00395242 File Offset: 0x00393442
	public virtual NGuiAction SetIsVisibleDelegate(NGuiAction.IsVisibleDelegate _isVisibleDelegate)
	{
		this.isVisibleDelegate = _isVisibleDelegate;
		return this;
	}

	// Token: 0x06009805 RID: 38917 RVA: 0x0039524C File Offset: 0x0039344C
	public virtual NGuiAction SetIsEnabledDelegate(NGuiAction.IsEnabledDelegate _isEnabledDelegate)
	{
		this.isEnabledDelegate = _isEnabledDelegate;
		return this;
	}

	// Token: 0x06009806 RID: 38918 RVA: 0x00395256 File Offset: 0x00393456
	public virtual NGuiAction SetClickActionDelegate(NGuiAction.OnClickActionDelegate _actionDelegate)
	{
		this.clickActionDelegate = _actionDelegate;
		return this;
	}

	// Token: 0x06009807 RID: 38919 RVA: 0x00395260 File Offset: 0x00393460
	public virtual NGuiAction SetReleaseActionDelegate(NGuiAction.OnReleaseActionDelegate _actionDelegate)
	{
		this.releaseActionDelegate = _actionDelegate;
		return this;
	}

	// Token: 0x06009808 RID: 38920 RVA: 0x0039526A File Offset: 0x0039346A
	public virtual NGuiAction SetDoubleClickActionDelegate(NGuiAction.OnDoubleClickActionDelegate _actionDelegate)
	{
		this.doubleClickActionDelegate = _actionDelegate;
		return this;
	}

	// Token: 0x06009809 RID: 38921 RVA: 0x00395274 File Offset: 0x00393474
	public virtual NGuiAction SetSelectActionDelegate(NGuiAction.OnSelectActionDelegate _selectActionDelegate)
	{
		this.selectActionDelegate = _selectActionDelegate;
		return this;
	}

	// Token: 0x0600980A RID: 38922 RVA: 0x000027FC File Offset: 0x000009FC
	public void UpdateUI()
	{
	}

	// Token: 0x0600980B RID: 38923 RVA: 0x0039527E File Offset: 0x0039347E
	public override string ToString()
	{
		if (this.text == null)
		{
			return string.Empty;
		}
		return this.text;
	}

	// Token: 0x040071C2 RID: 29122
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerAction hotkey;

	// Token: 0x040071C3 RID: 29123
	public static NGuiAction Separator = new NGuiAction("Sep", null);

	// Token: 0x040071C4 RID: 29124
	[PublicizedFrom(EAccessModifier.Private)]
	public string text;

	// Token: 0x040071C5 RID: 29125
	[PublicizedFrom(EAccessModifier.Private)]
	public string icon;

	// Token: 0x040071C6 RID: 29126
	[PublicizedFrom(EAccessModifier.Private)]
	public string description;

	// Token: 0x040071C7 RID: 29127
	[PublicizedFrom(EAccessModifier.Private)]
	public string tooltip;

	// Token: 0x040071C8 RID: 29128
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.OnClickActionDelegate clickActionDelegate;

	// Token: 0x040071C9 RID: 29129
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.OnReleaseActionDelegate releaseActionDelegate;

	// Token: 0x040071CA RID: 29130
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.OnDoubleClickActionDelegate doubleClickActionDelegate;

	// Token: 0x040071CB RID: 29131
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.OnSelectActionDelegate selectActionDelegate;

	// Token: 0x040071CC RID: 29132
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.IsVisibleDelegate isVisibleDelegate;

	// Token: 0x040071CD RID: 29133
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.IsCheckedDelegate isCheckedDelegate;

	// Token: 0x040071CE RID: 29134
	[PublicizedFrom(EAccessModifier.Private)]
	public NGuiAction.IsEnabledDelegate isEnabledDelegate;

	// Token: 0x040071CF RID: 29135
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bEnabled;

	// Token: 0x040071D0 RID: 29136
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bToggle;

	// Token: 0x040071D1 RID: 29137
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bChecked;

	// Token: 0x040071D2 RID: 29138
	public NGuiAction.EnumKeyMode KeyMode = NGuiAction.EnumKeyMode.FireOnPress;

	// Token: 0x020012B9 RID: 4793
	[Flags]
	public enum EnumKeyMode
	{
		// Token: 0x040071D4 RID: 29140
		None = 0,
		// Token: 0x040071D5 RID: 29141
		FireOnPress = 1,
		// Token: 0x040071D6 RID: 29142
		FireOnRelease = 2,
		// Token: 0x040071D7 RID: 29143
		FireOnRepeat = 4
	}

	// Token: 0x020012BA RID: 4794
	// (Invoke) Token: 0x0600980E RID: 38926
	public delegate void OnClickActionDelegate();

	// Token: 0x020012BB RID: 4795
	// (Invoke) Token: 0x06009812 RID: 38930
	public delegate void OnReleaseActionDelegate();

	// Token: 0x020012BC RID: 4796
	// (Invoke) Token: 0x06009816 RID: 38934
	public delegate void OnDoubleClickActionDelegate();

	// Token: 0x020012BD RID: 4797
	// (Invoke) Token: 0x0600981A RID: 38938
	public delegate void OnSelectActionDelegate(bool _bSelected);

	// Token: 0x020012BE RID: 4798
	// (Invoke) Token: 0x0600981E RID: 38942
	public delegate bool IsEnabledDelegate();

	// Token: 0x020012BF RID: 4799
	// (Invoke) Token: 0x06009822 RID: 38946
	public delegate bool IsVisibleDelegate();

	// Token: 0x020012C0 RID: 4800
	// (Invoke) Token: 0x06009826 RID: 38950
	public delegate bool IsCheckedDelegate();
}
