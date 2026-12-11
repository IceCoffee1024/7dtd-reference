using System;

namespace Platform.PS5
{
	// Token: 0x02001D32 RID: 7474
	public class UserDataRoamingPS5 : UserDataRoamingAbs
	{
		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x0600DD53 RID: 56659 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public override SaveRoamingMode SaveRoamingMode
		{
			get
			{
				return SaveRoamingMode.Forced;
			}
		}

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x0600DD54 RID: 56660 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override UserDataStorageType DefaultSaveStorage
		{
			get
			{
				return UserDataStorageType.Roaming;
			}
		}
	}
}
