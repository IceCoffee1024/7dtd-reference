using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using BhvrAnalyticsServices;
using BhvrAnalyticsServices.Interfaces;
using BhvrAnalyticsServices.Services;
using BhvrKraken.Services;
using BhvrKraken.Services.Config;
using BhvrKraken.Services.Util;
using Platform;
using SandboxOptions;
using Services;
using Services.Analytics;
using Services.Analytics.GameLog;
using UnityEngine;

// Token: 0x020011C7 RID: 4551
public class GameEntrypoint : MonoBehaviour
{
	// Token: 0x17001194 RID: 4500
	// (get) Token: 0x06009128 RID: 37160 RVA: 0x0036B204 File Offset: 0x00369404
	// (set) Token: 0x06009129 RID: 37161 RVA: 0x0036B20B File Offset: 0x0036940B
	public static bool EntrypointSuccess
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x0600912A RID: 37162 RVA: 0x0036B213 File Offset: 0x00369413
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		ThreadManager.RunCoroutineSync(GameEntrypoint.EntrypointCoroutine());
	}

	// Token: 0x0600912B RID: 37163 RVA: 0x0036B220 File Offset: 0x00369420
	public static bool FirstFrameInit()
	{
		Cursor.visible = false;
		ThreadManager.SetMainThreadRef(Thread.CurrentThread);
		PlatformOptimizations.Init();
		if (GameEntrypoint.HasPrefCollisions())
		{
			return false;
		}
		GamePrefs.InitPropertyDeclarations();
		if (!GameStartupHelper.Instance.InitCommandLine())
		{
			return false;
		}
		if (!string.IsNullOrEmpty(LaunchPrefs.RunAutomation.Value))
		{
			AutomationRunner.InitialiseLogging();
		}
		GameIO.InitializeUserDataPaths(LaunchPrefs.UserDataFolder.Value);
		if (!PlatformApplicationManager.Init())
		{
			return false;
		}
		if (!PlatformManager.Init())
		{
			return false;
		}
		ServiceProvider.Init();
		global::BhvrAnalyticsServices.LogLevel logLevel = global::BhvrAnalyticsServices.LogLevel.None;
		string launchArgument = GameUtils.GetLaunchArgument("analyticsLogLevel");
		if (launchArgument != null)
		{
			EnumUtils.TryParse<global::BhvrAnalyticsServices.LogLevel>(launchArgument, out logLevel, true);
		}
		ServiceProvider.Instance.Register(typeof(IAnalyticsService), AnalyticsServiceFactory.CreateAnalyticsService(AnalyticsServiceFactory.LoadServiceConfiguration(Helper.IsDevConfig()), EventTypes.VersionDictionary, logLevel, Constants.cVersionInformation.LongString));
		ServiceProvider.Instance.Get<IAnalyticsService>().StartService();
		global::Services.Analytics.GameLog.Utils.EnableGameLogs();
		ServiceProvider.Instance.Register(typeof(KrakenHealthService), KrakenServicesFactory.CreateKrakenService<KrakenHealthService>(Helper.IsDevConfig() ? KrakenServicesEnvSettings.Load().DevelopmentConfiguration : KrakenServicesEnvSettings.Load().ReleaseConfiguration));
		Application.targetFrameRate = (int)PlatformApplicationManager.Application.GetCurrentRefreshRate().value;
		return true;
	}

	// Token: 0x0600912C RID: 37164 RVA: 0x0036B34A File Offset: 0x0036954A
	public static IEnumerator EntrypointCoroutine()
	{
		if (GameEntrypoint.s_entrypointEntered)
		{
			while (!GameEntrypoint.s_entrypointFinished)
			{
				yield return null;
			}
			yield break;
		}
		GameEntrypoint.s_entrypointEntered = true;
		try
		{
			if (!GameEntrypoint.FirstFrameInit())
			{
				yield break;
			}
			yield return GameEntrypoint.EntrypointCoroutineInternal();
		}
		finally
		{
			GameEntrypoint.s_entrypointFinished = true;
			if (!GameEntrypoint.EntrypointSuccess)
			{
				Log.Error("[GameEntrypoint] Failed initializing core systems, shutting down");
				Application.Quit();
			}
		}
		yield break;
		yield break;
	}

	// Token: 0x0600912D RID: 37165 RVA: 0x0036B352 File Offset: 0x00369552
	[PublicizedFrom(EAccessModifier.Private)]
	public static IEnumerator EntrypointCoroutineInternal()
	{
		yield return SaveDataUtils.InitStaticCoroutine();
		yield return null;
		GameOptionsReset.Init();
		RoamingPrefs.Init();
		PrefVersionStore store = RoamingPrefs.Store;
		if (store != null)
		{
			store.Apply();
		}
		GamePrefs.InitPrefs();
		SandboxOptionManager.Current.Init();
		GamePrefs.SetupSandboxReferences();
		GameStats.SetupSandboxReferences();
		if (!GameStartupHelper.Instance.InitGamePrefs())
		{
			yield break;
		}
		PlatformManager.MultiPlatform.UserDataRoaming.ValidateRoamingMode();
		yield return null;
		try
		{
			Localization.Init();
		}
		catch (Exception ex)
		{
			Log.Exception(ex, string.Format("[GameEntrypoint] Failed initializing localization: {0}", ex.GetType()), "Game", new SdtdErrorCodes?(SdtdErrorCodes.LocalizationInitError));
			yield break;
		}
		GameEntrypoint.PerformKrakenHealthCheck();
		ProfileSDF.InitializeStatics();
		Archetype.InitializeStatics();
		GameEntrypoint.EntrypointSuccess = true;
		yield break;
	}

	// Token: 0x0600912E RID: 37166 RVA: 0x0036B35C File Offset: 0x0036955C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void PerformKrakenHealthCheck()
	{
		KrakenHealthService healthService = ServiceProvider.Instance.Get<KrakenHealthService>();
		KrakenHealthService healthService2 = healthService;
		bool flag;
		if (healthService2 == null)
		{
			flag = true;
		}
		else
		{
			RuntimeServiceConfiguration serviceConfiguration = healthService2.ServiceConfiguration;
			bool? flag2 = ((serviceConfiguration != null) ? new bool?(serviceConfiguration.IsKrakenHealthcheckEnabled) : null);
			bool flag3 = true;
			flag = !((flag2.GetValueOrDefault() == flag3) & (flag2 != null));
		}
		if (flag)
		{
			string text = "[GameEntrypoint] Skipping Healthcheck, Local HealthCheck Service is not available";
			Log.Warning(text);
			GameEntrypoint.LogHealthCheck(false, text);
			return;
		}
		ServiceProvider.Instance.Get<KrakenHealthService>().IsHealthy().ContinueWith(delegate(Task<bool?> healthcheckTask)
		{
			ThreadManager.AddSingleTaskMainThread("KrakenHealthCheck", delegate
			{
				GameEntrypoint.OnKrakenHealthCheckCompleted(healthcheckTask, healthService);
			});
		});
	}

	// Token: 0x0600912F RID: 37167 RVA: 0x0036B3FC File Offset: 0x003695FC
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnKrakenHealthCheckCompleted(Task<bool?> healthcheckTask, KrakenHealthService healthService)
	{
		bool flag = false;
		BhvrKraken.Services.Util.LogLevel logLevel = BhvrKraken.Services.Util.LogLevel.None;
		string text;
		try
		{
			if (healthcheckTask.IsCanceled || healthcheckTask.IsFaulted)
			{
				AggregateException exception = healthcheckTask.Exception;
				text = string.Format("[GameEntrypoint][{0}] Kraken Health check failed with exception: {1}", SdtdErrorCodes.KrakenHealthServiceError, (exception != null) ? exception.Message : null);
				logLevel = BhvrKraken.Services.Util.LogLevel.Error;
			}
			else
			{
				bool? result = healthcheckTask.Result;
				if (result != null && result.GetValueOrDefault())
				{
					flag = true;
					text = "[GameEntrypoint] Kraken Health check complete, service is up and running";
					logLevel = BhvrKraken.Services.Util.LogLevel.Info;
				}
				else
				{
					text = "[GameEntrypoint] Kraken Health check failed, service is unavailable or not healthy";
					logLevel = BhvrKraken.Services.Util.LogLevel.Warning;
				}
			}
		}
		catch (Exception ex)
		{
			text = string.Format("[GameEntrypoint] Perform Health Check threw an exception when checking the result \n {0}:{1}\nStackTrace:{2}", ex, ex.Message, ex.StackTrace);
			Log.Warning(text);
		}
		healthService.LogInternalMessage(text, logLevel);
		GameEntrypoint.LogHealthCheck(flag, text);
	}

	// Token: 0x06009130 RID: 37168 RVA: 0x0036B4C4 File Offset: 0x003696C4
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogHealthCheck(bool success, string message)
	{
		LoggerData loggerData = new LoggerData("[KrakenHealthService]", success ? null : new SdtdErrorCodes?(SdtdErrorCodes.KrakenHealthServiceError));
		global::Services.Analytics.GameLog.LoggerEventData loggerEventData = new global::Services.Analytics.GameLog.LoggerEventData(message, null, (success ? BhvrKraken.Services.Util.LogLevel.Info : BhvrKraken.Services.Util.LogLevel.Warning).ToString(), in loggerData);
		ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(loggerEventData);
	}

	// Token: 0x06009131 RID: 37169 RVA: 0x0036B524 File Offset: 0x00369724
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool HasPrefCollisions()
	{
		foreach (string text in EnumUtils.Names<EnumGamePrefs>())
		{
			ILaunchPref launchPref;
			if (LaunchPrefs.All.TryGetValue(text, out launchPref))
			{
				Log.Error(string.Concat(new string[] { "Name collision between LaunchPref '", launchPref.Name, "' and GamePref '", text, "'." }));
				return true;
			}
		}
		return false;
	}

	// Token: 0x06009132 RID: 37170 RVA: 0x0036B5B4 File Offset: 0x003697B4
	[Conditional("NEVER_DEFINED")]
	public static void ProfileSection(string identifier)
	{
		if (GameEntrypoint.s_profileTotal == null)
		{
			GameEntrypoint.s_profileTotal = new MicroStopwatch(true);
		}
		if (GameEntrypoint.s_profileSection == null)
		{
			GameEntrypoint.s_profileSection = new MicroStopwatch(true);
		}
		GameEntrypoint.s_profileIdentifier = identifier;
	}

	// Token: 0x06009133 RID: 37171 RVA: 0x0036B5E0 File Offset: 0x003697E0
	[Conditional("PROFILE_GAME_ENTRYPOINT")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ProfileSectionEnd()
	{
		if (GameEntrypoint.s_profileIdentifier == null)
		{
			return;
		}
		Log.Out(string.Format("[GameEntrypoint: Profile] Section {0} {1:F3} ms", GameEntrypoint.s_profileIdentifier, GameEntrypoint.s_profileSection.Elapsed.TotalMilliseconds));
		GameEntrypoint.s_profileSection.Restart();
		GameEntrypoint.s_profileIdentifier = null;
	}

	// Token: 0x06009134 RID: 37172 RVA: 0x0036B630 File Offset: 0x00369830
	[Conditional("PROFILE_GAME_ENTRYPOINT")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ProfileEnd()
	{
		if (GameEntrypoint.s_profileTotal == null)
		{
			return;
		}
		Log.Out(string.Format("[GameEntrypoint: Profile] TOTAL {0:F3} ms", GameEntrypoint.s_profileTotal.Elapsed.TotalMilliseconds));
		GameEntrypoint.s_profileTotal = null;
	}

	// Token: 0x04006B3D RID: 27453
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static bool s_entrypointEntered;

	// Token: 0x04006B3E RID: 27454
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static bool s_entrypointFinished;

	// Token: 0x04006B40 RID: 27456
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static MicroStopwatch s_profileTotal;

	// Token: 0x04006B41 RID: 27457
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static MicroStopwatch s_profileSection;

	// Token: 0x04006B42 RID: 27458
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static string s_profileIdentifier;
}
