using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Platform.Local
{
	// Token: 0x02001D41 RID: 7489
	public class User : IUserClient
	{
		// Token: 0x17001C5C RID: 7260
		// (get) Token: 0x0600DDE6 RID: 56806 RVA: 0x004EFF48 File Offset: 0x004EE148
		// (set) Token: 0x0600DDE7 RID: 56807 RVA: 0x004EFF50 File Offset: 0x004EE150
		public EUserStatus UserStatus
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x1400013C RID: 316
		// (add) Token: 0x0600DDE8 RID: 56808 RVA: 0x004EFF5C File Offset: 0x004EE15C
		// (remove) Token: 0x0600DDE9 RID: 56809 RVA: 0x000027FC File Offset: 0x000009FC
		public event Action<IPlatform> UserLoggedIn
		{
			add
			{
				lock (this)
				{
					value(this.owner);
				}
			}
			remove
			{
			}
		}

		// Token: 0x1400013D RID: 317
		// (add) Token: 0x0600DDEA RID: 56810 RVA: 0x000027FC File Offset: 0x000009FC
		// (remove) Token: 0x0600DDEB RID: 56811 RVA: 0x000027FC File Offset: 0x000009FC
		public event UserBlocksChangedCallback UserBlocksChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x0600DDEC RID: 56812 RVA: 0x004EFFA0 File Offset: 0x004EE1A0
		public void Init(IPlatform _owner)
		{
			this.owner = _owner;
			GamePrefs.OnGamePrefChanged += delegate(EnumGamePrefs _pref)
			{
				if (_pref == EnumGamePrefs.PlayerName)
				{
					this.platformUserId = new UserIdentifierLocal(GamePrefs.GetString(EnumGamePrefs.PlayerName));
				}
			};
		}

		// Token: 0x17001C5D RID: 7261
		// (get) Token: 0x0600DDED RID: 56813 RVA: 0x004EFFBA File Offset: 0x004EE1BA
		public PlatformUserIdentifierAbs PlatformUserId
		{
			get
			{
				return this.platformUserId;
			}
		}

		// Token: 0x0600DDEE RID: 56814 RVA: 0x004EFFC2 File Offset: 0x004EE1C2
		public void Login(LoginUserCallback _delegate)
		{
			this.platformUserId = new UserIdentifierLocal(GamePrefs.GetString(EnumGamePrefs.PlayerName));
			_delegate(this.owner, EApiStatusReason.Ok, null);
		}

		// Token: 0x0600DDEF RID: 56815 RVA: 0x004EFFE5 File Offset: 0x004EE1E5
		public void PlayOffline(LoginUserCallback _delegate)
		{
			this.UserStatus = EUserStatus.OfflineMode;
			_delegate(this.owner, EApiStatusReason.Ok, null);
		}

		// Token: 0x0600DDF0 RID: 56816 RVA: 0x000027FC File Offset: 0x000009FC
		public void StartAdvertisePlaying(GameServerInfo _serverInfo)
		{
		}

		// Token: 0x0600DDF1 RID: 56817 RVA: 0x000027FC File Offset: 0x000009FC
		public void StopAdvertisePlaying()
		{
		}

		// Token: 0x0600DDF2 RID: 56818 RVA: 0x000883A8 File Offset: 0x000865A8
		public void GetLoginTicket(Action<bool, byte[], string> _callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DDF3 RID: 56819 RVA: 0x000883A8 File Offset: 0x000865A8
		public void GetLoginTicketForWebApi(string _identity, Action<bool, byte[], string> _callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DDF4 RID: 56820 RVA: 0x0001FF22 File Offset: 0x0001E122
		public string GetFriendName(PlatformUserIdentifierAbs _playerId)
		{
			return null;
		}

		// Token: 0x0600DDF5 RID: 56821 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool IsFriend(PlatformUserIdentifierAbs _playerId)
		{
			return true;
		}

		// Token: 0x17001C5E RID: 7262
		// (get) Token: 0x0600DDF6 RID: 56822 RVA: 0x001B4338 File Offset: 0x001B2538
		public EUserPerms Permissions
		{
			get
			{
				return EUserPerms.All;
			}
		}

		// Token: 0x0600DDF7 RID: 56823 RVA: 0x0001FF22 File Offset: 0x0001E122
		public string GetPermissionDenyReason(EUserPerms _perms)
		{
			return null;
		}

		// Token: 0x0600DDF8 RID: 56824 RVA: 0x004ECF48 File Offset: 0x004EB148
		public IEnumerator ResolvePermissions(EUserPerms _perms, bool _canPrompt, CoroutineCancellationToken _cancellationToken = null)
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x0600DDF9 RID: 56825 RVA: 0x000027FC File Offset: 0x000009FC
		public void UserAdded(PlatformUserIdentifierAbs _userId, bool _isPrimary)
		{
		}

		// Token: 0x0600DDFA RID: 56826 RVA: 0x004ECF48 File Offset: 0x004EB148
		public IEnumerator ResolveUserBlocks(IReadOnlyList<IPlatformUserBlockedResults> _results)
		{
			return Enumerable.Empty<object>().GetEnumerator();
		}

		// Token: 0x0600DDFB RID: 56827 RVA: 0x000027FC File Offset: 0x000009FC
		public void Destroy()
		{
		}

		// Token: 0x0400A7B2 RID: 42930
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform owner;

		// Token: 0x0400A7B3 RID: 42931
		[PublicizedFrom(EAccessModifier.Private)]
		public UserIdentifierLocal platformUserId;
	}
}
