using System;
using System.Collections;
using Platform;
using UnityEngine;

// Token: 0x02001329 RID: 4905
public class TitleStorageOverridesManager
{
	// Token: 0x17001285 RID: 4741
	// (get) Token: 0x06009AE2 RID: 39650 RVA: 0x003AC1F5 File Offset: 0x003AA3F5
	public static TitleStorageOverridesManager Instance
	{
		get
		{
			TitleStorageOverridesManager titleStorageOverridesManager;
			if ((titleStorageOverridesManager = TitleStorageOverridesManager.instance) == null)
			{
				titleStorageOverridesManager = (TitleStorageOverridesManager.instance = new TitleStorageOverridesManager());
			}
			return titleStorageOverridesManager;
		}
	}

	// Token: 0x14000100 RID: 256
	// (add) Token: 0x06009AE3 RID: 39651 RVA: 0x003AC20C File Offset: 0x003AA40C
	// (remove) Token: 0x06009AE4 RID: 39652 RVA: 0x003AC244 File Offset: 0x003AA444
	[method: PublicizedFrom(EAccessModifier.Private)]
	public event Action<TitleStorageOverridesManager.TSOverrides> fetchFinished;

	// Token: 0x17001286 RID: 4742
	// (get) Token: 0x06009AE5 RID: 39653 RVA: 0x003AC27C File Offset: 0x003AA47C
	public static DateTime UtcNow
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			ServerDateTimeResult serverClockSync = GameManager.ServerClockSync;
			if (!serverClockSync.RequestComplete || serverClockSync.HasError)
			{
				return DateTime.UtcNow;
			}
			return DateTime.UtcNow.AddSeconds((double)(-(double)serverClockSync.SecondsOffset));
		}
	}

	// Token: 0x06009AE6 RID: 39654 RVA: 0x003AC2C0 File Offset: 0x003AA4C0
	public void FetchFromSource(Action<TitleStorageOverridesManager.TSOverrides> _callback)
	{
		IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
		if (crossplatformPlatform == null || crossplatformPlatform.PlatformIdentifier != EPlatformIdentifier.EOS)
		{
			if (_callback != null)
			{
				_callback(TitleStorageOverridesManager.TSOverrides.DefaultInstance);
			}
			return;
		}
		bool flag = false;
		object obj = this.fetchLock;
		lock (obj)
		{
			if (!this.fetching)
			{
				flag = true;
				this.fetching = true;
			}
			this.fetchFinished += _callback;
		}
		if (flag)
		{
			ThreadManager.StartCoroutine(this.RequestDataCo());
		}
	}

	// Token: 0x06009AE7 RID: 39655 RVA: 0x003AC34C File Offset: 0x003AA54C
	public void ClearOverrides()
	{
		this.overrides = TitleStorageOverridesManager.TSOverrides.DefaultInstance;
	}

	// Token: 0x06009AE8 RID: 39656 RVA: 0x003AC35C File Offset: 0x003AA55C
	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetLocalPlatformNetworkString()
	{
		if ((DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX).IsCurrent())
		{
			if (PlatformManager.NativePlatform.PlatformIdentifier == EPlatformIdentifier.Steam)
			{
				return "Standalone_Steam";
			}
			if (PlatformManager.NativePlatform.PlatformIdentifier == EPlatformIdentifier.XBL)
			{
				return "Standalone_XBL";
			}
		}
		else
		{
			if (DeviceFlag.XBoxSeriesX.IsCurrent())
			{
				return "XboxSeriesX_XBL";
			}
			if (DeviceFlag.XBoxSeriesS.IsCurrent())
			{
				return "XboxSeriesS_XBL";
			}
			if (DeviceFlag.PS5.IsCurrent())
			{
				return "PS5_PSN";
			}
		}
		return null;
	}

	// Token: 0x06009AE9 RID: 39657 RVA: 0x003AC3C4 File Offset: 0x003AA5C4
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator RequestDataCo()
	{
		TitleStorageOverridesManager.<>c__DisplayClass17_0 CS$<>8__locals1 = new TitleStorageOverridesManager.<>c__DisplayClass17_0();
		CS$<>8__locals1.<>4__this = this;
		try
		{
			if ((DateTime.Now - this.lastSuccess).TotalMinutes < 5.0)
			{
				Log.Out("[TitleStorageOverridesManager] Using cached last success.");
				yield break;
			}
			IRemoteFileStorage storage = PlatformManager.MultiPlatform.RemoteFileStorage;
			if (storage == null)
			{
				Log.Warning("[TitleStorageOverridesManager] No remote file storage implementation available.");
				yield break;
			}
			bool loggedSlow = false;
			float startTime = Time.time;
			while (!storage.IsReady)
			{
				if (storage.Unavailable)
				{
					Log.Warning("[TitleStorageOverridesManager] Remote Storage is unavailable");
					this.ClearOverrides();
					yield break;
				}
				yield return null;
				if (!loggedSlow && Time.time > startTime + 30f)
				{
					loggedSlow = true;
					Log.Warning("[TitleStorageOverridesManager] Waiting for title storage overrides from remote storage exceeded 30s");
				}
			}
			CS$<>8__locals1.fileDownloadComplete = false;
			float fileDownloadStart = Time.time;
			storage.GetFile("PlatformOverrides", new IRemoteFileStorage.FileDownloadCompleteCallback(CS$<>8__locals1.<RequestDataCo>g__fileDownloadedCallback|0));
			while (!CS$<>8__locals1.fileDownloadComplete)
			{
				if (Time.time - fileDownloadStart > 5f)
				{
					storage.CancelGetFile("PlatformOverrides", "Timed Out");
				}
				yield return null;
			}
			storage = null;
		}
		finally
		{
			TransformDebug.ApplyRemoteSetting(this.overrides.TransformDebug);
			object obj = this.fetchLock;
			lock (obj)
			{
				Action<TitleStorageOverridesManager.TSOverrides> action = this.fetchFinished;
				if (action != null)
				{
					action(this.overrides);
				}
				this.fetchFinished = null;
				this.fetching = false;
			}
		}
		yield break;
		yield break;
	}

	// Token: 0x040074A3 RID: 29859
	public const string RFSUri = "PlatformOverrides";

	// Token: 0x040074A4 RID: 29860
	[PublicizedFrom(EAccessModifier.Private)]
	public static TitleStorageOverridesManager instance;

	// Token: 0x040074A5 RID: 29861
	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime lastSuccess = DateTime.MinValue;

	// Token: 0x040074A6 RID: 29862
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly object fetchLock = new object();

	// Token: 0x040074A7 RID: 29863
	[PublicizedFrom(EAccessModifier.Private)]
	public bool fetching;

	// Token: 0x040074A9 RID: 29865
	[PublicizedFrom(EAccessModifier.Private)]
	public TitleStorageOverridesManager.TSOverrides overrides = TitleStorageOverridesManager.TSOverrides.DefaultInstance;

	// Token: 0x0200132A RID: 4906
	public struct TSOverrides
	{
		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06009AEB RID: 39659 RVA: 0x003AC3FC File Offset: 0x003AA5FC
		public static TitleStorageOverridesManager.TSOverrides DefaultInstance
		{
			get
			{
				return new TitleStorageOverridesManager.TSOverrides
				{
					Crossplay = true,
					KrakenEnabled = true
				};
			}
		}

		// Token: 0x040074AA RID: 29866
		public bool Crossplay;

		// Token: 0x040074AB RID: 29867
		public bool TransformDebug;

		// Token: 0x040074AC RID: 29868
		public bool KrakenEnabled;
	}
}
