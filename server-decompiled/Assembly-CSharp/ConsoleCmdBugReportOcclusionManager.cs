using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020001F1 RID: 497
[Preserve]
public class ConsoleCmdBugReportOcclusionManager : ConsoleCmdAbstract
{
	// Token: 0x1700013B RID: 315
	// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x00063A19 File Offset: 0x00061C19
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "testoccreport", "toccr" };
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x00063A31 File Offset: 0x00061C31
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Test the occlusion manager self reporting to backtrace, requires Backtrace to be enabled at build creation";
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool AllowedInMainMenu
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x00063A38 File Offset: 0x00061C38
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (!GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled))
		{
			return;
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("testoccreport: Command unavailable without Backtrace.");
	}
}
