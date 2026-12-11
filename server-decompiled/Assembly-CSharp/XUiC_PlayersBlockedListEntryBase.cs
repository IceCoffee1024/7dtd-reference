using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000E48 RID: 3656
[Preserve]
public class XUiC_PlayersBlockedListEntryBase : XUiController
{
	// Token: 0x17000CAC RID: 3244
	// (get) Token: 0x06006FD5 RID: 28629 RVA: 0x002B7017 File Offset: 0x002B5217
	// (set) Token: 0x06006FD6 RID: 28630 RVA: 0x002B701F File Offset: 0x002B521F
	public PlatformUserIdentifierAbs PlayerId
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.playerId;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.playerId = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000CAD RID: 3245
	// (get) Token: 0x06006FD7 RID: 28631 RVA: 0x002B702F File Offset: 0x002B522F
	[XuiXmlBinding("hasentry")]
	public bool HasEntry
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.PlayerId != null;
		}
	}

	// Token: 0x06006FD8 RID: 28632 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06006FD9 RID: 28633 RVA: 0x002B703C File Offset: 0x002B523C
	public virtual void UpdateEntry(PlatformUserIdentifierAbs _playerId)
	{
		BlockedPlayerList.ListEntry playerStateInfo = BlockedPlayerList.Instance.GetPlayerStateInfo(_playerId);
		if (playerStateInfo != null)
		{
			this.PlayerId = _playerId;
			this.PlayerName.UpdatePlayerData(playerStateInfo.PlayerData, true, null);
			return;
		}
		this.Clear();
	}

	// Token: 0x06006FDA RID: 28634 RVA: 0x002B7079 File Offset: 0x002B5279
	public void Clear()
	{
		this.PlayerId = null;
		this.PlayerName.ClearPlayerData();
	}

	// Token: 0x06006FDB RID: 28635 RVA: 0x002B708D File Offset: 0x002B528D
	[XuiBindEvent("OnPress", "btnReportPlayer")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void reportPlayerPressed(XUiController _sender, int _mouseButton)
	{
		if (PlatformManager.MultiPlatform.PlayerReporting == null || this.PlayerId == null)
		{
			return;
		}
		XUiC_ReportPlayer.Open(BlockedPlayerList.Instance.GetPlayerStateInfo(this.PlayerId).PlayerData, EnumReportCategory.None, "");
	}

	// Token: 0x040054E6 RID: 21734
	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformUserIdentifierAbs playerId;

	// Token: 0x040054E7 RID: 21735
	[XuiBindParent(true)]
	public readonly XUiC_BlockedPlayersList BlockList;

	// Token: 0x040054E8 RID: 21736
	[XuiBindComponent("playerName", true)]
	public readonly XUiC_PlayerName PlayerName;

	// Token: 0x040054E9 RID: 21737
	[XuiBindComponent("btnReportPlayer", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnReportPlayer;
}
