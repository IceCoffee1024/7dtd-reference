using System;
using UnityEngine.Scripting;

namespace Platform.Kraken
{
	// Token: 0x02001D54 RID: 7508
	[Preserve]
	[DoNotTouchSerializableFlags]
	[Serializable]
	public class UserIdentifierKraken : PlatformUserIdentifierAbs
	{
		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x0600DE76 RID: 56950 RVA: 0x000817E9 File Offset: 0x0007F9E9
		public override EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.Kraken;
			}
		}

		// Token: 0x17001C72 RID: 7282
		// (get) Token: 0x0600DE77 RID: 56951 RVA: 0x004F1462 File Offset: 0x004EF662
		public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.Kraken);

		// Token: 0x17001C73 RID: 7283
		// (get) Token: 0x0600DE78 RID: 56952 RVA: 0x004F146A File Offset: 0x004EF66A
		public override string ReadablePlatformUserIdentifier { get; }

		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x0600DE79 RID: 56953 RVA: 0x004F1472 File Offset: 0x004EF672
		public override string CombinedString { get; }

		// Token: 0x0600DE7A RID: 56954 RVA: 0x004F147A File Offset: 0x004EF67A
		public UserIdentifierKraken(string krakenId)
		{
			this.ReadablePlatformUserIdentifier = krakenId;
			this.CombinedString = this.PlatformIdentifierString + "_" + krakenId;
		}

		// Token: 0x0600DE7B RID: 56955 RVA: 0x000883A8 File Offset: 0x000865A8
		public override bool DecodeTicket(string ticket)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DE7C RID: 56956 RVA: 0x004F14AC File Offset: 0x004EF6AC
		public override bool Equals(PlatformUserIdentifierAbs other)
		{
			return other != null && this != other && other is UserIdentifierKraken && other.ReadablePlatformUserIdentifier.Equals(this.ReadablePlatformUserIdentifier);
		}
	}
}
