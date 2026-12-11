using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200023C RID: 572
[Preserve]
public class ConsoleCmdListThreads : ConsoleCmdAbstract
{
	// Token: 0x0600111F RID: 4383 RVA: 0x0006CD05 File Offset: 0x0006AF05
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "listthreads", "lt" };
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06001120 RID: 4384 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06001121 RID: 4385 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0006CD20 File Offset: 0x0006AF20
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Threads:");
		int num = 0;
		foreach (KeyValuePair<string, ThreadManager.ThreadInfo> keyValuePair in ThreadManager.ActiveThreads)
		{
			SdtdConsole instance = SingletonMonoBehaviour<SdtdConsole>.Instance;
			int num2;
			num = (num2 = num + 1);
			instance.Output(num2.ToString() + ". " + keyValuePair.Key);
		}
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0006CDA4 File Offset: 0x0006AFA4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "lists all threads";
	}
}
