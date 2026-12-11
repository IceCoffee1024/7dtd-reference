using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000DB7 RID: 3511
[Preserve]
public class XUiC_OptionEntryGamePrefIntIndex : XUiC_OptionEntryGamePrefAbs
{
	// Token: 0x17000B89 RID: 2953
	// (get) Token: 0x06006A51 RID: 27217 RVA: 0x0029FB18 File Offset: 0x0029DD18
	// (set) Token: 0x06006A52 RID: 27218 RVA: 0x0029FB20 File Offset: 0x0029DD20
	[XuiXmlAttribute("allow_custom", false)]
	public bool AllowCustomValue
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B8A RID: 2954
	// (get) Token: 0x06006A53 RID: 27219 RVA: 0x0029FB29 File Offset: 0x0029DD29
	// (set) Token: 0x06006A54 RID: 27220 RVA: 0x0029FB31 File Offset: 0x0029DD31
	public int SettingValue
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B8B RID: 2955
	// (get) Token: 0x06006A55 RID: 27221 RVA: 0x0029FB3A File Offset: 0x0029DD3A
	// (set) Token: 0x06006A56 RID: 27222 RVA: 0x0029FB50 File Offset: 0x0029DD50
	public int CurrentValue
	{
		get
		{
			XUiC_ComboBoxBase comboGeneric = this.comboGeneric;
			return (int)((comboGeneric != null) ? comboGeneric.ValueGeneric : 0L);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.comboGeneric.ValueGeneric = (long)Mathf.Clamp(value, (int)this.comboGeneric.ValueMinGeneric, (int)this.comboGeneric.ValueMaxGeneric);
		}
	}

	// Token: 0x17000B8C RID: 2956
	// (get) Token: 0x06006A57 RID: 27223 RVA: 0x0029FB7C File Offset: 0x0029DD7C
	// (set) Token: 0x06006A58 RID: 27224 RVA: 0x0029FBAC File Offset: 0x0029DDAC
	public override object SelectedValue
	{
		get
		{
			int num = this.CurrentValue;
			if (this.MapListIndexToGamePref != null)
			{
				num = this.MapListIndexToGamePref(num);
			}
			return num;
		}
		set
		{
			if (value is int)
			{
				int num = (int)value;
				if (this.MapGamePrefToListIndex != null)
				{
					num = this.MapGamePrefToListIndex(num);
				}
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

	// Token: 0x17000B8D RID: 2957
	// (get) Token: 0x06006A59 RID: 27225 RVA: 0x0029FC3A File Offset: 0x0029DE3A
	public override bool IsChanged
	{
		get
		{
			return this.CurrentValue != this.SettingValue;
		}
	}

	// Token: 0x17000B8E RID: 2958
	// (get) Token: 0x06006A5A RID: 27226 RVA: 0x0029FC4D File Offset: 0x0029DE4D
	public override bool IsDefault
	{
		get
		{
			return this.gamePref == null || this.CurrentValue == this.getPrefDefault();
		}
	}

	// Token: 0x17000B8F RID: 2959
	// (get) Token: 0x06006A5B RID: 27227 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override GamePrefs.EnumType expectedPrefType
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return GamePrefs.EnumType.Int;
		}
	}

	// Token: 0x06006A5C RID: 27228 RVA: 0x0029FC6C File Offset: 0x0029DE6C
	public override void Init()
	{
		base.Init();
		if (this.AllowCustomValue)
		{
			XUiC_ComboBoxList<string> xuiC_ComboBoxList = this.comboGeneric as XUiC_ComboBoxList<string>;
			if (xuiC_ComboBoxList != null)
			{
				this.origEntriesLength = (int)(this.comboGeneric.ValueMaxGeneric + 1L);
				this.comboGeneric.ValueMaxGeneric = (long)(this.origEntriesLength - 1);
				xuiC_ComboBoxList.Elements.Add("Custom");
			}
		}
	}

	// Token: 0x06006A5D RID: 27229 RVA: 0x0029FCD0 File Offset: 0x0029DED0
	[PublicizedFrom(EAccessModifier.Private)]
	public int getPrefDefault()
	{
		int num = (int)GamePrefs.GetDefault(this.gamePref.Value);
		if (this.MapGamePrefToListIndex != null)
		{
			num = this.MapGamePrefToListIndex(num);
		}
		return num;
	}

	// Token: 0x06006A5E RID: 27230 RVA: 0x0029FD0C File Offset: 0x0029DF0C
	[PublicizedFrom(EAccessModifier.Private)]
	public int getPrefValue()
	{
		int num = GamePrefs.GetInt(this.gamePref.Value);
		if (this.MapGamePrefToListIndex != null)
		{
			num = this.MapGamePrefToListIndex(num);
		}
		return num;
	}

	// Token: 0x06006A5F RID: 27231 RVA: 0x0029FD40 File Offset: 0x0029DF40
	[PublicizedFrom(EAccessModifier.Private)]
	public void setPrefValue(int _value)
	{
		if (this.MapListIndexToGamePref != null)
		{
			_value = this.MapListIndexToGamePref(_value);
		}
		GamePrefs.Set(this.gamePref.Value, _value);
	}

	// Token: 0x06006A60 RID: 27232 RVA: 0x0029FD6C File Offset: 0x0029DF6C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void initCurrentValue()
	{
		if (this.gamePref == null)
		{
			return;
		}
		int prefValue = this.getPrefValue();
		if (this.AllowCustomValue && prefValue >= this.origEntriesLength)
		{
			this.comboGeneric.ValueMaxGeneric = (long)this.origEntriesLength;
			prefValue = this.origEntriesLength;
		}
		this.CurrentValue = (this.SettingValue = prefValue);
		XUiC_OptionEntryAbs.DebugLog(string.Format("GOT CURRENT INT FOR {0}: {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A61 RID: 27233 RVA: 0x0029FDF0 File Offset: 0x0029DFF0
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

	// Token: 0x06006A62 RID: 27234 RVA: 0x0029FE50 File Offset: 0x0029E050
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void applySelectionInternal()
	{
		if (!this.AllowCustomValue || this.comboGeneric.ValueGeneric < (long)this.origEntriesLength)
		{
			this.SettingValue = this.CurrentValue;
			this.setPrefValue(this.SettingValue);
		}
		XUiC_OptionEntryAbs.DebugLog(string.Format("SAVED INT FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A63 RID: 27235 RVA: 0x0029FEB8 File Offset: 0x0029E0B8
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

	// Token: 0x06006A64 RID: 27236 RVA: 0x0029FF26 File Offset: 0x0029E126
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void immediatelyApplyCurrentSelection()
	{
		this.setPrefValue(this.CurrentValue);
	}

	// Token: 0x0400519C RID: 20892
	public Func<int, int> MapGamePrefToListIndex;

	// Token: 0x0400519D RID: 20893
	public Func<int, int> MapListIndexToGamePref;

	// Token: 0x040051A0 RID: 20896
	[PublicizedFrom(EAccessModifier.Private)]
	public int origEntriesLength;
}
