using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200028A RID: 650
[Preserve]
public class ConsoleCmdSetTargetFps : ConsoleCmdAbstract
{
	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x060012FB RID: 4859 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x060012FC RID: 4860 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x000758DB File Offset: 0x00073ADB
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "settargetfps" };
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x000758EB File Offset: 0x00073AEB
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Set the target FPS the game should run at (upper limit)";
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x000758F2 File Offset: 0x00073AF2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Set the target FPS the game should run at (upper limit).\nUsage:\n  1. settargetfps\n  2. settargetfps <fps>\n1. gets the current target FPS.\n2. sets the target FPS to the given integer value, 0 disables the FPS limiter.";
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x000758FC File Offset: 0x00073AFC
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			int targetFrameRate = Application.targetFrameRate;
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output((targetFrameRate > 0) ? string.Format("Current FPS limit is {0}", targetFrameRate) : "FPS limiter is currently disabled");
			return;
		}
		if (_params.Count != 1)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Wrong number of arguments, expected 0 or 1, found {0}.", _params.Count));
			return;
		}
		int num;
		if (!int.TryParse(_params[0], out num))
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("\"" + _params[0] + "\" is not a valid integer.");
			return;
		}
		if (num < 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("FPS must be >= 0");
			return;
		}
		Application.targetFrameRate = ((num == 0) ? (-1) : num);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output((num > 0) ? string.Format("Set FPS limit to {0}", num) : "Disabled target FPS limiter");
	}
}
