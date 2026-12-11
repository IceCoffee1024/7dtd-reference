using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001893 RID: 6291
	public class TwitchCommandUnpauseCommand : BaseTwitchCommand
	{
		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x0600C1D5 RID: 49621 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x0600C1D6 RID: 49622 RVA: 0x0047395B File Offset: 0x00471B5B
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#unpause" };
			}
		}

		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x0600C1D7 RID: 49623 RVA: 0x0047396B File Offset: 0x00471B6B
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_Unpause", false, null) };
			}
		}

		// Token: 0x0600C1D8 RID: 49624 RVA: 0x00473982 File Offset: 0x00471B82
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			if (message.Message.Split(' ', StringSplitOptions.None).Length == 1)
			{
				TwitchManager.Current.SetTwitchActive(true);
			}
		}

		// Token: 0x0600C1D9 RID: 49625 RVA: 0x004739A2 File Offset: 0x00471BA2
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 1)
			{
				TwitchManager.Current.SetTwitchActive(true);
			}
		}
	}
}
