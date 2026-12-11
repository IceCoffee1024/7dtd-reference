using System;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016BF RID: 5823
	public class LoggerEventData : BaseEventData
	{
		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x0600B5D4 RID: 46548 RVA: 0x00440177 File Offset: 0x0043E377
		public override string EventType
		{
			get
			{
				return "Logger." + this.LogType;
			}
		}

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x0600B5D5 RID: 46549 RVA: 0x00440189 File Offset: 0x0043E389
		public SdtdErrorCodes? ErrorCode
		{
			get
			{
				return this.Data.ErrorCode;
			}
		}

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x0600B5D6 RID: 46550 RVA: 0x00440196 File Offset: 0x0043E396
		public string Context
		{
			get
			{
				return this.Data.Context;
			}
		}

		// Token: 0x0600B5D7 RID: 46551 RVA: 0x004401A3 File Offset: 0x0043E3A3
		public LoggerEventData(string message, string trace, string logType, in LoggerData data)
		{
			this.Message = message;
			this.Trace = trace;
			this.LogType = logType;
			this.Data = data;
		}

		// Token: 0x0400883F RID: 34879
		public string Message;

		// Token: 0x04008840 RID: 34880
		public string Trace;

		// Token: 0x04008841 RID: 34881
		public string LogType;

		// Token: 0x04008842 RID: 34882
		public readonly LoggerData Data;
	}
}
