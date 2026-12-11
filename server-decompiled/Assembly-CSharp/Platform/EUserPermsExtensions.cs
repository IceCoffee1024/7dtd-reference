using System;
using System.Runtime.CompilerServices;

namespace Platform
{
	// Token: 0x02001C23 RID: 7203
	public static class EUserPermsExtensions
	{
		// Token: 0x0600D663 RID: 54883 RVA: 0x004D3291 File Offset: 0x004D1491
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasMultiplayer(this EUserPerms _perms)
		{
			return _perms.HasFlag(EUserPerms.Multiplayer);
		}

		// Token: 0x0600D664 RID: 54884 RVA: 0x004D32A4 File Offset: 0x004D14A4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasCommunication(this EUserPerms _perms)
		{
			return _perms.HasFlag(EUserPerms.Communication);
		}

		// Token: 0x0600D665 RID: 54885 RVA: 0x004D32B7 File Offset: 0x004D14B7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasCrossplay(this EUserPerms _perms)
		{
			return _perms.HasFlag(EUserPerms.Crossplay);
		}

		// Token: 0x0600D666 RID: 54886 RVA: 0x004D32CA File Offset: 0x004D14CA
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasHostMultiplayer(this EUserPerms _perms)
		{
			return _perms.HasFlag(EUserPerms.HostMultiplayer);
		}
	}
}
