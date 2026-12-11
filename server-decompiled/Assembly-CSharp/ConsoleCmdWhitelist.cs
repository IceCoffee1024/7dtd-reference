using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020002C5 RID: 709
[Preserve]
public class ConsoleCmdWhitelist : ConsoleCmdAbstract
{
	// Token: 0x0600145E RID: 5214 RVA: 0x0007B8E2 File Offset: 0x00079AE2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "whitelist" };
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x0600145F RID: 5215 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06001460 RID: 5216 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x0007B8F2 File Offset: 0x00079AF2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Manage whitelist entries";
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x0007B8F9 File Offset: 0x00079AF9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Set/get whitelist entries. Note: If there is at least one entry on the list\nno user who is not on this list will be able to join the server!\nUsage:\n   whitelist add <name / entity id / platform + platform user id> [displayname]\n   whitelist remove <name / entity id / platform + platform user id>\n   whitelist addgroup <steam id> [displayname]\n   whitelist removegroup <steam id>\n   whitelist list\nTo use the add/remove sub commands with a name or entity ID the player has\nto be online, the variant with platform and platform ID can be used for currently offline\nusers too.\nDisplayname can be used to put a descriptive name to the ban list in addition\nto the user's platform ID. If used on an online user the player name is used by default.";
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x0007B900 File Offset: 0x00079B00
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (GameManager.Instance.adminTools == null)
		{
			return;
		}
		if (_params.Count < 1)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("No sub command given.");
			return;
		}
		if (_params[0].EqualsCaseInsensitive("add"))
		{
			this.ExecuteAdd(_params);
			return;
		}
		if (_params[0].EqualsCaseInsensitive("remove"))
		{
			this.ExecuteRemove(_params);
			return;
		}
		if (_params[0].EqualsCaseInsensitive("addgroup"))
		{
			this.ExecuteAddGroup(_params);
			return;
		}
		if (_params[0].EqualsCaseInsensitive("removegroup"))
		{
			this.ExecuteRemoveGroup(_params);
			return;
		}
		if (_params[0].EqualsCaseInsensitive("list"))
		{
			this.ExecuteList();
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Invalid sub command \"" + _params[0] + "\".");
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x0007B9DC File Offset: 0x00079BDC
	[PublicizedFrom(EAccessModifier.Private)]
	public void ExecuteAdd(List<string> _params)
	{
		if (_params.Count != 2 && _params.Count != 3)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Wrong number of arguments, expected 2 or 3, found " + _params.Count.ToString() + ".");
			return;
		}
		string text = null;
		if (_params.Count > 2)
		{
			text = _params[2];
		}
		ClientInfo clientInfo = ConsoleHelper.ParseParamIdOrName(_params[1], true, false);
		PlatformUserIdentifierAbs platformUserIdentifierAbs;
		if (clientInfo != null)
		{
			platformUserIdentifierAbs = clientInfo.InternalId;
			if (text == null)
			{
				text = clientInfo.playerName;
			}
		}
		else if ((platformUserIdentifierAbs = ConsoleHelper.ParseParamUserId(_params[1])) == null)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("\"" + _params[1] + "\" is not a valid entity id, player name or user id.");
			return;
		}
		bool flag = GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled();
		GameManager.Instance.adminTools.Whitelist.AddUser(text, platformUserIdentifierAbs);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("{0} added to whitelist.", platformUserIdentifierAbs));
		this.WhitelistStateChangedMessage(flag);
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x0007BAD8 File Offset: 0x00079CD8
	[PublicizedFrom(EAccessModifier.Private)]
	public void ExecuteRemove(List<string> _params)
	{
		if (_params.Count != 2)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Wrong number of arguments, expected 2, found " + _params.Count.ToString() + ".");
			return;
		}
		ClientInfo clientInfo = ConsoleHelper.ParseParamIdOrName(_params[1], true, false);
		if (clientInfo != null)
		{
			bool flag = GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled();
			GameManager.Instance.adminTools.Whitelist.RemoveUser(clientInfo.PlatformId);
			if (clientInfo.CrossplatformId != null)
			{
				GameManager.Instance.adminTools.Whitelist.RemoveUser(clientInfo.CrossplatformId);
			}
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("{0} {1} the whitelist.", clientInfo.InternalId, this.WhitelistStateChangedMessage(flag) ? "removed from" : "was not on"));
			return;
		}
		PlatformUserIdentifierAbs platformUserIdentifierAbs;
		if ((platformUserIdentifierAbs = ConsoleHelper.ParseParamUserId(_params[1])) != null)
		{
			bool flag2 = GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled();
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("{0} {1} the whitelist.", platformUserIdentifierAbs, GameManager.Instance.adminTools.Whitelist.RemoveUser(platformUserIdentifierAbs) ? "removed from" : "was not on"));
			this.WhitelistStateChangedMessage(flag2);
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("\"" + _params[1] + "\" is not a valid entity id, player name or user id.");
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x0007BC38 File Offset: 0x00079E38
	[PublicizedFrom(EAccessModifier.Private)]
	public void ExecuteAddGroup(List<string> _params)
	{
		if (_params.Count != 2 && _params.Count != 3)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Wrong number of arguments, expected 2 or 3, found " + _params.Count.ToString() + ".");
			return;
		}
		string text = null;
		if (_params.Count > 2)
		{
			text = _params[2];
		}
		if (ConsoleHelper.ParseParamSteamGroupIdValid(_params[1]))
		{
			string text2 = _params[1];
			bool flag = GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled();
			GameManager.Instance.adminTools.Whitelist.AddGroup(text, text2);
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Group " + text2 + " added to whitelist.");
			this.WhitelistStateChangedMessage(flag);
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("\"" + _params[1] + "\" is not a valid steam group id.");
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x0007BD18 File Offset: 0x00079F18
	[PublicizedFrom(EAccessModifier.Private)]
	public void ExecuteRemoveGroup(List<string> _params)
	{
		if (_params.Count != 2)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Wrong number of arguments, expected 2, found " + _params.Count.ToString() + ".");
			return;
		}
		if (ConsoleHelper.ParseParamSteamGroupIdValid(_params[1]))
		{
			string text = _params[1];
			bool flag = GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled();
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[]
			{
				"Group ",
				text,
				" ",
				GameManager.Instance.adminTools.Whitelist.RemoveGroup(text) ? "removed from" : "was not on",
				" the whitelist."
			}));
			this.WhitelistStateChangedMessage(flag);
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("\"" + _params[1] + "\" is not a valid steam group id.");
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x0007BE04 File Offset: 0x0007A004
	[PublicizedFrom(EAccessModifier.Private)]
	public void ExecuteList()
	{
		if (!GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled())
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("No users or groups on whitelist, whitelist only mode not enabled.");
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Whitelisted users:");
		foreach (KeyValuePair<PlatformUserIdentifierAbs, AdminWhitelist.WhitelistUser> keyValuePair in GameManager.Instance.adminTools.Whitelist.GetUsers())
		{
			AdminWhitelist.WhitelistUser value = keyValuePair.Value;
			ClientInfo clientInfo = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForUserId(value.UserIdentifier);
			if (clientInfo != null)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("  {0} ({1}, stored name: {2})", value.UserIdentifier, clientInfo.playerName, value.Name ?? ""));
			}
			else
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("  {0} (stored name: {1})", value.UserIdentifier, value.Name ?? ""));
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Whitelisted groups:");
		foreach (KeyValuePair<string, AdminWhitelist.WhitelistGroup> keyValuePair2 in GameManager.Instance.adminTools.Whitelist.GetGroups())
		{
			AdminWhitelist.WhitelistGroup value2 = keyValuePair2.Value;
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[] { "  ", value2.SteamIdGroup, " (stored name: ", value2.Name, ")" }));
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Whitelist only mode active.");
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x0007BFC8 File Offset: 0x0007A1C8
	[PublicizedFrom(EAccessModifier.Private)]
	public bool WhitelistStateChangedMessage(bool _whitelistEnabledBefore)
	{
		bool flag = GameManager.Instance.adminTools.Whitelist.IsWhiteListEnabled();
		if (flag == _whitelistEnabledBefore)
		{
			return false;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Whitelist only mode has been " + (flag ? "ACTIVATED" : "DISABLED") + "!");
		return true;
	}
}
