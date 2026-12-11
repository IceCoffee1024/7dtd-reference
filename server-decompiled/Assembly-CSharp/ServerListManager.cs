using System;
using System.Collections.Generic;
using Platform;
using UnityEngine;

// Token: 0x020008B2 RID: 2226
public class ServerListManager
{
	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x0600400E RID: 16398 RVA: 0x001934B8 File Offset: 0x001916B8
	public static ServerListManager Instance
	{
		get
		{
			ServerListManager serverListManager;
			if ((serverListManager = ServerListManager.instance) == null)
			{
				serverListManager = (ServerListManager.instance = new ServerListManager());
			}
			return serverListManager;
		}
	}

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x0600400F RID: 16399 RVA: 0x001934CE File Offset: 0x001916CE
	// (set) Token: 0x06004010 RID: 16400 RVA: 0x001934D6 File Offset: 0x001916D6
	public bool IsRefreshing
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x06004011 RID: 16401 RVA: 0x001934DF File Offset: 0x001916DF
	// (set) Token: 0x06004012 RID: 16402 RVA: 0x001934E7 File Offset: 0x001916E7
	public bool IsPrefilteredSearch
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06004013 RID: 16403 RVA: 0x001934F0 File Offset: 0x001916F0
	public void StartSearch(List<IServerListInterface.ServerFilter> _activeFilters)
	{
		this.IsRefreshing = true;
		foreach (IServerListInterface serverListInterface in this.serverLists)
		{
			serverListInterface.StartSearch(_activeFilters);
		}
	}

	// Token: 0x06004014 RID: 16404 RVA: 0x00193548 File Offset: 0x00191748
	public void StopSearch()
	{
		this.IsRefreshing = false;
		foreach (IServerListInterface serverListInterface in this.serverLists)
		{
			serverListInterface.StopSearch();
		}
	}

	// Token: 0x06004015 RID: 16405 RVA: 0x001935A0 File Offset: 0x001917A0
	[PublicizedFrom(EAccessModifier.Private)]
	public ServerListManager()
	{
		if (GameManager.IsDedicatedServer)
		{
			return;
		}
		Application.wantsToQuit += delegate
		{
			this.Disconnect();
			return true;
		};
		IList<IServerListInterface> serverListInterfaces = PlatformManager.MultiPlatform.ServerListInterfaces;
		if (serverListInterfaces != null)
		{
			this.serverLists.AddRange(serverListInterfaces);
		}
		using (List<IServerListInterface>.Enumerator enumerator = this.serverLists.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsPrefiltered)
				{
					this.IsPrefilteredSearch = true;
				}
			}
		}
	}

	// Token: 0x06004016 RID: 16406 RVA: 0x00193640 File Offset: 0x00191840
	public void RegisterAdditionalServerList(IServerListInterface _serverList)
	{
		this.serverLists.Add(_serverList);
		if (_serverList.IsPrefiltered)
		{
			this.IsPrefilteredSearch = true;
		}
	}

	// Token: 0x06004017 RID: 16407 RVA: 0x00193660 File Offset: 0x00191860
	public void Disconnect()
	{
		foreach (IServerListInterface serverListInterface in this.serverLists)
		{
			serverListInterface.Disconnect();
		}
		this.IsRefreshing = false;
	}

	// Token: 0x06004018 RID: 16408 RVA: 0x001936B8 File Offset: 0x001918B8
	public void RegisterGameServerFoundCallback(GameServerFoundCallback _serverFound, MaxResultsReachedCallback _maxResultsCallback, ServerSearchErrorCallback _errorCallback)
	{
		foreach (IServerListInterface serverListInterface in this.serverLists)
		{
			serverListInterface.RegisterGameServerFoundCallback(_serverFound, _maxResultsCallback, _errorCallback);
		}
	}

	// Token: 0x040033F7 RID: 13303
	[PublicizedFrom(EAccessModifier.Private)]
	public static ServerListManager instance;

	// Token: 0x040033FA RID: 13306
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<IServerListInterface> serverLists = new List<IServerListInterface>();
}
