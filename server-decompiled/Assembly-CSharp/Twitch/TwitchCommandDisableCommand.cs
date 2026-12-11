using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001882 RID: 6274
	public class TwitchCommandDisableCommand : BaseTwitchCommand
	{
		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x0600C170 RID: 49520 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x0600C171 RID: 49521 RVA: 0x00472730 File Offset: 0x00470930
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#disable" };
			}
		}

		// Token: 0x1700183A RID: 6202
		// (get) Token: 0x0600C172 RID: 49522 RVA: 0x00472740 File Offset: 0x00470940
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_Disable", false, null) };
			}
		}

		// Token: 0x0600C173 RID: 49523 RVA: 0x00472758 File Offset: 0x00470958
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
						twitchAction.Enabled = false;
						flag = true;
					}
				}
				if (flag)
				{
					twitchManager.SendChannelMessage("[7DTD]: Command Disabled: " + array[1], true);
					twitchManager.SetupAvailableCommands();
				}
			}
		}

		// Token: 0x0600C174 RID: 49524 RVA: 0x00472820 File Offset: 0x00470A20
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
						twitchAction.Enabled = false;
						flag = true;
					}
				}
				if (flag)
				{
					twitchManager.SendChannelMessage("[7DTD]: Command Disabled: " + arguments[1], true);
					twitchManager.SetupAvailableCommands();
				}
			}
		}
	}
}
