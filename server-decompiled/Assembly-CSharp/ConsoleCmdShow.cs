using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200028F RID: 655
[Preserve]
public class ConsoleCmdShow : ConsoleCmdAbstract
{
	// Token: 0x170001FC RID: 508
	// (get) Token: 0x0600131B RID: 4891 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x0600131C RID: 4892 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x00075EA4 File Offset: 0x000740A4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "show" };
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x00075EB4 File Offset: 0x000740B4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Shows custom layers of rendering.";
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x00075EBC File Offset: 0x000740BC
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Enable(ConsoleCmdShow.DebugView dView)
	{
		ConsoleCmdShow.Disable();
		ConsoleCmdShow.enabledKeyword = dView.key;
		Shader.EnableKeyword(ConsoleCmdShow.enabledKeyword);
		ConsoleCmdShow.savedShadowsOption = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxShadowQuality);
		ConsoleCmdShow.savedSSAOOption = GamePrefs.GetBool(EnumGamePrefs.OptionsGfxSSAO);
		ConsoleCmdShow.savedDOFOption = GamePrefs.GetBool(EnumGamePrefs.OptionsGfxDOF);
		if (dView.disableShadows)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxShadowQuality, 0);
		}
		if (dView.disableSSAO)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxSSAO, false);
		}
		if (dView.disableDOF)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxDOF, false);
		}
		GameManager.Instance.ApplyAllOptions();
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x00075F54 File Offset: 0x00074154
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Disable()
	{
		if (ConsoleCmdShow.enabledKeyword.Length < 1)
		{
			return;
		}
		Shader.DisableKeyword(ConsoleCmdShow.enabledKeyword);
		ConsoleCmdShow.enabledKeyword = "";
		GamePrefs.Set(EnumGamePrefs.OptionsGfxShadowQuality, ConsoleCmdShow.savedShadowsOption);
		GamePrefs.Set(EnumGamePrefs.OptionsGfxSSAO, ConsoleCmdShow.savedSSAOOption);
		GamePrefs.Set(EnumGamePrefs.OptionsGfxDOF, ConsoleCmdShow.savedDOFOption);
		GameManager.Instance.ApplyAllOptions();
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x00075FBA File Offset: 0x000741BA
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool IsEnabled(string key)
	{
		return ConsoleCmdShow.enabledKeyword.Length >= 1 && ConsoleCmdShow.enabledKeyword.EqualsCaseInsensitive(key);
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x00075FD8 File Offset: 0x000741D8
	public static void Init()
	{
		for (int i = 0; i < ConsoleCmdShow.Commands.Length; i++)
		{
			Shader.DisableKeyword(ConsoleCmdShow.Commands[i].key);
		}
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x00076008 File Offset: 0x00074208
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Switch(ConsoleCmdShow.DebugView dView)
	{
		if (ConsoleCmdShow.IsEnabled(dView.key))
		{
			ConsoleCmdShow.Disable();
			return;
		}
		ConsoleCmdShow.Enable(dView);
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x00076024 File Offset: 0x00074224
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output(this.GetDescription());
			return;
		}
		if (_params.Count == 1)
		{
			for (int i = 0; i < ConsoleCmdShow.Commands.Length; i++)
			{
				if (_params[0].EqualsCaseInsensitive(ConsoleCmdShow.Commands[i].cmd))
				{
					ConsoleCmdShow.Switch(ConsoleCmdShow.Commands[i]);
					return;
				}
			}
			if (_params[0].EqualsCaseInsensitive("none") || _params[0].EqualsCaseInsensitive("off"))
			{
				ConsoleCmdShow.Disable();
			}
			return;
		}
		if (_params.Count > 1)
		{
			StringParsers.ParseFloat(_params[1], 0, -1, NumberStyles.Any);
		}
		_params[0].EqualsCaseInsensitive("NA");
	}

	// Token: 0x04000D5D RID: 3421
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool DISABLE_SHADOWS = true;

	// Token: 0x04000D5E RID: 3422
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool ENABLE_SHADOWS = false;

	// Token: 0x04000D5F RID: 3423
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool DISABLE_SSAO = true;

	// Token: 0x04000D60 RID: 3424
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool ENABLE_SSAO = false;

	// Token: 0x04000D61 RID: 3425
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool DISABLE_DOF = true;

	// Token: 0x04000D62 RID: 3426
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool ENABLE_DOF = false;

	// Token: 0x04000D63 RID: 3427
	[PublicizedFrom(EAccessModifier.Private)]
	public static ConsoleCmdShow.DebugView[] Commands = new ConsoleCmdShow.DebugView[]
	{
		new ConsoleCmdShow.DebugView("blockAO", "SHOW_BLOCK_AO", ConsoleCmdShow.DISABLE_SHADOWS, ConsoleCmdShow.DISABLE_SSAO, ConsoleCmdShow.DISABLE_DOF),
		new ConsoleCmdShow.DebugView("occlusion", "SHOW_OCCLUSION", ConsoleCmdShow.DISABLE_SHADOWS, ConsoleCmdShow.DISABLE_SSAO, ConsoleCmdShow.DISABLE_DOF),
		new ConsoleCmdShow.DebugView("lighting", "SHOW_LIGHTING", ConsoleCmdShow.ENABLE_SHADOWS, ConsoleCmdShow.ENABLE_SSAO, ConsoleCmdShow.DISABLE_DOF),
		new ConsoleCmdShow.DebugView("normals", "SHOW_NORMALS", ConsoleCmdShow.DISABLE_SHADOWS, ConsoleCmdShow.DISABLE_SSAO, ConsoleCmdShow.DISABLE_DOF)
	};

	// Token: 0x04000D64 RID: 3428
	[PublicizedFrom(EAccessModifier.Private)]
	public static string enabledKeyword = "";

	// Token: 0x04000D65 RID: 3429
	[PublicizedFrom(EAccessModifier.Private)]
	public static int savedShadowsOption = -1;

	// Token: 0x04000D66 RID: 3430
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool savedSSAOOption = false;

	// Token: 0x04000D67 RID: 3431
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool savedDOFOption = false;

	// Token: 0x02000290 RID: 656
	public class DebugView
	{
		// Token: 0x06001327 RID: 4903 RVA: 0x000761C4 File Offset: 0x000743C4
		public DebugView(string _cmd, string _key, bool _disableShadows, bool _disableSSAO, bool _disableDOF)
		{
			this.cmd = _cmd;
			this.key = _key;
			this.disableShadows = _disableShadows;
			this.disableSSAO = _disableSSAO;
			this.disableDOF = _disableDOF;
		}

		// Token: 0x04000D68 RID: 3432
		public string cmd;

		// Token: 0x04000D69 RID: 3433
		public string key;

		// Token: 0x04000D6A RID: 3434
		public bool disableShadows;

		// Token: 0x04000D6B RID: 3435
		public bool disableSSAO;

		// Token: 0x04000D6C RID: 3436
		public bool disableDOF;
	}
}
