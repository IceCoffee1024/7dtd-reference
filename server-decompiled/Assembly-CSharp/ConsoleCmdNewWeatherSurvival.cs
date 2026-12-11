using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000251 RID: 593
[Preserve]
public class ConsoleCmdNewWeatherSurvival : ConsoleCmdAbstract
{
	// Token: 0x060011A5 RID: 4517 RVA: 0x0006F4D5 File Offset: 0x0006D6D5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "newweathersurvival" };
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x0006F4E5 File Offset: 0x0006D6E5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Enables/disables new weather survival";
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x0006F4EC File Offset: 0x0006D6EC
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count > 0)
		{
			if (_params.Count > 1 || (_params[0] != "on" && _params[0] != "off"))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Usage: newweathersurvival [on/off]");
				return;
			}
			EntityStats.NewWeatherSurvivalEnabled = _params[0] == "on";
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("New Weather survival is " + (EntityStats.NewWeatherSurvivalEnabled ? "on" : "off"));
	}
}
