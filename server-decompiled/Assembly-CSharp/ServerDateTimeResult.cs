using System;

// Token: 0x020008A8 RID: 2216
public struct ServerDateTimeResult
{
	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x0019209A File Offset: 0x0019029A
	// (set) Token: 0x06003FD5 RID: 16341 RVA: 0x001920A2 File Offset: 0x001902A2
	public bool RequestComplete
	{
		readonly get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x001920AB File Offset: 0x001902AB
	// (set) Token: 0x06003FD7 RID: 16343 RVA: 0x001920B3 File Offset: 0x001902B3
	public bool HasError
	{
		readonly get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x06003FD8 RID: 16344 RVA: 0x001920BC File Offset: 0x001902BC
	// (set) Token: 0x06003FD9 RID: 16345 RVA: 0x001920C4 File Offset: 0x001902C4
	public int SecondsOffset
	{
		readonly get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06003FDA RID: 16346 RVA: 0x001920CD File Offset: 0x001902CD
	public ServerDateTimeResult(bool _requestComplete, bool _hasError, int _secondsOffset)
	{
		this.RequestComplete = _requestComplete;
		this.HasError = _hasError;
		this.SecondsOffset = _secondsOffset;
	}
}
