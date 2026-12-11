using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200187C RID: 6268
	public class TwitchCommandAddPoints : BaseTwitchCommand
	{
		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x0600C14E RID: 49486 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x0600C14F RID: 49487 RVA: 0x0047215D File Offset: 0x0047035D
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#addpp" };
			}
		}

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x0600C150 RID: 49488 RVA: 0x0047216D File Offset: 0x0047036D
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_AddPoints", false, null) };
			}
		}

		// Token: 0x0600C151 RID: 49489 RVA: 0x00472184 File Offset: 0x00470384
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 3)
			{
				int num = 0;
				if (int.TryParse(array[2], out num))
				{
					if (array[1].EqualsCaseInsensitive(BaseTwitchCommand.allText))
					{
						TwitchManager.Current.ViewerData.AddPoints("", num, false, true);
						return;
					}
					TwitchManager.Current.ViewerData.AddPoints(array[1], num, false, true);
				}
			}
		}

		// Token: 0x0600C152 RID: 49490 RVA: 0x004721F0 File Offset: 0x004703F0
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 3)
			{
				int num = 0;
				if (int.TryParse(arguments[2], out num))
				{
					if (arguments[1].EqualsCaseInsensitive(BaseTwitchCommand.allText))
					{
						TwitchManager.Current.ViewerData.AddPoints("", num, false, true);
						return;
					}
					TwitchManager.Current.ViewerData.AddPoints(arguments[1], num, false, true);
				}
			}
		}
	}
}
