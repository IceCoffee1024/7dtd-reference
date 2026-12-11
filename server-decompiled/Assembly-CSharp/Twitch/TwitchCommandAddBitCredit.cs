using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200187B RID: 6267
	public class TwitchCommandAddBitCredit : BaseTwitchCommand
	{
		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x0600C148 RID: 49480 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x0600C149 RID: 49481 RVA: 0x004720A2 File Offset: 0x004702A2
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#addcredit" };
			}
		}

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x0600C14A RID: 49482 RVA: 0x004720B2 File Offset: 0x004702B2
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_AddBitCredit", false, null) };
			}
		}

		// Token: 0x0600C14B RID: 49483 RVA: 0x004720CC File Offset: 0x004702CC
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 3)
			{
				int num = 0;
				if (int.TryParse(array[2], out num))
				{
					TwitchManager.Current.ViewerData.AddCredit(array[1], num, true);
				}
			}
		}

		// Token: 0x0600C14C RID: 49484 RVA: 0x00472114 File Offset: 0x00470314
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 3)
			{
				int num = 0;
				if (int.TryParse(arguments[2], out num))
				{
					TwitchManager.Current.ViewerData.AddCredit(arguments[1], num, true);
				}
			}
		}
	}
}
