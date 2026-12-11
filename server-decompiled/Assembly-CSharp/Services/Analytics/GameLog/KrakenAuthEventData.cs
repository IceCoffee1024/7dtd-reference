using System;
using Platform;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016BE RID: 5822
	public class KrakenAuthEventData : BaseEventData
	{
		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x0600B5D2 RID: 46546 RVA: 0x0044014C File Offset: 0x0043E34C
		public override string EventType
		{
			get
			{
				return "KrakenAuth";
			}
		}

		// Token: 0x0600B5D3 RID: 46547 RVA: 0x00440153 File Offset: 0x0043E353
		public KrakenAuthEventData()
		{
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			this.Provider = ((nativePlatform != null) ? nativePlatform.PlatformIdentifier.ToStringCached<EPlatformIdentifier>() : null);
			base..ctor();
		}

		// Token: 0x0400883B RID: 34875
		public string Provider;

		// Token: 0x0400883C RID: 34876
		public string BasePath;

		// Token: 0x0400883D RID: 34877
		public string Message;

		// Token: 0x0400883E RID: 34878
		public SdtdErrorCodes? ErrorCode;
	}
}
