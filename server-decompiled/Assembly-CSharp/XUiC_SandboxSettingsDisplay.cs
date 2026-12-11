using System;
using System.Collections.Generic;
using System.Text;
using SandboxOptions;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E5E RID: 3678
[Preserve]
public class XUiC_SandboxSettingsDisplay : XUiController
{
	// Token: 0x17000CCA RID: 3274
	// (get) Token: 0x06007074 RID: 28788 RVA: 0x002B937D File Offset: 0x002B757D
	// (set) Token: 0x06007075 RID: 28789 RVA: 0x002B9385 File Offset: 0x002B7585
	[XuiXmlAttribute("pause_game", false)]
	public bool PauseGame
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000CCB RID: 3275
	// (get) Token: 0x06007076 RID: 28790 RVA: 0x002B938E File Offset: 0x002B758E
	// (set) Token: 0x06007077 RID: 28791 RVA: 0x002B9396 File Offset: 0x002B7596
	[XuiXmlAttribute("sandbox_values_columns", false)]
	public int SandboxValuesColumns
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.sandboxValuesColumns;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.sandboxValuesColumns = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CCC RID: 3276
	// (get) Token: 0x06007078 RID: 28792 RVA: 0x002B93A6 File Offset: 0x002B75A6
	// (set) Token: 0x06007079 RID: 28793 RVA: 0x002B93B0 File Offset: 0x002B75B0
	[XuiXmlAttribute("sandbox_values_template", false)]
	public string SandBoxValuesTemplate
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.sandBoxValuesTemplate;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (value == null)
			{
				this.sandBoxValuesTemplate = "";
				this.IsDirty = true;
				return;
			}
			this.sandBoxValuesTemplate = value.Replace("%0", "{0}").Replace("%1", "{1}");
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CCD RID: 3277
	// (get) Token: 0x0600707A RID: 28794 RVA: 0x002B93FF File Offset: 0x002B75FF
	// (set) Token: 0x0600707B RID: 28795 RVA: 0x002B9408 File Offset: 0x002B7608
	[XuiXmlAttribute("sandbox_values_template_defaults", false)]
	public string SandBoxValuesTemplateDefaults
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.sandBoxValuesTemplateDefaults;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (value == null)
			{
				this.sandBoxValuesTemplateDefaults = "";
				this.IsDirty = true;
				return;
			}
			this.sandBoxValuesTemplateDefaults = value.Replace("%0", "{0}").Replace("%1", "{1}");
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CCE RID: 3278
	// (get) Token: 0x0600707C RID: 28796 RVA: 0x002B9457 File Offset: 0x002B7657
	// (set) Token: 0x0600707D RID: 28797 RVA: 0x002B9468 File Offset: 0x002B7668
	[XuiXmlAttribute("sandboxcode", false)]
	[XuiXmlBinding("sandboxcode")]
	public string SandboxCode
	{
		get
		{
			return this.sandboxCode ?? "";
		}
		set
		{
			if (string.Equals(value, this.sandboxCode))
			{
				return;
			}
			this.sandboxName = null;
			this.sandboxCode = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CCF RID: 3279
	// (get) Token: 0x0600707E RID: 28798 RVA: 0x002B948E File Offset: 0x002B768E
	// (set) Token: 0x0600707F RID: 28799 RVA: 0x002B949F File Offset: 0x002B769F
	[XuiXmlAttribute("sandboxname", false)]
	[XuiXmlBinding("sandboxname")]
	public string SandboxName
	{
		get
		{
			return this.sandboxName ?? "";
		}
		set
		{
			if (string.Equals(value, this.sandboxName))
			{
				return;
			}
			this.sandboxCode = null;
			this.sandboxName = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CD0 RID: 3280
	// (get) Token: 0x06007080 RID: 28800 RVA: 0x002B94C5 File Offset: 0x002B76C5
	// (set) Token: 0x06007081 RID: 28801 RVA: 0x002B94CD File Offset: 0x002B76CD
	[XuiXmlAttribute("descriptiontemplate", false)]
	public string SandboxDescriptionTemplate { get; set; }

	// Token: 0x17000CD1 RID: 3281
	// (get) Token: 0x06007082 RID: 28802 RVA: 0x002B94D6 File Offset: 0x002B76D6
	// (set) Token: 0x06007083 RID: 28803 RVA: 0x002B94DE File Offset: 0x002B76DE
	[XuiXmlBinding("sandboxcodevalid")]
	public bool Valid
	{
		get
		{
			return this.valid;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.valid == value)
			{
				return;
			}
			this.valid = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CD2 RID: 3282
	// (get) Token: 0x06007084 RID: 28804 RVA: 0x002B94F8 File Offset: 0x002B76F8
	[XuiXmlBinding("sandboxvalues")]
	public Dictionary<string, string> SandboxValues
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
	} = new Dictionary<string, string>();

	// Token: 0x06007085 RID: 28805 RVA: 0x002B9500 File Offset: 0x002B7700
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.RefreshBindings();
		if (this.IsDirty)
		{
			this.IsDirty = false;
			this.updateSandboxData();
		}
	}

	// Token: 0x06007086 RID: 28806 RVA: 0x002B9524 File Offset: 0x002B7724
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateSandboxData()
	{
		this.SandboxValues.Clear();
		if (this.sandboxName == null && this.sandboxCode == null)
		{
			return;
		}
		SandboxOptionPreset sandboxOptionPreset;
		if (this.sandboxName != null)
		{
			sandboxOptionPreset = SandboxOptionManager.Current.GetPreset(this.sandboxName);
			this.sandboxCode = sandboxOptionPreset.SandboxCode;
		}
		else
		{
			sandboxOptionPreset = new SandboxOptionPreset();
			this.Valid = this.sandboxManager.LoadOptionsFromCode(this.SandboxCode, sandboxOptionPreset);
			if (!this.valid)
			{
				return;
			}
		}
		List<ValueTuple<string, string, bool>> list;
		if (!this.sandboxManager.GetChangedPresetOptions(sandboxOptionPreset, out list))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < this.SandboxValuesColumns; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				int num = i + j * this.SandboxValuesColumns;
				if (num >= list.Count)
				{
					break;
				}
				stringBuilder.AppendFormat(list[num].Item3 ? this.SandBoxValuesTemplateDefaults : this.SandBoxValuesTemplate, list[num].Item1, list[num].Item2);
			}
			this.SandboxValues[(i + 1).ToString()] = stringBuilder.ToString();
			stringBuilder.Clear();
		}
		ThreadManager.RunTaskAfterFrames(delegate
		{
			if (this.sandboxPresetValuesScroll != null)
			{
				this.sandboxPresetValuesScroll.ResetPosition();
				return;
			}
			if (this.parentScroll != null)
			{
				this.parentScroll.ResetPosition();
			}
		}, 3);
	}

	// Token: 0x06007087 RID: 28807 RVA: 0x002B9669 File Offset: 0x002B7869
	[XuiBindEvent("OnPress", "btnCopyCode")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnCopyCode_OnPress(XUiController _sender, int _mouseButton)
	{
		GUIUtility.systemCopyBuffer = this.SandboxCode;
	}

	// Token: 0x06007088 RID: 28808 RVA: 0x002B9676 File Offset: 0x002B7876
	[XuiBindEvent("OnPress", "btnSaveAsPreset")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnSaveAsPreset_OnPress(XUiController _sender, int _mouseButton)
	{
		XUiC_SandboxSettingsSaveAsPreset.Open(LocalPlayerUI.primaryUI.xui, this.SandboxCode, this.SandboxDescriptionTemplate, null);
	}

	// Token: 0x06007089 RID: 28809 RVA: 0x002B9694 File Offset: 0x002B7894
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.PauseGame)
		{
			GameManager.Instance.Pause(true);
		}
	}

	// Token: 0x0600708A RID: 28810 RVA: 0x002B96AF File Offset: 0x002B78AF
	public override void OnClose()
	{
		base.OnOpen();
		if (this.PauseGame)
		{
			GameManager.Instance.Pause(false);
		}
	}

	// Token: 0x04005536 RID: 21814
	[XuiBindComponent("sandboxPresetValues.", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_ScrollView sandboxPresetValuesScroll;

	// Token: 0x04005537 RID: 21815
	[XuiBindParent(false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_ScrollView parentScroll;

	// Token: 0x04005538 RID: 21816
	[XuiBindComponent("btnCopyCode", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCopyCode;

	// Token: 0x04005539 RID: 21817
	[XuiBindComponent("btnSaveAsPreset", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnSaveAsPreset;

	// Token: 0x0400553A RID: 21818
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly SandboxOptionManager sandboxManager = SandboxOptionManager.Current;

	// Token: 0x0400553B RID: 21819
	[PublicizedFrom(EAccessModifier.Private)]
	public int sandboxValuesColumns;

	// Token: 0x0400553C RID: 21820
	[PublicizedFrom(EAccessModifier.Private)]
	public string sandBoxValuesTemplate;

	// Token: 0x0400553D RID: 21821
	[PublicizedFrom(EAccessModifier.Private)]
	public string sandBoxValuesTemplateDefaults;

	// Token: 0x0400553F RID: 21823
	[PublicizedFrom(EAccessModifier.Private)]
	public string sandboxCode;

	// Token: 0x04005540 RID: 21824
	[PublicizedFrom(EAccessModifier.Private)]
	public string sandboxName;

	// Token: 0x04005542 RID: 21826
	[PublicizedFrom(EAccessModifier.Private)]
	public bool valid;
}
