using System;
using Newtonsoft.Json;

// Token: 0x02000003 RID: 3
[JsonObject(MemberSerialization.OptOut)]
public readonly struct LoggerData
{
	// Token: 0x0600001C RID: 28 RVA: 0x000029AA File Offset: 0x00000BAA
	public LoggerData(string context, SdtdErrorCodes? errorCode = null)
	{
		this.Context = context;
		this.ErrorCode = errorCode;
	}

	// Token: 0x0600001D RID: 29 RVA: 0x000029BC File Offset: 0x00000BBC
	public override string ToString()
	{
		return ((this.Context != null) ? ("[" + this.Context + "] ") : null) + ((this.ErrorCode != null) ? string.Format("{0}: ", this.ErrorCode) : null);
	}

	// Token: 0x0400000A RID: 10
	[JsonIgnore]
	public readonly SdtdErrorCodes? ErrorCode;

	// Token: 0x0400000B RID: 11
	[JsonIgnore]
	public readonly string Context;
}
