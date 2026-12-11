using System;
using UnityEngine.Scripting;

namespace Platform.XBL
{
	// Token: 0x02001C89 RID: 7305
	[Preserve]
	[DoNotTouchSerializableFlags]
	[Serializable]
	public class UserIdentifierXbl : PlatformUserIdentifierAbs
	{
		// Token: 0x17001B86 RID: 7046
		// (get) Token: 0x0600D897 RID: 55447 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public override EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.XBL;
			}
		}

		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x0600D898 RID: 55448 RVA: 0x004DAAF8 File Offset: 0x004D8CF8
		public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.XBL);

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x0600D899 RID: 55449 RVA: 0x004DAB00 File Offset: 0x004D8D00
		public override string ReadablePlatformUserIdentifier { get; }

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x0600D89A RID: 55450 RVA: 0x004DAB08 File Offset: 0x004D8D08
		public override string CombinedString { get; }

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x0600D89B RID: 55451 RVA: 0x004DAB10 File Offset: 0x004D8D10
		public ulong Xuid
		{
			get
			{
				return XblXuidMapper.GetXuid(this);
			}
		}

		// Token: 0x0600D89C RID: 55452 RVA: 0x004DAB18 File Offset: 0x004D8D18
		public UserIdentifierXbl(string _pxuid)
		{
			this.pxuid = _pxuid;
			this.ReadablePlatformUserIdentifier = _pxuid;
			this.CombinedString = this.PlatformIdentifierString + "_" + _pxuid;
			this.hashcode = _pxuid.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600D89D RID: 55453 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool DecodeTicket(string _ticket)
		{
			return true;
		}

		// Token: 0x0600D89E RID: 55454 RVA: 0x004DAB78 File Offset: 0x004D8D78
		public override bool Equals(PlatformUserIdentifierAbs _other)
		{
			if (_other == null)
			{
				return false;
			}
			if (this == _other)
			{
				return true;
			}
			UserIdentifierXbl userIdentifierXbl = _other as UserIdentifierXbl;
			return userIdentifierXbl != null && string.Equals(userIdentifierXbl.pxuid, this.pxuid, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600D89F RID: 55455 RVA: 0x004DABAE File Offset: 0x004D8DAE
		public override int GetHashCode()
		{
			return this.hashcode;
		}

		// Token: 0x0400A492 RID: 42130
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string pxuid;

		// Token: 0x0400A493 RID: 42131
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int hashcode;
	}
}
