using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000296 RID: 662
[Preserve]
public class ConsoleCmdShowSpecular : ConsoleCmdAbstract
{
	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06001346 RID: 4934 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x000766B9 File Offset: 0x000748B9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "showspecular", "spec" };
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x000766D1 File Offset: 0x000748D1
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		Polarizer.SetDebugView((Polarizer.GetDebugView() != Polarizer.ViewEnums.Specular) ? Polarizer.ViewEnums.Specular : Polarizer.ViewEnums.None);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("showspecular " + ((Polarizer.GetDebugView() == Polarizer.ViewEnums.Specular) ? "on" : "off"));
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x0007670C File Offset: 0x0007490C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "enables/disables display of specular values in gBuffer";
	}
}
