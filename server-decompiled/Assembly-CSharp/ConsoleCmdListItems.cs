using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000239 RID: 569
[Preserve]
public class ConsoleCmdListItems : ConsoleCmdAbstract
{
	// Token: 0x06001110 RID: 4368 RVA: 0x0006C8A1 File Offset: 0x0006AAA1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "lists all items that contain the given substring";
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x0006C8A8 File Offset: 0x0006AAA8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "listitems", "li" };
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0006C8C0 File Offset: 0x0006AAC0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "List all available item names\nUsage:\n   1. listitems <searchString>\n   2. listitems *\n1. List only names that contain the given string.\n2. List all names.";
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0006C8C8 File Offset: 0x0006AAC8
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count != 1 || _params[0].Length == 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Usage: listitems <searchString>");
			return;
		}
		int count = ItemClass.ItemNames.Count;
		bool flag = _params[0].Trim().Equals("*");
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			string text = ItemClass.ItemNames[i];
			if (flag || text.IndexOf(_params[0], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				SingletonMonoBehaviour<SdtdConsole>.Instance.Output("    " + text);
				num++;
			}
		}
		SingletonMonoBehaviour<SdtdConsole>.Instance.Output(string.Format("Listed {0} matching items.", num));
	}
}
