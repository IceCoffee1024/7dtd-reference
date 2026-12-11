using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001880 RID: 6272
	public class TwitchCommandCommands : BaseTwitchCommand
	{
		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x0600C164 RID: 49508 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x0600C165 RID: 49509 RVA: 0x0047264D File Offset: 0x0047084D
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#commands" };
			}
		}

		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x0600C166 RID: 49510 RVA: 0x0047265D File Offset: 0x0047085D
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_Commands", false, null) };
			}
		}

		// Token: 0x0600C167 RID: 49511 RVA: 0x00472674 File Offset: 0x00470874
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			TwitchManager.Current.DisplayCommands(message.isBroadcaster, message.isMod, message.isVIP, message.isSub);
		}

		// Token: 0x0600C168 RID: 49512 RVA: 0x00472698 File Offset: 0x00470898
		public override void ExecuteConsole(List<string> arguments)
		{
			TwitchManager.Current.DisplayCommands(true, true, true, true);
		}
	}
}
