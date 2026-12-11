using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000291 RID: 657
[Preserve]
public class ConsoleCmdShowAlbedo : ConsoleCmdAbstract
{
	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06001328 RID: 4904 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06001329 RID: 4905 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x000761F1 File Offset: 0x000743F1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "showalbedo", "albedo" };
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x00076209 File Offset: 0x00074409
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		Polarizer.SetDebugView((Polarizer.GetDebugView() != Polarizer.ViewEnums.Albedo) ? Polarizer.ViewEnums.Albedo : Polarizer.ViewEnums.None);
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("showalbedo " + ((Polarizer.GetDebugView() == Polarizer.ViewEnums.Albedo) ? "on" : "off"));
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x00076244 File Offset: 0x00074444
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "enables/disables display of albedo in gBuffer";
	}
}
