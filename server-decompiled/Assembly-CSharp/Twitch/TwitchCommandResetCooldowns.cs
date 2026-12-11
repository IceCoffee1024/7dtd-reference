using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200188E RID: 6286
	public class TwitchCommandResetCooldowns : BaseTwitchCommand
	{
		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x0600C1B7 RID: 49591 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x0600C1B8 RID: 49592 RVA: 0x004734CF File Offset: 0x004716CF
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#reset_cooldowns" };
			}
		}

		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x0600C1B9 RID: 49593 RVA: 0x004734DF File Offset: 0x004716DF
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_ResetCooldowns", false, null) };
			}
		}

		// Token: 0x0600C1BA RID: 49594 RVA: 0x004734F8 File Offset: 0x004716F8
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			TwitchManager twitchManager = TwitchManager.Current;
			float currentUnityTime = twitchManager.CurrentUnityTime;
			foreach (string text in TwitchActionManager.TwitchActions.Keys)
			{
				TwitchActionManager.TwitchActions[text].ResetCooldown(currentUnityTime);
			}
			twitchManager.SetupAvailableCommands();
			twitchManager.SendChannelMessage("Action Cooldowns have been reset!", true);
		}

		// Token: 0x0600C1BB RID: 49595 RVA: 0x00473578 File Offset: 0x00471778
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 1)
			{
				TwitchManager twitchManager = TwitchManager.Current;
				float currentUnityTime = twitchManager.CurrentUnityTime;
				foreach (string text in TwitchActionManager.TwitchActions.Keys)
				{
					TwitchActionManager.TwitchActions[text].ResetCooldown(currentUnityTime);
				}
				twitchManager.SetupAvailableCommands();
				twitchManager.SendChannelMessage("Action Cooldowns have been reset!", true);
			}
		}
	}
}
