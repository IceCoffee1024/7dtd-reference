using System;
using System.Collections.Generic;
using System.Text;

namespace Twitch
{
	// Token: 0x02001881 RID: 6273
	public class TwitchCommandDebug : BaseTwitchCommand
	{
		// Token: 0x17001835 RID: 6197
		// (get) Token: 0x0600C16A RID: 49514 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001836 RID: 6198
		// (get) Token: 0x0600C16B RID: 49515 RVA: 0x004726A8 File Offset: 0x004708A8
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#debug" };
			}
		}

		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x0600C16C RID: 49516 RVA: 0x004726B8 File Offset: 0x004708B8
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("#debug", false, null) };
			}
		}

		// Token: 0x0600C16D RID: 49517 RVA: 0x004726CF File Offset: 0x004708CF
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			TwitchManager.Current.DisplayDebug(message.Message);
		}

		// Token: 0x0600C16E RID: 49518 RVA: 0x004726E4 File Offset: 0x004708E4
		public override void ExecuteConsole(List<string> arguments)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < arguments.Count; i++)
			{
				stringBuilder.Append(arguments[i] + " ");
			}
			TwitchManager.Current.DisplayDebug(stringBuilder.ToString());
		}
	}
}
