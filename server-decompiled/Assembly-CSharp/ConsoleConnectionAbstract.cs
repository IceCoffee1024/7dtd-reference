using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002CC RID: 716
public abstract class ConsoleConnectionAbstract : IConsoleConnection
{
	// Token: 0x06001497 RID: 5271
	public abstract void SendLines(List<string> _output);

	// Token: 0x06001498 RID: 5272
	public abstract void SendLine(string _text);

	// Token: 0x06001499 RID: 5273
	public abstract void SendLog(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime);

	// Token: 0x0600149A RID: 5274
	public abstract string GetDescription();

	// Token: 0x0600149B RID: 5275 RVA: 0x0007CB7A File Offset: 0x0007AD7A
	public void EnableLogLevel(LogType _type, bool _enable)
	{
		if (_enable)
		{
			this.enabledLogLevels.Add(_type);
			return;
		}
		this.enabledLogLevels.Remove(_type);
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x0007CB9A File Offset: 0x0007AD9A
	public bool IsLogLevelEnabled(LogType _type)
	{
		return this.enabledLogLevels.Contains(_type);
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x0007CBA8 File Offset: 0x0007ADA8
	[PublicizedFrom(EAccessModifier.Protected)]
	public ConsoleConnectionAbstract()
	{
	}

	// Token: 0x04000DAD RID: 3501
	[PublicizedFrom(EAccessModifier.Private)]
	public HashSet<LogType> enabledLogLevels = new HashSet<LogType>
	{
		LogType.Log,
		LogType.Warning,
		LogType.Error,
		LogType.Exception,
		LogType.Assert
	};
}
