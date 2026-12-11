using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000DB5 RID: 3509
[Preserve]
public class XUiC_OptionEntryGamePrefFloat : XUiC_OptionEntryGamePrefAbs
{
	// Token: 0x17000B7D RID: 2941
	// (get) Token: 0x06006A2D RID: 27181 RVA: 0x0029F5C7 File Offset: 0x0029D7C7
	// (set) Token: 0x06006A2E RID: 27182 RVA: 0x0029F5CF File Offset: 0x0029D7CF
	public float SettingValue
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B7E RID: 2942
	// (get) Token: 0x06006A2F RID: 27183 RVA: 0x0029F5D8 File Offset: 0x0029D7D8
	// (set) Token: 0x06006A30 RID: 27184 RVA: 0x0029F5F5 File Offset: 0x0029D7F5
	public float CurrentValue
	{
		get
		{
			XUiC_ComboBoxFloat xuiC_ComboBoxFloat = this.combo;
			return (float)((xuiC_ComboBoxFloat != null) ? xuiC_ComboBoxFloat.Value : 0.0);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.combo.Value = (double)value;
		}
	}

	// Token: 0x17000B7F RID: 2943
	// (get) Token: 0x06006A31 RID: 27185 RVA: 0x0029F604 File Offset: 0x0029D804
	// (set) Token: 0x06006A32 RID: 27186 RVA: 0x0029F614 File Offset: 0x0029D814
	public override object SelectedValue
	{
		get
		{
			return this.CurrentValue;
		}
		set
		{
			if (value is float)
			{
				float num = (float)value;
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

	// Token: 0x17000B80 RID: 2944
	// (get) Token: 0x06006A33 RID: 27187 RVA: 0x0029F68D File Offset: 0x0029D88D
	public override bool IsChanged
	{
		get
		{
			return !Mathf.Approximately(this.CurrentValue, this.SettingValue);
		}
	}

	// Token: 0x17000B81 RID: 2945
	// (get) Token: 0x06006A34 RID: 27188 RVA: 0x0029F6A3 File Offset: 0x0029D8A3
	public override bool IsDefault
	{
		get
		{
			return this.gamePref == null || Mathf.Approximately(this.CurrentValue, this.getPrefDefault());
		}
	}

	// Token: 0x17000B82 RID: 2946
	// (get) Token: 0x06006A35 RID: 27189 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override GamePrefs.EnumType expectedPrefType
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return GamePrefs.EnumType.Float;
		}
	}

	// Token: 0x06006A36 RID: 27190 RVA: 0x0029F6C5 File Offset: 0x0029D8C5
	[PublicizedFrom(EAccessModifier.Private)]
	public float getPrefDefault()
	{
		return (float)GamePrefs.GetDefault(this.gamePref.Value);
	}

	// Token: 0x06006A37 RID: 27191 RVA: 0x0029F6DC File Offset: 0x0029D8DC
	[PublicizedFrom(EAccessModifier.Private)]
	public float getPrefValue()
	{
		return GamePrefs.GetFloat(this.gamePref.Value);
	}

	// Token: 0x06006A38 RID: 27192 RVA: 0x0029F6EE File Offset: 0x0029D8EE
	[PublicizedFrom(EAccessModifier.Private)]
	public void setPrefValue(float _value)
	{
		GamePrefs.Set(this.gamePref.Value, _value);
	}

	// Token: 0x06006A39 RID: 27193 RVA: 0x0029F704 File Offset: 0x0029D904
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void initCurrentValue()
	{
		if (this.gamePref == null)
		{
			return;
		}
		this.CurrentValue = (this.SettingValue = this.getPrefValue());
		XUiC_OptionEntryAbs.DebugLog(string.Format("GOT CURRENT FLOAT FOR {0}: {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A3A RID: 27194 RVA: 0x0029F75C File Offset: 0x0029D95C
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
		XUiC_OptionEntryAbs.DebugLog(string.Format("DISCARDED FLOAT FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A3B RID: 27195 RVA: 0x0029F7BC File Offset: 0x0029D9BC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void applySelectionInternal()
	{
		this.SettingValue = this.CurrentValue;
		this.setPrefValue(this.SettingValue);
		XUiC_OptionEntryAbs.DebugLog(string.Format("SAVED FLOAT FOR {0} TO {1}", this.gamePref, this.SettingValue));
	}

	// Token: 0x06006A3C RID: 27196 RVA: 0x0029F7FC File Offset: 0x0029D9FC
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
		XUiC_OptionEntryAbs.DebugLog(string.Format("RESET FLOAT FOR {0} TO {1}", this.gamePref, this.CurrentValue));
		base.invokeValueChanged();
	}

	// Token: 0x06006A3D RID: 27197 RVA: 0x0029F86A File Offset: 0x0029DA6A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void immediatelyApplyCurrentSelection()
	{
		this.setPrefValue(this.CurrentValue);
	}

	// Token: 0x04005198 RID: 20888
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ComboBoxFloat combo;
}
