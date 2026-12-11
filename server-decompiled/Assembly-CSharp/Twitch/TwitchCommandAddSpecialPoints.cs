using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200187D RID: 6269
	public class TwitchCommandAddSpecialPoints : BaseTwitchCommand
	{
		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x0600C154 RID: 49492 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x0600C155 RID: 49493 RVA: 0x0047225C File Offset: 0x0047045C
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#addsp" };
			}
		}

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x0600C156 RID: 49494 RVA: 0x0047226C File Offset: 0x0047046C
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_AddSpecialPoints", false, null) };
			}
		}

		// Token: 0x0600C157 RID: 49495 RVA: 0x00472284 File Offset: 0x00470484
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
						TwitchManager.Current.ViewerData.AddPoints("", num, true, true);
						return;
					}
					TwitchManager.Current.ViewerData.AddPoints(array[1], num, true, true);
				}
			}
		}

		// Token: 0x0600C158 RID: 49496 RVA: 0x004722F0 File Offset: 0x004704F0
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 3)
			{
				int num = 0;
				if (int.TryParse(arguments[2], out num))
				{
					if (arguments[1].EqualsCaseInsensitive(BaseTwitchCommand.allText))
					{
						TwitchManager.Current.ViewerData.AddPoints("", num, true, true);
						return;
					}
					TwitchManager.Current.ViewerData.AddPoints(arguments[1], num, true, true);
				}
			}
		}
	}
}
