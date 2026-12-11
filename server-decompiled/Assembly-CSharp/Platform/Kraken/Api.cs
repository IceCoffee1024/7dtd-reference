using System;
using BhvrKraken.Services;
using BhvrKraken.Services.Config;
using Services.Analytics;

namespace Platform.Kraken
{
	// Token: 0x02001D50 RID: 7504
	public class Api : IPlatformApi
	{
		// Token: 0x17001C6C RID: 7276
		// (get) Token: 0x0600DE44 RID: 56900 RVA: 0x004F0C88 File Offset: 0x004EEE88
		// (set) Token: 0x0600DE45 RID: 56901 RVA: 0x004F0C90 File Offset: 0x004EEE90
		public EApiStatus ClientApiStatus
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = EApiStatus.Uninitialized;

		// Token: 0x1400013E RID: 318
		// (add) Token: 0x0600DE46 RID: 56902 RVA: 0x004F0C9C File Offset: 0x004EEE9C
		// (remove) Token: 0x0600DE47 RID: 56903 RVA: 0x004F0CD4 File Offset: 0x004EEED4
		public event Action ClientApiInitialized;

		// Token: 0x0600DE48 RID: 56904 RVA: 0x004F0D09 File Offset: 0x004EEF09
		public void Init(IPlatform owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600DE49 RID: 56905 RVA: 0x004F0D14 File Offset: 0x004EEF14
		public bool InitClientApis()
		{
			if (this.ClientApiStatus == EApiStatus.Ok)
			{
				return true;
			}
			this.AuthService = KrakenServicesFactory.CreateKrakenService<KrakenAuthService>(Helper.IsDevConfig() ? KrakenServicesEnvSettings.Load().DevelopmentConfiguration : KrakenServicesEnvSettings.Load().ReleaseConfiguration);
			if (this.AuthService.ServiceStatus != KrakenServiceStatus.Ok)
			{
				this.ClientApiStatus = EApiStatus.PermanentError;
				return false;
			}
			this.ClientApiStatus = EApiStatus.Ok;
			Action clientApiInitialized = this.ClientApiInitialized;
			if (clientApiInitialized != null)
			{
				clientApiInitialized();
			}
			return true;
		}

		// Token: 0x0600DE4A RID: 56906 RVA: 0x000883A8 File Offset: 0x000865A8
		public bool InitServerApis()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE4B RID: 56907 RVA: 0x000883A8 File Offset: 0x000865A8
		public void ServerApiLoaded()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE4C RID: 56908 RVA: 0x000883A8 File Offset: 0x000865A8
		public void Update()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE4D RID: 56909 RVA: 0x004F0D82 File Offset: 0x004EEF82
		public void Destroy()
		{
			KrakenAuthService authService = this.AuthService;
			if (authService != null)
			{
				authService.Shutdown();
			}
			this.AuthService = null;
		}

		// Token: 0x0600DE4E RID: 56910 RVA: 0x000883A8 File Offset: 0x000865A8
		public float GetScreenBoundsValueFromSystem()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400A7EA RID: 42986
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform _owner;

		// Token: 0x0400A7EB RID: 42987
		public KrakenAuthService AuthService;
	}
}
