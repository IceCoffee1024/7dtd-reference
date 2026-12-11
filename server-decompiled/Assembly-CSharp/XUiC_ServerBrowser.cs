using System;
using System.Collections;
using System.Collections.Generic;
using BhvrAnalyticsServices.Interfaces;
using Platform;
using Services;
using Services.Analytics.GameLog;
using UnityEngine.Scripting;

// Token: 0x02000DDF RID: 3551
[Preserve]
public class XUiC_ServerBrowser : XUiC_PlayGameDialogBase
{
	// Token: 0x17000BF3 RID: 3059
	// (get) Token: 0x06006C0D RID: 27661 RVA: 0x002A750F File Offset: 0x002A570F
	// (set) Token: 0x06006C0E RID: 27662 RVA: 0x002A7517 File Offset: 0x002A5717
	[XuiXmlBinding("filtersvisible")]
	public bool ShowingFilters
	{
		get
		{
			return this.showingFilters;
		}
		set
		{
			if (value != this.showingFilters)
			{
				this.showingFilters = value;
				if (!this.showingFilters)
				{
					this.filtersHiddenRefreshRequired = true;
				}
				this.IsDirty = true;
			}
		}
	}

	// Token: 0x17000BF4 RID: 3060
	// (get) Token: 0x06006C0F RID: 27663 RVA: 0x002A753F File Offset: 0x002A573F
	[XuiXmlBinding("filtersbuttonselected")]
	public bool HasActiveFilters
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.anyFilterSet();
		}
	}

	// Token: 0x17000BF5 RID: 3061
	// (get) Token: 0x06006C10 RID: 27664 RVA: 0x002A7547 File Offset: 0x002A5747
	[XuiXmlBinding("selectedlisttype")]
	public XUiC_ServersList.EnumServerLists SelectedListType
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ServersList xuiC_ServersList = this.serversList;
			if (xuiC_ServersList == null)
			{
				return XUiC_ServersList.EnumServerLists.Dedicated;
			}
			return xuiC_ServersList.CurrentServerTypeList;
		}
	}

	// Token: 0x17000BF6 RID: 3062
	// (get) Token: 0x06006C11 RID: 27665 RVA: 0x002A755A File Offset: 0x002A575A
	[XuiXmlBinding("typededicatedcount")]
	public int ServersCountDedicated
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ServersList xuiC_ServersList = this.serversList;
			if (xuiC_ServersList == null)
			{
				return 0;
			}
			return xuiC_ServersList.GetServerCount(XUiC_ServersList.EnumServerLists.Dedicated);
		}
	}

	// Token: 0x17000BF7 RID: 3063
	// (get) Token: 0x06006C12 RID: 27666 RVA: 0x002A756E File Offset: 0x002A576E
	[XuiXmlBinding("typepeercount")]
	public int ServersCountPeer
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ServersList xuiC_ServersList = this.serversList;
			if (xuiC_ServersList == null)
			{
				return 0;
			}
			return xuiC_ServersList.GetServerCount(XUiC_ServersList.EnumServerLists.Peer);
		}
	}

	// Token: 0x17000BF8 RID: 3064
	// (get) Token: 0x06006C13 RID: 27667 RVA: 0x002A7582 File Offset: 0x002A5782
	[XuiXmlBinding("typefriendscount")]
	public int ServersCountFriends
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ServersList xuiC_ServersList = this.serversList;
			if (xuiC_ServersList == null)
			{
				return 0;
			}
			return xuiC_ServersList.GetServerCount(XUiC_ServersList.EnumServerLists.Friends);
		}
	}

	// Token: 0x17000BF9 RID: 3065
	// (get) Token: 0x06006C14 RID: 27668 RVA: 0x002A7596 File Offset: 0x002A5796
	[XuiXmlBinding("typehistorycount")]
	public int ServersCountHistory
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ServersList xuiC_ServersList = this.serversList;
			if (xuiC_ServersList == null)
			{
				return 0;
			}
			return xuiC_ServersList.GetServerCount(XUiC_ServersList.EnumServerLists.History);
		}
	}

	// Token: 0x17000BFA RID: 3066
	// (get) Token: 0x06006C15 RID: 27669 RVA: 0x002A75AA File Offset: 0x002A57AA
	[XuiXmlBinding("typelancount")]
	public int ServersCountLan
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_ServersList xuiC_ServersList = this.serversList;
			if (xuiC_ServersList == null)
			{
				return 0;
			}
			return xuiC_ServersList.GetServerCount(XUiC_ServersList.EnumServerLists.LAN);
		}
	}

	// Token: 0x17000BFB RID: 3067
	// (get) Token: 0x06006C16 RID: 27670 RVA: 0x002A75BF File Offset: 0x002A57BF
	[XuiXmlBinding("isprefilteredsearch")]
	public bool IsPrefilteredSearch
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ServerListManager.Instance.IsPrefilteredSearch;
		}
	}

	// Token: 0x17000BFC RID: 3068
	// (get) Token: 0x06006C17 RID: 27671 RVA: 0x002A75CB File Offset: 0x002A57CB
	[XuiXmlBinding("limitwarningvisible")]
	public bool SearchLimitReached
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.maxSearchResultsReached;
		}
	}

	// Token: 0x17000BFD RID: 3069
	// (get) Token: 0x06006C18 RID: 27672 RVA: 0x002A75D3 File Offset: 0x002A57D3
	[XuiXmlBinding("resultlimit")]
	public int SearchLimit
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.searchResultLimit;
		}
	}

	// Token: 0x06006C19 RID: 27673 RVA: 0x002A75DC File Offset: 0x002A57DC
	public override void Init()
	{
		base.Init();
		XUiC_ServerBrowser.ID = base.WindowGroup.Id;
		using (IEnumerator<XUiC_ServersList.EnumServerLists> enumerator = EnumUtils.Values<XUiC_ServersList.EnumServerLists>().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				XUiC_ServersList.EnumServerLists list = enumerator.Current;
				string text = "type" + list.ToStringCached<XUiC_ServersList.EnumServerLists>();
				XUiController xuiController;
				XUiC_Button xuiC_Button;
				if (base.TryGetChildController<XUiController>(text, out xuiController) && xuiController.TryGetChildController<XUiC_Button>("", out xuiC_Button))
				{
					xuiC_Button.OnPress += delegate(XUiController _, int _)
					{
						this.serversList.SetServerTypeFilter(list);
						this.IsDirty = true;
					};
				}
			}
		}
		this.serverFilters.SetServersList(this.serversList);
		this.setServerListType((DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5).IsCurrent() ? XUiC_ServersList.EnumServerLists.Peer : XUiC_ServersList.EnumServerLists.Dedicated);
	}

	// Token: 0x06006C1A RID: 27674 RVA: 0x002A76B0 File Offset: 0x002A58B0
	[PublicizedFrom(EAccessModifier.Private)]
	public void setServerListType(XUiC_ServersList.EnumServerLists _type)
	{
		this.serversList.SetServerTypeFilter(_type);
		this.serverInfo.InitializeForListFilter(_type);
		this.IsDirty = true;
	}

	// Token: 0x06006C1B RID: 27675 RVA: 0x002A76D4 File Offset: 0x002A58D4
	[XuiBindEvent("OnPress", "btnDirectConnect")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDirectConnect_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_ServerBrowserDirectConnect.Open(this.xui, delegate
		{
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		}, delegate
		{
			_sender.SelectCursorElement(true, false);
		});
	}

	// Token: 0x06006C1C RID: 27676 RVA: 0x002A7718 File Offset: 0x002A5918
	[XuiBindEvent("OnPress", "btnConnect")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnConnect_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_ServerBrowser.<>c__DisplayClass37_0 CS$<>8__locals1 = new XUiC_ServerBrowser.<>c__DisplayClass37_0();
		CS$<>8__locals1.<>4__this = this;
		if (!this.btnConnect.ViewComponent.Enabled)
		{
			return;
		}
		XUiC_ServerBrowser.<>c__DisplayClass37_0 CS$<>8__locals2 = CS$<>8__locals1;
		XUiC_ServersList xuiC_ServersList = this.serversList;
		GameServerInfo gameServerInfo;
		if (xuiC_ServersList == null)
		{
			gameServerInfo = null;
		}
		else
		{
			XUiC_ServersList.ListEntry selectedEntryData = xuiC_ServersList.SelectedEntryData;
			gameServerInfo = ((selectedEntryData != null) ? selectedEntryData.GameServerInfo : null);
		}
		CS$<>8__locals2.gsi = gameServerInfo;
		if (CS$<>8__locals1.gsi == null)
		{
			return;
		}
		if (CS$<>8__locals1.gsi.SessionCount > 1)
		{
			ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(new DuplicateServerSessionEventData(true, CS$<>8__locals1.gsi.SessionCount, CS$<>8__locals1.gsi.HasServerKey, CS$<>8__locals1.gsi.IsDedicated, CS$<>8__locals1.gsi.GetValue(GameInfoString.IP), CS$<>8__locals1.gsi.GetValue(GameInfoInt.Port), CS$<>8__locals1.gsi.GetValue(GameInfoString.SessionId), CS$<>8__locals1.gsi.GetValue(GameInfoString.UniqueId), CS$<>8__locals1.gsi.GetValue(GameInfoString.GameHost)));
		}
		XUiC_MultiplayerPrivilegeNotification.ResolvePrivilegesWithDialog(CS$<>8__locals1.gsi.AllowsCrossplay ? (EUserPerms.Multiplayer | EUserPerms.Crossplay) : EUserPerms.Multiplayer, delegate(bool _result)
		{
			if (!_result)
			{
				return;
			}
			SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo = CS$<>8__locals1.gsi;
			IAntiCheatClient antiCheatClient = PlatformManager.MultiPlatform.AntiCheatClient;
			if ((antiCheatClient == null || !antiCheatClient.ClientAntiCheatEnabled()) && CS$<>8__locals1.gsi.EACEnabled)
			{
				XUi xui = CS$<>8__locals1.<>4__this.xui;
				string text = Localization.Get("xuiServerEacNeeded", false, null);
				string text2 = Localization.Get("xuiServerEacNeededText", false, null);
				string text3 = "";
				Action action;
				if ((action = CS$<>8__locals1.<>9__1) == null)
				{
					action = (CS$<>8__locals1.<>9__1 = delegate
					{
						CS$<>8__locals1.<>4__this.btnConnect.SelectCursorElement(true, false);
					});
				}
				XUiC_MessageBoxWindowGroup.ShowOk(xui, text, text2, text3, action, false, false, true);
				return;
			}
			if (CS$<>8__locals1.gsi.GetValue(GameInfoBool.IsPasswordProtected))
			{
				XUiC_ServerPasswordWindow.OpenPasswordWindow(CS$<>8__locals1.<>4__this.xui, false, ServerInfoCache.Instance.GetPassword(CS$<>8__locals1.gsi), false, new Action<string>(CS$<>8__locals1.<>4__this.connectToServer), delegate
				{
				});
				return;
			}
			CS$<>8__locals1.<>4__this.connectToServer("");
		}, -1f, false, null);
	}

	// Token: 0x06006C1D RID: 27677 RVA: 0x002A7820 File Offset: 0x002A5A20
	[PublicizedFrom(EAccessModifier.Private)]
	public void connectToServer(string _password)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo != null)
		{
			ServerInfoCache.Instance.SavePassword(SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo, _password);
		}
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		SingletonMonoBehaviour<ConnectionManager>.Instance.LastJoinSource = "Server Browser";
		SingletonMonoBehaviour<ConnectionManager>.Instance.Connect(SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo);
	}

	// Token: 0x06006C1E RID: 27678 RVA: 0x002A788D File Offset: 0x002A5A8D
	[XuiBindEvent("OnFilterChanged", "serverFilters")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnFilterValueChanged(IServerBrowserFilterControl _sender)
	{
		this.serversList.SetFilter(_sender.GetFilter());
		this.IsDirty = true;
	}

	// Token: 0x06006C1F RID: 27679 RVA: 0x002A78A7 File Offset: 0x002A5AA7
	[PublicizedFrom(EAccessModifier.Private)]
	public bool anyFilterSet()
	{
		return this.serversList != null && this.serversList.GetActiveFilterCount() > 0;
	}

	// Token: 0x06006C20 RID: 27680 RVA: 0x002A78C1 File Offset: 0x002A5AC1
	[XuiBindEvent("OnPress", "btnShowFilters")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ShowFiltersButton_OnPress(XUiController _sender, int _mouseButton)
	{
		this.showFilters();
	}

	// Token: 0x06006C21 RID: 27681 RVA: 0x002A78CC File Offset: 0x002A5ACC
	[PublicizedFrom(EAccessModifier.Private)]
	public void showFilters()
	{
		if (ServerListManager.Instance.IsPrefilteredSearch)
		{
			ServerListManager.Instance.StopSearch();
		}
		this.ShowingFilters = true;
		this.serverFilters.GetChildByType<XUiC_TabSelector>().SelectedTabIndex = 0;
		if (!ServerListManager.Instance.IsPrefilteredSearch)
		{
			this.xui.playerUI.CursorController.SetNavigationLockView(this.serverFilters.ViewComponent, this.serverFilters.GetInitialSelectedElement());
		}
	}

	// Token: 0x06006C22 RID: 27682 RVA: 0x002A7940 File Offset: 0x002A5B40
	public override void OnOpen()
	{
		this.IsDirty = true;
		base.OnOpen();
		this.windowGroup.isEscClosable = false;
		ServerListManager.Instance.RegisterGameServerFoundCallback(new GameServerFoundCallback(this.onGameServerFoundCallback), new MaxResultsReachedCallback(this.maxResultsCallback), new ServerSearchErrorCallback(this.serverSearchErrorCallback));
		this.btnConnect.ViewComponent.Enabled = false;
		if (ServerListManager.Instance.IsPrefilteredSearch)
		{
			this.showFilters();
			return;
		}
		ServerListManager.Instance.StartSearch(null);
		this.ShowingFilters = false;
		base.GetChildById("btnBack").SelectCursorElement(false, false);
	}

	// Token: 0x06006C23 RID: 27683 RVA: 0x002A79DD File Offset: 0x002A5BDD
	public override void OnClose()
	{
		base.OnClose();
		XUiC_MultiplayerPrivilegeNotification.Close();
		ServerListManager.Instance.Disconnect();
	}

	// Token: 0x06006C24 RID: 27684 RVA: 0x002A79F4 File Offset: 0x002A5BF4
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (!PermissionsManager.IsMultiplayerAllowed() && this.xui.playerUI.windowManager.IsWindowOpen(this.windowGroup.Id))
		{
			this.CloseBrowser();
		}
		if (this.xui.playerUI.playerInput == null)
		{
			return;
		}
		if (XUiUtils.HotkeysAllowedFor(this.children[0].ViewComponent, false) && this.xui.playerUI.playerInput.GUIActions.Apply.WasPressed && this.btnConnect.ViewComponent.Enabled)
		{
			this.BtnConnect_OnPressed(null, 0);
		}
	}

	// Token: 0x06006C25 RID: 27685 RVA: 0x002A7A9E File Offset: 0x002A5C9E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void close()
	{
		this.handleBackOrEscape();
	}

	// Token: 0x06006C26 RID: 27686 RVA: 0x002A7AA8 File Offset: 0x002A5CA8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void onDirtyUpdate()
	{
		base.onDirtyUpdate();
		if (!this.filtersHiddenRefreshRequired)
		{
			return;
		}
		this.filtersHiddenRefreshRequired = false;
		if (ServerListManager.Instance.IsPrefilteredSearch)
		{
			base.GetChildById("btnBack").SelectCursorElement(true, false);
			return;
		}
		base.GetChildById("btnShowFilters").SelectCursorElement(true, false);
	}

	// Token: 0x06006C27 RID: 27687 RVA: 0x002A7AFE File Offset: 0x002A5CFE
	[PublicizedFrom(EAccessModifier.Private)]
	public void onGameServerDetailsCallback(bool _success, string _message, GameServerInfo _info)
	{
		if (!_success)
		{
			return;
		}
		this.serversList.SetAllChildrenDirty();
		XUiC_ServersList.ListEntry selectedEntryData = this.serversList.SelectedEntryData;
		if (_info.Equals((selectedEntryData != null) ? selectedEntryData.GameServerInfo : null))
		{
			this.serverInfo.SetServerInfo(_info);
		}
	}

	// Token: 0x06006C28 RID: 27688 RVA: 0x002A7B3C File Offset: 0x002A5D3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void onGameServerFoundCallback(IPlatform _owner, GameServerInfo _gameServerInfo, EServerRelationType _source)
	{
		if (!(_gameServerInfo.AllowsCrossplay ? PermissionsManager.IsCrossplayAllowed() : _gameServerInfo.PlayGroup.IsCurrent()))
		{
			return;
		}
		if (Submission.Enabled && !_gameServerInfo.IsCompatibleVersion)
		{
			return;
		}
		if (_gameServerInfo.IsDedicated)
		{
			this.serversList.AddGameServer(_gameServerInfo, _source);
			this.IsDirty = true;
			return;
		}
		string value = _gameServerInfo.GetValue(GameInfoString.CombinedPrimaryId);
		string value2 = _gameServerInfo.GetValue(GameInfoString.CombinedNativeId);
		if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(value2))
		{
			this.serversList.AddGameServer(_gameServerInfo, _source);
			this.IsDirty = true;
			return;
		}
		PlatformUserIdentifierAbs platformUserIdentifierAbs = PlatformUserIdentifierAbs.FromCombinedString(value, true);
		PlatformUserIdentifierAbs platformUserIdentifierAbs2 = PlatformUserIdentifierAbs.FromCombinedString(value2, true);
		ThreadManager.StartCoroutine(this.resolveBlocksAndAddServerCoroutine(platformUserIdentifierAbs, platformUserIdentifierAbs2, _gameServerInfo, _source));
	}

	// Token: 0x06006C29 RID: 27689 RVA: 0x002A7BEC File Offset: 0x002A5DEC
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator resolveBlocksAndAddServerCoroutine(PlatformUserIdentifierAbs _hostPrimaryId, PlatformUserIdentifierAbs _hostNativeId, GameServerInfo _gameServerInfo, EServerRelationType _source)
	{
		IPlatformUserData userData = PlatformUserManager.GetOrCreate(_hostPrimaryId);
		userData.NativeId = _hostNativeId;
		userData.MarkBlockedStateChanged();
		yield return PlatformUserManager.ResolveUserBlockedCoroutine(userData);
		if (userData.Blocked[EBlockType.Play].IsBlocked())
		{
			yield break;
		}
		this.serversList.AddGameServer(_gameServerInfo, _source);
		this.IsDirty = true;
		yield break;
	}

	// Token: 0x06006C2A RID: 27690 RVA: 0x002A7C18 File Offset: 0x002A5E18
	[PublicizedFrom(EAccessModifier.Private)]
	public void maxResultsCallback(IPlatform _sourcePlatform, bool _maxReached, int _limit)
	{
		this.maxSearchResultsReached = _maxReached;
		this.searchResultLimit = _limit;
		this.IsDirty = true;
	}

	// Token: 0x06006C2B RID: 27691 RVA: 0x002A7C2F File Offset: 0x002A5E2F
	[PublicizedFrom(EAccessModifier.Private)]
	public void serverSearchErrorCallback(string _message)
	{
		XUiC_MessageBoxWindowGroup.ShowOk(this.xui, Localization.Get("xuiServerBrowserSearchErrorTitle", false, null), _message, "", null, false, false, true);
	}

	// Token: 0x06006C2C RID: 27692 RVA: 0x002A7C52 File Offset: 0x002A5E52
	[XuiBindEvent("ListEntryDoubleClicked", "serversList")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ServersList_OnEntryDoubleClicked(XUiC_List<XUiC_ServersList.ListEntry> _list, XUiC_ServersList.ListEntry _entry)
	{
		if (PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard && this.serversList.SelectedEntryIndex >= 0)
		{
			this.BtnConnect_OnPressed(this, -1);
		}
	}

	// Token: 0x06006C2D RID: 27693 RVA: 0x002A7C7C File Offset: 0x002A5E7C
	[XuiBindEvent("SelectionChanged", "serversList")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ServersList_OnSelectionChanged(XUiC_List<XUiC_ServersList.ListEntry> _list, XUiC_ServersList.ListEntry _previousEntry, XUiC_ServersList.ListEntry _newEntry)
	{
		bool flag = _newEntry != null;
		GameServerInfo gameServerInfo = (flag ? _newEntry.GameServerInfo : null);
		this.btnConnect.ViewComponent.Enabled = flag && gameServerInfo.IsCompatibleVersion;
		this.serverInfo.SetServerInfo(gameServerInfo);
		if (flag)
		{
			ServerInformationTcpClient.RequestRules(gameServerInfo, false, new ServerInformationTcpClient.RulesRequestDone(this.onGameServerDetailsCallback));
		}
	}

	// Token: 0x06006C2E RID: 27694 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[XuiBindEvent("CountsChanged", "serversList")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void ServersList_OnCountsChanged()
	{
		this.IsDirty = true;
	}

	// Token: 0x06006C2F RID: 27695 RVA: 0x002A7CDC File Offset: 0x002A5EDC
	[PublicizedFrom(EAccessModifier.Private)]
	public void handleBackOrEscape()
	{
		if (ServerListManager.Instance.IsPrefilteredSearch)
		{
			if (this.ShowingFilters)
			{
				this.CloseBrowser();
				return;
			}
			this.maxSearchResultsReached = false;
			this.serversList.RebuildList(false);
			this.showFilters();
			this.btnConnect.ViewComponent.Enabled = false;
			return;
		}
		else
		{
			if (this.ShowingFilters)
			{
				this.serverFilters.CloseFilters();
				base.GetChildById("btnShowFilters").SelectCursorElement(true, false);
				return;
			}
			this.CloseBrowser();
			return;
		}
	}

	// Token: 0x06006C30 RID: 27696 RVA: 0x0008AB2F File Offset: 0x00088D2F
	public void CloseBrowser()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		this.xui.playerUI.windowManager.Open(XUiC_MainMenu.ID, true);
	}

	// Token: 0x040052C4 RID: 21188
	public static string ID = "";

	// Token: 0x040052C5 RID: 21189
	[XuiBindComponent("btnConnect", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnConnect;

	// Token: 0x040052C6 RID: 21190
	[XuiBindComponent("btnDirectConnect", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button[] btnDirectConnect;

	// Token: 0x040052C7 RID: 21191
	[XuiBindComponent("btnShowFilters", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnShowFilters;

	// Token: 0x040052C8 RID: 21192
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ServersList serversList;

	// Token: 0x040052C9 RID: 21193
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ServerFilters serverFilters;

	// Token: 0x040052CA RID: 21194
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ServerInfo serverInfo;

	// Token: 0x040052CB RID: 21195
	[PublicizedFrom(EAccessModifier.Private)]
	public bool maxSearchResultsReached;

	// Token: 0x040052CC RID: 21196
	[PublicizedFrom(EAccessModifier.Private)]
	public int searchResultLimit;

	// Token: 0x040052CD RID: 21197
	[PublicizedFrom(EAccessModifier.Private)]
	public bool showingFilters;

	// Token: 0x040052CE RID: 21198
	[PublicizedFrom(EAccessModifier.Private)]
	public bool filtersHiddenRefreshRequired;
}
