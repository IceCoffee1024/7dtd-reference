using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Scripting;

// Token: 0x020001FF RID: 511
[Preserve]
public class ConsoleCmdConfig : ConsoleCmdAbstract
{
	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x000656FC File Offset: 0x000638FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "config" };
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0006570C File Offset: 0x0006390C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Import/export config data from/to external file";
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00065713 File Offset: 0x00063913
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Imports/exports config data from/to external file\nUsage:\n   config import [filename]\n   config export [filename]\n";
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x0006571C File Offset: 0x0006391C
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		try
		{
			string text = _params[1].ToLower();
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = _params[0];
				if (!(text2 == "import"))
				{
					if (text2 == "export")
					{
						if (File.Exists(text))
						{
							File.Delete(text);
						}
						File.WriteAllText(text, GameOptionsControls.Export());
					}
				}
				else if (File.Exists(text))
				{
					GameOptionsControls.Import(File.ReadAllText(text));
				}
			}
		}
		catch
		{
		}
	}
}
