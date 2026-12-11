using System;
using System.Collections;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

namespace Platform.Steam
{
	// Token: 0x02001D01 RID: 7425
	public abstract class LobbyListAbs : IServerListInterface
	{
		// Token: 0x0600DBA5 RID: 56229 RVA: 0x004E9169 File Offset: 0x004E7369
		[PublicizedFrom(EAccessModifier.Protected)]
		public LobbyListAbs()
		{
			if (GameManager.IsDedicatedServer)
			{
				return;
			}
			Application.wantsToQuit += this.OnApplicationQuit;
		}

		// Token: 0x17001BE8 RID: 7144
		// (get) Token: 0x0600DBA6 RID: 56230 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsPrefiltered
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600DBA7 RID: 56231
		public abstract void Init(IPlatform _owner);

		// Token: 0x0600DBA8 RID: 56232 RVA: 0x004E918B File Offset: 0x004E738B
		public void RegisterGameServerFoundCallback(GameServerFoundCallback _serverFound, MaxResultsReachedCallback _maxResultsCallback, ServerSearchErrorCallback _errorCallback)
		{
			this.gameServerFoundCallback = _serverFound;
		}

		// Token: 0x17001BE9 RID: 7145
		// (get) Token: 0x0600DBA9 RID: 56233 RVA: 0x004E9194 File Offset: 0x004E7394
		public bool IsRefreshing
		{
			get
			{
				return this.isRefreshing;
			}
		}

		// Token: 0x0600DBAA RID: 56234
		public abstract void StartSearch(IList<IServerListInterface.ServerFilter> _activeFilters);

		// Token: 0x0600DBAB RID: 56235
		public abstract void StopSearch();

		// Token: 0x0600DBAC RID: 56236 RVA: 0x004E919C File Offset: 0x004E739C
		public virtual void Disconnect()
		{
			this.StopSearch();
			this.gameServerFoundCallback = null;
		}

		// Token: 0x0600DBAD RID: 56237 RVA: 0x000883A8 File Offset: 0x000865A8
		public void GetSingleServerDetails(GameServerInfo _serverInfo, EServerRelationType _relation, GameServerFoundCallback _callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DBAE RID: 56238 RVA: 0x004E91AB File Offset: 0x004E73AB
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual bool OnApplicationQuit()
		{
			this.Disconnect();
			return true;
		}

		// Token: 0x0600DBAF RID: 56239 RVA: 0x004E91B4 File Offset: 0x004E73B4
		[PublicizedFrom(EAccessModifier.Protected)]
		public IEnumerator restartRefreshCo(float _delay)
		{
			yield return new WaitForSeconds(_delay);
			this.StartSearch(null);
			yield break;
		}

		// Token: 0x0600DBB0 RID: 56240 RVA: 0x004E91CC File Offset: 0x004E73CC
		[PublicizedFrom(EAccessModifier.Protected)]
		public void ParseLobbyData(CSteamID _lobbyId, EServerRelationType _source)
		{
			if (this.gameServerFoundCallback == null)
			{
				return;
			}
			GameServerInfo gameServerInfo = new GameServerInfo
			{
				IsLobby = true
			};
			int lobbyDataCount = SteamMatchmaking.GetLobbyDataCount(_lobbyId);
			for (int i = 0; i < lobbyDataCount; i++)
			{
				string text;
				string text2;
				if (SteamMatchmaking.GetLobbyDataByIndex(_lobbyId, i, out text, 100, out text2, 200))
				{
					gameServerInfo.ParseAny(text, text2);
				}
			}
			if (PlatformManager.CrossplatformPlatform == null)
			{
				gameServerInfo.SetValue(GameInfoString.UniqueId, gameServerInfo.GetValue(GameInfoString.SteamID));
			}
			gameServerInfo.IsFriends = _source == EServerRelationType.Friends;
			this.gameServerFoundCallback(this.owner, gameServerInfo, _source);
		}

		// Token: 0x0400A6A4 RID: 42660
		[PublicizedFrom(EAccessModifier.Protected)]
		public IPlatform owner;

		// Token: 0x0400A6A5 RID: 42661
		[PublicizedFrom(EAccessModifier.Protected)]
		public GameServerFoundCallback gameServerFoundCallback;

		// Token: 0x0400A6A6 RID: 42662
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool isRefreshing;
	}
}
