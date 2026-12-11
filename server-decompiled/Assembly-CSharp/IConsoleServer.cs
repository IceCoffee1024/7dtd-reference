using System;
using UnityEngine;

// Token: 0x020002CF RID: 719
public interface IConsoleServer
{
	// Token: 0x060014AC RID: 5292
	void Disconnect();

	// Token: 0x060014AD RID: 5293
	void SendLine(string _line);

	// Token: 0x060014AE RID: 5294
	void SendLog(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime);
}
