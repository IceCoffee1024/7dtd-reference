using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SandboxOptions;
using UnityEngine.Scripting;

// Token: 0x02000221 RID: 545
[Preserve]
public class ConsoleCmdGetSandboxOptions : ConsoleCmdAbstract
{
	// Token: 0x0600107C RID: 4220 RVA: 0x00067CF4 File Offset: 0x00065EF4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "getsandboxoptions", "gso" };
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x0600107D RID: 4221 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00067D0C File Offset: 0x00065F0C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Gets the current game's Sandbox Options";
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00067D13 File Offset: 0x00065F13
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return ("\r\n\t\t\t|Usage:\r\n\t\t\t|  " + this.PrimaryCommand + " [show all]\r\n\t\t\t|Shows the currently loaded game's Sandbox Options.\r\n\t\t\t|By default only shows those that have non-default values, but can show all options by specifying the optional argument with \"true\".\r\n\t\t\t").Unindent(true);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00067D30 File Offset: 0x00065F30
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		bool flag = _params.Count > 0 && StringParsers.ParseBool(_params[0], 0, -1, true);
		ConsoleCmdGetSandboxOptions.LogOptions(GameStats.GetString(EnumGameStats.SandboxCode), flag, ConsoleCmdGetSandboxOptions.ELogType.RemoteConsole);
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00067D68 File Offset: 0x00065F68
	public static void LogOptions(string _code, bool _showAll, ConsoleCmdGetSandboxOptions.ELogType _logTarget)
	{
		Action<string> action;
		switch (_logTarget)
		{
		case ConsoleCmdGetSandboxOptions.ELogType.LogOnly:
			action = new Action<string>(ConsoleCmdGetSandboxOptions.<LogOptions>g__PrintLog|7_0);
			break;
		case ConsoleCmdGetSandboxOptions.ELogType.Console:
			action = new Action<string>(ConsoleCmdGetSandboxOptions.<LogOptions>g__PrintConsole|7_1);
			break;
		case ConsoleCmdGetSandboxOptions.ELogType.RemoteConsole:
			action = new Action<string>(ConsoleCmdGetSandboxOptions.<LogOptions>g__PrintRemoteConsole|7_2);
			break;
		default:
			throw new ArgumentOutOfRangeException("_logTarget", _logTarget, null);
		}
		Action<string> action2 = action;
		if (_code == null)
		{
			_code = "";
		}
		action2("Sandbox Code: " + _code);
		action2("Sandbox Options:");
		SandboxOptionManager sandboxOptionManager = SandboxOptionManager.Current;
		SandboxOptionPreset sandboxOptionPreset = new SandboxOptionPreset();
		if (!sandboxOptionManager.LoadOptionsFromCode(_code, sandboxOptionPreset))
		{
			action2("  - Invalid code -");
			return;
		}
		foreach (KeyValuePair<string, List<BaseSandboxOption>> keyValuePair in sandboxOptionManager.OptionsByCategory.dict)
		{
			string text;
			List<BaseSandboxOption> list;
			keyValuePair.Deconstruct(out text, out list);
			string text2 = text;
			List<BaseSandboxOption> list2 = list;
			bool flag = false;
			foreach (BaseSandboxOption baseSandboxOption in list2)
			{
				int defaultIndex = baseSandboxOption.GetDefaultIndex();
				int num = defaultIndex;
				if (sandboxOptionPreset.PresetValues.TryGetValue(baseSandboxOption.Option, out num) || _showAll)
				{
					if (!flag)
					{
						flag = true;
						action2("*** " + text2.ToUpper() + " ***");
					}
					string valueTextFromIndex = baseSandboxOption.GetValueTextFromIndex(num, null);
					string valueTextFromIndex2 = baseSandboxOption.GetValueTextFromIndex(defaultIndex, null);
					action2(string.Format("Option {0}: {1}/{2} (default: {3}/{4})", new object[]
					{
						baseSandboxOption.Option.ToStringCached<global::SandboxOptions.SandboxOptions>(),
						num,
						valueTextFromIndex,
						defaultIndex,
						valueTextFromIndex2
					}));
				}
			}
		}
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00067F6C File Offset: 0x0006616C
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static void <LogOptions>g__PrintLog|7_0(string _line)
	{
		Log.WriteLine(_line);
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00067F74 File Offset: 0x00066174
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static void <LogOptions>g__PrintConsole|7_1(string _line)
	{
		Log.Out(_line);
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00067F7C File Offset: 0x0006617C
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static void <LogOptions>g__PrintRemoteConsole|7_2(string _line)
	{
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(_line);
	}

	// Token: 0x02000222 RID: 546
	public enum ELogType
	{
		// Token: 0x04000CB7 RID: 3255
		LogOnly,
		// Token: 0x04000CB8 RID: 3256
		Console,
		// Token: 0x04000CB9 RID: 3257
		RemoteConsole
	}
}
