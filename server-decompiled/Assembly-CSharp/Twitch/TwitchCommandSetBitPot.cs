using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200188F RID: 6287
	public class TwitchCommandSetBitPot : BaseTwitchCommand
	{
		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x0600C1BD RID: 49597 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x0600C1BE RID: 49598 RVA: 0x00473604 File Offset: 0x00471804
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#setbitpot" };
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x0600C1BF RID: 49599 RVA: 0x00473614 File Offset: 0x00471814
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_SetBitPot", false, null) };
			}
		}

		// Token: 0x0600C1C0 RID: 49600 RVA: 0x0047362C File Offset: 0x0047182C
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				int num = 0;
				if (int.TryParse(array[1], out num))
				{
					TwitchManager.Current.SetBitPot(num);
				}
			}
		}

		// Token: 0x0600C1C1 RID: 49601 RVA: 0x00473668 File Offset: 0x00471868
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				int num = 0;
				if (int.TryParse(arguments[1], out num))
				{
					TwitchManager.Current.SetBitPot(num);
				}
			}
		}
	}
}
