using System;
using UnityEngine.Scripting;

namespace Platform.Local
{
	// Token: 0x02001D43 RID: 7491
	[Preserve]
	[DoNotTouchSerializableFlags]
	[Serializable]
	public class UserIdentifierLocal : PlatformUserIdentifierAbs
	{
		// Token: 0x17001C5F RID: 7263
		// (get) Token: 0x0600DE00 RID: 56832 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.Local;
			}
		}

		// Token: 0x17001C60 RID: 7264
		// (get) Token: 0x0600DE01 RID: 56833 RVA: 0x004F001E File Offset: 0x004EE21E
		public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.Local);

		// Token: 0x17001C61 RID: 7265
		// (get) Token: 0x0600DE02 RID: 56834 RVA: 0x004F0026 File Offset: 0x004EE226
		public override string ReadablePlatformUserIdentifier { get; }

		// Token: 0x17001C62 RID: 7266
		// (get) Token: 0x0600DE03 RID: 56835 RVA: 0x004F002E File Offset: 0x004EE22E
		public override string CombinedString { get; }

		// Token: 0x0600DE04 RID: 56836 RVA: 0x004F0038 File Offset: 0x004EE238
		public UserIdentifierLocal(string _playername)
		{
			if (string.IsNullOrEmpty(_playername))
			{
				throw new ArgumentException("Playername must not be empty", "_playername");
			}
			this.PlayerName = _playername;
			this.ReadablePlatformUserIdentifier = _playername;
			this.CombinedString = this.PlatformIdentifierString + "_" + _playername;
			this.hashcode = _playername.GetHashCode() ^ ((int)this.PlatformIdentifier * 397);
		}

		// Token: 0x0600DE05 RID: 56837 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool DecodeTicket(string _ticket)
		{
			return true;
		}

		// Token: 0x0600DE06 RID: 56838 RVA: 0x004F00B0 File Offset: 0x004EE2B0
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
			UserIdentifierLocal userIdentifierLocal = _other as UserIdentifierLocal;
			return userIdentifierLocal != null && userIdentifierLocal.PlayerName == this.PlayerName;
		}

		// Token: 0x0600DE07 RID: 56839 RVA: 0x004F00E5 File Offset: 0x004EE2E5
		public override int GetHashCode()
		{
			return this.hashcode;
		}

		// Token: 0x0400A7B8 RID: 42936
		public readonly string PlayerName;

		// Token: 0x0400A7B9 RID: 42937
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int hashcode;
	}
}
