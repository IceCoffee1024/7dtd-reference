using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000254 RID: 596
[Preserve]
public class ConsoleCmdOverrideServerMaxPlayerCount : ConsoleCmdAbstract
{
	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x0006F796 File Offset: 0x0006D996
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "overridemaxplayercount" };
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0006F7A6 File Offset: 0x0006D9A6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Override Max Server Player Count";
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0006F7B0 File Offset: 0x0006D9B0
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		int num;
		if (_params.Count >= 1 && int.TryParse(_params[0], out num))
		{
			GameModeSurvival.OverrideMaxPlayerCount = num;
			Log.Out(string.Format("Survival Max Player Count Override set to {0}", num));
			return;
		}
		Log.Out("Incorrect param, expected an integer for max player count.");
	}
}
