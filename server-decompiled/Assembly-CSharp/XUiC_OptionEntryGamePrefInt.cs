using System;
using UnityEngine.Scripting;

// Token: 0x02000DB6 RID: 3510
[Preserve]
public class XUiC_OptionEntryGamePrefInt : XUiC_OptionEntryGamePrefAbs
{
	// Token: 0x17000B83 RID: 2947
	// (get) Token: 0x06006A3F RID: 27199 RVA: 0x0029F878 File Offset: 0x0029DA78
	// (set) Token: 0x06006A40 RID: 27200 RVA: 0x0029F880 File Offset: 0x0029DA80
	public int SettingValue
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B84 RID: 2948
	// (get) Token: 0x06006A41 RID: 27201 RVA: 0x0029F889 File Offset: 0x0029DA89
	// (set) Token: 0x06006A42 RID: 27202 RVA: 0x0029F89F File Offset: 0x0029DA9F
	public int CurrentValue
	{
		get
		{
			XUiC_ComboBoxInt xuiC_ComboBoxInt = this.combo;
			return (int)((xuiC_ComboBoxInt != null) ? xuiC_ComboBoxInt.Value : 0L);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.combo.Value = (long)value;
		}
	}

	// Token: 0x17000B85 RID: 2949
	// (get) Token: 0x06006A43 RID: 27203 RVA: 0x0029F8AE File Offset: 0x0029DAAE
	// (set) Token: 0x06006A44 RID: 27204 RVA: 0x0029F8BC File Offset: 0x0029DABC
	public override object SelectedValue
	{
		get
		{
			return this.CurrentValue;
		}
		set
		{
			if (value is int)
			{
				int num = (int)value;
				this.CurrentValue = num;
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

	// Token: 0x17000B86 RID: 2950
	// (get) Token: 0x06006A45 RID: 27205 RVA: 0x0029F935 File Offset: 0x0029DB35
	public override bool IsChanged
	{
		get
		{
			return this.CurrentValue != this.SettingValue;
		}
	}

	// Token: 0x17000B87 RID: 2951
	// (get) Token: 0x06006A46 RID: 27206 RVA: 0x0029F948 File Offset: 0x0029DB48
	public override bool IsDefault
	{
		get
		{
			return this.gamePref == null || this.CurrentValue == this.getPrefDefault();
		}
	}

	// Token: 0x17000B88 RID: 2952
	// (get) Token: 0x06006A47 RID: 27207 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override GamePrefs.EnumType expectedPrefType
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return GamePrefs.EnumType.Int;
		}
	}

	// Token: 0x06006A48 RID: 27208 RVA: 0x0029F967 File Offset: 0x0029DB67
	[PublicizedFrom(EAccessModifier.Private)]
	public int getPrefDefault()
	{
		return (int)GamePrefs.GetDefault(this.gamePref.Value);
	}

	// Token: 0x06006A49 RID: 27209 RVA: 0x0029F97E File Offset: 0x0029DB7E
	[PublicizedFrom(EAccessModifier.Private)]
	public int getPrefValue()
	{
		return GamePrefs.GetInt(this.gamePref.Value);
	}

	// Token: 0x06006A4A RID: 27210 RVA: 0x0029F990 File Offset: 0x0029DB90
	[PublicizedFrom(EAccessModifier.Private)]
	public void setPrefValue(int _value)
	{
		GamePrefs.Set(this.gamePref.Value, _value);
	}

	// Token: 0x06006A4B RID: 27211 RVA: 0x0029F9A4 File Offset: 0x0029DBA4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void initCurrentValue()
	{
		if (this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = (this.SettingValue = this.getPrefValue());
		XUiC_OptionEntryAbs.DebugLog(string.Format("GOT CURRENT INT FOR {0}: {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A4C RID: 27212 RVA: 0x0029F9FC File Offset: 0x0029DBFC
	public override void DiscardCurrentChange()
	{
		if (this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = this.SettingValue;
		if (base.ApplyImmediately)
		{
			this.setPrefValue(this.CurrentValue);
		}
		XUiC_OptionEntryAbs.DebugLog(string.Format("DISCARDED INT FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A4D RID: 27213 RVA: 0x0029FA5C File Offset: 0x0029DC5C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void applySelectionInternal()
	{
		this.SettingValue = this.CurrentValue;
		this.setPrefValue(this.SettingValue);
		XUiC_OptionEntryAbs.DebugLog(string.Format("SAVED INT FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A4E RID: 27214 RVA: 0x0029FA9C File Offset: 0x0029DC9C
	public override void ResetToDefault()
	{
		if (!base.ApplyDefaults || this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = this.getPrefDefault();
		if (base.ApplyImmediately)
		{
			this.setPrefValue(this.CurrentValue);
		}
		XUiC_OptionEntryAbs.DebugLog(string.Format("RESET INT FOR {0} TO {1}", this.gamePref, this.CurrentValue));
		base.invokeValueChanged();
	}

	// Token: 0x06006A4F RID: 27215 RVA: 0x0029FB0A File Offset: 0x0029DD0A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void immediatelyApplyCurrentSelection()
	{
		this.setPrefValue(this.CurrentValue);
	}

	// Token: 0x0400519A RID: 20890
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxInt combo;
}
