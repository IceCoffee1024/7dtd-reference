using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BhvrAnalyticsServices.Interfaces;
using Platform;
using Platform.EOS;
using SandboxOptions;
using Services.Analytics.Events;
using Steamworks;
using UnityEngine;

namespace Services.Analytics
{
	// Token: 0x020016B5 RID: 5813
	public static class Helper
	{
		// Token: 0x0600B598 RID: 46488 RVA: 0x0043F860 File Offset: 0x0043DA60
		public static bool IsBuffEventValidOrNew(BuffValue buffV)
		{
			DateTime dateTime;
			return !Helper.DictionaryStatusTime.TryGetValue(buffV, out dateTime) || (DateTime.UtcNow - dateTime).TotalSeconds >= 60.0;
		}

		// Token: 0x0600B599 RID: 46489 RVA: 0x0043F89F File Offset: 0x0043DA9F
		public static void SetUseDateTimeForBuff(BuffValue buffV, DateTime time)
		{
			Helper.DictionaryStatusTime[buffV] = time;
		}

		// Token: 0x0600B59A RID: 46490 RVA: 0x0043F8B0 File Offset: 0x0043DAB0
		public static string GetServerId()
		{
			GameServerInfo currentGameServerInfoServerOrClient = SingletonMonoBehaviour<ConnectionManager>.Instance.CurrentGameServerInfoServerOrClient;
			string text = ((currentGameServerInfoServerOrClient != null) ? currentGameServerInfoServerOrClient.GetValue(GameInfoString.UniqueId) : null);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return null;
		}

		// Token: 0x0600B59B RID: 46491 RVA: 0x0043F8E1 File Offset: 0x0043DAE1
		public static string GetSaveId()
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				return GamePrefs.GetString(EnumGamePrefs.GameGuidClient);
			}
			if (!(GameManager.Instance != null))
			{
				return null;
			}
			World world = GameManager.Instance.World;
			if (world == null)
			{
				return null;
			}
			return world.Guid;
		}

		// Token: 0x0600B59C RID: 46492 RVA: 0x0043F920 File Offset: 0x0043DB20
		public static int? GetServerPlayerCount()
		{
			World world = GameManager.Instance.World;
			if (world == null)
			{
				return null;
			}
			if (GameManager.IsDedicatedServer)
			{
				return new int?(world.Players.dict.Values.Count);
			}
			if (world.Players.dict.Values.Count <= 0)
			{
				return null;
			}
			return new int?(world.Players.dict.Values.Count);
		}

		// Token: 0x0600B59D RID: 46493 RVA: 0x0043F9A4 File Offset: 0x0043DBA4
		public static bool IsDevConfig()
		{
			if (!GameManager.IsDedicatedServer && PlatformManager.NativePlatform.PlatformIdentifier == EPlatformIdentifier.Steam)
			{
				try
				{
					string text;
					if (SteamApps.GetCurrentBetaName(out text, 128) && text.StartsWith("testing_", StringComparison.Ordinal))
					{
						return true;
					}
					return false;
				}
				catch (Exception ex)
				{
					Log.Out(string.Format("[Analytics] Failed to find current Steam Branch\n{0}\n{1}", ex, ex.Message));
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600B59E RID: 46494 RVA: 0x0043FA18 File Offset: 0x0043DC18
		public static string GetSaveID()
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				return GamePrefs.GetString(EnumGamePrefs.GameGuidClient);
			}
			World world = GameManager.Instance.World;
			if (world == null)
			{
				return null;
			}
			return world.Guid;
		}

		// Token: 0x0600B59F RID: 46495 RVA: 0x0043FA46 File Offset: 0x0043DC46
		public static IList<Mod> GetTruncatedLoadedMods(int modCountLimit)
		{
			return ModManager.GetLoadedMods().GetRange(0, Math.Min(ModManager.GetLoadedMods().Count, modCountLimit));
		}

		// Token: 0x0600B5A0 RID: 46496 RVA: 0x0043FA64 File Offset: 0x0043DC64
		public static Dictionary<string, string> GetSandboxSettingsDelta(SandboxOptionPreset preset)
		{
			return preset.PresetValues.ToDictionary<KeyValuePair<global::SandboxOptions.SandboxOptions, int>, string, string>((KeyValuePair<global::SandboxOptions.SandboxOptions, int> kvp) => SandboxOptionManager.Current.SandboxOptionsDict[kvp.Key].OptionName, (KeyValuePair<global::SandboxOptions.SandboxOptions, int> kvp) => SandboxOptionManager.Current.SandboxOptionsDict[kvp.Key].GetValueTextFromIndex(kvp.Value, "english"));
		}

		// Token: 0x0600B5A1 RID: 46497 RVA: 0x0043FABA File Offset: 0x0043DCBA
		public static bool IsEditingOrPlaytesting()
		{
			return GameManager.Instance.IsEditMode() || GameUtils.IsPlaytesting();
		}

		// Token: 0x0600B5A2 RID: 46498 RVA: 0x0043FACF File Offset: 0x0043DCCF
		public static IEnumerator LoginEventAnalyticCoroutine(bool isNewLogin)
		{
			float startTime = Time.realtimeSinceStartup;
			for (;;)
			{
				IPlatform backendPlatform = PlatformManager.BackendPlatform;
				bool flag;
				if (backendPlatform == null)
				{
					flag = false;
				}
				else
				{
					IPlatformApi api = backendPlatform.Api;
					EApiStatus? eapiStatus = ((api != null) ? new EApiStatus?(api.ClientApiStatus) : null);
					EApiStatus eapiStatus2 = EApiStatus.Ok;
					flag = (eapiStatus.GetValueOrDefault() == eapiStatus2) & (eapiStatus != null);
				}
				if (!flag || PlatformManager.BackendPlatform.User.UserStatus != EUserStatus.NotAttempted || Time.realtimeSinceStartup - startTime > 60f)
				{
					break;
				}
				yield return Helper.WaitForOneSecondRealtime;
			}
			LoginEventData loginEventData = new LoginEventData();
			loginEventData.SessionStartTimeStamp = DateTime.UtcNow.ToString("O");
			loginEventData.CrossplayEnabled = GamePrefs.GetBool(EnumGamePrefs.OptionsCrossplay);
			LoginEventData loginEventData2 = loginEventData;
			EUserAccountState userAccountState = EosHelpers.UserAccountState;
			bool? flag2;
			if (userAccountState != EUserAccountState.NewUser)
			{
				if (userAccountState == EUserAccountState.Unknown)
				{
					flag2 = null;
				}
				else
				{
					flag2 = new bool?(false);
				}
			}
			else
			{
				flag2 = new bool?(true);
			}
			loginEventData2.IsFirstLaunchEos = flag2;
			loginEventData.IsNewLogin = isNewLogin;
			LoginEventData loginEventData3 = loginEventData;
			IAnalyticsService analyticsService = ServiceProvider.Instance.Get<IAnalyticsService>();
			analyticsService.LogEvent(loginEventData3);
			SingletonMonoBehaviour<ConnectionManager>.Instance.BeginHeartbeat((float)analyticsService.Configuration.HeartbeatInSeconds);
			if (isNewLogin)
			{
				analyticsService.LogEvent(new HardwareInfoEventData());
				if (PlatformManager.NativePlatform.Api.ClientApiStatus != EApiStatus.Ok)
				{
					PlatformManager.NativePlatform.Api.ClientApiInitialized += Helper.<LoginEventAnalyticCoroutine>g__OnClientApiInitialized|17_0;
				}
				else
				{
					GameManager.Instance.StartCoroutine(Helper.LogDlcEntitlementsAnalytic());
				}
			}
			yield break;
		}

		// Token: 0x0600B5A3 RID: 46499 RVA: 0x0043FADE File Offset: 0x0043DCDE
		[PublicizedFrom(EAccessModifier.Private)]
		public static IEnumerator LogDlcEntitlementsAnalytic()
		{
			while (EntitlementManager.Instance.IsFetchingEntitlements())
			{
				yield return null;
			}
			List<DlcOwnershipEventData.EntitlementData> list = (from entitlement in EnumUtils.Values<EntitlementSetEnum>()
				where entitlement > EntitlementSetEnum.None
				where EntitlementManager.Instance.HasEntitlement(entitlement)
				select entitlement).Select<EntitlementSetEnum, DlcOwnershipEventData.EntitlementData>(delegate(EntitlementSetEnum entitlement)
			{
				DateTime? dateTime;
				return new DlcOwnershipEventData.EntitlementData
				{
					Name = entitlement.ToStringCached<EntitlementSetEnum>(),
					ID = EntitlementManager.Instance.GetEntitlementSetId(entitlement),
					AcquiredDate = ((EntitlementManager.Instance.GetAcquiredDate(entitlement) != null) ? dateTime.GetValueOrDefault().ToUniversalTime().ToString("o") : null)
				};
			}).ToList<DlcOwnershipEventData.EntitlementData>();
			IAnalyticsService analyticsService = ServiceProvider.Instance.Get<IAnalyticsService>();
			DlcOwnershipEventData dlcOwnershipEventData = new DlcOwnershipEventData();
			dlcOwnershipEventData.DlcOwned = ((list.Count > 0) ? list : null);
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			bool? flag;
			if (nativePlatform == null)
			{
				flag = null;
			}
			else
			{
				IUtils utils = nativePlatform.Utils;
				flag = ((utils != null) ? utils.IsFamilyShare() : null);
			}
			dlcOwnershipEventData.IsFamilyShare = flag;
			analyticsService.LogEvent(dlcOwnershipEventData);
			yield break;
		}

		// Token: 0x0600B5A5 RID: 46501 RVA: 0x0043FB01 File Offset: 0x0043DD01
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Internal)]
		public static void <LoginEventAnalyticCoroutine>g__OnClientApiInitialized|17_0()
		{
			PlatformManager.NativePlatform.Api.ClientApiInitialized -= Helper.<LoginEventAnalyticCoroutine>g__OnClientApiInitialized|17_0;
			GameManager.Instance.StartCoroutine(Helper.LogDlcEntitlementsAnalytic());
		}

		// Token: 0x04008815 RID: 34837
		public const int ModCountLimit = 100;

		// Token: 0x04008816 RID: 34838
		[PublicizedFrom(EAccessModifier.Private)]
		public const string TestingPrefix = "testing_";

		// Token: 0x04008817 RID: 34839
		public const int MinIntervalStatusUpdate = 60;

		// Token: 0x04008818 RID: 34840
		[PublicizedFrom(EAccessModifier.Private)]
		public const float BackendLoginTimeoutSeconds = 60f;

		// Token: 0x04008819 RID: 34841
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly WaitForSecondsRealtime WaitForOneSecondRealtime = new WaitForSecondsRealtime(1f);

		// Token: 0x0400881A RID: 34842
		[PublicizedFrom(EAccessModifier.Private)]
		public static Dictionary<BuffValue, DateTime> DictionaryStatusTime = new Dictionary<BuffValue, DateTime>();

		// Token: 0x020016B6 RID: 5814
		public enum GenderType
		{
			// Token: 0x0400881C RID: 34844
			Male,
			// Token: 0x0400881D RID: 34845
			Female
		}
	}
}
