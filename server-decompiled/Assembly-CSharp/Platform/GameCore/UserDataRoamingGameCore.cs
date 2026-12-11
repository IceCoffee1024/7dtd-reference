using System;

namespace Platform.GameCore
{
	// Token: 0x02001CF0 RID: 7408
	public class UserDataRoamingGameCore : UserDataRoamingAbs
	{
		// Token: 0x17001BD7 RID: 7127
		// (get) Token: 0x0600DB33 RID: 56115 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public override SaveRoamingMode SaveRoamingMode
		{
			get
			{
				return SaveRoamingMode.Forced;
			}
		}

		// Token: 0x17001BD8 RID: 7128
		// (get) Token: 0x0600DB34 RID: 56116 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override UserDataStorageType DefaultSaveStorage
		{
			get
			{
				return UserDataStorageType.Roaming;
			}
		}
	}
}
