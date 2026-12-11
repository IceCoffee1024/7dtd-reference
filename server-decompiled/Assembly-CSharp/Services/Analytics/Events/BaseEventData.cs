using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using BhvrAnalyticsServices.Interfaces;
using Newtonsoft.Json;
using Platform;
using UnityEngine;

namespace Services.Analytics.Events
{
	// Token: 0x020016C3 RID: 5827
	[JsonObject(MemberSerialization.OptIn, ItemNullValueHandling = NullValueHandling.Ignore)]
	public abstract class BaseEventData : IAnalyticsEventData
	{
		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x0600B5F8 RID: 46584
		public abstract string EventType { get; }

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x0600B5F9 RID: 46585 RVA: 0x0044078D File Offset: 0x0043E98D
		[JsonProperty(PropertyName = "provider_user_id")]
		[Description("The unique player identifier based on the provider_id (anonymized)")]
		[KrakenIdTransform("$.provider_user_id")]
		public string ProviderUserId { get; }

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x0600B5FA RID: 46586 RVA: 0x00440798 File Offset: 0x0043E998
		[JsonProperty(PropertyName = "session_build")]
		[Description("The name of the build used for the game session initiated (patch/CL number)")]
		public string SessionBuild
		{
			get
			{
				return Constants.cVersionInformation.Build.ToString();
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x0600B5FB RID: 46587 RVA: 0x004407B7 File Offset: 0x0043E9B7
		[JsonProperty(PropertyName = "game_version")]
		[Description("The name of the game version (Major.Minor.Hotfix)")]
		public string GameVersion
		{
			get
			{
				return Constants.cVersionInformation.ShortString;
			}
		}

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x0600B5FC RID: 46588 RVA: 0x004407C3 File Offset: 0x0043E9C3
		[JsonProperty(PropertyName = "easy_anti_cheat_enabled")]
		[Description("TRUE if the player launched with EAC activated")]
		public bool EasyAntiCheatEnabled { get; }

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x0600B5FD RID: 46589 RVA: 0x004407CB File Offset: 0x0043E9CB
		[JsonProperty(PropertyName = "steam_branch_name")]
		[Description("The name of the steam branch")]
		public string SteamBranchName
		{
			get
			{
				IPlatform nativePlatform = PlatformManager.NativePlatform;
				string text;
				if (nativePlatform == null)
				{
					text = null;
				}
				else
				{
					IUtils utils = nativePlatform.Utils;
					text = ((utils != null) ? utils.GetStoreBranchName() : null);
				}
				return text ?? "none";
			}
		}

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x0600B5FE RID: 46590 RVA: 0x004407F3 File Offset: 0x0043E9F3
		[JsonProperty(PropertyName = "platform")]
		[Description("The platform that the game session was initiated on.")]
		public string Platform { get; }

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x0600B5FF RID: 46591 RVA: 0x004407FB File Offset: 0x0043E9FB
		[JsonProperty(PropertyName = "provider")]
		[Description("Provider Used to launch the game (Steam, XBL, PSN)")]
		public string Provider { get; }

		// Token: 0x0600B600 RID: 46592 RVA: 0x00440804 File Offset: 0x0043EA04
		[PublicizedFrom(EAccessModifier.Protected)]
		public BaseEventData()
		{
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			string text;
			if (nativePlatform == null)
			{
				text = null;
			}
			else
			{
				IUserClient user = nativePlatform.User;
				if (user == null)
				{
					text = null;
				}
				else
				{
					PlatformUserIdentifierAbs platformUserId = user.PlatformUserId;
					text = ((platformUserId != null) ? platformUserId.ReadablePlatformUserIdentifier : null);
				}
			}
			this.ProviderUserId = text;
			IPlatform multiPlatform = PlatformManager.MultiPlatform;
			bool? flag;
			if (multiPlatform == null)
			{
				flag = null;
			}
			else
			{
				IAntiCheatClient antiCheatClient = multiPlatform.AntiCheatClient;
				flag = ((antiCheatClient != null) ? new bool?(antiCheatClient.ClientAntiCheatEnabled()) : null);
			}
			bool? flag2 = flag;
			this.EasyAntiCheatEnabled = flag2.GetValueOrDefault();
			this.Platform = Application.platform.ToString();
			IPlatform nativePlatform2 = PlatformManager.NativePlatform;
			this.Provider = ((nativePlatform2 != null) ? nativePlatform2.PlatformIdentifier.ToString() : null) ?? "Unknown";
			base..ctor();
		}
	}
}
