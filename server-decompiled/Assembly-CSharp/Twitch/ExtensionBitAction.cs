using System;

namespace Twitch
{
	// Token: 0x0200183C RID: 6204
	[Serializable]
	public class ExtensionBitAction : ExtensionAction
	{
		// Token: 0x04008FA2 RID: 36770
		public string txn_id;

		// Token: 0x04008FA3 RID: 36771
		public long time_created;

		// Token: 0x04008FA4 RID: 36772
		public int cost;
	}
}
