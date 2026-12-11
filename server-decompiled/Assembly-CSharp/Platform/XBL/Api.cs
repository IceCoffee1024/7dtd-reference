using System;

namespace Platform.XBL
{
	// Token: 0x02001CA6 RID: 7334
	public class Api : XblPlatformApi
	{
		// Token: 0x17001B96 RID: 7062
		// (get) Token: 0x0600D91D RID: 55581 RVA: 0x004DCCB6 File Offset: 0x004DAEB6
		public override string SCID
		{
			get
			{
				return "00000000-0000-0000-0000-0000680ee616";
			}
		}

		// Token: 0x0600D91E RID: 55582 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Init(IPlatform _owner)
		{
		}

		// Token: 0x0600D91F RID: 55583 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool InitServerApis()
		{
			return true;
		}

		// Token: 0x0600D920 RID: 55584 RVA: 0x000027FC File Offset: 0x000009FC
		public override void ServerApiLoaded()
		{
		}

		// Token: 0x0400A54A RID: 42314
		public const string s_scid = "00000000-0000-0000-0000-0000680ee616";

		// Token: 0x0400A54B RID: 42315
		public const int TitleId = 1745806870;
	}
}
