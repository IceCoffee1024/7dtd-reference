using System;
using UnityEngine.Scripting;

// Token: 0x0200024E RID: 590
[Preserve]
public class ConsoleCmdNetworkClient : ConsoleCmdNetworkServer
{
	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06001196 RID: 4502 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x0006F363 File Offset: 0x0006D563
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "networkclient", "netc" };
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x0006F37B File Offset: 0x0006D57B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Client side network commands";
	}
}
