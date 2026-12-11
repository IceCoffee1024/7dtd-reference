using System;

namespace Platform
{
	// Token: 0x02001BD1 RID: 7121
	public sealed class ClientAuthenticateServerContext
	{
		// Token: 0x0600D4D0 RID: 54480 RVA: 0x004D2110 File Offset: 0x004D0310
		public ClientAuthenticateServerContext(GameServerInfo _gameServerInfo, PlatformUserIdentifierAbs _platformUserId, PlatformUserIdentifierAbs _crossplatformUserId, ClientAuthenticateServerSuccessDelegate _success, ClientAuthenticateServerDisconnectDelegate _disconnect)
		{
			this.GameServerInfo = _gameServerInfo;
			this.PlatformUserId = _platformUserId;
			this.CrossplatformUserId = _crossplatformUserId;
			this.success = _success;
			this.disconnect = _disconnect;
		}

		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x0600D4D1 RID: 54481 RVA: 0x004D213D File Offset: 0x004D033D
		public GameServerInfo GameServerInfo { get; }

		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x0600D4D2 RID: 54482 RVA: 0x004D2145 File Offset: 0x004D0345
		public PlatformUserIdentifierAbs PlatformUserId { get; }

		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x0600D4D3 RID: 54483 RVA: 0x004D214D File Offset: 0x004D034D
		public PlatformUserIdentifierAbs CrossplatformUserId { get; }

		// Token: 0x0600D4D4 RID: 54484 RVA: 0x004D2155 File Offset: 0x004D0355
		public void Success()
		{
			ClientAuthenticateServerSuccessDelegate clientAuthenticateServerSuccessDelegate = this.success;
			if (clientAuthenticateServerSuccessDelegate == null)
			{
				return;
			}
			clientAuthenticateServerSuccessDelegate();
		}

		// Token: 0x0600D4D5 RID: 54485 RVA: 0x004D2168 File Offset: 0x004D0368
		public void DisconnectNoCrossplay()
		{
			string text = PermissionsManager.GetPermissionDenyReason(EUserPerms.Crossplay, PermissionsManager.PermissionSources.All) ?? Localization.Get("auth_noCrossplay", false, null);
			ClientAuthenticateServerDisconnectDelegate clientAuthenticateServerDisconnectDelegate = this.disconnect;
			if (clientAuthenticateServerDisconnectDelegate == null)
			{
				return;
			}
			clientAuthenticateServerDisconnectDelegate(text);
		}

		// Token: 0x0600D4D6 RID: 54486 RVA: 0x004D219F File Offset: 0x004D039F
		public void DisconnectNoCrossplay(EPlayGroup otherPlayGroup)
		{
			ClientAuthenticateServerDisconnectDelegate clientAuthenticateServerDisconnectDelegate = this.disconnect;
			if (clientAuthenticateServerDisconnectDelegate == null)
			{
				return;
			}
			clientAuthenticateServerDisconnectDelegate(string.Format(Localization.Get("auth_noCrossplayBetween", false, null), EPlayGroupExtensions.Current, otherPlayGroup));
		}

		// Token: 0x0400A2A3 RID: 41635
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly ClientAuthenticateServerSuccessDelegate success;

		// Token: 0x0400A2A4 RID: 41636
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly ClientAuthenticateServerDisconnectDelegate disconnect;
	}
}
