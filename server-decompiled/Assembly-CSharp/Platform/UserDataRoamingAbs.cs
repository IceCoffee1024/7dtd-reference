using System;

namespace Platform
{
	// Token: 0x02001C2B RID: 7211
	public abstract class UserDataRoamingAbs : IUserDataRoaming
	{
		// Token: 0x0600D674 RID: 54900 RVA: 0x004D334B File Offset: 0x004D154B
		public void Init(IPlatform platform)
		{
			this.platform = platform;
		}

		// Token: 0x17001B2D RID: 6957
		// (get) Token: 0x0600D675 RID: 54901 RVA: 0x004D3354 File Offset: 0x004D1554
		public bool IsSupported
		{
			get
			{
				return this.platform.SaveGameProvider != null;
			}
		}

		// Token: 0x17001B2E RID: 6958
		// (get) Token: 0x0600D676 RID: 54902
		public abstract SaveRoamingMode SaveRoamingMode { get; }

		// Token: 0x17001B2F RID: 6959
		// (get) Token: 0x0600D677 RID: 54903 RVA: 0x004D3364 File Offset: 0x004D1564
		public bool SaveRoamingEnabled
		{
			get
			{
				return this.IsSupported && (this.SaveRoamingMode == SaveRoamingMode.Optional || this.SaveRoamingMode == SaveRoamingMode.Forced);
			}
		}

		// Token: 0x17001B30 RID: 6960
		// (get) Token: 0x0600D678 RID: 54904 RVA: 0x004D3384 File Offset: 0x004D1584
		public bool IsRoamingOptional
		{
			get
			{
				return this.SaveRoamingMode == SaveRoamingMode.Optional;
			}
		}

		// Token: 0x17001B31 RID: 6961
		// (get) Token: 0x0600D679 RID: 54905
		public abstract UserDataStorageType DefaultSaveStorage { get; }

		// Token: 0x0600D67A RID: 54906 RVA: 0x004D338F File Offset: 0x004D158F
		public void ValidateRoamingMode()
		{
			this.ValidateStoragePref(EnumGamePrefs.GameSaveStorageType);
			this.ValidateStoragePref(EnumGamePrefs.UserWorldStorageType);
		}

		// Token: 0x0600D67B RID: 54907 RVA: 0x004D33A8 File Offset: 0x004D15A8
		[PublicizedFrom(EAccessModifier.Private)]
		public void ValidateStoragePref(EnumGamePrefs pref)
		{
			UserDataStorageType @int = (UserDataStorageType)GamePrefs.GetInt(pref);
			UserDataStorageType userDataStorageType = @int;
			SaveRoamingMode saveRoamingMode = this.SaveRoamingMode;
			if (saveRoamingMode != SaveRoamingMode.None)
			{
				if (saveRoamingMode == SaveRoamingMode.Forced)
				{
					userDataStorageType = UserDataStorageType.Roaming;
				}
			}
			else
			{
				userDataStorageType = UserDataStorageType.DeviceLocal;
			}
			if (@int != userDataStorageType)
			{
				Log.Out(string.Format("UserDataRoaming invalid storage pref {0} configured for {1}. Platform roaming mode is {2}. Changing to {3}", new object[]
				{
					@int,
					pref.ToStringCached<EnumGamePrefs>(),
					this.SaveRoamingMode,
					userDataStorageType
				}));
				GamePrefs.Set(pref, (int)userDataStorageType);
			}
		}

		// Token: 0x0600D67C RID: 54908 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public UserDataRoamingAbs()
		{
		}

		// Token: 0x0400A341 RID: 41793
		[PublicizedFrom(EAccessModifier.Protected)]
		public IPlatform platform;
	}
}
