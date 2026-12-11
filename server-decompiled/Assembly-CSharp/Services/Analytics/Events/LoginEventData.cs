using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016CF RID: 5839
	[EventTitle("Login")]
	public class LoginEventData : BaseEventData
	{
		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x0600B66D RID: 46701 RVA: 0x00440D17 File Offset: 0x0043EF17
		public override string EventType
		{
			get
			{
				return "login";
			}
		}

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x0600B66E RID: 46702 RVA: 0x00440D1E File Offset: 0x0043EF1E
		// (set) Token: 0x0600B66F RID: 46703 RVA: 0x00440D26 File Offset: 0x0043EF26
		[JsonProperty(PropertyName = "session_start_ts")]
		[DateTimeFormat]
		[Description("the timestamp in UTC when the session was launched")]
		public string SessionStartTimeStamp { get; set; }

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x0600B670 RID: 46704 RVA: 0x00440D2F File Offset: 0x0043EF2F
		[JsonProperty(PropertyName = "country_code", NullValueHandling = NullValueHandling.Include)]
		[Description("The country that the game session was initiated from. Converted From IP Address")]
		public string CountryCode { get; }

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x0600B671 RID: 46705 RVA: 0x00440D37 File Offset: 0x0043EF37
		// (set) Token: 0x0600B672 RID: 46706 RVA: 0x00440D3F File Offset: 0x0043EF3F
		[JsonProperty(PropertyName = "ip")]
		[IpToCountryTransform("$.ip")]
		[DropTransform("$.ip")]
		[EventAdditionalProperty]
		public string IP { get; set; }

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x0600B673 RID: 46707 RVA: 0x00440D48 File Offset: 0x0043EF48
		// (set) Token: 0x0600B674 RID: 46708 RVA: 0x00440D50 File Offset: 0x0043EF50
		[JsonProperty(PropertyName = "crossplay_enabled")]
		[Description("Was crossplay enabled when the player launched the game")]
		public bool CrossplayEnabled { get; set; }

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x0600B675 RID: 46709 RVA: 0x00440D59 File Offset: 0x0043EF59
		// (set) Token: 0x0600B676 RID: 46710 RVA: 0x00440D61 File Offset: 0x0043EF61
		[JsonProperty(PropertyName = "is_first_launch_eos")]
		[Description("A flag to identify first session based on EOS")]
		public bool? IsFirstLaunchEos { get; set; }

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x0600B677 RID: 46711 RVA: 0x00440D6A File Offset: 0x0043EF6A
		// (set) Token: 0x0600B678 RID: 46712 RVA: 0x00440D72 File Offset: 0x0043EF72
		[JsonProperty(PropertyName = "is_new_login")]
		[Description("Is false if the session became stale")]
		public bool IsNewLogin { get; set; }
	}
}
