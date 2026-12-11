using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001888 RID: 6280
	public class TwitchCommandRedeemCreatorGoal : BaseTwitchCommand
	{
		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x0600C193 RID: 49555 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x0600C194 RID: 49556 RVA: 0x00472DCF File Offset: 0x00470FCF
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#redeem_goal" };
			}
		}

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x0600C195 RID: 49557 RVA: 0x00472DDF File Offset: 0x00470FDF
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_RedeemGoal", false, null) };
			}
		}

		// Token: 0x0600C196 RID: 49558 RVA: 0x00472DF8 File Offset: 0x00470FF8
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				TwitchManager.Current.HandleCreatorGoalRedeem(array[1]);
			}
		}

		// Token: 0x0600C197 RID: 49559 RVA: 0x00472E27 File Offset: 0x00471027
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				TwitchManager.Current.HandleCreatorGoalRedeem(arguments[1]);
			}
		}
	}
}
