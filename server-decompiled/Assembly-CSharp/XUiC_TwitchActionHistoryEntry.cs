using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010B9 RID: 4281
[Preserve]
public class XUiC_TwitchActionHistoryEntry : XUiController
{
	// Token: 0x17001008 RID: 4104
	// (get) Token: 0x060087E4 RID: 34788 RVA: 0x0033F84B File Offset: 0x0033DA4B
	// (set) Token: 0x060087E5 RID: 34789 RVA: 0x0033F853 File Offset: 0x0033DA53
	public TwitchActionHistoryEntry HistoryItem
	{
		get
		{
			return this.historyItem;
		}
		set
		{
			base.ViewComponent.Enabled = value != null;
			this.historyItem = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17001009 RID: 4105
	// (get) Token: 0x060087E6 RID: 34790 RVA: 0x0033F872 File Offset: 0x0033DA72
	// (set) Token: 0x060087E7 RID: 34791 RVA: 0x0033F87A File Offset: 0x0033DA7A
	public XUiC_TwitchInfoWindowGroup TwitchInfoUIHandler { get; set; }

	// Token: 0x060087E8 RID: 34792 RVA: 0x0033F884 File Offset: 0x0033DA84
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.historyItem != null;
		uint num = <PrivateImplementationDetails>.ComputeStringHash(bindingName);
		if (num <= 2472102578U)
		{
			if (num <= 1320097209U)
			{
				if (num != 765459171U)
				{
					if (num == 1320097209U)
					{
						if (bindingName == "username")
						{
							if (flag)
							{
								if (this.historyItem.IsRefunded)
								{
									value = this.historyItem.UserName;
								}
								else
								{
									value = string.Format("[{0}]{1}[-]", this.historyItem.UserColor, this.historyItem.UserName);
								}
							}
							else
							{
								value = "";
							}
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
			else if (num != 1656712805U)
			{
				if (num == 2472102578U)
				{
					if (bindingName == "command")
					{
						value = (flag ? this.historyItem.Command : "");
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
		else if (num <= 3284901973U)
		{
			if (num != 2511012101U)
			{
				if (num == 3284901973U)
				{
					if (bindingName == "command_with_cost")
					{
						value = (flag ? this.historyItem.Command : "");
						return true;
					}
				}
			}
			else if (bindingName == "commandcolor")
			{
				if (flag)
				{
					if (this.historyItem.Action != null)
					{
						if (this.historyItem.IsRefunded)
						{
							value = this.disabledColor;
						}
						else if (this.historyItem.Action.IsPositive)
						{
							value = this.positiveColor;
						}
						else
						{
							value = this.negativeColor;
						}
					}
					else if (this.historyItem.Vote != null)
					{
						value = this.historyItem.Vote.TitleColor;
					}
					else if (this.historyItem.EventEntry != null)
					{
						value = "255,255,255,255";
					}
				}
				return true;
			}
		}
		else if (num != 3644377122U)
		{
			if (num == 3898356536U)
			{
				if (bindingName == "cost")
				{
					value = (flag ? this.historyItem.Action.CurrentCost.ToString() : "");
					return true;
				}
			}
		}
		else if (bindingName == "textstatecolor")
		{
			value = "255,255,255,255";
			if (flag)
			{
				value = (this.historyItem.IsRefunded ? this.disabledColor : this.enabledColor);
			}
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x060087E9 RID: 34793 RVA: 0x002E3ABC File Offset: 0x002E1CBC
	public override void Init()
	{
		base.Init();
		this.IsDirty = true;
	}

	// Token: 0x060087EA RID: 34794 RVA: 0x0033FB53 File Offset: 0x0033DD53
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		base.OnHovered(_isOver);
		if (this.historyItem == null)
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

	// Token: 0x060087EB RID: 34795 RVA: 0x0033FB82 File Offset: 0x0033DD82
	public override void OnCursorSelected(bool _isActualElement)
	{
		base.OnCursorSelected(_isActualElement);
		base.GetParentByType<XUiC_TwitchActionHistoryEntryList>().SelectedEntry = this;
		this.TwitchInfoUIHandler.SetEntry(this);
	}

	// Token: 0x060087EC RID: 34796 RVA: 0x002CA121 File Offset: 0x002C8321
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		this.IsDirty = false;
		base.Update(_dt);
	}

	// Token: 0x060087ED RID: 34797 RVA: 0x0008ACDD File Offset: 0x00088EDD
	public void Refresh()
	{
		this.IsDirty = true;
	}

	// Token: 0x060087EE RID: 34798 RVA: 0x0033FBA4 File Offset: 0x0033DDA4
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

	// Token: 0x040064FA RID: 25850
	[PublicizedFrom(EAccessModifier.Private)]
	public string enabledColor;

	// Token: 0x040064FB RID: 25851
	[PublicizedFrom(EAccessModifier.Private)]
	public string disabledColor;

	// Token: 0x040064FC RID: 25852
	[PublicizedFrom(EAccessModifier.Private)]
	public string rowColor;

	// Token: 0x040064FD RID: 25853
	[PublicizedFrom(EAccessModifier.Private)]
	public string hoverColor;

	// Token: 0x040064FE RID: 25854
	[PublicizedFrom(EAccessModifier.Private)]
	public string positiveColor = "0,0,255";

	// Token: 0x040064FF RID: 25855
	[PublicizedFrom(EAccessModifier.Private)]
	public string negativeColor = "255,0,0";

	// Token: 0x04006500 RID: 25856
	public new bool Selected;

	// Token: 0x04006501 RID: 25857
	public bool IsHovered;

	// Token: 0x04006502 RID: 25858
	[PublicizedFrom(EAccessModifier.Private)]
	public TwitchActionHistoryEntry historyItem;

	// Token: 0x04006504 RID: 25860
	public XUiC_TwitchActionHistoryEntryList Owner;
}
