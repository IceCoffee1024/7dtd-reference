using System;
using System.Collections.Generic;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;

namespace Platform.XBL
{
	// Token: 0x02001CA8 RID: 7336
	public class DownloadableContentValidator : IEntitlementValidator
	{
		// Token: 0x0600D92C RID: 55596 RVA: 0x004DCDA8 File Offset: 0x004DAFA8
		public void Init(IPlatform _owner)
		{
			PlatformManager.NativePlatform.User.UserLoggedIn += delegate(IPlatform _)
			{
				this.user = (User)_owner.User;
				foreach (EntitlementSetEnum entitlementSetEnum in DownloadableContentValidator.entitlementMap.Keys)
				{
					this.FetchEntitlement(entitlementSetEnum, null);
				}
			};
		}

		// Token: 0x0600D92D RID: 55597 RVA: 0x004DCDE4 File Offset: 0x004DAFE4
		[PublicizedFrom(EAccessModifier.Private)]
		public void FetchEntitlement(EntitlementSetEnum _dlcSet, Action<EntitlementSetEnum> _onDlcFetched = null)
		{
			DownloadableContentValidator.<>c__DisplayClass7_0 CS$<>8__locals1 = new DownloadableContentValidator.<>c__DisplayClass7_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1._dlcSet = _dlcSet;
			CS$<>8__locals1._onDlcFetched = _onDlcFetched;
			if (CS$<>8__locals1._dlcSet == EntitlementSetEnum.None)
			{
				return;
			}
			if (!DownloadableContentValidator.entitlementMap.ContainsKey(CS$<>8__locals1._dlcSet))
			{
				Log.Warning(string.Format("[XBL] DLC map missing entry for DLC Set {0}", CS$<>8__locals1._dlcSet));
				return;
			}
			if (!this.StartStoreOperation())
			{
				return;
			}
			SDK.XStoreAcquireLicenseForDurablesAsync(this.storeContext, DownloadableContentValidator.entitlementMap[CS$<>8__locals1._dlcSet], new XStoreAcquireLicenseForDurablesCompleted(CS$<>8__locals1.<FetchEntitlement>g__licenseAcquired|0));
		}

		// Token: 0x0600D92E RID: 55598 RVA: 0x004DCE73 File Offset: 0x004DB073
		public bool IsAvailableOnPlatform(EntitlementSetEnum _dlcSet)
		{
			return _dlcSet == EntitlementSetEnum.None || DownloadableContentValidator.entitlementMap.ContainsKey(_dlcSet);
		}

		// Token: 0x0600D92F RID: 55599 RVA: 0x004DCE88 File Offset: 0x004DB088
		public bool IsEntitlementPurchasable(EntitlementSetEnum _dlcSet)
		{
			DLCEnvironmentFlags dlcenvironmentFlags = DLCEnvironmentFlags.None;
			string text = ((this.user != null) ? this.user.SandboxHelper.SandboxId : null);
			if (text == null)
			{
				Log.Warning(string.Format("[XBL] {0} no sandbox id. Defaulting to {1}", "DLCEnvironmentFlags", DLCEnvironmentFlags.None));
			}
			else
			{
				dlcenvironmentFlags = XblSandboxHelper.SandboxIdToDLCEnvironment(text);
			}
			return DLCTitleStorageManager.Instance.IsDLCPurchasable(_dlcSet, dlcenvironmentFlags);
		}

		// Token: 0x0600D930 RID: 55600 RVA: 0x004DCEE5 File Offset: 0x004DB0E5
		public string GetEntitlementSetId(EntitlementSetEnum _entitlementSet)
		{
			return DownloadableContentValidator.entitlementMap.GetValueOrDefault(_entitlementSet);
		}

		// Token: 0x0600D931 RID: 55601 RVA: 0x004DCEF4 File Offset: 0x004DB0F4
		public DateTime? GetAcquiredDate(EntitlementSetEnum _entitlementSet)
		{
			return null;
		}

		// Token: 0x0600D932 RID: 55602 RVA: 0x004DCF0C File Offset: 0x004DB10C
		public bool IsFetchingEntitlements()
		{
			object obj = this.lockObj;
			bool flag2;
			lock (obj)
			{
				flag2 = this.storeContext != null;
			}
			return flag2;
		}

		// Token: 0x0600D933 RID: 55603 RVA: 0x004DCF54 File Offset: 0x004DB154
		public bool HasEntitlement(EntitlementSetEnum _dlcSet)
		{
			if (_dlcSet == EntitlementSetEnum.None)
			{
				return true;
			}
			if (!DownloadableContentValidator.entitlementMap.ContainsKey(_dlcSet))
			{
				return false;
			}
			object obj = this.lockObj;
			bool flag2;
			lock (obj)
			{
				flag2 = this.ownedEntitlements.Contains(DownloadableContentValidator.entitlementMap[_dlcSet]);
			}
			return flag2;
		}

		// Token: 0x0600D934 RID: 55604 RVA: 0x004DCFBC File Offset: 0x004DB1BC
		public bool OpenStore(EntitlementSetEnum _dlcSet, Action<EntitlementSetEnum> _onDlcPurchased)
		{
			DownloadableContentValidator.<>c__DisplayClass14_0 CS$<>8__locals1 = new DownloadableContentValidator.<>c__DisplayClass14_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1._onDlcPurchased = _onDlcPurchased;
			CS$<>8__locals1._dlcSet = _dlcSet;
			if (!DownloadableContentValidator.entitlementMap.ContainsKey(CS$<>8__locals1._dlcSet))
			{
				return false;
			}
			CS$<>8__locals1.dlcId = DownloadableContentValidator.entitlementMap[CS$<>8__locals1._dlcSet];
			if (!this.StartStoreOperation())
			{
				return true;
			}
			SDK.XStoreShowPurchaseUIAsync(this.storeContext, CS$<>8__locals1.dlcId, null, null, new XStoreShowPurchaseUICompleted(CS$<>8__locals1.<OpenStore>g__OnStoreClosed|0));
			return true;
		}

		// Token: 0x0600D935 RID: 55605 RVA: 0x004DD03C File Offset: 0x004DB23C
		[PublicizedFrom(EAccessModifier.Private)]
		public bool StartStoreOperation()
		{
			object obj = this.lockObj;
			bool flag2;
			lock (obj)
			{
				this.remainingStoreOperations++;
				if (this.storeContext == null)
				{
					int num = SDK.XStoreCreateContext(null, out this.storeContext);
					if (Unity.XGamingRuntime.Interop.HR.FAILED(num))
					{
						this.remainingStoreOperations--;
						Log.Error(string.Format("Failed to create store context with error {0}.", num));
						return false;
					}
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x0600D936 RID: 55606 RVA: 0x004DD0D4 File Offset: 0x004DB2D4
		[PublicizedFrom(EAccessModifier.Private)]
		public void CompleteStoreOperation()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				if (this.remainingStoreOperations > 0)
				{
					this.remainingStoreOperations--;
				}
				if (this.remainingStoreOperations == 0 && this.storeContext != null)
				{
					SDK.XStoreCloseContextHandle(this.storeContext);
					this.storeContext = null;
				}
			}
		}

		// Token: 0x0400A54E RID: 42318
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Dictionary<EntitlementSetEnum, string> entitlementMap = new Dictionary<EntitlementSetEnum, string>
		{
			{
				EntitlementSetEnum.MarauderCosmetic,
				"9P0P2QLB276Q"
			},
			{
				EntitlementSetEnum.HoarderCosmetic,
				"9NZ80ZC0SS1S"
			},
			{
				EntitlementSetEnum.DesertCosmetic,
				"9MZV1FWF2CGR"
			},
			{
				EntitlementSetEnum.ClassicSurvivorCosmetic,
				"9MWGC48ZGF76"
			},
			{
				EntitlementSetEnum.PirateCosmetic,
				"9P54R75H9N3Z"
			},
			{
				EntitlementSetEnum.ChristmasCosmetics,
				"9NB7W1P5CQ30"
			},
			{
				EntitlementSetEnum.HellreaverCosmetic,
				"9NJQPF9T4XLD"
			},
			{
				EntitlementSetEnum.ButcherCosmetic,
				"9N63SN1VPKR3"
			},
			{
				EntitlementSetEnum.BeachCosmetic,
				"9P1WF3JZN172"
			},
			{
				EntitlementSetEnum.WorkingStiffCosmetic,
				"9NT7PFJQ30S6"
			},
			{
				EntitlementSetEnum.HenpocalypseCosmetic,
				"9NL21ND88ZVM"
			},
			{
				EntitlementSetEnum.OktoberfestCosmetic,
				"9NQJBBMD3PFQ"
			},
			{
				EntitlementSetEnum.WraithWoodWitch,
				"9MWQDD1FMNN6"
			},
			{
				EntitlementSetEnum.ScarletScoundrel,
				"9NR0823XZJM7"
			},
			{
				EntitlementSetEnum.RedRidingRogue,
				"9PNHZG1GWC8G"
			},
			{
				EntitlementSetEnum.CreepyTheSnowman,
				"9NVMPJM51J83"
			},
			{
				EntitlementSetEnum.MolassesMarauder,
				"9PLLJ8D6NWSS"
			},
			{
				EntitlementSetEnum.NaughtyList,
				"9N8PR6PZ5LKT"
			}
		};

		// Token: 0x0400A54F RID: 42319
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly HashSet<string> ownedEntitlements = new HashSet<string>();

		// Token: 0x0400A550 RID: 42320
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly object lockObj = new object();

		// Token: 0x0400A551 RID: 42321
		[PublicizedFrom(EAccessModifier.Private)]
		public User user;

		// Token: 0x0400A552 RID: 42322
		[PublicizedFrom(EAccessModifier.Private)]
		public XStoreContext storeContext;

		// Token: 0x0400A553 RID: 42323
		[PublicizedFrom(EAccessModifier.Private)]
		public int remainingStoreOperations;
	}
}
