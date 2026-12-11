using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001891 RID: 6289
	public class TwitchCommandSetPot : BaseTwitchCommand
	{
		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x0600C1C9 RID: 49609 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x0600C1CA RID: 49610 RVA: 0x00473753 File Offset: 0x00471953
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#setpot" };
			}
		}

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x0600C1CB RID: 49611 RVA: 0x00473763 File Offset: 0x00471963
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_SetPot", false, null) };
			}
		}

		// Token: 0x0600C1CC RID: 49612 RVA: 0x0047377C File Offset: 0x0047197C
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				int num = 0;
				if (int.TryParse(array[1], out num))
				{
					TwitchManager.Current.SetPot(num);
				}
			}
		}

		// Token: 0x0600C1CD RID: 49613 RVA: 0x004737B8 File Offset: 0x004719B8
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				int num = 0;
				if (int.TryParse(arguments[1], out num))
				{
					TwitchManager.Current.SetPot(num);
				}
			}
		}
	}
}
