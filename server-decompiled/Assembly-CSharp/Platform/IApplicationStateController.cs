using System;

namespace Platform
{
	// Token: 0x02001BCD RID: 7117
	public interface IApplicationStateController
	{
		// Token: 0x1400011B RID: 283
		// (add) Token: 0x0600D4BB RID: 54459
		// (remove) Token: 0x0600D4BC RID: 54460
		event IApplicationStateController.ApplicationStateChanged OnApplicationStateChanged;

		// Token: 0x1400011C RID: 284
		// (add) Token: 0x0600D4BD RID: 54461
		// (remove) Token: 0x0600D4BE RID: 54462
		event IApplicationStateController.NetworkStateChanged OnNetworkStateChanged;

		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x0600D4BF RID: 54463
		bool NetworkConnectionState { get; }

		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x0600D4C0 RID: 54464
		ApplicationState CurrentApplicationState { get; }

		// Token: 0x0600D4C1 RID: 54465
		void Init(IPlatform owner);

		// Token: 0x0600D4C2 RID: 54466
		void Destroy();

		// Token: 0x0600D4C3 RID: 54467
		void Update();

		// Token: 0x02001BCE RID: 7118
		// (Invoke) Token: 0x0600D4C5 RID: 54469
		public delegate void ApplicationStateChanged(ApplicationState newState);

		// Token: 0x02001BCF RID: 7119
		// (Invoke) Token: 0x0600D4C9 RID: 54473
		public delegate void NetworkStateChanged(bool connectionState);
	}
}
