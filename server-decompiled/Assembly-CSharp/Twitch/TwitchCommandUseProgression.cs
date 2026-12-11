using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001894 RID: 6292
	public class TwitchCommandUseProgression : BaseTwitchCommand
	{
		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x0600C1DB RID: 49627 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Broadcaster;
			}
		}

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x0600C1DC RID: 49628 RVA: 0x004739B8 File Offset: 0x00471BB8
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#useprogression" };
			}
		}

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x0600C1DD RID: 49629 RVA: 0x004739C8 File Offset: 0x00471BC8
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_UseProgression", false, null) };
			}
		}

		// Token: 0x0600C1DE RID: 49630 RVA: 0x004739E0 File Offset: 0x00471BE0
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				bool flag = false;
				if (bool.TryParse(array[1], out flag))
				{
					TwitchManager.Current.SetUseProgression(flag);
				}
				TwitchManager.Current.SendChannelMessage("[7DTD]: Use Progression Enabled: " + (TwitchManager.Current.UseProgression ? "Yes" : "No"), true);
			}
		}

		// Token: 0x0600C1DF RID: 49631 RVA: 0x00473A48 File Offset: 0x00471C48
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				bool flag = false;
				if (bool.TryParse(arguments[1], out flag))
				{
					TwitchManager.Current.SetUseProgression(flag);
				}
				TwitchManager.Current.SendChannelMessage("[7DTD]: Use Progression Enabled: " + (TwitchManager.Current.UseProgression ? "Yes" : "No"), true);
			}
		}
	}
}
