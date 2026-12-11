using System;

namespace Platform.Shared
{
	// Token: 0x02001D2D RID: 7469
	public class UserDataRoaming : UserDataRoamingAbs
	{
		// Token: 0x0600DD2C RID: 56620 RVA: 0x004EE99F File Offset: 0x004ECB9F
		[PublicizedFrom(EAccessModifier.Private)]
		public UserDataRoaming(SaveRoamingMode mode, UserDataStorageType storageType)
		{
			this.mode = mode;
			this.storageType = storageType;
		}

		// Token: 0x17001C20 RID: 7200
		// (get) Token: 0x0600DD2D RID: 56621 RVA: 0x004EE9B5 File Offset: 0x004ECBB5
		public override SaveRoamingMode SaveRoamingMode
		{
			get
			{
				return this.mode;
			}
		}

		// Token: 0x17001C21 RID: 7201
		// (get) Token: 0x0600DD2E RID: 56622 RVA: 0x004EE9BD File Offset: 0x004ECBBD
		public override UserDataStorageType DefaultSaveStorage
		{
			get
			{
				return this.storageType;
			}
		}

		// Token: 0x17001C22 RID: 7202
		// (get) Token: 0x0600DD2F RID: 56623 RVA: 0x004EE9C5 File Offset: 0x004ECBC5
		public static UserDataRoaming OptionalSaveRoaming
		{
			get
			{
				return new UserDataRoaming(SaveRoamingMode.Optional, UserDataStorageType.Roaming);
			}
		}

		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x0600DD30 RID: 56624 RVA: 0x004EE9CE File Offset: 0x004ECBCE
		public static UserDataRoaming ForcedSaveRoaming
		{
			get
			{
				return new UserDataRoaming(SaveRoamingMode.Forced, UserDataStorageType.Roaming);
			}
		}

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x0600DD31 RID: 56625 RVA: 0x004EE9D7 File Offset: 0x004ECBD7
		public static UserDataRoaming NoSaveRoaming
		{
			get
			{
				return new UserDataRoaming(SaveRoamingMode.None, UserDataStorageType.DeviceLocal);
			}
		}

		// Token: 0x0400A78B RID: 42891
		[PublicizedFrom(EAccessModifier.Private)]
		public SaveRoamingMode mode;

		// Token: 0x0400A78C RID: 42892
		[PublicizedFrom(EAccessModifier.Private)]
		public UserDataStorageType storageType;
	}
}
