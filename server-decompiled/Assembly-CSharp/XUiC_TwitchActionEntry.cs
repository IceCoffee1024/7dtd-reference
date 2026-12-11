using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010B7 RID: 4279
[Preserve]
public class XUiC_TwitchActionEntry : XUiController
{
	// Token: 0x17001002 RID: 4098
	// (get) Token: 0x060087C6 RID: 34758 RVA: 0x0033EF72 File Offset: 0x0033D172
	public bool isEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.action.IsInPreset(this.Owner.CurrentPreset) && this.action.Enabled;
		}
	}

	// Token: 0x17001003 RID: 4099
	// (get) Token: 0x060087C7 RID: 34759 RVA: 0x0033EF99 File Offset: 0x0033D199
	// (set) Token: 0x060087C8 RID: 34760 RVA: 0x0033EFA1 File Offset: 0x0033D1A1
	public TwitchAction Action
	{
		get
		{
			return this.action;
		}
		set
		{
			base.ViewComponent.Enabled = value != null;
			this.action = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17001004 RID: 4100
	// (get) Token: 0x060087C9 RID: 34761 RVA: 0x0033EFC0 File Offset: 0x0033D1C0
	// (set) Token: 0x060087CA RID: 34762 RVA: 0x0033EFC8 File Offset: 0x0033D1C8
	public XUiC_TwitchInfoWindowGroup TwitchInfoUIHandler { get; set; }

	// Token: 0x17001005 RID: 4101
	// (get) Token: 0x060087CB RID: 34763 RVA: 0x0033EFD1 File Offset: 0x0033D1D1
	// (set) Token: 0x060087CC RID: 34764 RVA: 0x0033EFD9 File Offset: 0x0033D1D9
	public bool Tracked { get; set; }

	// Token: 0x060087CD RID: 34765 RVA: 0x0033EFE4 File Offset: 0x0033D1E4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.action != null;
		uint num = <PrivateImplementationDetails>.ComputeStringHash(bindingName);
		if (num <= 1838951150U)
		{
			if (num <= 782028412U)
			{
				if (num != 765459171U)
				{
					if (num == 782028412U)
					{
						if (bindingName == "actioncommand")
						{
							value = (flag ? this.action.Command : "");
							return true;
						}
					}
				}
				else if (bindingName == "rowstatecolor")
				{
					value = (this.Selected ? "255,255,255,255" : (this.IsHovered ? this.hoverColor : this.rowColor));
					return true;
				}
			}
			else if (num != 1129104269U)
			{
				if (num != 1656712805U)
				{
					if (num == 1838951150U)
					{
						if (bindingName == "actionicon")
						{
							value = "";
							if (flag && this.action.DisplayCategory != null)
							{
								value = this.action.DisplayCategory.Icon;
							}
							return true;
						}
					}
				}
				else if (bindingName == "rowstatesprite")
				{
					value = (this.Selected ? "ui_game_select_row" : "menu_empty");
					return true;
				}
			}
			else if (bindingName == "showicon")
			{
				value = ((this.Owner != null) ? (this.Owner.TwitchEntryListWindow.ActionCategory == "").ToString() : "true");
				return true;
			}
		}
		else if (num <= 2938772023U)
		{
			if (num != 2511012101U)
			{
				if (num == 2938772023U)
				{
					if (bindingName == "actiontitle")
					{
						value = (flag ? (this.action.Title + this.GetModifiedWithColor()) : "");
						return true;
					}
				}
			}
			else if (bindingName == "commandcolor")
			{
				if (flag)
				{
					if (this.isEnabled)
					{
						if (this.action.IsPositive)
						{
							value = this.positiveColor;
						}
						else
						{
							value = this.negativeColor;
						}
					}
					else
					{
						value = this.disabledColor;
					}
				}
				return true;
			}
		}
		else if (num != 3106195591U)
		{
			if (num != 3291327539U)
			{
				if (num == 3644377122U)
				{
					if (bindingName == "textstatecolor")
					{
						value = "255,255,255,255";
						if (flag)
						{
							value = (this.isEnabled ? this.enabledColor : this.disabledColor);
						}
						return true;
					}
				}
			}
			else if (bindingName == "actiondescription")
			{
				value = (flag ? this.action.Description : "");
				return true;
			}
		}
		else if (bindingName == "iconcolor")
		{
			value = "255,255,255,255";
			if (flag)
			{
				value = (this.isEnabled ? this.enabledColor : this.disabledColor);
			}
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x060087CE RID: 34766 RVA: 0x002E3ABC File Offset: 0x002E1CBC
	public override void Init()
	{
		base.Init();
		this.IsDirty = true;
	}

	// Token: 0x060087CF RID: 34767 RVA: 0x0033F2E2 File Offset: 0x0033D4E2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		base.OnHovered(_isOver);
		if (this.Action == null)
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

	// Token: 0x060087D0 RID: 34768 RVA: 0x002CA121 File Offset: 0x002C8321
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		this.IsDirty = false;
		base.Update(_dt);
	}

	// Token: 0x060087D1 RID: 34769 RVA: 0x0008ACDD File Offset: 0x00088EDD
	public void Refresh()
	{
		this.IsDirty = true;
	}

	// Token: 0x060087D2 RID: 34770 RVA: 0x0033F314 File Offset: 0x0033D514
	public string GetModifiedWithColor()
	{
		if (this.Action != null)
		{
			int num = this.Action.ModifiedCost - this.Action.DefaultCost;
			if (num > 0)
			{
				return "[FF0000]*[-]";
			}
			if (num < 0)
			{
				return "[00FF00]*[-]";
			}
		}
		return "";
	}

	// Token: 0x060087D3 RID: 34771 RVA: 0x0033F35A File Offset: 0x0033D55A
	public override void OnCursorSelected(bool _isActualElement)
	{
		base.OnCursorSelected(_isActualElement);
		base.GetParentByType<XUiC_TwitchActionEntryList>().SelectedEntry = this;
		this.TwitchInfoUIHandler.SetEntry(this);
	}

	// Token: 0x060087D4 RID: 34772 RVA: 0x0033F37C File Offset: 0x0033D57C
	public override bool ParseAttribute(string name, string value)
	{
		if (name == "enabled_color")
		{
			this.enabledColor = value;
			return true;
		}
		if (name == "disabled_color")
		{
			this.disabledColor = value;
			return true;
		}
		if (name == "positive_color")
		{
			this.positiveColor = value;
			return true;
		}
		if (name == "negative_color")
		{
			this.negativeColor = value;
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

	// Token: 0x040064E5 RID: 25829
	[PublicizedFrom(EAccessModifier.Private)]
	public string enabledColor;

	// Token: 0x040064E6 RID: 25830
	[PublicizedFrom(EAccessModifier.Private)]
	public string disabledColor;

	// Token: 0x040064E7 RID: 25831
	[PublicizedFrom(EAccessModifier.Private)]
	public string rowColor;

	// Token: 0x040064E8 RID: 25832
	[PublicizedFrom(EAccessModifier.Private)]
	public string hoverColor;

	// Token: 0x040064E9 RID: 25833
	[PublicizedFrom(EAccessModifier.Private)]
	public string positiveColor = "0,0,255";

	// Token: 0x040064EA RID: 25834
	[PublicizedFrom(EAccessModifier.Private)]
	public string negativeColor = "255,0,0";

	// Token: 0x040064EB RID: 25835
	public new bool Selected;

	// Token: 0x040064EC RID: 25836
	public bool IsHovered;

	// Token: 0x040064ED RID: 25837
	[PublicizedFrom(EAccessModifier.Private)]
	public TwitchAction action;

	// Token: 0x040064EF RID: 25839
	public XUiC_TwitchActionEntryList Owner;
}
