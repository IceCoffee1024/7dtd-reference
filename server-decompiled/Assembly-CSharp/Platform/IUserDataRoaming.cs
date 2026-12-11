using System;

namespace Platform
{
	// Token: 0x02001C2A RID: 7210
	public interface IUserDataRoaming
	{
		// Token: 0x0600D66D RID: 54893
		void Init(IPlatform platform);

		// Token: 0x17001B28 RID: 6952
		// (get) Token: 0x0600D66E RID: 54894
		bool IsSupported { get; }

		// Token: 0x17001B29 RID: 6953
		// (get) Token: 0x0600D66F RID: 54895
		SaveRoamingMode SaveRoamingMode { get; }

		// Token: 0x17001B2A RID: 6954
		// (get) Token: 0x0600D670 RID: 54896
		bool SaveRoamingEnabled { get; }

		// Token: 0x17001B2B RID: 6955
		// (get) Token: 0x0600D671 RID: 54897
		bool IsRoamingOptional { get; }

		// Token: 0x17001B2C RID: 6956
		// (get) Token: 0x0600D672 RID: 54898
		UserDataStorageType DefaultSaveStorage { get; }

		// Token: 0x0600D673 RID: 54899
		void ValidateRoamingMode();
	}
}
