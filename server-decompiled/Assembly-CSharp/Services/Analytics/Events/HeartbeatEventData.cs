using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016CD RID: 5837
	[EventTitle("Heartbeat")]
	public class HeartbeatEventData : BaseEventData
	{
		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x0600B662 RID: 46690 RVA: 0x00440C9D File Offset: 0x0043EE9D
		public override string EventType
		{
			get
			{
				return "heartbeat";
			}
		}

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x0600B663 RID: 46691 RVA: 0x00440CA4 File Offset: 0x0043EEA4
		// (set) Token: 0x0600B664 RID: 46692 RVA: 0x00440CAC File Offset: 0x0043EEAC
		[JsonProperty(PropertyName = "heartbeat_ts")]
		[Description("Timestamp of the heartbeat. Sent every 5 minutes after login")]
		[DateTimeFormat]
		public string HeartbeatTimestamp { get; set; }

		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x0600B665 RID: 46693 RVA: 0x00440CB5 File Offset: 0x0043EEB5
		// (set) Token: 0x0600B666 RID: 46694 RVA: 0x00440CBD File Offset: 0x0043EEBD
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server, null if not in one")]
		public string ServerId { get; set; }

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x0600B667 RID: 46695 RVA: 0x00440CC6 File Offset: 0x0043EEC6
		// (set) Token: 0x0600B668 RID: 46696 RVA: 0x00440CCE File Offset: 0x0043EECE
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x0600B669 RID: 46697 RVA: 0x00440CD7 File Offset: 0x0043EED7
		// (set) Token: 0x0600B66A RID: 46698 RVA: 0x00440CDF File Offset: 0x0043EEDF
		[JsonProperty(PropertyName = "player_count")]
		[Description("The player count of the active zero, null when no server or 0 when not a dedicated server")]
		public int? PlayerCount { get; set; }

		// Token: 0x0400889C RID: 34972
		[JsonProperty(PropertyName = "context_data")]
		[Description("The context surounding the heartbeat")]
		public HeartbeatEventData.ContextDataType ContextData;

		// Token: 0x020016CE RID: 5838
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public readonly struct ContextDataType
		{
			// Token: 0x0600B66C RID: 46700 RVA: 0x00440CE8 File Offset: 0x0043EEE8
			public ContextDataType(bool inEditingMode, bool isPlayTesting, bool inWorld, bool inMenu, bool isPaused, string menuType)
			{
				this.InEditingMode = inEditingMode;
				this.IsPlayTesting = isPlayTesting;
				this.InWorld = inWorld;
				this.IsPaused = isPaused;
				this.InMenu = inMenu;
				this.MenuType = menuType;
			}

			// Token: 0x0400889D RID: 34973
			public readonly bool InEditingMode;

			// Token: 0x0400889E RID: 34974
			public readonly bool IsPlayTesting;

			// Token: 0x0400889F RID: 34975
			public readonly bool InWorld;

			// Token: 0x040088A0 RID: 34976
			public readonly bool IsPaused;

			// Token: 0x040088A1 RID: 34977
			public readonly bool InMenu;

			// Token: 0x040088A2 RID: 34978
			public readonly string MenuType;
		}
	}
}
