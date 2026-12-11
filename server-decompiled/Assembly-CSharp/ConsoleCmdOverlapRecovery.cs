using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000253 RID: 595
[Preserve]
public class ConsoleCmdOverlapRecovery : ConsoleCmdAbstract
{
	// Token: 0x060011B0 RID: 4528 RVA: 0x0006F722 File Offset: 0x0006D922
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "overlap" };
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x060011B1 RID: 4529 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool AllowedInMainMenu
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x0006F732 File Offset: 0x0006D932
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Toggle LocalPlayer's Character Controller Overlap Recovery";
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x00032197 File Offset: 0x00030397
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "";
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x0006F73C File Offset: 0x0006D93C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		CharacterControllerUnity characterControllerUnity = ((primaryPlayer != null) ? primaryPlayer.m_characterController : null) as CharacterControllerUnity;
		if (characterControllerUnity != null)
		{
			characterControllerUnity.enableOverlapRecovery = !characterControllerUnity.enableOverlapRecovery;
			Log.Out(string.Format("CharacterController.enableOverlapRecovery set to {0}", characterControllerUnity.enableOverlapRecovery));
		}
	}
}
