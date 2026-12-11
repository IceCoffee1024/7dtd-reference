using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002CE RID: 718
public interface IConsoleConnection
{
	// Token: 0x060014A7 RID: 5287
	void SendLines(List<string> _output);

	// Token: 0x060014A8 RID: 5288
	void SendLine(string _text);

	// Token: 0x060014A9 RID: 5289
	void SendLog(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime);

	// Token: 0x060014AA RID: 5290
	void EnableLogLevel(LogType _type, bool _enable);

	// Token: 0x060014AB RID: 5291
	string GetDescription();
}
