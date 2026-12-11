using System;
using Newtonsoft.Json;
using Platform;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016C0 RID: 5824
	public class PlatformLoginsEventData : BaseEventData
	{
		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x0600B5D8 RID: 46552 RVA: 0x004401CD File Offset: 0x0043E3CD
		public override string EventType
		{
			get
			{
				return "PlatformLoginsEvent";
			}
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x0600B5D9 RID: 46553 RVA: 0x004401D4 File Offset: 0x0043E3D4
		// (set) Token: 0x0600B5DA RID: 46554 RVA: 0x004401DC File Offset: 0x0043E3DC
		[JsonProperty(PropertyName = "nativePlatformLoginResult")]
		public PlatformLoginResult NativePlatformLoginResult { get; set; }

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x0600B5DB RID: 46555 RVA: 0x004401E5 File Offset: 0x0043E3E5
		// (set) Token: 0x0600B5DC RID: 46556 RVA: 0x004401ED File Offset: 0x0043E3ED
		[JsonProperty(PropertyName = "multiPlatformLoginResult")]
		public PlatformLoginResult MultiPlatformLoginResult { get; set; }

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x0600B5DD RID: 46557 RVA: 0x004401F6 File Offset: 0x0043E3F6
		// (set) Token: 0x0600B5DE RID: 46558 RVA: 0x004401FE File Offset: 0x0043E3FE
		[JsonProperty(PropertyName = "crossPlatformLoginResult")]
		public PlatformLoginResult CrossPlatformLoginResult { get; set; }

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x0600B5DF RID: 46559 RVA: 0x00440207 File Offset: 0x0043E407
		// (set) Token: 0x0600B5E0 RID: 46560 RVA: 0x0044020F File Offset: 0x0043E40F
		[JsonProperty(PropertyName = "backendPlatformLoginResult")]
		public PlatformLoginResult BackendPlatformLoginResult { get; set; }

		// Token: 0x0600B5E1 RID: 46561 RVA: 0x00440218 File Offset: 0x0043E418
		public PlatformLoginsEventData(IPlatform nativePlatform, IPlatform multiPlatform, IPlatform crossPlatform, IPlatform backendPlatform)
		{
			this.NativePlatformLoginResult = this.CreatePlatformLoginResult(nativePlatform);
			this.MultiPlatformLoginResult = this.CreatePlatformLoginResult(multiPlatform);
			this.CrossPlatformLoginResult = this.CreatePlatformLoginResult(crossPlatform);
			this.BackendPlatformLoginResult = this.CreatePlatformLoginResult(backendPlatform);
		}

		// Token: 0x0600B5E2 RID: 46562 RVA: 0x00440258 File Offset: 0x0043E458
		[PublicizedFrom(EAccessModifier.Private)]
		public PlatformLoginResult CreatePlatformLoginResult(IPlatform nativePlatform)
		{
			PlatformLoginResult platformLoginResult = new PlatformLoginResult();
			platformLoginResult.PlatformId = ((nativePlatform != null) ? nativePlatform.PlatformIdentifier : EPlatformIdentifier.None);
			EUserStatus? euserStatus;
			if (nativePlatform == null)
			{
				euserStatus = null;
			}
			else
			{
				IUserClient user = nativePlatform.User;
				euserStatus = ((user != null) ? new EUserStatus?(user.UserStatus) : null);
			}
			platformLoginResult.LoginStatus = euserStatus ?? EUserStatus.NotAttempted;
			return platformLoginResult;
		}
	}
}
