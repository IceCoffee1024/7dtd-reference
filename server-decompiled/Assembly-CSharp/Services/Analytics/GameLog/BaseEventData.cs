using System;
using BhvrAnalyticsServices.Interfaces;
using Newtonsoft.Json;
using UnityEngine;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016BB RID: 5819
	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore, MemberSerialization = MemberSerialization.OptOut)]
	public abstract class BaseEventData : IGameLogEventData
	{
		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x0600B5BD RID: 46525 RVA: 0x0043FF56 File Offset: 0x0043E156
		public string BuildVersion
		{
			get
			{
				return Constants.cVersionInformation.LongString;
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x0600B5BE RID: 46526
		[JsonIgnore]
		public abstract string EventType { get; }

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x0600B5BF RID: 46527 RVA: 0x0043FF62 File Offset: 0x0043E162
		// (set) Token: 0x0600B5C0 RID: 46528 RVA: 0x0043FF6A File Offset: 0x0043E16A
		public string SessionID
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x0600B5C1 RID: 46529 RVA: 0x0043FF73 File Offset: 0x0043E173
		public string Platform
		{
			get
			{
				return Application.platform.ToStringCached<RuntimePlatform>();
			}
		}

		// Token: 0x0600B5C2 RID: 46530 RVA: 0x0043FF7F File Offset: 0x0043E17F
		public void SetSessionID(string sessionID)
		{
			this.SessionID = sessionID;
		}

		// Token: 0x0600B5C3 RID: 46531 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public BaseEventData()
		{
		}
	}
}
