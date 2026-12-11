using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000250 RID: 592
[Preserve]
public class ConsoleCmdNewAvatarTest : ConsoleCmdAbstract
{
	// Token: 0x060011A0 RID: 4512 RVA: 0x0006F4AB File Offset: 0x0006D6AB
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Test new HD stuff.";
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x0006F4B2 File Offset: 0x0006D6B2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Usage:\n  1. na\n";
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x0006F4B9 File Offset: 0x0006D6B9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "na" };
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x0006F4C9 File Offset: 0x0006D6C9
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		Log.Warning("No New Avatar!");
	}
}
