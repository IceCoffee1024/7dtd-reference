using System;

namespace Platform
{
	// Token: 0x02001C3B RID: 7227
	public class UserDataRoamingMultiPlatform : UserDataRoamingAbs
	{
		// Token: 0x17001B32 RID: 6962
		// (get) Token: 0x0600D6AF RID: 54959 RVA: 0x004D347A File Offset: 0x004D167A
		public override SaveRoamingMode SaveRoamingMode
		{
			get
			{
				if (GameManager.IsDedicatedServer)
				{
					return SaveRoamingMode.None;
				}
				IUserDataRoaming userDataRoaming = PlatformManager.NativePlatform.UserDataRoaming;
				if (userDataRoaming == null)
				{
					return SaveRoamingMode.None;
				}
				return userDataRoaming.SaveRoamingMode;
			}
		}

		// Token: 0x17001B33 RID: 6963
		// (get) Token: 0x0600D6B0 RID: 54960 RVA: 0x004D349A File Offset: 0x004D169A
		public override UserDataStorageType DefaultSaveStorage
		{
			get
			{
				if (GameManager.IsDedicatedServer)
				{
					return UserDataStorageType.DeviceLocal;
				}
				IUserDataRoaming userDataRoaming = PlatformManager.NativePlatform.UserDataRoaming;
				if (userDataRoaming == null)
				{
					return UserDataStorageType.DeviceLocal;
				}
				return userDataRoaming.DefaultSaveStorage;
			}
		}
	}
}
