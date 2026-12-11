using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001883 RID: 6275
	public class TwitchCommandEnableCommand : BaseTwitchCommand
	{
		// Token: 0x1700183B RID: 6203
		// (get) Token: 0x0600C176 RID: 49526 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x1700183C RID: 6204
		// (get) Token: 0x0600C177 RID: 49527 RVA: 0x004728E0 File Offset: 0x00470AE0
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#enable" };
			}
		}

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x0600C178 RID: 49528 RVA: 0x004728F0 File Offset: 0x00470AF0
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_Enable", false, null) };
			}
		}

		// Token: 0x0600C179 RID: 49529 RVA: 0x00472908 File Offset: 0x00470B08
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				TwitchManager twitchManager = TwitchManager.Current;
				bool flag = false;
				foreach (string text in TwitchActionManager.TwitchActions.Keys)
				{
					TwitchAction twitchAction = TwitchActionManager.TwitchActions[text];
					if (twitchAction.IsInPreset(twitchManager.CurrentActionPreset) && twitchAction.Command.Equals(array[1]))
					{
						twitchAction.Enabled = true;
						flag = true;
					}
				}
				if (flag)
				{
					twitchManager.SendChannelMessage("[7DTD]: Command Enabled: " + array[1], true);
					twitchManager.SetupAvailableCommands();
				}
			}
		}

		// Token: 0x0600C17A RID: 49530 RVA: 0x004729D0 File Offset: 0x00470BD0
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				TwitchManager twitchManager = TwitchManager.Current;
				bool flag = false;
				foreach (string text in TwitchActionManager.TwitchActions.Keys)
				{
					TwitchAction twitchAction = TwitchActionManager.TwitchActions[text];
					if (twitchAction.IsInPreset(twitchManager.CurrentActionPreset) && twitchAction.Command.Equals(arguments[1]))
					{
						twitchAction.Enabled = true;
						flag = true;
					}
				}
				if (flag)
				{
					twitchManager.SendChannelMessage("[7DTD]: Command Enabled: " + arguments[1], true);
					twitchManager.SetupAvailableCommands();
				}
			}
		}
	}
}
