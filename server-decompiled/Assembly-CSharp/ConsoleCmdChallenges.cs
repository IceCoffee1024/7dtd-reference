using System;
using System.Collections.Generic;
using Challenges;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020001F5 RID: 501
[Preserve]
public class ConsoleCmdChallenges : ConsoleCmdAbstract
{
	// Token: 0x06000F66 RID: 3942 RVA: 0x00063E8D File Offset: 0x0006208D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "challenges" };
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x00063E9D File Offset: 0x0006209D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Complete certain challenges";
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x00063EA4 File Offset: 0x000620A4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return string.Concat(new string[]
		{
			"\r\n\t\t\t|Usage:\r\n\t\t\t|  1. ", this.PrimaryCommand, " list [group name]\r\n\t\t\t|  2. ", this.PrimaryCommand, " complete all [\"redeem\"/\"r\"]\r\n\t\t\t|  3. ", this.PrimaryCommand, " complete first [\"redeem\"/\"r\"]\r\n\t\t\t|  4. ", this.PrimaryCommand, " complete challenge <challenge name> [\"redeem\"/\"r\"]\r\n\t\t\t|  5. ", this.PrimaryCommand,
			" complete group <group name> [\"redeem\"/\"r\"]\r\n\t\t\t|  6. ", this.PrimaryCommand, " complete category <category name> [\"redeem\"/\"r\"]\r\n\t\t\t|  7. ", this.PrimaryCommand, " groups [category name]\r\n\t\t\t|Short forms: \"list\"->\"l\", \"complete\"->\"c\", \"groups\"->\"g\".\r\n\t\t\t|1. List challenges - optionally limited to a specific group.\r\n\t\t\t|2. Set all challenges to completed.\r\n\t\t\t|3. Set challenges of the first defined group to completed.\r\n\t\t\t|4. Set given challenge to completed.\r\n\t\t\t|5. Set all challenges in the given group to completed.\r\n\t\t\t|6. Set all challenges in the given category to completed.\r\n\t\t\t|2.-6. If the optional \"redeem\" or \"r\" is specified it will automatically redeem the completed challenges.\r\n\t\t\t|7. List all groups - optionally limited to a specific category.\r\n\t\t\t"
		}).Unindent(true);
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypesClient
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x00063F48 File Offset: 0x00062148
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (GameManager.IsDedicatedServer)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Cannot execute " + this.PrimaryCommand + " on dedicated server, please execute as a client");
			return;
		}
		if (_params.Count < 1)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Missing arguments (see help)");
			return;
		}
		string text = _params[0];
		if (text.EqualsCaseInsensitive("list") || text.EqualsCaseInsensitive("l"))
		{
			this.executeList(_params);
			return;
		}
		if (text.EqualsCaseInsensitive("complete") || text.EqualsCaseInsensitive("c"))
		{
			this.executeComplete(_params);
			return;
		}
		if (text.EqualsCaseInsensitive("groups") || text.EqualsCaseInsensitive("g"))
		{
			this.executeListGroups(_params);
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Unknown subcommand '" + text + "'");
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x00064020 File Offset: 0x00062220
	[PublicizedFrom(EAccessModifier.Private)]
	public void executeListGroups(List<string> _params)
	{
		Func<ChallengeGroup, bool> func = null;
		if (_params.Count > 1)
		{
			string filterValue = _params[1];
			if (!string.IsNullOrEmpty(filterValue))
			{
				func = (ChallengeGroup _group) => _group.Category.EqualsCaseInsensitive(filterValue);
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Challenge groups:");
		foreach (KeyValuePair<string, ChallengeGroup> keyValuePair in ChallengeGroup.s_ChallengeGroups)
		{
			string text;
			ChallengeGroup challengeGroup;
			keyValuePair.Deconstruct(out text, out challengeGroup);
			ChallengeGroup challengeGroup2 = challengeGroup;
			if (func == null || func(challengeGroup2))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[] { "  ", challengeGroup2.Name, " (category: ", challengeGroup2.Category, ")" }));
			}
		}
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x0006410C File Offset: 0x0006230C
	[PublicizedFrom(EAccessModifier.Private)]
	public void executeList(List<string> _params)
	{
		Func<ChallengeClass, bool> func = null;
		if (_params.Count > 1)
		{
			string filterValue = _params[1];
			if (!string.IsNullOrEmpty(filterValue))
			{
				func = (ChallengeClass _class) => _class.ChallengeGroup.Name.EqualsCaseInsensitive(filterValue);
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Challenges:");
		foreach (KeyValuePair<string, ChallengeClass> keyValuePair in ChallengeClass.s_Challenges)
		{
			string text;
			ChallengeClass challengeClass;
			keyValuePair.Deconstruct(out text, out challengeClass);
			ChallengeClass challengeClass2 = challengeClass;
			if (func == null || func(challengeClass2))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[]
				{
					"  ",
					challengeClass2.Name,
					" (group: ",
					challengeClass2.ChallengeGroup.Name,
					", category: ",
					challengeClass2.ChallengeGroup.Category,
					")"
				}));
			}
		}
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x00064218 File Offset: 0x00062418
	[PublicizedFrom(EAccessModifier.Private)]
	public void executeComplete(List<string> _params)
	{
		if (_params.Count < 2)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Subcommand 'complete' expects at least one further argument");
			return;
		}
		string text = _params[1];
		string name = ((_params.Count > 2) ? _params[2] : null);
		Func<ChallengeClass, bool> func;
		if (text.EqualsCaseInsensitive("all"))
		{
			func = null;
		}
		else
		{
			if (text.EqualsCaseInsensitive("first"))
			{
				func = null;
				using (Dictionary<string, ChallengeGroup>.Enumerator enumerator = ChallengeGroup.s_ChallengeGroups.GetEnumerator())
				{
					if (!enumerator.MoveNext())
					{
						goto IL_0221;
					}
					KeyValuePair<string, ChallengeGroup> keyValuePair = enumerator.Current;
					string text2;
					ChallengeGroup challengeGroup;
					keyValuePair.Deconstruct(out text2, out challengeGroup);
					ChallengeGroup group = challengeGroup;
					func = (ChallengeClass _class) => _class.ChallengeGroup.Name.Equals(group.Name);
					goto IL_0221;
				}
			}
			if (text.EqualsCaseInsensitive("challenge"))
			{
				if (string.IsNullOrEmpty(name))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Subcommand 'complete' with argument 'challenge': Expects challenge name");
					return;
				}
				if (!ChallengeClass.s_Challenges.ContainsKey(name))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Challenge '" + name + "' does not exist");
					return;
				}
				func = (ChallengeClass _class) => _class.Name.EqualsCaseInsensitive(name);
			}
			else if (text.EqualsCaseInsensitive("group"))
			{
				if (string.IsNullOrEmpty(name))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Subcommand 'complete' with argument 'group': Expects group name");
					return;
				}
				if (!ChallengeGroup.s_ChallengeGroups.ContainsKey(name))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Group '" + name + "' does not exist");
					return;
				}
				func = (ChallengeClass _class) => _class.ChallengeGroup.Name.EqualsCaseInsensitive(name);
			}
			else
			{
				if (!text.EqualsCaseInsensitive("category"))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Subcommand 'complete': Invalid argument '" + text + "'");
					return;
				}
				if (string.IsNullOrEmpty(name))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Subcommand 'complete' with argument 'category': Expects category name");
					return;
				}
				if (!ChallengeCategory.s_ChallengeCategories.ContainsKey(name))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Category '" + name + "' does not exist");
					return;
				}
				func = (ChallengeClass _class) => _class.ChallengeGroup.Category.EqualsCaseInsensitive(name);
			}
		}
		IL_0221:
		string text3 = _params[_params.Count - 1];
		bool flag = text3.EqualsCaseInsensitive("redeem") || text3.EqualsCaseInsensitive("r");
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Marking challenges as completed:");
		foreach (Challenge challenge in GameManager.Instance.World.GetPrimaryPlayer().challengeJournal.Challenges)
		{
			ChallengeClass challengeClass = challenge.ChallengeClass;
			if (func == null || func(challengeClass))
			{
				if (!challenge.IsActive && (!flag || challenge.ChallengeState != Challenge.ChallengeStates.Completed))
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[]
					{
						"  ",
						challengeClass.Name,
						" already complete (group: ",
						challengeClass.ChallengeGroup.Name,
						", category: ",
						challengeClass.ChallengeGroup.Category,
						")"
					}));
				}
				else
				{
					SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Concat(new string[]
					{
						"  ",
						challengeClass.Name,
						" (group: ",
						challengeClass.ChallengeGroup.Name,
						", category: ",
						challengeClass.ChallengeGroup.Category,
						")"
					}));
					challenge.CompleteChallenge(flag, true, false);
				}
			}
		}
	}
}
