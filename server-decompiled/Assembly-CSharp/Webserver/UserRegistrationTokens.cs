using System;
using System.Collections.Generic;

namespace Webserver
{
	// Token: 0x02001B30 RID: 6960
	public static class UserRegistrationTokens
	{
		// Token: 0x0600D145 RID: 53573 RVA: 0x004BDA08 File Offset: 0x004BBC08
		public static bool TryValidate(string _token, out UserRegistrationTokens.RegistrationData _data)
		{
			return UserRegistrationTokens.activeTokens.TryGetValue(_token, out _data) && _data.ExpiryTime > DateTime.Now;
		}

		// Token: 0x0600D146 RID: 53574 RVA: 0x004BDA2C File Offset: 0x004BBC2C
		public static string CreateToken(string _playerName, PlatformUserIdentifierAbs _platformUserId, PlatformUserIdentifierAbs _crossPlatformUserId)
		{
			string text = Utils.GenerateGuid();
			DateTime currentTime = DateTime.Now;
			UserRegistrationTokens.activeTokens.RemoveAll<string, UserRegistrationTokens.RegistrationData>(delegate(UserRegistrationTokens.RegistrationData _data)
			{
				if (!(_data.ExpiryTime < currentTime) && !_platformUserId.Equals(_data.PlatformUserId))
				{
					PlatformUserIdentifierAbs crossPlatformUserId = _crossPlatformUserId;
					return crossPlatformUserId != null && crossPlatformUserId.Equals(_data.CrossPlatformUserId);
				}
				return true;
			});
			UserRegistrationTokens.RegistrationData registrationData = new UserRegistrationTokens.RegistrationData(_playerName, _platformUserId, _crossPlatformUserId);
			UserRegistrationTokens.activeTokens[text] = registrationData;
			return text;
		}

		// Token: 0x04009E77 RID: 40567
		[PublicizedFrom(EAccessModifier.Private)]
		public const float tokenExpirationMinutes = 3f;

		// Token: 0x04009E78 RID: 40568
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Dictionary<string, UserRegistrationTokens.RegistrationData> activeTokens = new Dictionary<string, UserRegistrationTokens.RegistrationData>();

		// Token: 0x02001B31 RID: 6961
		public class RegistrationData
		{
			// Token: 0x0600D148 RID: 53576 RVA: 0x004BDAA0 File Offset: 0x004BBCA0
			public RegistrationData(string _playerName, PlatformUserIdentifierAbs _platformUserId, PlatformUserIdentifierAbs _crossPlatformUserId)
			{
				this.PlayerName = _playerName;
				this.ExpiryTime = DateTime.Now + TimeSpan.FromMinutes(3.0);
				this.PlatformUserId = _platformUserId;
				this.CrossPlatformUserId = _crossPlatformUserId;
			}

			// Token: 0x04009E79 RID: 40569
			public readonly string PlayerName;

			// Token: 0x04009E7A RID: 40570
			public readonly DateTime ExpiryTime;

			// Token: 0x04009E7B RID: 40571
			public readonly PlatformUserIdentifierAbs PlatformUserId;

			// Token: 0x04009E7C RID: 40572
			public readonly PlatformUserIdentifierAbs CrossPlatformUserId;
		}
	}
}
