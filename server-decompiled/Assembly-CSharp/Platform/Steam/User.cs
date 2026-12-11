using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using InControl;
using Steamworks;

namespace Platform.Steam
{
	// Token: 0x02001D18 RID: 7448
	public class User : IUserClient
	{
		// Token: 0x17001C00 RID: 7168
		// (get) Token: 0x0600DC68 RID: 56424 RVA: 0x004EC9F5 File Offset: 0x004EABF5
		// (set) Token: 0x0600DC69 RID: 56425 RVA: 0x004EC9FD File Offset: 0x004EABFD
		public EUserStatus UserStatus
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = EUserStatus.NotAttempted;

		// Token: 0x14000136 RID: 310
		// (add) Token: 0x0600DC6A RID: 56426 RVA: 0x004ECA08 File Offset: 0x004EAC08
		// (remove) Token: 0x0600DC6B RID: 56427 RVA: 0x004ECA68 File Offset: 0x004EAC68
		public event Action<IPlatform> UserLoggedIn
		{
			add
			{
				lock (this)
				{
					this.userLoggedIn = (Action<IPlatform>)Delegate.Combine(this.userLoggedIn, value);
					if (this.UserStatus == EUserStatus.LoggedIn)
					{
						value(this.owner);
					}
				}
			}
			remove
			{
				lock (this)
				{
					this.userLoggedIn = (Action<IPlatform>)Delegate.Remove(this.userLoggedIn, value);
				}
			}
		}

		// Token: 0x14000137 RID: 311
		// (add) Token: 0x0600DC6C RID: 56428 RVA: 0x000027FC File Offset: 0x000009FC
		// (remove) Token: 0x0600DC6D RID: 56429 RVA: 0x000027FC File Offset: 0x000009FC
		public event UserBlocksChangedCallback UserBlocksChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x17001C01 RID: 7169
		// (get) Token: 0x0600DC6E RID: 56430 RVA: 0x004ECAB4 File Offset: 0x004EACB4
		public PlatformUserIdentifierAbs PlatformUserId
		{
			get
			{
				return this.platformUserId;
			}
		}

		// Token: 0x0600DC6F RID: 56431 RVA: 0x004ECABC File Offset: 0x004EACBC
		public void Init(IPlatform _owner)
		{
			this.owner = _owner;
			this.owner.Api.ClientApiInitialized += delegate
			{
				if (!GameManager.IsDedicatedServer && this.m_gameOverlayActivated == null)
				{
					this.m_gameOverlayActivated = Callback<GameOverlayActivated_t>.Create(new Callback<GameOverlayActivated_t>.DispatchDelegate(this.GameOverlayActivated));
				}
			};
		}

		// Token: 0x0600DC70 RID: 56432 RVA: 0x004ECAE4 File Offset: 0x004EACE4
		public void Login(LoginUserCallback _delegate)
		{
			if (this.UserStatus == EUserStatus.LoggedIn)
			{
				Log.Out("[Steamworks.NET] Already logged in");
				_delegate(this.owner, EApiStatusReason.Ok, null);
				return;
			}
			if (this.owner.Api.ClientApiStatus == EApiStatus.PermanentError)
			{
				Log.Out("[Steamworks.NET] API could not be loaded.");
				this.UserStatus = EUserStatus.PermanentError;
				_delegate(this.owner, EApiStatusReason.ApiNotLoadable, null);
				return;
			}
			if (this.owner.Api.ClientApiStatus == EApiStatus.TemporaryError)
			{
				this.owner.Api.InitClientApis();
				if (this.owner.Api.ClientApiStatus == EApiStatus.TemporaryError)
				{
					Log.Out("[Steamworks.NET] API could not be initialized - probably Steam not running.");
					this.UserStatus = EUserStatus.TemporaryError;
					_delegate(this.owner, EApiStatusReason.SteamNotRunning, null);
					return;
				}
			}
			if (!SteamApps.BIsSubscribedApp((AppId_t)251570U))
			{
				Log.Out("[Steamworks.NET] User not licensed for app.");
				this.UserStatus = EUserStatus.PermanentError;
				_delegate(this.owner, EApiStatusReason.NoLicense, null);
				return;
			}
			string personaName = SteamFriends.GetPersonaName();
			if (string.IsNullOrEmpty(personaName))
			{
				Log.Out("[Steamworks.NET] Username not found.");
				this.UserStatus = EUserStatus.TemporaryError;
				_delegate(this.owner, EApiStatusReason.NoFriendsName, null);
				return;
			}
			GamePrefs.Set(EnumGamePrefs.PlayerName, personaName);
			this.platformUserId = new UserIdentifierSteam(SteamUser.GetSteamID());
			if (!SteamUser.BLoggedOn())
			{
				this.UserStatus = EUserStatus.OfflineMode;
				Log.Out("[Steamworks.NET] User not logged in.");
				_delegate(this.owner, EApiStatusReason.NotLoggedOn, null);
				return;
			}
			Log.Out("[Steamworks.NET] Login ok.");
			this.UserStatus = EUserStatus.LoggedIn;
			Action<IPlatform> action = this.userLoggedIn;
			if (action != null)
			{
				action(this.owner);
			}
			_delegate(this.owner, EApiStatusReason.Ok, null);
		}

		// Token: 0x0600DC71 RID: 56433 RVA: 0x004ECC74 File Offset: 0x004EAE74
		public void PlayOffline(LoginUserCallback _delegate)
		{
			if (this.UserStatus != EUserStatus.OfflineMode && this.UserStatus != EUserStatus.LoggedIn)
			{
				throw new Exception("Can not explicitly set Steam to offline mode");
			}
			this.UserStatus = EUserStatus.OfflineMode;
			Action<IPlatform> action = this.userLoggedIn;
			if (action != null)
			{
				action(this.owner);
			}
			_delegate(this.owner, EApiStatusReason.Ok, null);
		}

		// Token: 0x0600DC72 RID: 56434 RVA: 0x000027FC File Offset: 0x000009FC
		public void StartAdvertisePlaying(GameServerInfo _serverInfo)
		{
		}

		// Token: 0x0600DC73 RID: 56435 RVA: 0x000027FC File Offset: 0x000009FC
		public void StopAdvertisePlaying()
		{
		}

		// Token: 0x0600DC74 RID: 56436 RVA: 0x004ECCCC File Offset: 0x004EAECC
		public void GetLoginTicket(Action<bool, byte[], string> _callback)
		{
			if (this.requestEncryptedAppTicketCallback == null)
			{
				this.requestEncryptedAppTicketCallback = CallResult<EncryptedAppTicketResponse_t>.Create(new CallResult<EncryptedAppTicketResponse_t>.APIDispatchDelegate(this.EncryptedAppTicketCallback));
			}
			this.encryptedAppTicketCallback = _callback;
			SteamAPICall_t steamAPICall_t = SteamUser.RequestEncryptedAppTicket(null, 0);
			this.requestEncryptedAppTicketCallback.Set(steamAPICall_t, null);
		}

		// Token: 0x0600DC75 RID: 56437 RVA: 0x004ECD14 File Offset: 0x004EAF14
		public void GetLoginTicketForWebApi(string identity, Action<bool, byte[], string> _callback)
		{
			if (this.getTicketForWebApiCallback == null)
			{
				this.getTicketForWebApiCallback = Callback<GetTicketForWebApiResponse_t>.Create(new Callback<GetTicketForWebApiResponse_t>.DispatchDelegate(this.GetTicketForWebApiCallback));
			}
			this.ticketForWebApiCallback = _callback;
			this.authTicketHandle = SteamUser.GetAuthTicketForWebApi("7DTD_KRAKEN");
			if (this.authTicketHandle == HAuthTicket.Invalid)
			{
				Log.Warning("[Steam] Failed to initiate GetAuthTicketForWebApi call");
				Action<bool, byte[], string> action = this.ticketForWebApiCallback;
				if (action != null)
				{
					action(false, null, null);
				}
				this.ticketForWebApiCallback = null;
			}
		}

		// Token: 0x0600DC76 RID: 56438 RVA: 0x004ECD90 File Offset: 0x004EAF90
		[PublicizedFrom(EAccessModifier.Private)]
		public void GetTicketForWebApiCallback(GetTicketForWebApiResponse_t _callback)
		{
			if (_callback.m_hAuthTicket != this.authTicketHandle)
			{
				this.<GetTicketForWebApiCallback>g__Callback|29_0(null, "[Steam] stored AuthTicket Handle doesn't match the callback");
				return;
			}
			if (_callback.m_eResult != EResult.k_EResultOK)
			{
				this.<GetTicketForWebApiCallback>g__Callback|29_0(null, "[Steam] Failed to get Steam Web API Ticket. Result: " + _callback.m_eResult.ToStringCached<EResult>());
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(_callback.m_cubTicket * 2);
			for (int i = 0; i < _callback.m_cubTicket; i++)
			{
				stringBuilder.AppendFormat("{0:x2}", _callback.m_rgubTicket[i]);
			}
			this.<GetTicketForWebApiCallback>g__Callback|29_0(stringBuilder.ToString(), null);
		}

		// Token: 0x0600DC77 RID: 56439 RVA: 0x004ECE28 File Offset: 0x004EB028
		[PublicizedFrom(EAccessModifier.Private)]
		public void EncryptedAppTicketCallback(EncryptedAppTicketResponse_t _result, bool _ioFailure)
		{
			if (_ioFailure || _result.m_eResult != EResult.k_EResultOK)
			{
				this.<EncryptedAppTicketCallback>g__Callback|30_0(null, "[Steamworks.NET] RequestEncryptedAppTicket failed (result=" + _result.m_eResult.ToStringCached<EResult>() + ")");
				return;
			}
			uint num;
			SteamUser.GetEncryptedAppTicket(null, 0, out num);
			if (num == 0U || num > 1024U)
			{
				this.<EncryptedAppTicketCallback>g__Callback|30_0(null, string.Format("[Steamworks.NET] Fetching encrypted app ticket size: {0}", num));
				return;
			}
			byte[] array = new byte[num];
			uint num2;
			if (!SteamUser.GetEncryptedAppTicket(array, (int)num, out num2))
			{
				this.<EncryptedAppTicketCallback>g__Callback|30_0(null, "[Steamworks.NET] Failed fetching encrypted app ticket");
				return;
			}
			if (num2 != num)
			{
				this.<EncryptedAppTicketCallback>g__Callback|30_0(null, string.Format("[Steamworks.NET] Ticket size expected {0} does not match ticket size received {1}", num, num2));
				return;
			}
			this.<EncryptedAppTicketCallback>g__Callback|30_0(array, null);
		}

		// Token: 0x0600DC78 RID: 56440 RVA: 0x004ECEDC File Offset: 0x004EB0DC
		public string GetFriendName(PlatformUserIdentifierAbs _playerId)
		{
			UserIdentifierSteam userIdentifierSteam = _playerId as UserIdentifierSteam;
			if (userIdentifierSteam == null)
			{
				return null;
			}
			return SteamFriends.GetFriendPersonaName(new CSteamID(userIdentifierSteam.SteamId));
		}

		// Token: 0x0600DC79 RID: 56441 RVA: 0x004ECF08 File Offset: 0x004EB108
		public bool IsFriend(PlatformUserIdentifierAbs _playerId)
		{
			UserIdentifierSteam userIdentifierSteam = _playerId as UserIdentifierSteam;
			return userIdentifierSteam != null && this.owner.Api.ClientApiStatus == EApiStatus.Ok && SteamFriends.GetFriendRelationship(new CSteamID(userIdentifierSteam.SteamId)) == EFriendRelationship.k_EFriendRelationshipFriend;
		}

		// Token: 0x17001C02 RID: 7170
		// (get) Token: 0x0600DC7A RID: 56442 RVA: 0x001B4338 File Offset: 0x001B2538
		public EUserPerms Permissions
		{
			get
			{
				return EUserPerms.All;
			}
		}

		// Token: 0x0600DC7B RID: 56443 RVA: 0x0001FF22 File Offset: 0x0001E122
		public string GetPermissionDenyReason(EUserPerms _perms)
		{
			return null;
		}

		// Token: 0x0600DC7C RID: 56444 RVA: 0x004ECF48 File Offset: 0x004EB148
		public IEnumerator ResolvePermissions(EUserPerms _perms, bool _canPrompt, CoroutineCancellationToken _cancellationToken = null)
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x0600DC7D RID: 56445 RVA: 0x000027FC File Offset: 0x000009FC
		public void UserAdded(PlatformUserIdentifierAbs _userId, bool _isPrimary)
		{
		}

		// Token: 0x0600DC7E RID: 56446 RVA: 0x004ECF48 File Offset: 0x004EB148
		public IEnumerator ResolveUserBlocks(IReadOnlyList<IPlatformUserBlockedResults> _results)
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x0600DC7F RID: 56447 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public EMatchmakingGroup GetMatchmakingGroup()
		{
			return EMatchmakingGroup.Retail;
		}

		// Token: 0x0600DC80 RID: 56448 RVA: 0x004ECF54 File Offset: 0x004EB154
		public void Destroy()
		{
			if (this.getTicketForWebApiCallback != null)
			{
				this.getTicketForWebApiCallback.Dispose();
			}
		}

		// Token: 0x0600DC81 RID: 56449 RVA: 0x004ECF69 File Offset: 0x004EB169
		[PublicizedFrom(EAccessModifier.Private)]
		public void GameOverlayActivated(GameOverlayActivated_t _val)
		{
			InputManager.Enabled = _val.m_bActive == 0;
		}

		// Token: 0x0600DC84 RID: 56452 RVA: 0x004ECFB0 File Offset: 0x004EB1B0
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <GetTicketForWebApiCallback>g__Callback|29_0(string _ticket, string _message)
		{
			if (_message != null)
			{
				Log.Warning(_message);
			}
			Action<bool, byte[], string> action = this.ticketForWebApiCallback;
			if (action != null)
			{
				action(_message == null, null, _ticket);
			}
			this.ticketForWebApiCallback = null;
		}

		// Token: 0x0600DC85 RID: 56453 RVA: 0x004ECFD9 File Offset: 0x004EB1D9
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <EncryptedAppTicketCallback>g__Callback|30_0(byte[] _ticket, string _message)
		{
			if (_message != null)
			{
				Log.Error(_message);
			}
			Action<bool, byte[], string> action = this.encryptedAppTicketCallback;
			if (action != null)
			{
				action(_message == null, _ticket, null);
			}
			this.encryptedAppTicketCallback = null;
		}

		// Token: 0x0400A722 RID: 42786
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform owner;

		// Token: 0x0400A724 RID: 42788
		[PublicizedFrom(EAccessModifier.Private)]
		public Action<IPlatform> userLoggedIn;

		// Token: 0x0400A725 RID: 42789
		[PublicizedFrom(EAccessModifier.Private)]
		public Callback<GameOverlayActivated_t> m_gameOverlayActivated;

		// Token: 0x0400A726 RID: 42790
		[PublicizedFrom(EAccessModifier.Private)]
		public UserIdentifierSteam platformUserId;

		// Token: 0x0400A727 RID: 42791
		[PublicizedFrom(EAccessModifier.Private)]
		public CallResult<EncryptedAppTicketResponse_t> requestEncryptedAppTicketCallback;

		// Token: 0x0400A728 RID: 42792
		[PublicizedFrom(EAccessModifier.Private)]
		public Action<bool, byte[], string> encryptedAppTicketCallback;

		// Token: 0x0400A729 RID: 42793
		[PublicizedFrom(EAccessModifier.Private)]
		public Callback<GetTicketForWebApiResponse_t> getTicketForWebApiCallback;

		// Token: 0x0400A72A RID: 42794
		[PublicizedFrom(EAccessModifier.Private)]
		public Action<bool, byte[], string> ticketForWebApiCallback;

		// Token: 0x0400A72B RID: 42795
		[PublicizedFrom(EAccessModifier.Private)]
		public HAuthTicket authTicketHandle;

		// Token: 0x0400A72C RID: 42796
		[PublicizedFrom(EAccessModifier.Private)]
		public const string WebServiceIdenity = "7DTD_KRAKEN";
	}
}
