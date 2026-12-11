using System;
using UnityEngine;

namespace Twitch.PubSub
{
	// Token: 0x020018F0 RID: 6384
	public class PubSubHypeTrainMessage : BasePubSubMessage
	{
		// Token: 0x0600C46A RID: 50282 RVA: 0x00484438 File Offset: 0x00482638
		public static PubSubHypeTrainMessage Deserialize(string message)
		{
			Debug.LogWarning("HypeTrainMessage:\n" + message);
			return new PubSubHypeTrainMessage();
		}

		// Token: 0x0400948E RID: 38030
		public PubSubHypeTrainMessage.HypeTrainData data;

		// Token: 0x020018F1 RID: 6385
		public class HypeTrainData : EventArgs
		{
			// Token: 0x170018C6 RID: 6342
			// (get) Token: 0x0600C46C RID: 50284 RVA: 0x0048444F File Offset: 0x0048264F
			// (set) Token: 0x0600C46D RID: 50285 RVA: 0x00484457 File Offset: 0x00482657
			public string user_name { get; set; }
		}
	}
}
