using System;

namespace Webserver.Permissions
{
	// Token: 0x02001B73 RID: 7027
	public static class PermissionUtils
	{
		// Token: 0x0600D2C7 RID: 53959 RVA: 0x004C6890 File Offset: 0x004C4A90
		public static bool CanViewAllPlayers(int _permissionLevel)
		{
			return AdminWebModules.Instance.ModuleAllowedWithLevel("webapi.viewallplayers", _permissionLevel);
		}

		// Token: 0x0600D2C8 RID: 53960 RVA: 0x004C68A2 File Offset: 0x004C4AA2
		public static bool CanViewAllClaims(int _permissionLevel)
		{
			return AdminWebModules.Instance.ModuleAllowedWithLevel("webapi.viewallclaims", _permissionLevel);
		}
	}
}
