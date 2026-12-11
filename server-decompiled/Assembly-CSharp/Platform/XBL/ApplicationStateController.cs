using System;

namespace Platform.XBL
{
	// Token: 0x02001CA7 RID: 7335
	public class ApplicationStateController : IApplicationStateController
	{
		// Token: 0x14000132 RID: 306
		// (add) Token: 0x0600D922 RID: 55586 RVA: 0x004DCCC8 File Offset: 0x004DAEC8
		// (remove) Token: 0x0600D923 RID: 55587 RVA: 0x004DCD00 File Offset: 0x004DAF00
		public event IApplicationStateController.ApplicationStateChanged OnApplicationStateChanged;

		// Token: 0x14000133 RID: 307
		// (add) Token: 0x0600D924 RID: 55588 RVA: 0x004DCD38 File Offset: 0x004DAF38
		// (remove) Token: 0x0600D925 RID: 55589 RVA: 0x004DCD70 File Offset: 0x004DAF70
		public event IApplicationStateController.NetworkStateChanged OnNetworkStateChanged;

		// Token: 0x17001B97 RID: 7063
		// (get) Token: 0x0600D926 RID: 55590 RVA: 0x00010C96 File Offset: 0x0000EE96
		public ApplicationState CurrentApplicationState
		{
			get
			{
				return ApplicationState.Foreground;
			}
		}

		// Token: 0x17001B98 RID: 7064
		// (get) Token: 0x0600D927 RID: 55591 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool NetworkConnectionState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600D928 RID: 55592 RVA: 0x000027FC File Offset: 0x000009FC
		public void Init(IPlatform owner)
		{
		}

		// Token: 0x0600D929 RID: 55593 RVA: 0x000027FC File Offset: 0x000009FC
		public void Destroy()
		{
		}

		// Token: 0x0600D92A RID: 55594 RVA: 0x000027FC File Offset: 0x000009FC
		public void Update()
		{
		}
	}
}
