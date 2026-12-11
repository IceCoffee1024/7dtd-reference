using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010CC RID: 4300
[Preserve]
public class XUiC_TwitchVoteInfoEntry : XUiController
{
	// Token: 0x1700101C RID: 4124
	// (get) Token: 0x060088AC RID: 34988 RVA: 0x003458FB File Offset: 0x00343AFB
	// (set) Token: 0x060088AD RID: 34989 RVA: 0x00345903 File Offset: 0x00343B03
	public TwitchVote Vote
	{
		get
		{
			return this.vote;
		}
		set
		{
			base.ViewComponent.Enabled = value != null;
			this.vote = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x1700101D RID: 4125
	// (get) Token: 0x060088AE RID: 34990 RVA: 0x00345922 File Offset: 0x00343B22
	// (set) Token: 0x060088AF RID: 34991 RVA: 0x0034592A File Offset: 0x00343B2A
	public XUiC_TwitchInfoWindowGroup TwitchInfoUIHandler { get; set; }

	// Token: 0x1700101E RID: 4126
	// (get) Token: 0x060088B0 RID: 34992 RVA: 0x00345933 File Offset: 0x00343B33
	// (set) Token: 0x060088B1 RID: 34993 RVA: 0x0034593B File Offset: 0x00343B3B
	public bool Tracked { get; set; }

	// Token: 0x060088B2 RID: 34994 RVA: 0x00345944 File Offset: 0x00343B44
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.vote != null;
		uint num = <PrivateImplementationDetails>.ComputeStringHash(bindingName);
		if (num <= 1656712805U)
		{
			if (num != 765459171U)
			{
				if (num != 1129104269U)
				{
					if (num == 1656712805U)
					{
						if (bindingName == "rowstatesprite")
						{
							value = (this.Selected ? "ui_game_select_row" : "menu_empty");
							return true;
						}
					}
				}
				else if (bindingName == "showicon")
				{
					value = ((this.Owner != null) ? (this.Owner.TwitchEntryListWindow.VoteCategory == "").ToString() : "true");
					return true;
				}
			}
			else if (bindingName == "rowstatecolor")
			{
				value = (this.Selected ? "255,255,255,255" : (this.IsHovered ? this.hoverColor : this.rowColor));
				return true;
			}
		}
		else if (num <= 2801367993U)
		{
			if (num != 2104701544U)
			{
				if (num == 2801367993U)
				{
					if (bindingName == "votetitle")
					{
						value = (flag ? this.vote.VoteDescription : "");
						return true;
					}
				}
			}
			else if (bindingName == "votecolor")
			{
				if (flag)
				{
					if (this.vote.Enabled)
					{
						value = ((this.vote.TitleColor == "") ? this.enabledColor : this.vote.TitleColor);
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
			if (num == 4217867520U)
			{
				if (bindingName == "voteicon")
				{
					value = "";
					if (flag && this.vote.MainVoteType != null)
					{
						value = this.vote.MainVoteType.Icon;
					}
					return true;
				}
			}
		}
		else if (bindingName == "iconcolor")
		{
			value = "255,255,255,255";
			if (flag)
			{
				value = (this.vote.Enabled ? this.enabledColor : this.disabledColor);
			}
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x060088B3 RID: 34995 RVA: 0x002E3ABC File Offset: 0x002E1CBC
	public override void Init()
	{
		base.Init();
		this.IsDirty = true;
	}

	// Token: 0x060088B4 RID: 34996 RVA: 0x00345B88 File Offset: 0x00343D88
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		base.OnHovered(_isOver);
		if (this.Vote == null)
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

	// Token: 0x060088B5 RID: 34997 RVA: 0x00345BB7 File Offset: 0x00343DB7
	public override void OnCursorSelected(bool _isActualElement)
	{
		base.OnCursorSelected(_isActualElement);
		base.GetParentByType<XUiC_TwitchVoteInfoEntryList>().SelectedEntry = this;
		this.TwitchInfoUIHandler.SetEntry(this);
	}

	// Token: 0x060088B6 RID: 34998 RVA: 0x002CA121 File Offset: 0x002C8321
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		this.IsDirty = false;
		base.Update(_dt);
	}

	// Token: 0x060088B7 RID: 34999 RVA: 0x0008ACDD File Offset: 0x00088EDD
	public void Refresh()
	{
		this.IsDirty = true;
	}

	// Token: 0x060088B8 RID: 35000 RVA: 0x00345BD8 File Offset: 0x00343DD8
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

	// Token: 0x040065D2 RID: 26066
	[PublicizedFrom(EAccessModifier.Private)]
	public string enabledColor;

	// Token: 0x040065D3 RID: 26067
	[PublicizedFrom(EAccessModifier.Private)]
	public string disabledColor;

	// Token: 0x040065D4 RID: 26068
	[PublicizedFrom(EAccessModifier.Private)]
	public string rowColor;

	// Token: 0x040065D5 RID: 26069
	[PublicizedFrom(EAccessModifier.Private)]
	public string hoverColor;

	// Token: 0x040065D6 RID: 26070
	[PublicizedFrom(EAccessModifier.Private)]
	public string positiveColor = "0,0,255";

	// Token: 0x040065D7 RID: 26071
	[PublicizedFrom(EAccessModifier.Private)]
	public string negativeColor = "255,0,0";

	// Token: 0x040065D8 RID: 26072
	public new bool Selected;

	// Token: 0x040065D9 RID: 26073
	public bool IsHovered;

	// Token: 0x040065DA RID: 26074
	[PublicizedFrom(EAccessModifier.Private)]
	public TwitchVote vote;

	// Token: 0x040065DC RID: 26076
	public XUiC_TwitchVoteInfoEntryList Owner;
}
