using System;
using UnityEngine.Scripting;

// Token: 0x02000DB3 RID: 3507
[Preserve]
public class XUiC_OptionEntryGamePrefBool : XUiC_OptionEntryGamePrefAbs
{
	// Token: 0x17000B76 RID: 2934
	// (get) Token: 0x06006A14 RID: 27156 RVA: 0x0029F2A0 File Offset: 0x0029D4A0
	// (set) Token: 0x06006A15 RID: 27157 RVA: 0x0029F2A8 File Offset: 0x0029D4A8
	[XuiXmlAttribute("invert", false)]
	public bool Invert
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B77 RID: 2935
	// (get) Token: 0x06006A16 RID: 27158 RVA: 0x0029F2B1 File Offset: 0x0029D4B1
	// (set) Token: 0x06006A17 RID: 27159 RVA: 0x0029F2B9 File Offset: 0x0029D4B9
	public bool SettingValue
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B78 RID: 2936
	// (get) Token: 0x06006A18 RID: 27160 RVA: 0x0029F2C2 File Offset: 0x0029D4C2
	// (set) Token: 0x06006A19 RID: 27161 RVA: 0x0029F2D5 File Offset: 0x0029D4D5
	public bool CurrentValue
	{
		get
		{
			XUiC_ComboBoxBool xuiC_ComboBoxBool = this.combo;
			return xuiC_ComboBoxBool != null && xuiC_ComboBoxBool.Value;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.combo.Value = value;
		}
	}

	// Token: 0x17000B79 RID: 2937
	// (get) Token: 0x06006A1A RID: 27162 RVA: 0x0029F2E3 File Offset: 0x0029D4E3
	// (set) Token: 0x06006A1B RID: 27163 RVA: 0x0029F2F8 File Offset: 0x0029D4F8
	public override object SelectedValue
	{
		get
		{
			return this.CurrentValue ^ this.Invert;
		}
		set
		{
			if (value is bool)
			{
				bool flag = (bool)value;
				this.CurrentValue = flag ^ this.Invert;
				base.invokeValueChanged();
				return;
			}
			Log.Error(string.Concat(new string[]
			{
				"[XUi] ",
				base.GetType().Name,
				".SelectedValue: Given value is not a ",
				this.expectedPrefType.ToStringCached<GamePrefs.EnumType>(),
				". Hierarchy: ",
				base.GetXuiHierarchy()
			}));
		}
	}

	// Token: 0x17000B7A RID: 2938
	// (get) Token: 0x06006A1C RID: 27164 RVA: 0x0029F378 File Offset: 0x0029D578
	public override bool IsChanged
	{
		get
		{
			return this.CurrentValue != this.SettingValue && (this.DoSaveOverride == null || this.DoSaveOverride());
		}
	}

	// Token: 0x17000B7B RID: 2939
	// (get) Token: 0x06006A1D RID: 27165 RVA: 0x0029F39F File Offset: 0x0029D59F
	public override bool IsDefault
	{
		get
		{
			return this.gamePref == null || this.CurrentValue == this.getPrefDefault();
		}
	}

	// Token: 0x17000B7C RID: 2940
	// (get) Token: 0x06006A1E RID: 27166 RVA: 0x0004700E File Offset: 0x0004520E
	public override GamePrefs.EnumType expectedPrefType
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return GamePrefs.EnumType.Bool;
		}
	}

	// Token: 0x06006A1F RID: 27167 RVA: 0x0029F3BE File Offset: 0x0029D5BE
	[PublicizedFrom(EAccessModifier.Private)]
	public bool getPrefDefault()
	{
		return (bool)GamePrefs.GetDefault(this.gamePref.Value) ^ this.Invert;
	}

	// Token: 0x06006A20 RID: 27168 RVA: 0x0029F3DC File Offset: 0x0029D5DC
	[PublicizedFrom(EAccessModifier.Private)]
	public bool getPrefValue()
	{
		return GamePrefs.GetBool(this.gamePref.Value) ^ this.Invert;
	}

	// Token: 0x06006A21 RID: 27169 RVA: 0x0029F3F5 File Offset: 0x0029D5F5
	[PublicizedFrom(EAccessModifier.Private)]
	public void setPrefValue(bool _value)
	{
		GamePrefs.Set(this.gamePref.Value, _value ^ this.Invert);
	}

	// Token: 0x06006A22 RID: 27170 RVA: 0x0029F410 File Offset: 0x0029D610
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void initCurrentValue()
	{
		if (this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = (this.SettingValue = this.getPrefValue());
		XUiC_OptionEntryAbs.DebugLog(string.Format("GOT CURRENT BOOL FOR {0}: {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A23 RID: 27171 RVA: 0x0029F468 File Offset: 0x0029D668
	[PublicizedFrom(EAccessModifier.Private)]
	public bool applyValueOverride(bool _value)
	{
		bool flag;
		if (this.OverrideSettingValue != null && this.OverrideSettingValue(_value, out flag))
		{
			_value = flag;
		}
		return _value;
	}

	// Token: 0x06006A24 RID: 27172 RVA: 0x0029F494 File Offset: 0x0029D694
	public override void DiscardCurrentChange()
	{
		if (this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = this.applyValueOverride(this.SettingValue);
		if (base.ApplyImmediately)
		{
			this.setPrefValue(this.CurrentValue);
		}
		XUiC_OptionEntryAbs.DebugLog(string.Format("DISCARDED BOOL FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A25 RID: 27173 RVA: 0x0029F4FA File Offset: 0x0029D6FA
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void applySelectionInternal()
	{
		this.SettingValue = this.CurrentValue;
		this.setPrefValue(this.SettingValue);
		XUiC_OptionEntryAbs.DebugLog(string.Format("SAVED BOOL FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A26 RID: 27174 RVA: 0x0029F53C File Offset: 0x0029D73C
	public override void ResetToDefault()
	{
		if (!base.ApplyDefaults || this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = this.getPrefDefault() ^ this.Invert;
		if (base.ApplyImmediately)
		{
			this.setPrefValue(this.CurrentValue);
		}
		XUiC_OptionEntryAbs.DebugLog(string.Format("RESET BOOL FOR {0} TO {1}", this.gamePref, this.CurrentValue));
		base.invokeValueChanged();
	}

	// Token: 0x06006A27 RID: 27175 RVA: 0x0029F5B1 File Offset: 0x0029D7B1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void immediatelyApplyCurrentSelection()
	{
		this.setPrefValue(this.CurrentValue);
	}

	// Token: 0x04005194 RID: 20884
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxBool combo;

	// Token: 0x04005197 RID: 20887
	public XUiC_OptionEntryGamePrefBool.OverrideSettingValueDelegate OverrideSettingValue;

	// Token: 0x02000DB4 RID: 3508
	// (Invoke) Token: 0x06006A2A RID: 27178
	public delegate bool OverrideSettingValueDelegate(bool _settingValue, out bool _overrideValue);
}
