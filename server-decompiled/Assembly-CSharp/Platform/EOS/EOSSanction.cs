using System;
using Epic.OnlineServices;

namespace Platform.EOS
{
	// Token: 0x02001D90 RID: 7568
	[PublicizedFrom(EAccessModifier.Internal)]
	public struct EOSSanction
	{
		// Token: 0x17001C8D RID: 7309
		// (get) Token: 0x0600DFD9 RID: 57305 RVA: 0x004F9F83 File Offset: 0x004F8183
		public readonly string ReferenceId { get; }

		// Token: 0x0600DFDA RID: 57306 RVA: 0x004F9F8B File Offset: 0x004F818B
		public EOSSanction(DateTime? expiryDate, Utf8String referenceId)
		{
			this.ReferenceId = referenceId;
			this.expiry = expiryDate.GetValueOrDefault();
		}

		// Token: 0x0400A8FD RID: 43261
		public DateTime expiry;
	}
}
