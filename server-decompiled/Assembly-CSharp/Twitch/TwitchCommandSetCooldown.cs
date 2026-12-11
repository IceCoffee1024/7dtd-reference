using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001890 RID: 6288
	public class TwitchCommandSetCooldown : BaseTwitchCommand
	{
		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x0600C1C3 RID: 49603 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x0600C1C4 RID: 49604 RVA: 0x0047369B File Offset: 0x0047189B
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#setcooldown" };
			}
		}

		// Token: 0x17001863 RID: 6243
		// (get) Token: 0x0600C1C5 RID: 49605 RVA: 0x004736AB File Offset: 0x004718AB
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_SetCooldown", false, null) };
			}
		}

		// Token: 0x0600C1C6 RID: 49606 RVA: 0x004736C4 File Offset: 0x004718C4
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				int num = 0;
				if (int.TryParse(array[1], out num))
				{
					if (num < 0)
					{
						num = 0;
					}
					TwitchManager.Current.SetCooldown((float)num + 0.5f, TwitchManager.CooldownTypes.Time, false, true);
				}
			}
		}

		// Token: 0x0600C1C7 RID: 49607 RVA: 0x00473710 File Offset: 0x00471910
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				int num = 0;
				if (int.TryParse(arguments[1], out num))
				{
					if (num < 0)
					{
						num = 0;
					}
					TwitchManager.Current.SetCooldown((float)num + 0.5f, TwitchManager.CooldownTypes.Time, false, true);
				}
			}
		}
	}
}
