using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020002C4 RID: 708
[Preserve]
public class ConsoleCmdWeatherSurvival : ConsoleCmdAbstract
{
	// Token: 0x0600145A RID: 5210 RVA: 0x0007B837 File Offset: 0x00079A37
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "weathersurvival" };
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x0007B847 File Offset: 0x00079A47
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Enables/disables weather survival";
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0007B850 File Offset: 0x00079A50
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count > 0)
		{
			if (_params.Count > 1 || (_params[0] != "on" && _params[0] != "off"))
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Usage: weathersurvival [on/off]");
				return;
			}
			EntityStats.WeatherSurvivalEnabled = _params[0] == "on";
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Weather survival is " + (EntityStats.WeatherSurvivalEnabled ? "on" : "off"));
	}
}
