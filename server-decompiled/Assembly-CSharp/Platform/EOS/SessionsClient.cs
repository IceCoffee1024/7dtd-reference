using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BhvrAnalyticsServices.Interfaces;
using Epic.OnlineServices;
using Epic.OnlineServices.Sessions;
using Services;
using Services.Analytics.GameLog;
using UnityEngine;

namespace Platform.EOS
{
	// Token: 0x02001D92 RID: 7570
	public class SessionsClient : IServerListInterface
	{
		// Token: 0x17001C91 RID: 7313
		// (get) Token: 0x0600DFE3 RID: 57315 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool IsPrefiltered
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600DFE4 RID: 57316 RVA: 0x004FA2E8 File Offset: 0x004F84E8
		public SessionsClient()
		{
			this.compatibilityVersionString = Constants.cVersionInformation.SerializableString;
			this.compatibilityVersionString = this.compatibilityVersionString.Substring(0, this.compatibilityVersionString.LastIndexOf('.') + 1);
		}

		// Token: 0x0600DFE5 RID: 57317 RVA: 0x004FA34D File Offset: 0x004F854D
		public void Init(IPlatform _owner)
		{
			this.owner = _owner;
			this.owner.Api.ClientApiInitialized += this.apiInitialized;
		}

		// Token: 0x0600DFE6 RID: 57318 RVA: 0x004FA374 File Offset: 0x004F8574
		[PublicizedFrom(EAccessModifier.Private)]
		public void apiInitialized()
		{
			object lockObject = AntiCheatCommon.LockObject;
			lock (lockObject)
			{
				this.sessionsInterface = ((Api)this.owner.Api).PlatformInterface.GetSessionsInterface();
			}
		}

		// Token: 0x0600DFE7 RID: 57319 RVA: 0x004FA3D0 File Offset: 0x004F85D0
		public void RegisterGameServerFoundCallback(GameServerFoundCallback _serverFound, MaxResultsReachedCallback _maxResultsCallback, ServerSearchErrorCallback _sessionSearchErrorCallback)
		{
			this.gameServerFoundCallback = _serverFound;
			this.maxResultsCallback = _maxResultsCallback;
			this.sessionSearchErrorCallback = _sessionSearchErrorCallback;
		}

		// Token: 0x17001C92 RID: 7314
		// (get) Token: 0x0600DFE8 RID: 57320 RVA: 0x004FA3E7 File Offset: 0x004F85E7
		public bool IsRefreshing
		{
			get
			{
				return this.refreshingSearchTypes.Count > 0;
			}
		}

		// Token: 0x0600DFE9 RID: 57321 RVA: 0x004FA3F8 File Offset: 0x004F85F8
		public void StartSearch(IList<IServerListInterface.ServerFilter> _activeFilters)
		{
			if (!this.pingCoroutineStarted)
			{
				ThreadManager.StartCoroutine(this.getServerPingsCo());
			}
			EosHelpers.AssertMainThread("SeCl.Start");
			bool flag = PermissionsManager.IsCrossplayAllowed();
			List<IServerListInterface.ServerFilter> list = new List<IServerListInterface.ServerFilter>();
			bool? flag2 = null;
			foreach (IServerListInterface.ServerFilter serverFilter in _activeFilters)
			{
				if (serverFilter.Name.ContainsCaseInsensitive(GameInfoString.PlayGroup.ToStringCached<GameInfoString>()))
				{
					Log.Error("[EOS] Play group should not be filterable by the user. It is for internal use only. Ignoring.");
				}
				else if (serverFilter.Name.ContainsCaseInsensitive(GameInfoBool.AllowCrossplay.ToStringCached<GameInfoBool>()))
				{
					flag2 = new bool?(serverFilter.BoolValue);
				}
				else
				{
					list.Add(serverFilter);
				}
			}
			if (flag)
			{
				if (flag2 != null)
				{
					this.<StartSearch>g__AddCrossplayFiltersAndSearch|15_0(list, flag2.Value);
					return;
				}
				List<IServerListInterface.ServerFilter> list2 = new List<IServerListInterface.ServerFilter>(list);
				this.<StartSearch>g__AddCrossplayFiltersAndSearch|15_0(list, false);
				this.<StartSearch>g__AddCrossplayFiltersAndSearch|15_0(list2, true);
				return;
			}
			else
			{
				bool? flag3 = flag2;
				bool flag4 = true;
				if ((flag3.GetValueOrDefault() == flag4) & (flag3 != null))
				{
					Log.Warning("[EOS] Active filter set for servers that allow crossplay, but client does not have crossplay permissions. No work to do.");
					return;
				}
				this.<StartSearch>g__AddCrossplayFiltersAndSearch|15_0(list, false);
				return;
			}
		}

		// Token: 0x0600DFEA RID: 57322 RVA: 0x004FA51C File Offset: 0x004F871C
		[PublicizedFrom(EAccessModifier.Private)]
		public void StartSearchInternal(IList<IServerListInterface.ServerFilter> _activeFilters, SessionsClient.ESessionSearchType searchType)
		{
			CreateSessionSearchOptions createSessionSearchOptions = new CreateSessionSearchOptions
			{
				MaxSearchResults = 200U
			};
			object obj = AntiCheatCommon.LockObject;
			SessionSearch sessionSearch;
			Result result;
			lock (obj)
			{
				result = this.sessionsInterface.CreateSessionSearch(ref createSessionSearchOptions, out sessionSearch);
			}
			if (result != Result.Success)
			{
				ServerSearchErrorCallback serverSearchErrorCallback = this.sessionSearchErrorCallback;
				if (serverSearchErrorCallback != null)
				{
					serverSearchErrorCallback(Localization.Get("xuiServerBrowserSearchErrorEOS", false, null));
				}
				Log.Error("[EOS] Failed creating sessions search: " + result.ToStringCached<Result>());
				return;
			}
			if (!this.setSearchParameters(sessionSearch, _activeFilters))
			{
				obj = AntiCheatCommon.LockObject;
				lock (obj)
				{
					sessionSearch.Release();
				}
				return;
			}
			MicroStopwatch microStopwatch = new MicroStopwatch(true);
			Log.Out(string.Format("[EOS] Starting session search with {0} filters", _activeFilters.Count));
			SessionSearchFindOptions sessionSearchFindOptions = new SessionSearchFindOptions
			{
				LocalUserId = ((UserIdentifierEos)this.owner.User.PlatformUserId).ProductUserId
			};
			this.refreshingSearchTypes.Add(searchType);
			obj = AntiCheatCommon.LockObject;
			lock (obj)
			{
				sessionSearch.Find(ref sessionSearchFindOptions, new SessionsClient.SessionSearchArgs(sessionSearch, microStopwatch, this.gameServerFoundCallback, EServerRelationType.Internet, false, true, searchType, _activeFilters), new SessionSearchOnFindCallback(this.searchFinishedCallback));
			}
		}

		// Token: 0x0600DFEB RID: 57323 RVA: 0x004FA6A4 File Offset: 0x004F88A4
		public void StopSearch()
		{
			this.refreshingSearchTypes.Clear();
			this.serverPingsToGet.Clear();
		}

		// Token: 0x0600DFEC RID: 57324 RVA: 0x004FA6BC File Offset: 0x004F88BC
		public void Disconnect()
		{
			this.StopSearch();
			this.gameServerFoundCallback = null;
			this.maxResultsCallback = null;
		}

		// Token: 0x0600DFED RID: 57325 RVA: 0x004FA6D4 File Offset: 0x004F88D4
		public void GetSingleServerDetails(GameServerInfo _serverInfo, EServerRelationType _relation, GameServerFoundCallback _callback)
		{
			string value = _serverInfo.GetValue(GameInfoString.UniqueId);
			if (string.IsNullOrEmpty(value))
			{
				Log.Error("[EOS] No session to search for in server info");
				_callback(this.owner, null, _relation);
				return;
			}
			EosHelpers.AssertMainThread("SeCl.Single");
			CreateSessionSearchOptions createSessionSearchOptions = new CreateSessionSearchOptions
			{
				MaxSearchResults = 200U
			};
			object obj = AntiCheatCommon.LockObject;
			SessionSearch sessionSearch;
			Result result;
			lock (obj)
			{
				result = this.sessionsInterface.CreateSessionSearch(ref createSessionSearchOptions, out sessionSearch);
			}
			if (result != Result.Success)
			{
				Log.Error("[EOS] Failed creating sessions search: " + result.ToStringCached<Result>());
				_callback(this.owner, null, _relation);
				return;
			}
			SessionSearchSetSessionIdOptions sessionSearchSetSessionIdOptions = new SessionSearchSetSessionIdOptions
			{
				SessionId = value
			};
			obj = AntiCheatCommon.LockObject;
			lock (obj)
			{
				result = sessionSearch.SetSessionId(ref sessionSearchSetSessionIdOptions);
			}
			if (result != Result.Success)
			{
				Log.Error("[EOS] Failed setting search session: " + result.ToStringCached<Result>());
				sessionSearch.Release();
				_callback(this.owner, null, _relation);
				return;
			}
			MicroStopwatch microStopwatch = new MicroStopwatch(true);
			SessionSearchFindOptions sessionSearchFindOptions = new SessionSearchFindOptions
			{
				LocalUserId = ((UserIdentifierEos)this.owner.User.PlatformUserId).ProductUserId
			};
			this.refreshingSearchTypes.Add(SessionsClient.ESessionSearchType.Single);
			obj = AntiCheatCommon.LockObject;
			lock (obj)
			{
				sessionSearch.Find(ref sessionSearchFindOptions, new SessionsClient.SessionSearchArgs(sessionSearch, microStopwatch, _callback, _relation, true, false, SessionsClient.ESessionSearchType.Single, null), new SessionSearchOnFindCallback(this.searchFinishedCallback));
			}
		}

		// Token: 0x0600DFEE RID: 57326 RVA: 0x004FA8A4 File Offset: 0x004F8AA4
		[PublicizedFrom(EAccessModifier.Private)]
		public bool setSearchParameters(SessionSearch _searchHandle, IList<IServerListInterface.ServerFilter> _activeFilters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.setSingleSearchParameter(_searchHandle, stringBuilder, GameInfoString.ServerVersion.ToStringCached<GameInfoString>(), AttributeType.String, ComparisonOp.Contains, ":", 0, false, this.compatibilityVersionString))
			{
				return false;
			}
			string matchmakingGroupTag = SessionsHost.GetMatchmakingGroupTag(PlatformManager.MultiPlatform.User.GetMatchmakingGroup());
			this.setSingleSearchParameter(_searchHandle, stringBuilder, SessionsInterface.SEARCH_BUCKET_ID, AttributeType.String, ComparisonOp.Equal, "=", 0, false, matchmakingGroupTag);
			if (_activeFilters.Count == 0)
			{
				Log.Warning("[EOS] Session search started without any filters from: " + StackTraceUtility.ExtractStackTrace());
				return this.setSingleSearchParameter(_searchHandle, stringBuilder, GameInfoString.LevelName.ToStringCached<GameInfoString>(), AttributeType.String, ComparisonOp.Contains, ":", 0, false, "");
			}
			foreach (IServerListInterface.ServerFilter serverFilter in _activeFilters)
			{
				bool flag;
				switch (serverFilter.Type)
				{
				case IServerListInterface.ServerFilter.EServerFilterType.Any:
					continue;
				case IServerListInterface.ServerFilter.EServerFilterType.BoolValue:
				{
					string text = string.Concat(new string[]
					{
						",",
						serverFilter.Name,
						"=",
						serverFilter.BoolValue ? "1" : "0",
						","
					});
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, "-BoolValues-", AttributeType.String, ComparisonOp.Contains, ":", 0, false, text);
					break;
				}
				case IServerListInterface.ServerFilter.EServerFilterType.IntValue:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.Int64, ComparisonOp.Equal, "=", serverFilter.IntMinValue, false, null);
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.IntNotValue:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.Int64, ComparisonOp.Notequal, "!=", serverFilter.IntMinValue, false, null);
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.IntMin:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.Int64, ComparisonOp.Greaterthanorequal, ">=", serverFilter.IntMinValue, false, null);
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.IntMax:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.Int64, ComparisonOp.Lessthanorequal, "<=", serverFilter.IntMaxValue, false, null);
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.IntRange:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.Int64, ComparisonOp.Greaterthanorequal, ">=", serverFilter.IntMinValue, false, null);
					if (flag)
					{
						flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.Int64, ComparisonOp.Lessthanorequal, "<=", serverFilter.IntMaxValue, false, null);
					}
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.StringValue:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.String, ComparisonOp.Contains, "=", 0, false, "~$#$~" + serverFilter.StringNeedle.ToLowerInvariant());
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.StringContains:
					flag = this.setSingleSearchParameter(_searchHandle, stringBuilder, serverFilter.Name, AttributeType.String, ComparisonOp.Contains, ":", 0, false, serverFilter.StringNeedle.ToLowerInvariant());
					break;
				default:
					throw new ArgumentOutOfRangeException("Type", serverFilter.Type, null);
				}
				if (!flag)
				{
					return false;
				}
			}
			string text2 = "[EOS] Session search filters: ";
			StringBuilder stringBuilder2 = stringBuilder;
			Log.Out(text2 + ((stringBuilder2 != null) ? stringBuilder2.ToString() : null));
			return true;
		}

		// Token: 0x0600DFEF RID: 57327 RVA: 0x004FAB98 File Offset: 0x004F8D98
		[PublicizedFrom(EAccessModifier.Private)]
		public bool setSingleSearchParameter(SessionSearch _searchHandle, StringBuilder _sb, string _key, AttributeType _type, ComparisonOp _comparison, string _comparisonString, int _intValue = 0, bool _boolValue = false, string _stringValue = null)
		{
			AttributeDataValue attributeDataValue;
			switch (_type)
			{
			case AttributeType.Boolean:
				attributeDataValue = new bool?(_boolValue);
				break;
			case AttributeType.Int64:
				attributeDataValue = new long?((long)_intValue);
				break;
			case AttributeType.Double:
				throw new NotSupportedException("[EOS] Session attribute search type Double not supported!");
			case AttributeType.String:
				attributeDataValue = _stringValue;
				break;
			default:
				throw new ArgumentOutOfRangeException("_type", _type, null);
			}
			AttributeDataValue attributeDataValue2 = attributeDataValue;
			SessionSearchSetParameterOptions sessionSearchSetParameterOptions = new SessionSearchSetParameterOptions
			{
				Parameter = new AttributeData?(new AttributeData
				{
					Key = _key,
					Value = attributeDataValue2
				}),
				ComparisonOp = _comparison
			};
			object lockObject = AntiCheatCommon.LockObject;
			Result result;
			lock (lockObject)
			{
				result = _searchHandle.SetParameter(ref sessionSearchSetParameterOptions);
			}
			string text;
			switch (_type)
			{
			case AttributeType.Boolean:
				text = _boolValue.ToString();
				break;
			case AttributeType.Int64:
				text = _intValue.ToString();
				break;
			case AttributeType.Double:
				throw new NotSupportedException("[EOS] Session attribute search type Double not supported!");
			case AttributeType.String:
				text = "\"" + _stringValue + "\"";
				break;
			default:
				throw new ArgumentOutOfRangeException("_type", _type, null);
			}
			string text2 = text;
			if (result != Result.Success)
			{
				Log.Error(string.Concat(new string[]
				{
					"[EOS] Failed setting search param '",
					_key,
					"' to '",
					text2,
					"': ",
					result.ToStringCached<Result>()
				}));
			}
			_sb.Append(_key);
			_sb.Append(_comparisonString);
			_sb.Append(text2);
			_sb.Append(", ");
			return result == Result.Success;
		}

		// Token: 0x0600DFF0 RID: 57328 RVA: 0x004FAD50 File Offset: 0x004F8F50
		[PublicizedFrom(EAccessModifier.Private)]
		public void searchFinishedCallback(ref SessionSearchFindCallbackInfo _callbackData)
		{
			SessionsClient.SessionSearchArgs sessionSearchArgs = (SessionsClient.SessionSearchArgs)_callbackData.ClientData;
			sessionSearchArgs.Stopwatch.Stop();
			Log.Out(string.Format("[EOS] Search took: {0} ms", sessionSearchArgs.Stopwatch.ElapsedMilliseconds));
			object obj;
			if (_callbackData.ResultCode != Result.Success)
			{
				if (!sessionSearchArgs.CallbackOnFailure)
				{
					Log.Error("[EOS] Failed searching sessions on backend: " + _callbackData.ResultCode.ToStringCached<Result>());
					ServerSearchErrorCallback serverSearchErrorCallback = this.sessionSearchErrorCallback;
					if (serverSearchErrorCallback != null)
					{
						serverSearchErrorCallback(Localization.Get("xuiServerBrowserSearchErrorEOS", false, null));
					}
				}
				obj = AntiCheatCommon.LockObject;
				lock (obj)
				{
					sessionSearchArgs.SearchHandle.Release();
				}
				if (sessionSearchArgs.UpdateRefreshing)
				{
					this.refreshingSearchTypes.Remove(sessionSearchArgs.SearchType);
				}
				if (sessionSearchArgs.CallbackOnFailure)
				{
					GameServerFoundCallback callback = sessionSearchArgs.Callback;
					if (callback == null)
					{
						return;
					}
					callback(this.owner, null, sessionSearchArgs.RelationType);
				}
				return;
			}
			SessionSearchGetSearchResultCountOptions sessionSearchGetSearchResultCountOptions = default(SessionSearchGetSearchResultCountOptions);
			obj = AntiCheatCommon.LockObject;
			uint searchResultCount;
			lock (obj)
			{
				searchResultCount = sessionSearchArgs.SearchHandle.GetSearchResultCount(ref sessionSearchGetSearchResultCountOptions);
			}
			if (sessionSearchArgs.SearchType != SessionsClient.ESessionSearchType.Single)
			{
				MaxResultsReachedCallback maxResultsReachedCallback = this.maxResultsCallback;
				if (maxResultsReachedCallback != null)
				{
					maxResultsReachedCallback(this.owner, searchResultCount >= 200U, 200);
				}
			}
			Log.Out("[EOS] Sessions received: " + searchResultCount.ToString());
			Api.EDebugLevel edebugLevel = Api.EDebugLevel.Off;
			string launchArgument = GameUtils.GetLaunchArgument("debugsessions");
			if (launchArgument != null)
			{
				edebugLevel = ((launchArgument == "verbose") ? Api.EDebugLevel.Verbose : Api.EDebugLevel.Normal);
			}
			List<string> list = null;
			List<Dictionary<string, string>> list2 = null;
			StringBuilder stringBuilder = null;
			if (edebugLevel != Api.EDebugLevel.Off)
			{
				list = new List<string>();
				list2 = new List<Dictionary<string, string>>();
				stringBuilder = new StringBuilder();
			}
			this.results.Clear();
			for (uint num = 0U; num < searchResultCount; num += 1U)
			{
				SessionSearchCopySearchResultByIndexOptions sessionSearchCopySearchResultByIndexOptions = new SessionSearchCopySearchResultByIndexOptions
				{
					SessionIndex = num
				};
				obj = AntiCheatCommon.LockObject;
				SessionDetails sessionDetails;
				Result result;
				lock (obj)
				{
					result = sessionSearchArgs.SearchHandle.CopySearchResultByIndex(ref sessionSearchCopySearchResultByIndexOptions, out sessionDetails);
				}
				if (result != Result.Success)
				{
					Log.Error(string.Format("[EOS] Failed getting session {0} data: {1}", num, result.ToStringCached<Result>()));
				}
				else
				{
					SessionDetailsCopyInfoOptions sessionDetailsCopyInfoOptions = default(SessionDetailsCopyInfoOptions);
					obj = AntiCheatCommon.LockObject;
					SessionDetailsInfo? sessionDetailsInfo;
					lock (obj)
					{
						result = sessionDetails.CopyInfo(ref sessionDetailsCopyInfoOptions, out sessionDetailsInfo);
					}
					if (result != Result.Success)
					{
						Log.Error(string.Format("[EOS] Failed getting session {0} data details: {1}", num, result.ToStringCached<Result>()));
						sessionDetails.Release();
					}
					else if (edebugLevel != Api.EDebugLevel.Off && !this.debugLogSessionInfo(num, sessionDetails, sessionDetailsInfo.Value, edebugLevel == Api.EDebugLevel.Verbose, stringBuilder, list, list2))
					{
						sessionDetails.Release();
					}
					else
					{
						GameServerInfo gameServerInfo = this.parseSession(sessionDetails, sessionDetailsInfo.Value);
						string text = sessionDetailsInfo.Value.OwnerServerClientId;
						sessionDetails.Release();
						if (this.matchesFilters(gameServerInfo, sessionSearchArgs.SearchFilters))
						{
							gameServerInfo.HasServerKey = text != null;
							this.results.AddSession(gameServerInfo);
						}
					}
				}
			}
			foreach (KeyValuePair<SessionsClient.SessionGrouping, SessionsClient.SessionsGroup> keyValuePair in this.results.SessionGroups)
			{
				SessionsClient.SessionGrouping sessionGrouping;
				SessionsClient.SessionsGroup sessionsGroup;
				keyValuePair.Deconstruct(out sessionGrouping, out sessionsGroup);
				SessionsClient.SessionsGroup sessionsGroup2 = sessionsGroup;
				int count = sessionsGroup2.Sessions.Count;
				if (count > 1)
				{
					GameServerInfo gameServerInfo2 = sessionsGroup2.Sessions[0];
					ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(new DuplicateServerSessionEventData(false, count, gameServerInfo2.HasServerKey, gameServerInfo2.IsDedicated, gameServerInfo2.GetValue(GameInfoString.IP), gameServerInfo2.GetValue(GameInfoInt.Port), gameServerInfo2.GetValue(GameInfoString.SessionId), gameServerInfo2.GetValue(GameInfoString.UniqueId), gameServerInfo2.GetValue(GameInfoString.GameHost)));
				}
				foreach (GameServerInfo gameServerInfo3 in sessionsGroup2.Sessions)
				{
					gameServerInfo3.SessionCount = count;
					GameServerFoundCallback callback2 = sessionSearchArgs.Callback;
					if (callback2 != null)
					{
						callback2(this.owner, gameServerInfo3, sessionSearchArgs.RelationType);
					}
					this.serverPingsToGet.Enqueue(gameServerInfo3);
				}
			}
			if (edebugLevel != Api.EDebugLevel.Off)
			{
				SessionsClient.debugWriteSessionsCsv(list, list2);
			}
			if (this.results.SessionGroups.Count == 0 && sessionSearchArgs.CallbackOnFailure)
			{
				GameServerFoundCallback callback3 = sessionSearchArgs.Callback;
				if (callback3 != null)
				{
					callback3(this.owner, null, sessionSearchArgs.RelationType);
				}
			}
			sessionSearchArgs.SearchHandle.Release();
			if (sessionSearchArgs.UpdateRefreshing)
			{
				this.refreshingSearchTypes.Remove(sessionSearchArgs.SearchType);
			}
			this.results.Clear();
		}

		// Token: 0x0600DFF1 RID: 57329 RVA: 0x004FB2A8 File Offset: 0x004F94A8
		[PublicizedFrom(EAccessModifier.Private)]
		public bool matchesFilters(GameServerInfo _gameServerInfo, IList<IServerListInterface.ServerFilter> _searchFilters)
		{
			SessionsClient.<>c__DisplayClass29_0 CS$<>8__locals1;
			CS$<>8__locals1._gameServerInfo = _gameServerInfo;
			if (_searchFilters == null)
			{
				return true;
			}
			foreach (IServerListInterface.ServerFilter serverFilter in _searchFilters)
			{
				switch (serverFilter.Type)
				{
				case IServerListInterface.ServerFilter.EServerFilterType.Any:
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.BoolValue:
					if (!SessionsClient.<matchesFilters>g__TestBoolInfo|29_0(serverFilter, ref CS$<>8__locals1))
					{
						return false;
					}
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.IntValue:
				case IServerListInterface.ServerFilter.EServerFilterType.IntNotValue:
				case IServerListInterface.ServerFilter.EServerFilterType.IntMin:
				case IServerListInterface.ServerFilter.EServerFilterType.IntMax:
				case IServerListInterface.ServerFilter.EServerFilterType.IntRange:
					if (!SessionsClient.<matchesFilters>g__TestIntInfo|29_1(serverFilter, ref CS$<>8__locals1))
					{
						return false;
					}
					break;
				case IServerListInterface.ServerFilter.EServerFilterType.StringValue:
				case IServerListInterface.ServerFilter.EServerFilterType.StringContains:
					if (!SessionsClient.<matchesFilters>g__TestStringInfo|29_2(serverFilter, ref CS$<>8__locals1))
					{
						return false;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException("Type", serverFilter.Type, null);
				}
			}
			return true;
		}

		// Token: 0x0600DFF2 RID: 57330 RVA: 0x004FB374 File Offset: 0x004F9574
		[PublicizedFrom(EAccessModifier.Private)]
		public GameServerInfo parseSession(SessionDetails _sessionDetails, SessionDetailsInfo _sessionDetailsInfo)
		{
			GameServerInfo gameServerInfo = new GameServerInfo();
			GameServerInfo gameServerInfo2 = gameServerInfo;
			OnlineSessionPermissionLevel permissionLevel = _sessionDetailsInfo.Settings.Value.PermissionLevel;
			int i;
			if (permissionLevel != OnlineSessionPermissionLevel.PublicAdvertised)
			{
				if (permissionLevel != OnlineSessionPermissionLevel.JoinViaPresence)
				{
					i = 0;
				}
				else
				{
					i = 1;
				}
			}
			else
			{
				i = 2;
			}
			gameServerInfo2.SetValue(GameInfoInt.ServerVisibility, i);
			gameServerInfo.SetValue(GameInfoString.SessionId, _sessionDetailsInfo.SessionId);
			gameServerInfo.SetValue(GameInfoInt.MaxPlayers, (int)_sessionDetailsInfo.Settings.Value.NumPublicConnections);
			gameServerInfo.SetValue(GameInfoInt.CurrentPlayers, (int)(_sessionDetailsInfo.Settings.Value.NumPublicConnections - _sessionDetailsInfo.NumOpenPublicConnections));
			gameServerInfo.SetValue(GameInfoString.IP, _sessionDetailsInfo.HostAddress);
			if (_sessionDetailsInfo.OwnerUserId != null)
			{
				gameServerInfo.SetValue(GameInfoString.CombinedPrimaryId, UserIdentifierEos.CreateCombinedString(_sessionDetailsInfo.OwnerUserId));
			}
			SessionDetailsGetSessionAttributeCountOptions sessionDetailsGetSessionAttributeCountOptions = default(SessionDetailsGetSessionAttributeCountOptions);
			object obj = AntiCheatCommon.LockObject;
			uint sessionAttributeCount;
			lock (obj)
			{
				sessionAttributeCount = _sessionDetails.GetSessionAttributeCount(ref sessionDetailsGetSessionAttributeCountOptions);
			}
			for (uint num = 0U; num < sessionAttributeCount; num += 1U)
			{
				SessionDetailsCopySessionAttributeByIndexOptions sessionDetailsCopySessionAttributeByIndexOptions = new SessionDetailsCopySessionAttributeByIndexOptions
				{
					AttrIndex = num
				};
				obj = AntiCheatCommon.LockObject;
				SessionDetailsAttribute? sessionDetailsAttribute;
				Result result;
				lock (obj)
				{
					result = _sessionDetails.CopySessionAttributeByIndex(ref sessionDetailsCopySessionAttributeByIndexOptions, out sessionDetailsAttribute);
				}
				if (result != Result.Success)
				{
					Log.Error(string.Format("[EOS] Failed getting session attribute {0}: {1}", num, result.ToStringCached<Result>()));
					return null;
				}
				AttributeData value = sessionDetailsAttribute.Value.Data.Value;
				string text = value.Key;
				switch (value.Value.ValueType)
				{
				case AttributeType.Boolean:
					if (!gameServerInfo.Parse(text, value.Value.AsBool.GetValueOrDefault()))
					{
						return null;
					}
					break;
				case AttributeType.Int64:
					if (!gameServerInfo.Parse(text, (int)value.Value.AsInt64.GetValueOrDefault()))
					{
						return null;
					}
					break;
				case AttributeType.Double:
					Log.Error(string.Format("Session attribute '{0}' is of unsupported type double ({1})", value.Key, value.Value.AsDouble));
					return null;
				case AttributeType.String:
					if (text.EqualsCaseInsensitive("-BoolValues-"))
					{
						string text2 = value.Value.AsUtf8;
						if (text2 == "##EMPTY##")
						{
							text2 = "";
						}
						foreach (string text3 in text2.Split(',', StringSplitOptions.None))
						{
							if (text3.Length > 0)
							{
								int num2 = text3.IndexOf('=');
								if (num2 <= 0 || num2 >= text3.Length - 1)
								{
									Log.Warning(string.Concat(new string[] { "Session attribute ", text, " has invalid content for bool set: '", text3, "' (total: '", text2, "')" }));
								}
								else
								{
									string text4 = text3.Substring(0, num2);
									bool flag2 = text3[num2 + 1] == '1';
									if (!gameServerInfo.Parse(text4, flag2))
									{
										return null;
									}
								}
							}
						}
					}
					else
					{
						string text5 = value.Value.AsUtf8;
						if (text5 == "##EMPTY##")
						{
							text5 = "";
						}
						int num3 = text5.IndexOf("~$#$~", StringComparison.Ordinal);
						if (num3 >= 0)
						{
							text5 = text5.Substring(0, num3);
						}
						if (!gameServerInfo.Parse(text, text5))
						{
							return null;
						}
					}
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
			if (ServerInfoCache.Instance.IsFavorite(gameServerInfo))
			{
				gameServerInfo.IsFavorite = true;
			}
			gameServerInfo.LastPlayedLinux = (int)ServerInfoCache.Instance.IsHistory(gameServerInfo);
			return gameServerInfo;
		}

		// Token: 0x0600DFF3 RID: 57331 RVA: 0x004FB780 File Offset: 0x004F9980
		[PublicizedFrom(EAccessModifier.Private)]
		public bool debugLogSessionInfo(uint _sessionIndex, SessionDetails _sessionDetails, SessionDetailsInfo _sessionDetailsInfo, bool _logAttributes, StringBuilder _sbDebugText, List<string> _foundKeys, List<Dictionary<string, string>> _sessions)
		{
			SessionsClient.<>c__DisplayClass31_0 CS$<>8__locals1;
			CS$<>8__locals1._foundKeys = _foundKeys;
			CS$<>8__locals1.sessionValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			SessionDetailsSettings value = _sessionDetailsInfo.Settings.Value;
			_sbDebugText.AppendLine(string.Format("Session {0}:", _sessionIndex));
			_sbDebugText.AppendLine("    Details:");
			_sbDebugText.AppendLine(string.Format("        Address: {0}", _sessionDetailsInfo.HostAddress));
			_sbDebugText.AppendLine(string.Format("        SessionId: {0}", _sessionDetailsInfo.SessionId));
			_sbDebugText.AppendLine(string.Format("        ClientId: {0}", _sessionDetailsInfo.OwnerServerClientId ?? "<null>"));
			_sbDebugText.AppendLine(string.Format("        NumPublicConnections: {0}", value.NumPublicConnections));
			_sbDebugText.AppendLine(string.Format("        NumOpenPublicConnections: {0}", _sessionDetailsInfo.NumOpenPublicConnections));
			_sbDebugText.AppendLine(string.Format("        InvitesAllowed: {0}", value.InvitesAllowed));
			_sbDebugText.AppendLine(string.Format("        PermissionLevel: {0}", value.PermissionLevel));
			_sbDebugText.AppendLine(string.Format("        SanctionsEnabled: {0}", value.SanctionsEnabled));
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("HostAddress", _sessionDetailsInfo.HostAddress, ref CS$<>8__locals1);
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("ClientId", _sessionDetailsInfo.OwnerServerClientId ?? "<null>", ref CS$<>8__locals1);
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("SessionId", _sessionDetailsInfo.SessionId, ref CS$<>8__locals1);
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("BucketId", value.BucketId, ref CS$<>8__locals1);
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("NumPublicConnections", value.NumPublicConnections.ToString(), ref CS$<>8__locals1);
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("NumOpenPublicConnections", _sessionDetailsInfo.NumOpenPublicConnections.ToString(), ref CS$<>8__locals1);
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0("PermissionLevel", value.PermissionLevel.ToStringCached<OnlineSessionPermissionLevel>(), ref CS$<>8__locals1);
			string text = "SanctionsEnabled";
			bool flag = value.SanctionsEnabled;
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0(text, flag.ToString(), ref CS$<>8__locals1);
			string text2 = "InvitesAllowed";
			flag = value.InvitesAllowed;
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0(text2, flag.ToString(), ref CS$<>8__locals1);
			string text3 = "AllowJoinInProgress";
			flag = value.AllowJoinInProgress;
			SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0(text3, flag.ToString(), ref CS$<>8__locals1);
			SessionDetailsGetSessionAttributeCountOptions sessionDetailsGetSessionAttributeCountOptions = default(SessionDetailsGetSessionAttributeCountOptions);
			object obj = AntiCheatCommon.LockObject;
			uint sessionAttributeCount;
			lock (obj)
			{
				sessionAttributeCount = _sessionDetails.GetSessionAttributeCount(ref sessionDetailsGetSessionAttributeCountOptions);
			}
			_sbDebugText.AppendLine(string.Format("    Attributes: {0}", sessionAttributeCount));
			for (uint num = 0U; num < sessionAttributeCount; num += 1U)
			{
				SessionDetailsCopySessionAttributeByIndexOptions sessionDetailsCopySessionAttributeByIndexOptions = new SessionDetailsCopySessionAttributeByIndexOptions
				{
					AttrIndex = num
				};
				obj = AntiCheatCommon.LockObject;
				SessionDetailsAttribute? sessionDetailsAttribute;
				Result result;
				lock (obj)
				{
					result = _sessionDetails.CopySessionAttributeByIndex(ref sessionDetailsCopySessionAttributeByIndexOptions, out sessionDetailsAttribute);
				}
				if (result != Result.Success)
				{
					Log.Error(string.Format("[EOS] Failed getting session {0} attribute {1}: {2}", _sessionIndex, num, result.ToStringCached<Result>()));
					return false;
				}
				AttributeData value2 = sessionDetailsAttribute.Value.Data.Value;
				string text4 = value2.Key;
				string text5;
				switch (value2.Value.ValueType)
				{
				case AttributeType.Boolean:
					text5 = value2.Value.AsBool.ToString();
					break;
				case AttributeType.Int64:
					text5 = value2.Value.AsInt64.ToString();
					break;
				case AttributeType.Double:
					text5 = value2.Value.AsDouble.ToString();
					break;
				case AttributeType.String:
					text5 = value2.Value.AsUtf8;
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				string text6 = text5;
				SessionsClient.<debugLogSessionInfo>g__AddKeyValue|31_0(text4, text6, ref CS$<>8__locals1);
				if (_logAttributes || text4.ContainsCaseInsensitive(GameInfoBool.EACEnabled.ToStringCached<GameInfoBool>()) || text4.ContainsCaseInsensitive(GameInfoBool.SanctionsIgnored.ToStringCached<GameInfoBool>()) || text4.ContainsCaseInsensitive(GameInfoBool.IsPasswordProtected.ToStringCached<GameInfoBool>()) || text4.ContainsCaseInsensitive("-BoolValues-"))
				{
					_sbDebugText.AppendLine("    Attr " + text4 + ": " + text6);
				}
			}
			Log.Out(_sbDebugText.ToString());
			_sbDebugText.Clear();
			_sessions.Add(CS$<>8__locals1.sessionValues);
			return true;
		}

		// Token: 0x0600DFF4 RID: 57332 RVA: 0x004FBC30 File Offset: 0x004F9E30
		[PublicizedFrom(EAccessModifier.Private)]
		public static void debugWriteSessionsCsv(List<string> _foundKeys, List<Dictionary<string, string>> _sessions)
		{
			if (_foundKeys == null || _foundKeys.Count == 0 || _sessions == null)
			{
				return;
			}
			Log.Out(string.Format("Writing {0} sessions as CSV to log file", _sessions.Count));
			SessionsClient.<>c__DisplayClass32_0 CS$<>8__locals1;
			CS$<>8__locals1.sb = new StringBuilder();
			foreach (string text in _foundKeys)
			{
				SessionsClient.<debugWriteSessionsCsv>g__WriteCsvValue|32_0(text, ref CS$<>8__locals1);
				CS$<>8__locals1.sb.Append(",");
			}
			CS$<>8__locals1.sb.Remove(CS$<>8__locals1.sb.Length - 1, 1);
			CS$<>8__locals1.sb.AppendLine();
			foreach (Dictionary<string, string> dictionary in _sessions)
			{
				foreach (string text2 in _foundKeys)
				{
					string text3;
					if (dictionary.TryGetValue(text2, out text3))
					{
						SessionsClient.<debugWriteSessionsCsv>g__WriteCsvValue|32_0(text3, ref CS$<>8__locals1);
					}
					CS$<>8__locals1.sb.Append(",");
				}
				CS$<>8__locals1.sb.AppendLine();
			}
			Log.Out(CS$<>8__locals1.sb.ToString());
		}

		// Token: 0x0600DFF5 RID: 57333 RVA: 0x004FBD98 File Offset: 0x004F9F98
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator getServerPingsCo()
		{
			this.pingCoroutineStarted = true;
			for (;;)
			{
				if (this.pingRequestsInProgress < 8 && this.serverPingsToGet.Count > 0)
				{
					GameServerInfo gameServerInfo = this.serverPingsToGet.Dequeue();
					this.pingRequestsInProgress++;
					ServerInformationTcpClient.RequestRules(gameServerInfo, true, new ServerInformationTcpClient.RulesRequestDone(this.serverPingCallback));
				}
				yield return null;
			}
			yield break;
		}

		// Token: 0x0600DFF6 RID: 57334 RVA: 0x004FBDA7 File Offset: 0x004F9FA7
		[PublicizedFrom(EAccessModifier.Private)]
		public void serverPingCallback(bool _success, string _message, GameServerInfo _gsi)
		{
			this.pingRequestsInProgress--;
		}

		// Token: 0x0600DFF7 RID: 57335 RVA: 0x004FBDB8 File Offset: 0x004F9FB8
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <StartSearch>g__AddCrossplayFiltersAndSearch|15_0(List<IServerListInterface.ServerFilter> _filters, bool _allowCrossplay)
		{
			_filters.Add(new IServerListInterface.ServerFilter(GameInfoBool.AllowCrossplay.ToStringCached<GameInfoBool>(), IServerListInterface.ServerFilter.EServerFilterType.BoolValue, 0, 0, _allowCrossplay, null));
			if (_allowCrossplay)
			{
				Log.Out("[EOS] Searching for servers that allow crossplay.");
				_filters.Add(new IServerListInterface.ServerFilter(GameInfoBool.SanctionsIgnored.ToStringCached<GameInfoBool>(), IServerListInterface.ServerFilter.EServerFilterType.BoolValue, 0, 0, false, null));
				_filters.Add(new IServerListInterface.ServerFilter(GameInfoInt.MaxPlayers.ToStringCached<GameInfoInt>(), IServerListInterface.ServerFilter.EServerFilterType.IntMax, 0, 8, false, null));
				Log.Out("[EOS] Searching for servers that have crossplay compatible settings.");
			}
			else
			{
				string text = EPlayGroupExtensions.Current.ToStringCached<EPlayGroup>();
				_filters.Add(new IServerListInterface.ServerFilter(GameInfoString.PlayGroup.ToStringCached<GameInfoString>(), IServerListInterface.ServerFilter.EServerFilterType.StringValue, 0, 0, false, text));
				Log.Out("[EOS] Searching for servers that do not allow crossplay and are in the play group '" + text + "'.");
			}
			this.StartSearchInternal(_filters, _allowCrossplay ? SessionsClient.ESessionSearchType.OnlyCrossplatform : SessionsClient.ESessionSearchType.NoCrossplatform);
		}

		// Token: 0x0600DFF8 RID: 57336 RVA: 0x004FBE68 File Offset: 0x004FA068
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static bool <matchesFilters>g__TestBoolInfo|29_0(IServerListInterface.ServerFilter _filter, ref SessionsClient.<>c__DisplayClass29_0 A_1)
		{
			GameInfoBool gameInfoBool;
			if (!EnumUtils.TryParse<GameInfoBool>(_filter.Name, out gameInfoBool, false))
			{
				SessionsClient.<matchesFilters>g__LogMismatch|29_3("[EOS] Dropped search result, could not parse bool filter name '" + _filter.Name + "' to GameInfoBool");
				return false;
			}
			bool value = A_1._gameServerInfo.GetValue(gameInfoBool);
			if (value != _filter.BoolValue)
			{
				SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Format("[EOS] Dropped search result, bool value {0} does not match filter {1}=={2}", value, _filter.Name, _filter.BoolValue));
				return false;
			}
			return true;
		}

		// Token: 0x0600DFF9 RID: 57337 RVA: 0x004FBEE0 File Offset: 0x004FA0E0
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static bool <matchesFilters>g__TestIntInfo|29_1(IServerListInterface.ServerFilter _filter, ref SessionsClient.<>c__DisplayClass29_0 A_1)
		{
			GameInfoInt gameInfoInt;
			if (!EnumUtils.TryParse<GameInfoInt>(_filter.Name, out gameInfoInt, false))
			{
				SessionsClient.<matchesFilters>g__LogMismatch|29_3("[EOS] Dropped search result, could not parse int filter name '" + _filter.Name + "' to GameInfoInt");
				return false;
			}
			int value = A_1._gameServerInfo.GetValue(gameInfoInt);
			switch (_filter.Type)
			{
			case IServerListInterface.ServerFilter.EServerFilterType.IntValue:
				if (value != _filter.IntMinValue)
				{
					SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Format("[EOS] Dropped search result, int value {0} does not match filter {1}=={2}", value, _filter.Name, _filter.IntMinValue));
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntNotValue:
				if (value == _filter.IntMinValue)
				{
					SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Format("[EOS] Dropped search result, int value {0} does not match filter {1}!={2}", value, _filter.Name, _filter.IntMinValue));
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntMin:
				if (value < _filter.IntMinValue)
				{
					SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Format("[EOS] Dropped search result, int value {0} does not match filter {1}>={2}", value, _filter.Name, _filter.IntMinValue));
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntMax:
				if (value > _filter.IntMaxValue)
				{
					SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Format("[EOS] Dropped search result, int value {0} does not match filter {1}<={2}", value, _filter.Name, _filter.IntMaxValue));
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntRange:
				if (value < _filter.IntMinValue || value > _filter.IntMaxValue)
				{
					SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Format("[EOS] Dropped search result, int value {0} does not match filter {1}>={2} && {3}<={4}", new object[] { value, _filter.Name, _filter.IntMinValue, _filter.Name, _filter.IntMaxValue }));
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x0600DFFA RID: 57338 RVA: 0x004FC080 File Offset: 0x004FA280
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static bool <matchesFilters>g__TestStringInfo|29_2(IServerListInterface.ServerFilter _filter, ref SessionsClient.<>c__DisplayClass29_0 A_1)
		{
			GameInfoString gameInfoString;
			if (!EnumUtils.TryParse<GameInfoString>(_filter.Name, out gameInfoString, false))
			{
				SessionsClient.<matchesFilters>g__LogMismatch|29_3("[EOS] Dropped search result, could not parse string filter name '" + _filter.Name + "' to GameInfoString");
				return false;
			}
			string value = A_1._gameServerInfo.GetValue(gameInfoString);
			IServerListInterface.ServerFilter.EServerFilterType type = _filter.Type;
			if (type != IServerListInterface.ServerFilter.EServerFilterType.StringValue)
			{
				if (type == IServerListInterface.ServerFilter.EServerFilterType.StringContains)
				{
					if (value.IndexOf(_filter.StringNeedle, StringComparison.OrdinalIgnoreCase) < 0)
					{
						SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Concat(new string[] { "[EOS] Dropped search result, string value '", value, "' not included in match filter ", _filter.Name, ".Contains('", _filter.StringNeedle, "')" }));
						return false;
					}
				}
			}
			else if (!string.Equals(value, _filter.StringNeedle))
			{
				SessionsClient.<matchesFilters>g__LogMismatch|29_3(string.Concat(new string[] { "[EOS] Dropped search result, string value '", value, "' does not match filter ", _filter.Name, "=='", _filter.StringNeedle, "'" }));
				return false;
			}
			return true;
		}

		// Token: 0x0600DFFB RID: 57339 RVA: 0x000027FC File Offset: 0x000009FC
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static void <matchesFilters>g__LogMismatch|29_3(string _s)
		{
		}

		// Token: 0x0600DFFC RID: 57340 RVA: 0x004FC18C File Offset: 0x004FA38C
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static void <debugLogSessionInfo>g__AddKeyValue|31_0(string _key, string _value, ref SessionsClient.<>c__DisplayClass31_0 A_2)
		{
			if (!A_2._foundKeys.ContainsCaseInsensitive(_key))
			{
				A_2._foundKeys.Add(_key);
			}
			A_2.sessionValues[_key] = _value;
		}

		// Token: 0x0600DFFD RID: 57341 RVA: 0x004FC1B8 File Offset: 0x004FA3B8
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static void <debugWriteSessionsCsv>g__WriteCsvValue|32_0(string _val, ref SessionsClient.<>c__DisplayClass32_0 A_1)
		{
			_val = _val.Replace("\n", "\\n");
			bool flag = _val.IndexOf('"') >= 0 || _val.IndexOf(',') >= 0;
			if (flag)
			{
				A_1.sb.Append('"');
				_val = _val.Replace("\"", "\"\"");
			}
			A_1.sb.Append(_val);
			if (flag)
			{
				A_1.sb.Append('"');
			}
		}

		// Token: 0x0400A903 RID: 43267
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform owner;

		// Token: 0x0400A904 RID: 43268
		[PublicizedFrom(EAccessModifier.Private)]
		public SessionsInterface sessionsInterface;

		// Token: 0x0400A905 RID: 43269
		[PublicizedFrom(EAccessModifier.Private)]
		public HashSet<SessionsClient.ESessionSearchType> refreshingSearchTypes = new HashSet<SessionsClient.ESessionSearchType>();

		// Token: 0x0400A906 RID: 43270
		[PublicizedFrom(EAccessModifier.Private)]
		public GameServerFoundCallback gameServerFoundCallback;

		// Token: 0x0400A907 RID: 43271
		[PublicizedFrom(EAccessModifier.Private)]
		public MaxResultsReachedCallback maxResultsCallback;

		// Token: 0x0400A908 RID: 43272
		[PublicizedFrom(EAccessModifier.Private)]
		public ServerSearchErrorCallback sessionSearchErrorCallback;

		// Token: 0x0400A909 RID: 43273
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string compatibilityVersionString;

		// Token: 0x0400A90A RID: 43274
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly SessionsClient.SessionsResult results = new SessionsClient.SessionsResult();

		// Token: 0x0400A90B RID: 43275
		[PublicizedFrom(EAccessModifier.Private)]
		public bool pingCoroutineStarted;

		// Token: 0x0400A90C RID: 43276
		[PublicizedFrom(EAccessModifier.Private)]
		public const int concurrentPingRequests = 8;

		// Token: 0x0400A90D RID: 43277
		[PublicizedFrom(EAccessModifier.Private)]
		public int pingRequestsInProgress;

		// Token: 0x0400A90E RID: 43278
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Queue<GameServerInfo> serverPingsToGet = new Queue<GameServerInfo>();

		// Token: 0x02001D93 RID: 7571
		[PublicizedFrom(EAccessModifier.Private)]
		public enum ESessionSearchType
		{
			// Token: 0x0400A910 RID: 43280
			Single,
			// Token: 0x0400A911 RID: 43281
			NoCrossplatform,
			// Token: 0x0400A912 RID: 43282
			OnlyCrossplatform
		}

		// Token: 0x02001D94 RID: 7572
		[PublicizedFrom(EAccessModifier.Private)]
		public class SessionSearchArgs
		{
			// Token: 0x0600DFFE RID: 57342 RVA: 0x004FC234 File Offset: 0x004FA434
			public SessionSearchArgs(SessionSearch _searchHandle, MicroStopwatch _stopwatch, GameServerFoundCallback _callback, EServerRelationType _relation, bool _callbackOnFailure, bool _updateRefreshing, SessionsClient.ESessionSearchType _searchType, IList<IServerListInterface.ServerFilter> _activeFilters)
			{
				this.SearchHandle = _searchHandle;
				this.Stopwatch = _stopwatch;
				this.Callback = _callback;
				this.RelationType = _relation;
				this.CallbackOnFailure = _callbackOnFailure;
				this.UpdateRefreshing = _updateRefreshing;
				this.SearchType = _searchType;
				this.SearchFilters = _activeFilters;
			}

			// Token: 0x0400A913 RID: 43283
			public readonly SessionSearch SearchHandle;

			// Token: 0x0400A914 RID: 43284
			public readonly MicroStopwatch Stopwatch;

			// Token: 0x0400A915 RID: 43285
			public readonly GameServerFoundCallback Callback;

			// Token: 0x0400A916 RID: 43286
			public readonly EServerRelationType RelationType;

			// Token: 0x0400A917 RID: 43287
			public readonly bool CallbackOnFailure;

			// Token: 0x0400A918 RID: 43288
			public readonly bool UpdateRefreshing;

			// Token: 0x0400A919 RID: 43289
			public readonly SessionsClient.ESessionSearchType SearchType;

			// Token: 0x0400A91A RID: 43290
			public readonly IList<IServerListInterface.ServerFilter> SearchFilters;
		}

		// Token: 0x02001D95 RID: 7573
		[PublicizedFrom(EAccessModifier.Private)]
		public class SessionsResult
		{
			// Token: 0x0600DFFF RID: 57343 RVA: 0x004FC284 File Offset: 0x004FA484
			public void AddSession(GameServerInfo gsi)
			{
				SessionsClient.SessionGrouping sessionGrouping = new SessionsClient.SessionGrouping(gsi);
				SessionsClient.SessionsGroup sessionsGroup;
				if (!this.SessionGroups.TryGetValue(sessionGrouping, out sessionsGroup))
				{
					sessionsGroup = new SessionsClient.SessionsGroup();
					this.SessionGroups.Add(sessionGrouping, sessionsGroup);
				}
				sessionsGroup.AddSession(gsi);
			}

			// Token: 0x0600E000 RID: 57344 RVA: 0x004FC2C3 File Offset: 0x004FA4C3
			public void Clear()
			{
				this.SessionGroups.Clear();
			}

			// Token: 0x0400A91B RID: 43291
			public readonly Dictionary<SessionsClient.SessionGrouping, SessionsClient.SessionsGroup> SessionGroups = new Dictionary<SessionsClient.SessionGrouping, SessionsClient.SessionsGroup>();
		}

		// Token: 0x02001D96 RID: 7574
		[PublicizedFrom(EAccessModifier.Private)]
		public struct SessionGrouping : IEquatable<SessionsClient.SessionGrouping>
		{
			// Token: 0x0600E002 RID: 57346 RVA: 0x004FC2E3 File Offset: 0x004FA4E3
			public SessionGrouping(GameServerInfo _gsi)
			{
				this.IP = _gsi.GetValue(GameInfoString.IP);
				this.Port = _gsi.GetValue(GameInfoInt.Port);
			}

			// Token: 0x0600E003 RID: 57347 RVA: 0x004FC2FF File Offset: 0x004FA4FF
			public bool Equals(SessionsClient.SessionGrouping _other)
			{
				return string.Equals(this.IP, _other.IP, StringComparison.Ordinal) && this.Port == _other.Port;
			}

			// Token: 0x0600E004 RID: 57348 RVA: 0x004FC328 File Offset: 0x004FA528
			public override bool Equals(object _obj)
			{
				if (_obj is SessionsClient.SessionGrouping)
				{
					SessionsClient.SessionGrouping sessionGrouping = (SessionsClient.SessionGrouping)_obj;
					return this.Equals(sessionGrouping);
				}
				return false;
			}

			// Token: 0x0600E005 RID: 57349 RVA: 0x004FC34D File Offset: 0x004FA54D
			public override int GetHashCode()
			{
				return HashCode.Combine<string, int>(this.IP, this.Port);
			}

			// Token: 0x0400A91C RID: 43292
			public readonly string IP;

			// Token: 0x0400A91D RID: 43293
			public readonly int Port;
		}

		// Token: 0x02001D97 RID: 7575
		[PublicizedFrom(EAccessModifier.Private)]
		public class SessionsGroup
		{
			// Token: 0x17001C93 RID: 7315
			// (get) Token: 0x0600E006 RID: 57350 RVA: 0x004FC360 File Offset: 0x004FA560
			// (set) Token: 0x0600E007 RID: 57351 RVA: 0x004FC368 File Offset: 0x004FA568
			public bool AnyWithClientId
			{
				get; [PublicizedFrom(EAccessModifier.Private)]
				set;
			}

			// Token: 0x0600E008 RID: 57352 RVA: 0x004FC371 File Offset: 0x004FA571
			public SessionsGroup()
			{
				this.Sessions = this.sessions.AsReadOnly();
			}

			// Token: 0x0600E009 RID: 57353 RVA: 0x004FC395 File Offset: 0x004FA595
			public void AddSession(GameServerInfo gsi)
			{
				this.AnyWithClientId |= gsi.HasServerKey;
				this.sessions.Add(gsi);
			}

			// Token: 0x0400A91F RID: 43295
			[PublicizedFrom(EAccessModifier.Private)]
			public readonly List<GameServerInfo> sessions = new List<GameServerInfo>();

			// Token: 0x0400A920 RID: 43296
			public readonly IReadOnlyList<GameServerInfo> Sessions;
		}
	}
}
