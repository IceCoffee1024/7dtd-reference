using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016C7 RID: 5831
	[EventTitle("CosmeticUsage")]
	public class CosmeticUsageEventData : BaseEventData
	{
		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x0600B63F RID: 46655 RVA: 0x00440AC6 File Offset: 0x0043ECC6
		public override string EventType
		{
			get
			{
				return "cosmetic_usage";
			}
		}

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x0600B640 RID: 46656 RVA: 0x00440ACD File Offset: 0x0043ECCD
		// (set) Token: 0x0600B641 RID: 46657 RVA: 0x00440AD5 File Offset: 0x0043ECD5
		[JsonProperty(PropertyName = "server_id")]
		[Description("Id of the connected server, null if not in one")]
		public string ServerId { get; set; }

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x0600B642 RID: 46658 RVA: 0x00440ADE File Offset: 0x0043ECDE
		// (set) Token: 0x0600B643 RID: 46659 RVA: 0x00440AE6 File Offset: 0x0043ECE6
		[JsonProperty(PropertyName = "save_id")]
		[Description("Unique Id of the world save")]
		public string SaveId { get; set; }

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x0600B644 RID: 46660 RVA: 0x00440AEF File Offset: 0x0043ECEF
		// (set) Token: 0x0600B645 RID: 46661 RVA: 0x00440AF7 File Offset: 0x0043ECF7
		[JsonProperty(PropertyName = "cosmetic_change_ts")]
		[Description("The moment when the player equipped the item.")]
		[DateTimeFormat]
		public string CosmeticChangeTimestamp { get; set; }

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x0600B646 RID: 46662 RVA: 0x00440B00 File Offset: 0x0043ED00
		// (set) Token: 0x0600B647 RID: 46663 RVA: 0x00440B08 File Offset: 0x0043ED08
		[JsonProperty(PropertyName = "slot")]
		[Description("The slot where the equipment goes.")]
		public string Slot { get; set; }

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x0600B648 RID: 46664 RVA: 0x00440B11 File Offset: 0x0043ED11
		// (set) Token: 0x0600B649 RID: 46665 RVA: 0x00440B19 File Offset: 0x0043ED19
		[JsonProperty(PropertyName = "cosmetic_name")]
		[Description("The name of the item (truncated to the first 50 characters)")]
		[JsonConverter(typeof(TruncateStringSerializerConverter))]
		public string CosmeticName { get; set; }

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x0600B64A RID: 46666 RVA: 0x00440B22 File Offset: 0x0043ED22
		// (set) Token: 0x0600B64B RID: 46667 RVA: 0x00440B2A File Offset: 0x0043ED2A
		[JsonProperty(PropertyName = "set_name")]
		[Description("If the item is part of a set, we would like to know the set name.")]
		public string SetName { get; set; }

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x0600B64C RID: 46668 RVA: 0x00440B33 File Offset: 0x0043ED33
		// (set) Token: 0x0600B64D RID: 46669 RVA: 0x00440B3B File Offset: 0x0043ED3B
		[JsonProperty(PropertyName = "model_name")]
		[Description("Name of the character model used by the player")]
		public string ModelName { get; set; }

		// Token: 0x0400887C RID: 34940
		[JsonProperty(PropertyName = "character_gender")]
		[Description("Gender either male or female")]
		public string CharacterGender;
	}
}
