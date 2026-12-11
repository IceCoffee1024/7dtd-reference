using System;

namespace Platform
{
	// Token: 0x02001BE9 RID: 7145
	public interface IPlatformApi
	{
		// Token: 0x17001B10 RID: 6928
		// (get) Token: 0x0600D568 RID: 54632
		EApiStatus ClientApiStatus { get; }

		// Token: 0x14000121 RID: 289
		// (add) Token: 0x0600D569 RID: 54633
		// (remove) Token: 0x0600D56A RID: 54634
		event Action ClientApiInitialized;

		// Token: 0x0600D56B RID: 54635
		void Init(IPlatform _owner);

		// Token: 0x0600D56C RID: 54636
		bool InitClientApis();

		// Token: 0x0600D56D RID: 54637
		bool InitServerApis();

		// Token: 0x0600D56E RID: 54638
		void ServerApiLoaded();

		// Token: 0x0600D56F RID: 54639
		void Update();

		// Token: 0x0600D570 RID: 54640
		void Destroy();

		// Token: 0x0600D571 RID: 54641
		float GetScreenBoundsValueFromSystem();
	}
}
