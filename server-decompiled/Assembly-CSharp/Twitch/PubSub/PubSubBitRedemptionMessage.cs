using System;
using Newtonsoft.Json;

namespace Twitch.PubSub
{
	// Token: 0x020018E6 RID: 6374
	public class PubSubBitRedemptionMessage : BasePubSubMessage
	{
		// Token: 0x0600C432 RID: 50226 RVA: 0x004842AB File Offset: 0x004824AB
		public static PubSubBitRedemptionMessage Deserialize(string message)
		{
			return JsonConvert.DeserializeObject<PubSubBitRedemptionMessage>(message);
		}

		// Token: 0x04009477 RID: 38007
		public PubSubBitRedemptionMessage.BitRedemptionData data;

		// Token: 0x020018E7 RID: 6375
		public class BitRedemptionData : EventArgs
		{
			// Token: 0x170018B0 RID: 6320
			// (get) Token: 0x0600C434 RID: 50228 RVA: 0x004842BB File Offset: 0x004824BB
			// (set) Token: 0x0600C435 RID: 50229 RVA: 0x004842C3 File Offset: 0x004824C3
			public string user_name { get; set; }

			// Token: 0x170018B1 RID: 6321
			// (get) Token: 0x0600C436 RID: 50230 RVA: 0x004842CC File Offset: 0x004824CC
			// (set) Token: 0x0600C437 RID: 50231 RVA: 0x004842D4 File Offset: 0x004824D4
			public string channel_name { get; set; }

			// Token: 0x170018B2 RID: 6322
			// (get) Token: 0x0600C438 RID: 50232 RVA: 0x004842DD File Offset: 0x004824DD
			// (set) Token: 0x0600C439 RID: 50233 RVA: 0x004842E5 File Offset: 0x004824E5
			public string user_id { get; set; }

			// Token: 0x170018B3 RID: 6323
			// (get) Token: 0x0600C43A RID: 50234 RVA: 0x004842EE File Offset: 0x004824EE
			// (set) Token: 0x0600C43B RID: 50235 RVA: 0x004842F6 File Offset: 0x004824F6
			public string channel_id { get; set; }

			// Token: 0x170018B4 RID: 6324
			// (get) Token: 0x0600C43C RID: 50236 RVA: 0x004842FF File Offset: 0x004824FF
			// (set) Token: 0x0600C43D RID: 50237 RVA: 0x00484307 File Offset: 0x00482507
			public string chat_message { get; set; }

			// Token: 0x170018B5 RID: 6325
			// (get) Token: 0x0600C43E RID: 50238 RVA: 0x00484310 File Offset: 0x00482510
			// (set) Token: 0x0600C43F RID: 50239 RVA: 0x00484318 File Offset: 0x00482518
			public int bits_used { get; set; }

			// Token: 0x170018B6 RID: 6326
			// (get) Token: 0x0600C440 RID: 50240 RVA: 0x00484321 File Offset: 0x00482521
			// (set) Token: 0x0600C441 RID: 50241 RVA: 0x00484329 File Offset: 0x00482529
			public int total_bits_used { get; set; }

			// Token: 0x170018B7 RID: 6327
			// (get) Token: 0x0600C442 RID: 50242 RVA: 0x00484332 File Offset: 0x00482532
			// (set) Token: 0x0600C443 RID: 50243 RVA: 0x0048433A File Offset: 0x0048253A
			public bool is_anonymous { get; set; }
		}
	}
}
