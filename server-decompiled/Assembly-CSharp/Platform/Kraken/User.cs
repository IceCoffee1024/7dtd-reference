using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BhvrAnalyticsServices.Interfaces;
using BhvrKraken.Services;
using Platform.Kraken.LoginTicketProviders;
using Services;
using Services.Analytics.GameLog;
using UnityEngine;

namespace Platform.Kraken
{
	// Token: 0x02001D52 RID: 7506
	public class User : IUserClient
	{
		// Token: 0x17001C6D RID: 7277
		// (get) Token: 0x0600DE52 RID: 56914 RVA: 0x004F0DCB File Offset: 0x004EEFCB
		// (set) Token: 0x0600DE53 RID: 56915 RVA: 0x004F0DD3 File Offset: 0x004EEFD3
		public EUserStatus UserStatus
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = EUserStatus.NotAttempted;

		// Token: 0x1400013F RID: 319
		// (add) Token: 0x0600DE54 RID: 56916 RVA: 0x004F0DDC File Offset: 0x004EEFDC
		// (remove) Token: 0x0600DE55 RID: 56917 RVA: 0x004F0E14 File Offset: 0x004EF014
		public event Action<IPlatform> UserLoggedIn;

		// Token: 0x14000140 RID: 320
		// (add) Token: 0x0600DE56 RID: 56918 RVA: 0x000027FC File Offset: 0x000009FC
		// (remove) Token: 0x0600DE57 RID: 56919 RVA: 0x000027FC File Offset: 0x000009FC
		public event UserBlocksChangedCallback UserBlocksChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x17001C6E RID: 7278
		// (get) Token: 0x0600DE58 RID: 56920 RVA: 0x004F0E49 File Offset: 0x004EF049
		public PlatformUserIdentifierAbs PlatformUserId
		{
			get
			{
				return this._platformIdentifier;
			}
		}

		// Token: 0x17001C6F RID: 7279
		// (get) Token: 0x0600DE59 RID: 56921 RVA: 0x004F0E51 File Offset: 0x004EF051
		public KrakenAuthService AuthService
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return ((Api)this._owner.Api).AuthService;
			}
		}

		// Token: 0x0600DE5A RID: 56922 RVA: 0x004F0E68 File Offset: 0x004EF068
		public void Init(IPlatform owner)
		{
			this._owner = owner;
			PlatformManager.NativePlatform.User.UserLoggedIn -= this.OnNativePlatformUserLoggedIn;
			PlatformManager.NativePlatform.User.UserLoggedIn += this.OnNativePlatformUserLoggedIn;
		}

		// Token: 0x0600DE5B RID: 56923 RVA: 0x004F0EA8 File Offset: 0x004EF0A8
		public void Login(LoginUserCallback callback)
		{
			if (PlatformManager.NativePlatform.User.UserStatus != EUserStatus.LoggedIn)
			{
				this.SendKrakenAuthGameLog("User not logged in on native platform", new SdtdErrorCodes?(SdtdErrorCodes.PlatformError));
				return;
			}
			IKrakenLoginTicketProvider krakenLoginTicketProvider;
			if (User.LoginTicketProvidersByPlatform.TryGetValue(PlatformManager.NativePlatform.PlatformIdentifier, out krakenLoginTicketProvider))
			{
				krakenLoginTicketProvider.RetrieveAuthTicket(delegate(bool bSuccess, KrakenAuthService.LoginData loginData, KrakenAuthService.AuthCredentialType credentialType)
				{
					if (!bSuccess)
					{
						this.SendKrakenAuthGameLog("Failed to get login ticket", new SdtdErrorCodes?(SdtdErrorCodes.LoginTicketRetrievalError));
						return;
					}
					this.AuthService.AuthComplete -= this.OnKrakenLoginComplete;
					this.AuthService.AuthComplete += this.OnKrakenLoginComplete;
					this.AuthService.Login(loginData, credentialType);
				});
				return;
			}
			this.SendKrakenAuthGameLog(string.Format("Unsupported login ticket platform {0}", PlatformManager.NativePlatform.PlatformIdentifier), new SdtdErrorCodes?(SdtdErrorCodes.KrakenUnsupportedPlatformError));
		}

		// Token: 0x0600DE5C RID: 56924 RVA: 0x004F0F30 File Offset: 0x004EF130
		[NullableContext(2)]
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnKrakenLoginComplete(bool success, Exception exception)
		{
			this.AuthService.AuthComplete -= this.OnKrakenLoginComplete;
			this.UserStatus = (success ? EUserStatus.LoggedIn : EUserStatus.OfflineMode);
			IAnalyticsService analyticsService = ServiceProvider.Instance.Get<IAnalyticsService>();
			PlatformLoginsEventData platformLoginsEventData = new PlatformLoginsEventData(PlatformManager.NativePlatform, PlatformManager.MultiPlatform, PlatformManager.CrossplatformPlatform, PlatformManager.BackendPlatform);
			analyticsService.LogGameLogEvent(platformLoginsEventData);
			if (this.UserStatus != EUserStatus.LoggedIn)
			{
				this.SendKrakenAuthGameLog("Kraken Auth Failed " + ((exception != null) ? exception.Message : null), new SdtdErrorCodes?(SdtdErrorCodes.KrakenAuthServiceError));
				return;
			}
			this._platformIdentifier = new UserIdentifierKraken(this.AuthService.Id);
			ServiceProvider.Instance.Get<IAnalyticsService>().UserId = this.AuthService.Id;
			Action<IPlatform> userLoggedIn = this.UserLoggedIn;
			if (userLoggedIn == null)
			{
				return;
			}
			userLoggedIn(this._owner);
		}

		// Token: 0x0600DE5D RID: 56925 RVA: 0x004F1000 File Offset: 0x004EF200
		[PublicizedFrom(EAccessModifier.Private)]
		public bool CanAttemptLogin()
		{
			switch (this.UserStatus)
			{
			case EUserStatus.LoggedIn:
			case EUserStatus.PermanentError:
				return false;
			case EUserStatus.OfflineMode:
				return true;
			}
			return true;
		}

		// Token: 0x0600DE5E RID: 56926 RVA: 0x004F1031 File Offset: 0x004EF231
		[PublicizedFrom(EAccessModifier.Private)]
		public void SendKrakenAuthGameLog(string message, SdtdErrorCodes? errorCode = null)
		{
			IAnalyticsService analyticsService = ServiceProvider.Instance.Get<IAnalyticsService>();
			KrakenAuthEventData krakenAuthEventData = new KrakenAuthEventData();
			KrakenAuthService authService = this.AuthService;
			krakenAuthEventData.BasePath = ((authService != null) ? authService.BasePath : null);
			krakenAuthEventData.Message = message;
			krakenAuthEventData.ErrorCode = errorCode;
			analyticsService.LogGameLogEvent(krakenAuthEventData);
		}

		// Token: 0x0600DE5F RID: 56927 RVA: 0x004F1070 File Offset: 0x004EF270
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnNativePlatformUserLoggedIn(IPlatform platform)
		{
			PlatformManager.NativePlatform.User.UserLoggedIn -= this.OnNativePlatformUserLoggedIn;
			try
			{
				this.WaitForPlatformLoginAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "Failed to start fetching platform overrides:", "Kraken", new SdtdErrorCodes?(SdtdErrorCodes.KrakenError));
			}
		}

		// Token: 0x0600DE60 RID: 56928 RVA: 0x004F10CC File Offset: 0x004EF2CC
		[PublicizedFrom(EAccessModifier.Private)]
		public async Task WaitForPlatformLoginAsync()
		{
			IUserClient platformUser = PlatformManager.MultiPlatform.User;
			float startTime = Time.realtimeSinceStartup;
			while (platformUser.UserStatus == EUserStatus.NotAttempted)
			{
				if (Time.realtimeSinceStartup - startTime > 30f)
				{
					ThreadManager.AddSingleTaskMainThread("Kraken OnPlatformOverridesLoaded", delegate
					{
						Log.Out("[KrakenAuth] Took too long, forcing now");
						Log.Warning(string.Format("[Kraken] Platform login did not finish within {0}s, using default platform overrides", 30f));
						this.OnPlatformOverridesLoaded(TitleStorageOverridesManager.TSOverrides.DefaultInstance);
					});
					return;
				}
				await Task.Delay(TimeSpan.FromSeconds(1.0));
			}
			ThreadManager.AddSingleTaskMainThread("Kraken TitleStorageOverridesManager", delegate
			{
				try
				{
					TitleStorageOverridesManager.Instance.FetchFromSource(new Action<TitleStorageOverridesManager.TSOverrides>(this.OnPlatformOverridesLoaded));
				}
				catch (Exception ex)
				{
					Log.Exception(ex, "Failed to fetch platform overrides:", "Kraken", new SdtdErrorCodes?(SdtdErrorCodes.KrakenError));
				}
			});
		}

		// Token: 0x0600DE61 RID: 56929 RVA: 0x004F1110 File Offset: 0x004EF310
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnPlatformOverridesLoaded(TitleStorageOverridesManager.TSOverrides overrides)
		{
			try
			{
				if (this.CanAttemptLogin())
				{
					bool flag = overrides.KrakenEnabled;
					bool flag2;
					if (this.HasKrakenEnablementOverride(out flag2))
					{
						flag = flag2;
					}
					if (flag)
					{
						Log.Out("Attempting Kraken Login");
						this.Login(null);
					}
					else
					{
						string text = "Kraken is disabled";
						this.SendKrakenAuthGameLog(text, new SdtdErrorCodes?(SdtdErrorCodes.KrakenDisabled));
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "Failed to handle platform overrides:", "Kraken", new SdtdErrorCodes?(SdtdErrorCodes.KrakenError));
			}
		}

		// Token: 0x0600DE62 RID: 56930 RVA: 0x004F1194 File Offset: 0x004EF394
		[PublicizedFrom(EAccessModifier.Private)]
		public bool HasKrakenEnablementOverride(out bool bKrakenEnabled)
		{
			string launchArgument = GameUtils.GetLaunchArgument("TSKrakenEnabledOverride");
			bool flag;
			if (launchArgument != null && StringParsers.TryParseBool(launchArgument, out flag))
			{
				bKrakenEnabled = flag;
				return true;
			}
			bKrakenEnabled = false;
			return false;
		}

		// Token: 0x0600DE63 RID: 56931 RVA: 0x000883A8 File Offset: 0x000865A8
		public void PlayOffline(LoginUserCallback callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE64 RID: 56932 RVA: 0x000883A8 File Offset: 0x000865A8
		public void StartAdvertisePlaying(GameServerInfo serverInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE65 RID: 56933 RVA: 0x000883A8 File Offset: 0x000865A8
		public void StopAdvertisePlaying()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE66 RID: 56934 RVA: 0x000883A8 File Offset: 0x000865A8
		public void GetLoginTicket(Action<bool, byte[], string> callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE67 RID: 56935 RVA: 0x000883A8 File Offset: 0x000865A8
		public void GetLoginTicketForWebApi(string identity, Action<bool, byte[], string> _callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE68 RID: 56936 RVA: 0x000883A8 File Offset: 0x000865A8
		public string GetFriendName(PlatformUserIdentifierAbs playerId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE69 RID: 56937 RVA: 0x000883A8 File Offset: 0x000865A8
		public bool IsFriend(PlatformUserIdentifierAbs playerId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x0600DE6A RID: 56938 RVA: 0x004F11C2 File Offset: 0x004EF3C2
		public EUserPerms Permissions { get; }

		// Token: 0x0600DE6B RID: 56939 RVA: 0x000883A8 File Offset: 0x000865A8
		public string GetPermissionDenyReason(EUserPerms perms)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE6C RID: 56940 RVA: 0x000883A8 File Offset: 0x000865A8
		public IEnumerator ResolvePermissions(EUserPerms perms, bool canPrompt, CoroutineCancellationToken cancellationToken = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE6D RID: 56941 RVA: 0x000883A8 File Offset: 0x000865A8
		public IEnumerator ResolveUserBlocks(IReadOnlyList<IPlatformUserBlockedResults> results)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE6E RID: 56942 RVA: 0x004F11CA File Offset: 0x004EF3CA
		public void Destroy()
		{
			this.UserLoggedIn = null;
			this.UserStatus = EUserStatus.NotAttempted;
			this._platformIdentifier = null;
			this._owner = null;
		}

		// Token: 0x0400A7EE RID: 42990
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform _owner;

		// Token: 0x0400A7EF RID: 42991
		[PublicizedFrom(EAccessModifier.Private)]
		public UserIdentifierKraken _platformIdentifier;

		// Token: 0x0400A7F0 RID: 42992
		[PublicizedFrom(EAccessModifier.Private)]
		public const float PlatformLoginTimeoutSeconds = 30f;

		// Token: 0x0400A7F1 RID: 42993
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Dictionary<EPlatformIdentifier, IKrakenLoginTicketProvider> LoginTicketProvidersByPlatform = new Dictionary<EPlatformIdentifier, IKrakenLoginTicketProvider>
		{
			{
				EPlatformIdentifier.Steam,
				new SteamLoginTicketProvider()
			},
			{
				EPlatformIdentifier.PSN,
				new PsnLoginTicketProvider()
			},
			{
				EPlatformIdentifier.XBL,
				new XblLoginTicketProvider()
			}
		};
	}
}
