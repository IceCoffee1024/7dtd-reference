using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200188A RID: 6282
	public class TwitchCommandRedeemHypeTrain : BaseTwitchCommand
	{
		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x0600C19F RID: 49567 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x0600C1A0 RID: 49568 RVA: 0x00473020 File Offset: 0x00471220
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#redeem_hypetrain" };
			}
		}

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x0600C1A1 RID: 49569 RVA: 0x00473030 File Offset: 0x00471230
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_RedeemHypeTrain", false, null) };
			}
		}

		// Token: 0x0600C1A2 RID: 49570 RVA: 0x00473048 File Offset: 0x00471248
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				int num = 0;
				if (StringParsers.TryParseSInt32(array[1], out num))
				{
					TwitchManager.Current.HandleHypeTrainRedeem(num);
				}
			}
		}

		// Token: 0x0600C1A3 RID: 49571 RVA: 0x00473084 File Offset: 0x00471284
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				int num = 0;
				if (StringParsers.TryParseSInt32(arguments[1], out num))
				{
					TwitchManager.Current.HandleHypeTrainRedeem(num);
				}
			}
		}
	}
}
