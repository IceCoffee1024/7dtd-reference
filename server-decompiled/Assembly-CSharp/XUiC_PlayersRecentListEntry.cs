using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000E49 RID: 3657
[Preserve]
public class XUiC_PlayersRecentListEntry : XUiC_PlayersBlockedListEntryBase
{
	// Token: 0x17000CAE RID: 3246
	// (get) Token: 0x06006FDD RID: 28637 RVA: 0x002B70C4 File Offset: 0x002B52C4
	// (set) Token: 0x06006FDE RID: 28638 RVA: 0x002B70D5 File Offset: 0x002B52D5
	[XuiXmlBinding("lastseenage")]
	public string LastSeenAge
	{
		get
		{
			return this.lastSeenAge ?? "";
		}
		set
		{
			this.lastSeenAge = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CAF RID: 3247
	// (get) Token: 0x06006FDF RID: 28639 RVA: 0x002B70E5 File Offset: 0x002B52E5
	// (set) Token: 0x06006FE0 RID: 28640 RVA: 0x002B70ED File Offset: 0x002B52ED
	[XuiXmlBinding("canshowprofile")]
	public bool CanShowProfile
	{
		get
		{
			return this.canShowProfile;
		}
		set
		{
			this.canShowProfile = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06006FE1 RID: 28641 RVA: 0x002B7100 File Offset: 0x002B5300
	public override void UpdateEntry(PlatformUserIdentifierAbs _playerId)
	{
		base.UpdateEntry(_playerId);
		if (base.HasEntry)
		{
			BlockedPlayerList.ListEntry playerStateInfo = BlockedPlayerList.Instance.GetPlayerStateInfo(_playerId);
			this.LastSeenAge = Utils.DescribeTimeSince(DateTime.UtcNow, playerStateInfo.LastSeen);
			this.CanShowProfile = this.PlayerName.CanShowProfile();
		}
	}

	// Token: 0x06006FE2 RID: 28642 RVA: 0x002B7150 File Offset: 0x002B5350
	[XuiBindEvent("OnPress", "btnBlockPlayer")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void blockPlayerPressed(XUiController _sender, int _mouseButton)
	{
		if (base.PlayerId == null || this.PlayerName.CanShowProfile())
		{
			return;
		}
		BlockedPlayerList.ListEntry playerStateInfo = BlockedPlayerList.Instance.GetPlayerStateInfo(base.PlayerId);
		if (playerStateInfo != null && playerStateInfo.ResolvedOnce)
		{
			ValueTuple<bool, string> valueTuple = playerStateInfo.SetBlockState(true);
			bool item = valueTuple.Item1;
			string item2 = valueTuple.Item2;
			if (item)
			{
				this.BlockList.IsDirty = true;
				return;
			}
			if (!string.IsNullOrEmpty(item2))
			{
				this.BlockList.DisplayMessage(Localization.Get("xuiBlockedPlayersCantAddHeader", false, null), item2);
			}
		}
	}

	// Token: 0x06006FE3 RID: 28643 RVA: 0x002B71D3 File Offset: 0x002B53D3
	[XuiBindEvent("OnPress", "btnViewProfile")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void bntViewProfilePressed(XUiController _sender, int _mouseButton)
	{
		if (this.PlayerName.CanShowProfile())
		{
			this.PlayerName.ShowProfile();
		}
	}

	// Token: 0x040054EA RID: 21738
	[XuiBindComponent("lastSeen", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label lblLastSeenTime;

	// Token: 0x040054EB RID: 21739
	[XuiBindComponent("blockBtn", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnBlockPlayer;

	// Token: 0x040054EC RID: 21740
	[XuiBindComponent("btnViewProfile", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnViewProfile;

	// Token: 0x040054ED RID: 21741
	[PublicizedFrom(EAccessModifier.Private)]
	public string lastSeenAge;

	// Token: 0x040054EE RID: 21742
	[PublicizedFrom(EAccessModifier.Private)]
	public bool canShowProfile;
}
