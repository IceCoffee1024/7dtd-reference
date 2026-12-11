using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200187E RID: 6270
	public class TwitchCommandCheckCredit : BaseTwitchCommand
	{
		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x0600C15A RID: 49498 RVA: 0x0047235C File Offset: 0x0047055C
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#checkcredit" };
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x0600C15B RID: 49499 RVA: 0x0047236C File Offset: 0x0047056C
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_CheckCredit", false, null) };
			}
		}

		// Token: 0x0600C15C RID: 49500 RVA: 0x00472384 File Offset: 0x00470584
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				if (message.isMod || message.isBroadcaster)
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
					TwitchManager twitchManager = TwitchManager.Current;
					if (twitchManager.ViewerData.HasViewerEntry(text))
					{
						twitchManager.SendChannelCreditOutputMessage(text);
						return;
					}
					twitchManager.ircClient.SendChannelMessage(string.Format("[7DTD]: No viewer data for {0}.", array[1]), true);
					return;
				}
			}
			else if (array.Length == 1)
			{
				TwitchManager.Current.SendChannelCreditOutputMessage(message.UserName);
			}
		}

		// Token: 0x0600C15D RID: 49501 RVA: 0x0047242C File Offset: 0x0047062C
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count != 2)
			{
				if (arguments.Count == 1)
				{
					TwitchManager.Current.SendChannelPointOutputMessage(TwitchManager.Current.Authentication.userName);
				}
				return;
			}
			string text = arguments[1];
			if (text.StartsWith("@"))
			{
				text = text.Substring(1).ToLower();
			}
			else
			{
				text = text.ToLower();
			}
			TwitchManager twitchManager = TwitchManager.Current;
			if (twitchManager.ViewerData.HasViewerEntry(text))
			{
				twitchManager.SendChannelPointOutputMessage(text);
				return;
			}
			twitchManager.ircClient.SendChannelMessage(string.Format("[7DTD]: No viewer data for {0}.", arguments[1]), true);
		}
	}
}
