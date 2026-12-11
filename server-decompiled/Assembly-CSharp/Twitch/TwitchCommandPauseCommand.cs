using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001885 RID: 6277
	public class TwitchCommandPauseCommand : BaseTwitchCommand
	{
		// Token: 0x17001840 RID: 6208
		// (get) Token: 0x0600C181 RID: 49537 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x0600C182 RID: 49538 RVA: 0x00472ADA File Offset: 0x00470CDA
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#pause" };
			}
		}

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x0600C183 RID: 49539 RVA: 0x00472AEA File Offset: 0x00470CEA
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_Pause", false, null) };
			}
		}

		// Token: 0x0600C184 RID: 49540 RVA: 0x00472B01 File Offset: 0x00470D01
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			if (message.Message.Split(' ', StringSplitOptions.None).Length == 1)
			{
				TwitchManager.Current.SetTwitchActive(false);
			}
		}

		// Token: 0x0600C185 RID: 49541 RVA: 0x00472B21 File Offset: 0x00470D21
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 1)
			{
				TwitchManager.Current.SetTwitchActive(false);
			}
		}
	}
}
