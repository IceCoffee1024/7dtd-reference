using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001884 RID: 6276
	public class TwitchCommandGamestage : BaseTwitchCommand
	{
		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x0600C17C RID: 49532 RVA: 0x00472A90 File Offset: 0x00470C90
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#gamestage", "#gs" };
			}
		}

		// Token: 0x1700183F RID: 6207
		// (get) Token: 0x0600C17D RID: 49533 RVA: 0x00472AA8 File Offset: 0x00470CA8
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[]
				{
					Localization.Get("TwitchCommand_Gamestage1", false, null),
					Localization.Get("TwitchCommand_Gamestage1", false, null)
				};
			}
		}

		// Token: 0x0600C17E RID: 49534 RVA: 0x00472ACE File Offset: 0x00470CCE
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			TwitchManager.Current.DisplayGameStage();
		}

		// Token: 0x0600C17F RID: 49535 RVA: 0x00472ACE File Offset: 0x00470CCE
		public override void ExecuteConsole(List<string> arguments)
		{
			TwitchManager.Current.DisplayGameStage();
		}
	}
}
