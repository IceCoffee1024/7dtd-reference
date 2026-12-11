using System;
using UnityEngine.Scripting;

// Token: 0x0200024A RID: 586
[Preserve]
public class ConsoleCmdMemCl : ConsoleCmdMem
{
	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x0600117C RID: 4476 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x0600117D RID: 4477 RVA: 0x000618E2 File Offset: 0x0005FAE2
	public override int DefaultPermissionLevel
	{
		get
		{
			return 1000;
		}
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0006F055 File Offset: 0x0006D255
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "memcl" };
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x0006F065 File Offset: 0x0006D265
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Prints memory information on client and calls garbage collector";
	}
}
