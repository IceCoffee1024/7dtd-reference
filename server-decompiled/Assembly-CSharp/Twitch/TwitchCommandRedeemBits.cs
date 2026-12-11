using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001886 RID: 6278
	public class TwitchCommandRedeemBits : BaseTwitchCommand
	{
		// Token: 0x17001843 RID: 6211
		// (get) Token: 0x0600C187 RID: 49543 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001844 RID: 6212
		// (get) Token: 0x0600C188 RID: 49544 RVA: 0x00472B37 File Offset: 0x00470D37
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#redeem_bits" };
			}
		}

		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x0600C189 RID: 49545 RVA: 0x00472B47 File Offset: 0x00470D47
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_RedeemBits", false, null) };
			}
		}

		// Token: 0x0600C18A RID: 49546 RVA: 0x00472B60 File Offset: 0x00470D60
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				int num = 0;
				if (StringParsers.TryParseSInt32(array[1], out num))
				{
					TwitchManager.Current.HandleBitRedeem(message.UserName, num, null);
					return;
				}
			}
			else if (array.Length == 3)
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
				int num2 = 0;
				if (StringParsers.TryParseSInt32(array[2], out num2))
				{
					TwitchManager.Current.HandleBitRedeem(text, num2, null);
				}
			}
		}

		// Token: 0x0600C18B RID: 49547 RVA: 0x00472BEC File Offset: 0x00470DEC
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				int num = 0;
				if (StringParsers.TryParseSInt32(arguments[1], out num))
				{
					TwitchManager.Current.HandleBitRedeem(TwitchManager.Current.Authentication.userName, num, null);
					return;
				}
			}
			else if (arguments.Count == 3)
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
				int num2 = 0;
				if (StringParsers.TryParseSInt32(arguments[2], out num2))
				{
					TwitchManager.Current.HandleBitRedeem(text, num2, null);
				}
			}
		}
	}
}
