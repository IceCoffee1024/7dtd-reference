using System;
using Platform.XBL;

namespace Platform.GameCore
{
	// Token: 0x02001CEF RID: 7407
	public class Api : XblPlatformApi
	{
		// Token: 0x17001BD6 RID: 7126
		// (get) Token: 0x0600DB2E RID: 56110 RVA: 0x004E77EA File Offset: 0x004E59EA
		public override string SCID
		{
			get
			{
				return this.scid;
			}
		}

		// Token: 0x0600DB2F RID: 56111 RVA: 0x004E77F2 File Offset: 0x004E59F2
		public override void Init(IPlatform owner)
		{
			Log.Out("[XBL] API Startup. SCID: " + this.SCID);
		}

		// Token: 0x0600DB30 RID: 56112 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override bool InitServerApis()
		{
			return false;
		}

		// Token: 0x0600DB31 RID: 56113 RVA: 0x000027FC File Offset: 0x000009FC
		public override void ServerApiLoaded()
		{
		}

		// Token: 0x0400A678 RID: 42616
		[PublicizedFrom(EAccessModifier.Private)]
		public string scid;
	}
}
