using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200188B RID: 6283
	public class TwitchCommandRedeemRaid : BaseTwitchCommand
	{
		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x0600C1A5 RID: 49573 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x0600C1A6 RID: 49574 RVA: 0x004730B7 File Offset: 0x004712B7
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#redeem_raid" };
			}
		}

		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x0600C1A7 RID: 49575 RVA: 0x004730C7 File Offset: 0x004712C7
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_RedeemRaid", false, null) };
			}
		}

		// Token: 0x0600C1A8 RID: 49576 RVA: 0x004730E0 File Offset: 0x004712E0
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 3)
			{
				string text = array[1];
				if (text.StartsWith("@"))
				{
					text = text.Substring(1).ToLower();
				}
				else
				{
					text = text.ToLower();
				}
				int num = 0;
				if (StringParsers.TryParseSInt32(array[2], out num))
				{
					TwitchManager.Current.HandleRaidRedeem(text, num, null);
				}
			}
		}

		// Token: 0x0600C1A9 RID: 49577 RVA: 0x00473144 File Offset: 0x00471344
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 3)
			{
				string text = arguments[1];
				if (text.StartsWith("@"))
				{
					text = text.Substring(1).ToLower();
				}
				else
				{
					text = text.ToLower();
				}
				int num = 0;
				if (StringParsers.TryParseSInt32(arguments[2], out num))
				{
					TwitchManager.Current.HandleRaidRedeem(text, num, null);
				}
			}
		}
	}
}
