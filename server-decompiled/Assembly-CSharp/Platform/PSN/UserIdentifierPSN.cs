using System;
using UnityEngine.Scripting;

namespace Platform.PSN
{
	// Token: 0x02001D31 RID: 7473
	[Preserve]
	[DoNotTouchSerializableFlags]
	[Serializable]
	public class UserIdentifierPSN : PlatformUserIdentifierAbs
	{
		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x0600DD49 RID: 56649 RVA: 0x00080CE6 File Offset: 0x0007EEE6
		public override EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.PSN;
			}
		}

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x0600DD4A RID: 56650 RVA: 0x004EED3B File Offset: 0x004ECF3B
		public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.PSN);

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x0600DD4B RID: 56651 RVA: 0x004EED43 File Offset: 0x004ECF43
		public override string ReadablePlatformUserIdentifier { get; }

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x0600DD4C RID: 56652 RVA: 0x004EED4B File Offset: 0x004ECF4B
		public override string CombinedString { get; }

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x0600DD4D RID: 56653 RVA: 0x004EED53 File Offset: 0x004ECF53
		// (set) Token: 0x0600DD4E RID: 56654 RVA: 0x004EED5B File Offset: 0x004ECF5B
		public ulong AccountId
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600DD4F RID: 56655 RVA: 0x004EED64 File Offset: 0x004ECF64
		public UserIdentifierPSN(ulong _accountId)
		{
			this.AccountId = _accountId;
			this.ReadablePlatformUserIdentifier = this.AccountId.ToString();
			this.CombinedString = this.PlatformIdentifierString + "_" + this.ReadablePlatformUserIdentifier;
		}

		// Token: 0x0600DD50 RID: 56656 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool DecodeTicket(string _ticket)
		{
			return true;
		}

		// Token: 0x0600DD51 RID: 56657 RVA: 0x004EEDBA File Offset: 0x004ECFBA
		public override bool Equals(PlatformUserIdentifierAbs _other)
		{
			return _other != null && (this == _other || (_other is UserIdentifierPSN && this.AccountId == (_other as UserIdentifierPSN).AccountId));
		}

		// Token: 0x0600DD52 RID: 56658 RVA: 0x004EEDE4 File Offset: 0x004ECFE4
		public override int GetHashCode()
		{
			return this.AccountId.GetHashCode();
		}
	}
}
