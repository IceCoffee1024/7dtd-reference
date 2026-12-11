using System;
using System.Collections.Generic;
using System.Text;
using Platform;
using UnityEngine.Scripting;

// Token: 0x0200022B RID: 555
[Preserve]
public class ConsoleCmdHelp : ConsoleCmdAbstract
{
	// Token: 0x060010BD RID: 4285 RVA: 0x0006A577 File Offset: 0x00068777
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "help" };
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x060010BE RID: 4286 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x060010BF RID: 4287 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x060010C0 RID: 4288 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x0006A587 File Offset: 0x00068787
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Help on console and specific commands";
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x0006A58E File Offset: 0x0006878E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "\r\n\t\t\t|Usage:\r\n\t\t\t|  1. help\r\n\t\t\t|  2. help * <searchstring>\r\n\t\t\t|  3. help <command name>\r\n\t\t\t|  4. help output\r\n\t\t\t|  5. help outputdetailed\r\n\t\t\t|1. Show general help and list all available commands\r\n\t\t\t|2. List commands where either the name or the description contains the given text\r\n\t\t\t|3. Show help for the given command\r\n\t\t\t|4. Write command list to log file\r\n\t\t\t|5. Write command list with help texts to log file\r\n\t\t\t".Unindent(true);
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0006A59C File Offset: 0x0006879C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		ConsoleCmdHelp.sb.Clear();
		if (_params.Count == 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("*** Generic Console Help ***");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("To get further help on a specific topic or command type (without the brackets)");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("    help <topic / command>");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Generic notation of command parameters:");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("   <param name>              Required parameter");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("   <entityId / player name>  Possible types of parameter values");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("   [param name]              Optional parameter");
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("");
			ConsoleCmdHelp.sb.Clear();
			ConsoleCmdHelp.BuildStringCommandDescriptions();
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(ConsoleCmdHelp.sb.ToString());
			ConsoleCmdHelp.sb.Clear();
			return;
		}
		Action<List<string>> action = null;
		if (ConsoleCmdHelp.helpTopics.ContainsKey(_params[0]))
		{
			action = ConsoleCmdHelp.helpTopics[_params[0]].Action;
		}
		ConsoleCmdHelp.sb.Clear();
		ConsoleCmdHelp.BuildStringHelpText(_params[0]);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(ConsoleCmdHelp.sb.ToString());
		ConsoleCmdHelp.sb.Clear();
		if (action != null)
		{
			action(_params);
		}
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x0006A6E4 File Offset: 0x000688E4
	public static void ValidateNoCommandOverlap()
	{
		IList<IConsoleCommand> commands = SingletonMonoBehaviour<SdtdConsole>.Instance.GetCommands();
		for (int i = 0; i < commands.Count; i++)
		{
			foreach (string text in commands[i].GetCommands())
			{
				if (ConsoleCmdHelp.helpTopics.ContainsKey(text))
				{
					Log.Warning("Command with alias \"" + text + "\" conflicts with help topic command");
				}
			}
		}
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0006A754 File Offset: 0x00068954
	[PublicizedFrom(EAccessModifier.Private)]
	public static void BuildStringCommandDescriptions()
	{
		ConsoleCmdHelp.sb.AppendLine("*** List of Help Topics ***");
		foreach (KeyValuePair<string, ConsoleCmdHelp.HelpTopic> keyValuePair in ConsoleCmdHelp.helpTopics)
		{
			ConsoleCmdHelp.sb.Append(keyValuePair.Key);
			ConsoleCmdHelp.sb.Append(" => ");
			ConsoleCmdHelp.sb.AppendLine(keyValuePair.Value.Description);
		}
		ConsoleCmdHelp.sb.AppendLine("");
		ConsoleCmdHelp.sb.AppendLine("*** List of Commands ***");
		IList<IConsoleCommand> commands = SingletonMonoBehaviour<SdtdConsole>.Instance.GetCommands();
		for (int i = 0; i < commands.Count; i++)
		{
			IConsoleCommand consoleCommand = commands[i];
			if (consoleCommand.CanExecuteForDevice && consoleCommand != null)
			{
				foreach (string text in consoleCommand.GetCommands())
				{
					ConsoleCmdHelp.sb.Append(" ");
					ConsoleCmdHelp.sb.Append(text);
				}
				ConsoleCmdHelp.sb.Append(" => ");
				ConsoleCmdHelp.sb.AppendLine(consoleCommand.GetDescription());
			}
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0006A8A0 File Offset: 0x00068AA0
	[PublicizedFrom(EAccessModifier.Private)]
	public static void BuildStringHelpText(string key)
	{
		string text = null;
		string text2 = null;
		if (ConsoleCmdHelp.helpTopics.ContainsKey(key))
		{
			text = "Topic: " + key;
			text2 = ConsoleCmdHelp.helpTopics[key].ActionCompleteText;
		}
		else
		{
			IConsoleCommand command = SingletonMonoBehaviour<SdtdConsole>.Instance.GetCommand(key, false);
			if (command != null && command.CanExecuteForDevice)
			{
				text = "Command(s): " + string.Join(", ", command.GetCommands());
				text2 = command.GetHelp();
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "No detailed help available.\nDescription: " + command.GetDescription();
				}
			}
		}
		if (text != null)
		{
			ConsoleCmdHelp.sb.AppendLine("*** " + text + " ***");
			foreach (string text3 in text2.Split('\n', StringSplitOptions.None))
			{
				ConsoleCmdHelp.sb.AppendLine(text3);
			}
			return;
		}
		ConsoleCmdHelp.sb.AppendLine("No command or topic found by \"" + key + "\"");
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0006A999 File Offset: 0x00068B99
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OutputHelp(List<string> _params)
	{
		ConsoleCmdHelp.sb.Clear();
		ConsoleCmdHelp.BuildStringCommandDescriptions();
		Log.Out(ConsoleCmdHelp.sb.ToString());
		ConsoleCmdHelp.sb.Clear();
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0006A9C8 File Offset: 0x00068BC8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OutputDetailedHelp(List<string> _params)
	{
		ConsoleCmdHelp.sb.Clear();
		ConsoleCmdHelp.sb.AppendLine("*** List of Help Topics ***");
		foreach (KeyValuePair<string, ConsoleCmdHelp.HelpTopic> keyValuePair in ConsoleCmdHelp.helpTopics)
		{
			ConsoleCmdHelp.BuildStringHelpText(keyValuePair.Key);
			ConsoleCmdHelp.sb.AppendLine();
		}
		ConsoleCmdHelp.sb.AppendLine("*** List of Commands ***");
		foreach (IConsoleCommand consoleCommand in SingletonMonoBehaviour<SdtdConsole>.Instance.GetCommands())
		{
			ConsoleCmdHelp.BuildStringHelpText(consoleCommand.GetCommands()[0]);
			ConsoleCmdHelp.sb.AppendLine();
		}
		Log.Out(ConsoleCmdHelp.sb.ToString());
		ConsoleCmdHelp.sb.Clear();
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0006AAC0 File Offset: 0x00068CC0
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SearchHelp(List<string> _params)
	{
		ConsoleCmdHelp.sb.Clear();
		if (_params.Count < 2)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Argument for search mask missing");
			return;
		}
		string text = _params[1];
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("*** List of Commands for \"" + text + "\" ***");
		IList<IConsoleCommand> commands = SingletonMonoBehaviour<SdtdConsole>.Instance.GetCommands();
		for (int i = 0; i < commands.Count; i++)
		{
			IConsoleCommand consoleCommand = commands[i];
			string description = consoleCommand.GetDescription();
			bool flag = text == null;
			if (!flag)
			{
				flag = description.ContainsCaseInsensitive(text);
				foreach (string text2 in consoleCommand.GetCommands())
				{
					flag |= text2.ContainsCaseInsensitive(text);
				}
			}
			if (flag)
			{
				foreach (string text3 in consoleCommand.GetCommands())
				{
					ConsoleCmdHelp.sb.Append(" ");
					ConsoleCmdHelp.sb.Append(text3);
				}
				ConsoleCmdHelp.sb.Append(" => ");
				ConsoleCmdHelp.sb.Append(description);
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output(ConsoleCmdHelp.sb.ToString());
				ConsoleCmdHelp.sb.Length = 0;
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(ConsoleCmdHelp.sb.ToString());
		ConsoleCmdHelp.sb.Clear();
	}

	// Token: 0x04000CC4 RID: 3268
	[PublicizedFrom(EAccessModifier.Private)]
	public static StringBuilder sb = new StringBuilder();

	// Token: 0x04000CC5 RID: 3269
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, ConsoleCmdHelp.HelpTopic> helpTopics = new Dictionary<string, ConsoleCmdHelp.HelpTopic>
	{
		{
			"output",
			new ConsoleCmdHelp.HelpTopic("Prints commands to log file", new Action<List<string>>(ConsoleCmdHelp.OutputHelp), "Printed commands to log file")
		},
		{
			"outputdetailed",
			new ConsoleCmdHelp.HelpTopic("Prints commands with details to log file", new Action<List<string>>(ConsoleCmdHelp.OutputDetailedHelp), "Printed commands with details to log file")
		},
		{
			"search",
			new ConsoleCmdHelp.HelpTopic("Search for all commands matching a string", new Action<List<string>>(ConsoleCmdHelp.SearchHelp), "<first argument will be the string to match>")
		},
		{
			"*",
			new ConsoleCmdHelp.HelpTopic("Search for all commands matching a string", new Action<List<string>>(ConsoleCmdHelp.SearchHelp), "<first argument will be the string to match>")
		}
	};

	// Token: 0x0200022C RID: 556
	[PublicizedFrom(EAccessModifier.Private)]
	public struct HelpTopic
	{
		// Token: 0x060010CC RID: 4300 RVA: 0x0006ACE1 File Offset: 0x00068EE1
		public HelpTopic(string _desc, Action<List<string>> _action, string _actionCompleteText)
		{
			this.Description = _desc;
			this.Action = _action;
			this.ActionCompleteText = _actionCompleteText;
		}

		// Token: 0x04000CC6 RID: 3270
		public string Description;

		// Token: 0x04000CC7 RID: 3271
		public Action<List<string>> Action;

		// Token: 0x04000CC8 RID: 3272
		public string ActionCompleteText;
	}
}
