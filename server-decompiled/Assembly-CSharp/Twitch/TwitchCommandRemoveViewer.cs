using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200188D RID: 6285
	public class TwitchCommandRemoveViewer : BaseTwitchCommand
	{
		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x0600C1B1 RID: 49585 RVA: 0x0004700E File Offset: 0x0004520E
		public override BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Mod;
			}
		}

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x0600C1B2 RID: 49586 RVA: 0x00473451 File Offset: 0x00471651
		public override string[] CommandText
		{
			get
			{
				return new string[] { "#remove_viewer" };
			}
		}

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x0600C1B3 RID: 49587 RVA: 0x00473461 File Offset: 0x00471661
		public override string[] LocalizedCommandNames
		{
			get
			{
				return new string[] { Localization.Get("TwitchCommand_RemoveViewer", false, null) };
			}
		}

		// Token: 0x0600C1B4 RID: 49588 RVA: 0x00473478 File Offset: 0x00471678
		public override void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
			string[] array = message.Message.Split(' ', StringSplitOptions.None);
			if (array.Length == 2)
			{
				TwitchManager.Current.ViewerData.RemoveViewerEntry(array[1]);
			}
		}

		// Token: 0x0600C1B5 RID: 49589 RVA: 0x004734AD File Offset: 0x004716AD
		public override void ExecuteConsole(List<string> arguments)
		{
			if (arguments.Count == 2)
			{
				TwitchManager.Current.ViewerData.RemoveViewerEntry(arguments[1]);
			}
		}
	}
}
