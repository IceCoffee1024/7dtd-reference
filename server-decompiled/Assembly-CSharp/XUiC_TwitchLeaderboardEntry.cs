using System;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010C8 RID: 4296
[Preserve]
public class XUiC_TwitchLeaderboardEntry : XUiController
{
	// Token: 0x17001016 RID: 4118
	// (get) Token: 0x06008887 RID: 34951 RVA: 0x00344DCD File Offset: 0x00342FCD
	// (set) Token: 0x06008888 RID: 34952 RVA: 0x00344DD5 File Offset: 0x00342FD5
	public TwitchLeaderboardEntry LeaderboardEntry
	{
		get
		{
			return this.leaderboardEntry;
		}
		set
		{
			base.ViewComponent.Enabled = value != null;
			this.leaderboardEntry = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17001017 RID: 4119
	// (get) Token: 0x06008889 RID: 34953 RVA: 0x00344DF4 File Offset: 0x00342FF4
	// (set) Token: 0x0600888A RID: 34954 RVA: 0x00344DFC File Offset: 0x00342FFC
	public XUiC_TwitchInfoWindowGroup TwitchInfoUIHandler { get; set; }

	// Token: 0x0600888B RID: 34955 RVA: 0x00344E08 File Offset: 0x00343008
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.leaderboardEntry != null;
		if (bindingName == "username")
		{
			value = (flag ? string.Format("[{0}]{1}[-]", this.leaderboardEntry.UserColor, this.leaderboardEntry.UserName) : "");
			return true;
		}
		if (!(bindingName == "kills"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = (flag ? this.leaderboardEntry.Kills.ToString() : "");
		return true;
	}

	// Token: 0x0600888C RID: 34956 RVA: 0x002E3ABC File Offset: 0x002E1CBC
	public override void Init()
	{
		base.Init();
		this.IsDirty = true;
	}

	// Token: 0x0600888D RID: 34957 RVA: 0x002CA121 File Offset: 0x002C8321
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		this.IsDirty = false;
		base.Update(_dt);
	}

	// Token: 0x0600888E RID: 34958 RVA: 0x00344E8F File Offset: 0x0034308F
	public override void OnCursorSelected(bool _isActualElement)
	{
		base.OnCursorSelected(_isActualElement);
		base.GetParentByType<XUiC_TwitchLeaderboardEntryList>().SelectedEntry = this;
	}

	// Token: 0x0600888F RID: 34959 RVA: 0x0008ACDD File Offset: 0x00088EDD
	public void Refresh()
	{
		this.IsDirty = true;
	}

	// Token: 0x06008890 RID: 34960 RVA: 0x00344EA4 File Offset: 0x003430A4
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

	// Token: 0x040065B3 RID: 26035
	[PublicizedFrom(EAccessModifier.Private)]
	public string enabledColor;

	// Token: 0x040065B4 RID: 26036
	[PublicizedFrom(EAccessModifier.Private)]
	public string disabledColor;

	// Token: 0x040065B5 RID: 26037
	[PublicizedFrom(EAccessModifier.Private)]
	public string rowColor;

	// Token: 0x040065B6 RID: 26038
	[PublicizedFrom(EAccessModifier.Private)]
	public string hoverColor;

	// Token: 0x040065B7 RID: 26039
	[PublicizedFrom(EAccessModifier.Private)]
	public string positiveColor = "0,0,255";

	// Token: 0x040065B8 RID: 26040
	[PublicizedFrom(EAccessModifier.Private)]
	public string negativeColor = "255,0,0";

	// Token: 0x040065B9 RID: 26041
	public new bool Selected;

	// Token: 0x040065BA RID: 26042
	public bool IsHovered;

	// Token: 0x040065BB RID: 26043
	[PublicizedFrom(EAccessModifier.Private)]
	public TwitchLeaderboardEntry leaderboardEntry;

	// Token: 0x040065BD RID: 26045
	public XUiC_TwitchLeaderboardEntryList Owner;
}
