using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001879 RID: 6265
	public class BaseTwitchCommand
	{
		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x0600C13C RID: 49468 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual BaseTwitchCommand.PermissionLevels RequiredPermission
		{
			get
			{
				return BaseTwitchCommand.PermissionLevels.Everyone;
			}
		}

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x0600C13D RID: 49469 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual string[] CommandText
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x0600C13E RID: 49470 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual string[] LocalizedCommandNames
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600C140 RID: 49472 RVA: 0x00471F76 File Offset: 0x00470176
		public static void ClearCommandPermissionOverrides()
		{
			BaseTwitchCommand.CommandPermissionOverrides.Clear();
		}

		// Token: 0x0600C141 RID: 49473 RVA: 0x00471F82 File Offset: 0x00470182
		public static void AddCommandPermissionOverride(string commandName, BaseTwitchCommand.PermissionLevels permissionLevel)
		{
			if (!BaseTwitchCommand.CommandPermissionOverrides.ContainsKey(commandName))
			{
				BaseTwitchCommand.CommandPermissionOverrides.Add(commandName, permissionLevel);
			}
		}

		// Token: 0x0600C142 RID: 49474 RVA: 0x00471F9D File Offset: 0x0047019D
		public static BaseTwitchCommand.PermissionLevels GetPermission(BaseTwitchCommand cmd)
		{
			if (BaseTwitchCommand.CommandPermissionOverrides.ContainsKey(cmd.CommandText[0]))
			{
				return BaseTwitchCommand.CommandPermissionOverrides[cmd.CommandText[0]];
			}
			return cmd.RequiredPermission;
		}

		// Token: 0x0600C143 RID: 49475 RVA: 0x00471FCC File Offset: 0x004701CC
		public BaseTwitchCommand()
		{
			this.SetupCommandTextList();
			if (BaseTwitchCommand.allText == "")
			{
				BaseTwitchCommand.allText = Localization.Get("lblAll", false, null);
			}
		}

		// Token: 0x0600C144 RID: 49476 RVA: 0x00472008 File Offset: 0x00470208
		[PublicizedFrom(EAccessModifier.Private)]
		public void SetupCommandTextList()
		{
			this.CommandTextList.AddRange(this.CommandText);
			string[] localizedCommandNames = this.LocalizedCommandNames;
			for (int i = 0; i < localizedCommandNames.Length; i++)
			{
				if (!this.CommandTextList.Contains(localizedCommandNames[i]))
				{
					this.CommandTextList.Add(localizedCommandNames[i]);
				}
			}
		}

		// Token: 0x0600C145 RID: 49477 RVA: 0x0047205C File Offset: 0x0047025C
		public virtual bool CheckAllowed(TwitchIRCClient.TwitchChatMessage message)
		{
			BaseTwitchCommand.PermissionLevels permission = BaseTwitchCommand.GetPermission(this);
			if (permission == BaseTwitchCommand.PermissionLevels.Everyone)
			{
				return true;
			}
			if (permission == BaseTwitchCommand.PermissionLevels.Mod)
			{
				return message.isMod;
			}
			if (permission == BaseTwitchCommand.PermissionLevels.Broadcaster)
			{
				return message.isBroadcaster;
			}
			if (permission == BaseTwitchCommand.PermissionLevels.VIP)
			{
				return message.isVIP;
			}
			return permission == BaseTwitchCommand.PermissionLevels.Sub && message.isSub;
		}

		// Token: 0x0600C146 RID: 49478 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Execute(ViewerEntry entry, TwitchIRCClient.TwitchChatMessage message)
		{
		}

		// Token: 0x0600C147 RID: 49479 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void ExecuteConsole(List<string> arguments)
		{
		}

		// Token: 0x04009165 RID: 37221
		public List<string> CommandTextList = new List<string>();

		// Token: 0x04009166 RID: 37222
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string allText = "";

		// Token: 0x04009167 RID: 37223
		[PublicizedFrom(EAccessModifier.Protected)]
		public static Dictionary<string, BaseTwitchCommand.PermissionLevels> CommandPermissionOverrides = new Dictionary<string, BaseTwitchCommand.PermissionLevels>();

		// Token: 0x0200187A RID: 6266
		public enum PermissionLevels
		{
			// Token: 0x04009169 RID: 37225
			Everyone,
			// Token: 0x0400916A RID: 37226
			VIP,
			// Token: 0x0400916B RID: 37227
			Sub,
			// Token: 0x0400916C RID: 37228
			Mod,
			// Token: 0x0400916D RID: 37229
			Broadcaster
		}
	}
}
