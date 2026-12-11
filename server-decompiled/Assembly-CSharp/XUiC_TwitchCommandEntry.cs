using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010BB RID: 4283
[Preserve]
public class XUiC_TwitchCommandEntry : XUiController
{
	// Token: 0x1700100C RID: 4108
	// (get) Token: 0x060087FF RID: 34815 RVA: 0x00340174 File Offset: 0x0033E374
	// (set) Token: 0x06008800 RID: 34816 RVA: 0x0034017C File Offset: 0x0033E37C
	public XUiC_TwitchWindow Owner { get; set; }

	// Token: 0x1700100D RID: 4109
	// (get) Token: 0x06008801 RID: 34817 RVA: 0x00340185 File Offset: 0x0033E385
	// (set) Token: 0x06008802 RID: 34818 RVA: 0x0034018D File Offset: 0x0033E38D
	public TwitchAction Action
	{
		get
		{
			return this.action;
		}
		set
		{
			this.action = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06008803 RID: 34819 RVA: 0x003401A0 File Offset: 0x0033E3A0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.action != null;
		if (bindingName == "hascommand")
		{
			value = flag.ToString();
			return true;
		}
		if (bindingName == "commandname")
		{
			value = (flag ? this.action.Command : "");
			return true;
		}
		if (bindingName == "commandcost")
		{
			if (flag)
			{
				if (this.isReady)
				{
					if (this.Owner != null)
					{
						switch (this.action.PointType)
						{
						case TwitchAction.PointTypes.PP:
							value = string.Format("{0} {1}", this.action.CurrentCost, this.Owner.lblPointsPP);
							break;
						case TwitchAction.PointTypes.SP:
							value = string.Format("{0} {1}", this.action.CurrentCost, this.Owner.lblPointsSP);
							break;
						case TwitchAction.PointTypes.Bits:
							value = "* ";
							break;
						}
					}
					else
					{
						value = "";
					}
				}
				else
				{
					value = "--";
				}
			}
			else
			{
				value = "";
			}
			return true;
		}
		if (bindingName == "commandcolor")
		{
			if (flag)
			{
				if (this.isReady)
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
		if (bindingName == "costcolor")
		{
			if (flag)
			{
				if (this.isReady)
				{
					switch (this.action.PointType)
					{
					case TwitchAction.PointTypes.PP:
						value = this.defaultCostColor;
						break;
					case TwitchAction.PointTypes.SP:
						value = this.specialCostColor;
						break;
					case TwitchAction.PointTypes.Bits:
						value = this.bitCostColor;
						break;
					}
				}
				else
				{
					value = this.disabledColor;
				}
			}
			return true;
		}
		if (!(bindingName == "commandtextwidth"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		if (this.action != null && this.isBool)
		{
			value = "150";
		}
		else
		{
			value = "150";
		}
		return true;
	}

	// Token: 0x06008804 RID: 34820 RVA: 0x0034039C File Offset: 0x0033E59C
	public override bool ParseAttribute(string name, string value)
	{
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
		if (name == "disabled_color")
		{
			this.disabledColor = value;
			return true;
		}
		if (name == "default_cost_color")
		{
			this.defaultCostColor = value;
			return true;
		}
		if (!(name == "special_cost_color"))
		{
			return base.ParseAttribute(name, value);
		}
		this.specialCostColor = value;
		return true;
	}

	// Token: 0x06008805 RID: 34821 RVA: 0x0008B883 File Offset: 0x00089A83
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnCountChanged(XUiController _sender, OnCountChangedEventArgs _e)
	{
		base.RefreshBindings();
	}

	// Token: 0x06008806 RID: 34822 RVA: 0x00340424 File Offset: 0x0033E624
	public override void Update(float _dt)
	{
		if (this.Action != null)
		{
			this.IsDirty = true;
			this.isReady = this.action.IsReady(this.Owner.twitchManager);
		}
		else
		{
			this.isReady = false;
		}
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x0400650D RID: 25869
	[PublicizedFrom(EAccessModifier.Private)]
	public TwitchAction action;

	// Token: 0x0400650E RID: 25870
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isBool;

	// Token: 0x0400650F RID: 25871
	[PublicizedFrom(EAccessModifier.Private)]
	public string positiveColor = "0,0,255";

	// Token: 0x04006510 RID: 25872
	[PublicizedFrom(EAccessModifier.Private)]
	public string negativeColor = "255,0,0";

	// Token: 0x04006511 RID: 25873
	[PublicizedFrom(EAccessModifier.Private)]
	public string disabledColor = "80,80,80";

	// Token: 0x04006512 RID: 25874
	[PublicizedFrom(EAccessModifier.Private)]
	public string defaultCostColor = "255,255,255,255";

	// Token: 0x04006513 RID: 25875
	[PublicizedFrom(EAccessModifier.Private)]
	public string specialCostColor = "0,125,125,255";

	// Token: 0x04006514 RID: 25876
	[PublicizedFrom(EAccessModifier.Private)]
	public string bitCostColor = "145,70,255,255";

	// Token: 0x04006516 RID: 25878
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isReady;

	// Token: 0x04006517 RID: 25879
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatter<string> objectiveOptionalFormatter = new CachedStringFormatter<string>((string _s) => "(" + _s + ") ");
}
