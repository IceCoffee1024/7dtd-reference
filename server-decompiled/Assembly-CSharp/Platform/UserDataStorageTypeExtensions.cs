using System;

namespace Platform
{
	// Token: 0x02001C29 RID: 7209
	public static class UserDataStorageTypeExtensions
	{
		// Token: 0x0600D66B RID: 54891 RVA: 0x004D332C File Offset: 0x004D152C
		public static bool UsesDataLimit(this UserDataStorageType storage)
		{
			return storage == UserDataStorageType.Roaming;
		}

		// Token: 0x0600D66C RID: 54892 RVA: 0x004D3332 File Offset: 0x004D1532
		public static string LocalizedName(this UserDataStorageType storage)
		{
			return Localization.Get("xuiStorageTypeOptions" + storage.ToStringCached<UserDataStorageType>(), false, null);
		}
	}
}
