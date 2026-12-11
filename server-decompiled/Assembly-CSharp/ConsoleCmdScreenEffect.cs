using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000206 RID: 518
[Preserve]
public class ConsoleCmdScreenEffect : ConsoleCmdAbstract
{
	// Token: 0x06000FC7 RID: 4039 RVA: 0x0006611E File Offset: 0x0006431E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "ScreenEffect" };
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0006612E File Offset: 0x0006432E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Sets a screen effect";
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x00066135 File Offset: 0x00064335
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "ScreenEffect [name] [intensity] [fade time]\nScreenEffect clear\nScreenEffect reload";
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x0006613C File Offset: 0x0006433C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(this.GetHelp());
			return;
		}
		List<EntityPlayerLocal> localPlayers = GameManager.Instance.World.GetLocalPlayers();
		if (_params[0] == "clear")
		{
			for (int i = 0; i < localPlayers.Count; i++)
			{
				localPlayers[i].ScreenEffectManager.DisableScreenEffects();
			}
			return;
		}
		if (_params[0] == "reload")
		{
			for (int j = 0; j < localPlayers.Count; j++)
			{
				localPlayers[j].ScreenEffectManager.ResetEffects();
			}
			return;
		}
		float num = 0f;
		float num2 = 4f;
		if (_params.Count >= 2)
		{
			StringParsers.TryParseFloat(_params[1], out num);
		}
		if (_params.Count >= 3)
		{
			StringParsers.TryParseFloat(_params[2], out num2);
		}
		for (int k = 0; k < localPlayers.Count; k++)
		{
			localPlayers[k].ScreenEffectManager.SetScreenEffect(_params[0], num, num2);
		}
	}
}
