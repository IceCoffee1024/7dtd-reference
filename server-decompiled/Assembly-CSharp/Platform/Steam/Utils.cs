using System;
using InControl;
using Platform.Shared;
using Steamworks;

namespace Platform.Steam
{
	// Token: 0x02001D1B RID: 7451
	public class Utils : IUtils
	{
		// Token: 0x0600DC94 RID: 56468 RVA: 0x004ED27E File Offset: 0x004EB47E
		public void Init(IPlatform _owner)
		{
			this.owner = _owner;
			this.owner.Api.ClientApiInitialized += delegate
			{
				this.ResolveSteamBranchName();
			};
		}

		// Token: 0x0600DC95 RID: 56469 RVA: 0x004ED2A4 File Offset: 0x004EB4A4
		[PublicizedFrom(EAccessModifier.Private)]
		public void ResolveSteamBranchName()
		{
			if (this.owner.Api.ClientApiStatus != EApiStatus.Ok)
			{
				return;
			}
			string text;
			if (SteamApps.GetCurrentBetaName(out text, 128) && !string.IsNullOrEmpty(text))
			{
				this.branchName = text;
				return;
			}
			this.branchName = "public";
		}

		// Token: 0x0600DC96 RID: 56470 RVA: 0x004ED2ED File Offset: 0x004EB4ED
		public bool OpenBrowser(string _url)
		{
			if (global::Utils.IsValidWebUrl(ref _url))
			{
				SteamFriends.ActivateGameOverlayToWebPage(_url, EActivateGameOverlayToWebPageMode.k_EActivateGameOverlayToWebPageMode_Default);
			}
			return true;
		}

		// Token: 0x0600DC97 RID: 56471 RVA: 0x004ED300 File Offset: 0x004EB500
		public string GetPlatformLanguage()
		{
			if (GameManager.IsDedicatedServer)
			{
				return "english";
			}
			if (this.owner.Api.ClientApiStatus != EApiStatus.Ok)
			{
				Log.Warning("[Steam] Unable to get platform language, Steam not initialized");
				return "english";
			}
			string text = SteamUtils.GetSteamUILanguage().ToLower();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "english";
		}

		// Token: 0x0600DC98 RID: 56472 RVA: 0x004ED358 File Offset: 0x004EB558
		public string GetAppLanguage()
		{
			if (GameManager.IsDedicatedServer)
			{
				return "english";
			}
			if (this.owner.Api.ClientApiStatus != EApiStatus.Ok)
			{
				Log.Warning("[Steam] Unable to get app language, Steam not initialized");
				return "english";
			}
			string text = SteamApps.GetCurrentGameLanguage().ToLower();
			if (text == "latam")
			{
				text = "spanish";
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "english";
		}

		// Token: 0x0600DC99 RID: 56473 RVA: 0x004ED3C1 File Offset: 0x004EB5C1
		public string GetCountry()
		{
			if (GameManager.IsDedicatedServer)
			{
				return "??";
			}
			if (this.owner.Api.ClientApiStatus == EApiStatus.Ok)
			{
				return SteamUtils.GetIPCountry();
			}
			Log.Warning("[Steam] Unable to get country, Steam not initialized");
			return "??";
		}

		// Token: 0x0600DC9A RID: 56474 RVA: 0x004ED3F7 File Offset: 0x004EB5F7
		public string GetStoreBranchName()
		{
			return this.branchName;
		}

		// Token: 0x0600DC9B RID: 56475 RVA: 0x004ED3FF File Offset: 0x004EB5FF
		public void ClearTempFiles()
		{
			Platform.Shared.Utils.TryDeleteTempCacheContents();
		}

		// Token: 0x0600DC9C RID: 56476 RVA: 0x004ED406 File Offset: 0x004EB606
		public string GetTempFileName(string prefix = "", string suffix = "")
		{
			return Platform.Shared.Utils.GetRandomTempCacheFileName(prefix, suffix);
		}

		// Token: 0x0600DC9D RID: 56477 RVA: 0x004ED410 File Offset: 0x004EB610
		public bool? IsFamilyShare()
		{
			bool? flag;
			try
			{
				flag = new bool?(SteamApps.BIsSubscribedFromFamilySharing());
			}
			catch
			{
				flag = null;
			}
			return flag;
		}

		// Token: 0x0600DC9E RID: 56478 RVA: 0x000027FC File Offset: 0x000009FC
		public void ControllerDisconnected(InputDevice inputDevice)
		{
		}

		// Token: 0x0600DC9F RID: 56479 RVA: 0x004ED448 File Offset: 0x004EB648
		public string GetCrossplayPlayerIcon(EPlayGroup _playGroup, bool _fetchGenericIcons, EPlatformIdentifier _nativePlatform = EPlatformIdentifier.None)
		{
			switch (_playGroup)
			{
			case EPlayGroup.Standalone:
				if (_fetchGenericIcons)
				{
					return "ui_platform_pc";
				}
				break;
			case EPlayGroup.XBS:
				if (_fetchGenericIcons)
				{
					return "ui_platform_console";
				}
				break;
			case EPlayGroup.PS5:
				if (_fetchGenericIcons)
				{
					return "ui_platform_console";
				}
				break;
			}
			return string.Empty;
		}

		// Token: 0x0400A734 RID: 42804
		[PublicizedFrom(EAccessModifier.Private)]
		public IPlatform owner;

		// Token: 0x0400A735 RID: 42805
		[PublicizedFrom(EAccessModifier.Private)]
		public string branchName = "none";
	}
}
