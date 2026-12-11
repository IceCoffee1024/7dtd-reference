using System;
using UnityEngine.Scripting;

// Token: 0x02000F43 RID: 3907
[Preserve]
public class XUiC_DialogResponseEntry : XUiController
{
	// Token: 0x17000E5F RID: 3679
	// (get) Token: 0x060079FF RID: 31231 RVA: 0x002E38B4 File Offset: 0x002E1AB4
	// (set) Token: 0x06007A00 RID: 31232 RVA: 0x002E38BC File Offset: 0x002E1ABC
	public DialogResponse CurrentResponse
	{
		get
		{
			return this.currentResponse;
		}
		set
		{
			this.currentResponse = value;
			this.HasRequirement = true;
			base.ViewComponent.Enabled = value != null;
			if (this.currentResponse != null && this.currentResponse.RequirementList.Count > 0)
			{
				int i = 0;
				while (i < this.currentResponse.RequirementList.Count)
				{
					if (!this.currentResponse.RequirementList[i].CheckRequirement(this.xui.playerUI.entityPlayer, this.xui.Dialog.Respondent))
					{
						this.HasRequirement = false;
						if (this.currentResponse.RequirementList[i].RequirementVisibilityType == BaseDialogRequirement.RequirementVisibilityTypes.Hide)
						{
							this.currentResponse = null;
							break;
						}
						break;
					}
					else
					{
						i++;
					}
				}
			}
			base.RefreshBindings();
		}
	}

	// Token: 0x06007A01 RID: 31233 RVA: 0x002E3988 File Offset: 0x002E1B88
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.currentResponse != null;
		if (bindingName == "response")
		{
			value = "";
			if (flag)
			{
				value = (this.HasRequirement ? this.currentResponse.Text : this.currentResponse.GetRequiredDescription(this.xui.playerUI.entityPlayer));
			}
			return true;
		}
		if (bindingName == "textstatecolor")
		{
			value = "255,255,255,255";
			if (flag)
			{
				value = (this.HasRequirement ? XUiC_DialogResponseEntry.enabledColor : XUiC_DialogResponseEntry.disabledColor);
			}
			return true;
		}
		if (bindingName == "rowstatecolor")
		{
			value = "255,255,255,255";
			if (flag)
			{
				if (this.HasRequirement)
				{
					value = (this.Selected ? "255,255,255,255" : (this.IsHovered ? this.hoverColor : XUiC_DialogResponseEntry.enabledColor));
				}
				else
				{
					value = XUiC_DialogResponseEntry.disabledColor;
				}
			}
			return true;
		}
		if (bindingName == "rowstatesprite")
		{
			value = (this.Selected ? "ui_game_select_row" : "menu_empty");
			return true;
		}
		if (!(bindingName == "showresponse"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = flag.ToString();
		return true;
	}

	// Token: 0x06007A02 RID: 31234 RVA: 0x002E3ABC File Offset: 0x002E1CBC
	public override void Init()
	{
		base.Init();
		this.IsDirty = true;
	}

	// Token: 0x06007A03 RID: 31235 RVA: 0x002E3ACB File Offset: 0x002E1CCB
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		base.OnHovered(_isOver);
		if (this.currentResponse == null)
		{
			this.IsHovered = false;
			return;
		}
		if (this.IsHovered != _isOver)
		{
			this.IsHovered = _isOver;
			base.RefreshBindings();
		}
	}

	// Token: 0x06007A04 RID: 31236 RVA: 0x002CA121 File Offset: 0x002C8321
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		this.IsDirty = false;
		base.Update(_dt);
	}

	// Token: 0x06007A05 RID: 31237 RVA: 0x0008ACDD File Offset: 0x00088EDD
	public void Refresh()
	{
		this.IsDirty = true;
	}

	// Token: 0x06007A06 RID: 31238 RVA: 0x002E3AFC File Offset: 0x002E1CFC
	public override bool ParseAttribute(string name, string value)
	{
		if (name == "enabled_color")
		{
			XUiC_DialogResponseEntry.enabledColor = value;
			return true;
		}
		if (name == "disabled_color")
		{
			XUiC_DialogResponseEntry.disabledColor = value;
			return true;
		}
		if (name == "row_color")
		{
			this.rowColor = value;
			return true;
		}
		if (!(name == "hover_color"))
		{
			return base.ParseAttribute(name, value);
		}
		this.hoverColor = value;
		return true;
	}

	// Token: 0x04005A6B RID: 23147
	[PublicizedFrom(EAccessModifier.Private)]
	public string rowColor;

	// Token: 0x04005A6C RID: 23148
	[PublicizedFrom(EAccessModifier.Private)]
	public string hoverColor;

	// Token: 0x04005A6D RID: 23149
	public new bool Selected;

	// Token: 0x04005A6E RID: 23150
	public bool IsHovered;

	// Token: 0x04005A6F RID: 23151
	public bool HasRequirement = true;

	// Token: 0x04005A70 RID: 23152
	[PublicizedFrom(EAccessModifier.Private)]
	public static string enabledColor = "255,255,255,255";

	// Token: 0x04005A71 RID: 23153
	[PublicizedFrom(EAccessModifier.Private)]
	public static string disabledColor = "200,200,200,255";

	// Token: 0x04005A72 RID: 23154
	[PublicizedFrom(EAccessModifier.Private)]
	public DialogResponse currentResponse;
}
