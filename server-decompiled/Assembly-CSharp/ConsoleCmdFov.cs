using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200021B RID: 539
[Preserve]
public class ConsoleCmdFov : ConsoleCmdAbstract
{
	// Token: 0x0600104E RID: 4174 RVA: 0x000676BC File Offset: 0x000658BC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "fov" };
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x0600104F RID: 4175 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x000676CC File Offset: 0x000658CC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Camera field of view";
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00032197 File Offset: 0x00030397
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "";
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x000676D4 File Offset: 0x000658D4
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		int num;
		if (_params.Count == 1 && int.TryParse(_params[0], out num))
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxFOV, num);
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Set FOV to " + num.ToString());
		}
	}
}
