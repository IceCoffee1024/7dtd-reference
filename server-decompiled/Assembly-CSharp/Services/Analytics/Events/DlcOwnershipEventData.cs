using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events
{
	// Token: 0x020016C8 RID: 5832
	[EventTitle("DLC Ownership")]
	public class DlcOwnershipEventData : BaseEventData
	{
		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x0600B64F RID: 46671 RVA: 0x00440B44 File Offset: 0x0043ED44
		public override string EventType
		{
			get
			{
				return "dlc_ownership";
			}
		}

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x0600B650 RID: 46672 RVA: 0x00440B4B File Offset: 0x0043ED4B
		// (set) Token: 0x0600B651 RID: 46673 RVA: 0x00440B53 File Offset: 0x0043ED53
		[JsonProperty(PropertyName = "dlc_owned")]
		[Description("Dlc owned by a player, Acquired data is steam only ")]
		public IEnumerable<DlcOwnershipEventData.EntitlementData> DlcOwned { get; set; }

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x0600B652 RID: 46674 RVA: 0x00440B5C File Offset: 0x0043ED5C
		// (set) Token: 0x0600B653 RID: 46675 RVA: 0x00440B64 File Offset: 0x0043ED64
		[JsonProperty(PropertyName = "is_family_share")]
		[Description("Is the user playing form a family library? (Steam Only)")]
		public bool? IsFamilyShare { get; set; }

		// Token: 0x020016C9 RID: 5833
		[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
		public struct EntitlementData
		{
			// Token: 0x04008880 RID: 34944
			public string Name;

			// Token: 0x04008881 RID: 34945
			public string ID;

			// Token: 0x04008882 RID: 34946
			public string AcquiredDate;
		}
	}
}
