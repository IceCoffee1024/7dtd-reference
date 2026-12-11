using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020002AD RID: 685
[Preserve]
public class ConsoleCmdSwitchView : ConsoleCmdAbstract
{
	// Token: 0x060013C4 RID: 5060 RVA: 0x000788DA File Offset: 0x00076ADA
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "switchview", "sv" };
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x000788F2 File Offset: 0x00076AF2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Switch between fpv and tpv";
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x000788FC File Offset: 0x00076AFC
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (GameManager.Instance.World.GetPrimaryPlayer() == null)
		{
			return;
		}
		GameManager.Instance.World.GetPrimaryPlayer().SwitchFirstPersonViewFromInput();
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Switched to " + (GameManager.Instance.World.GetPrimaryPlayer().bFirstPersonView ? "FPV" : "TPV"));
	}
}
