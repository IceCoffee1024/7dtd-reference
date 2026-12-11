using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200023E RID: 574
[Preserve]
public class ConsoleCmdLogEnvironment : ConsoleCmdAbstract
{
	// Token: 0x0600112B RID: 4395 RVA: 0x0006CEB1 File Offset: 0x0006B0B1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "logenv" };
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x0600112C RID: 4396 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0006CEC1 File Offset: 0x0006B0C1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Log the process environment variables";
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x00032197 File Offset: 0x00030397
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "";
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x0006CEC8 File Offset: 0x0006B0C8
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		foreach (object obj in Environment.GetEnvironmentVariables())
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			string text = dictionaryEntry.Key as string;
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = dictionaryEntry.Value as string;
				Log.Out(string.Concat(new string[] { "Environment variable '", text, "' = '", text2, "'" }));
			}
		}
	}
}
