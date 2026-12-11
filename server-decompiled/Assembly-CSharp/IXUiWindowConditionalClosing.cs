using System;

// Token: 0x02000DC6 RID: 3526
public interface IXUiWindowConditionalClosing
{
	// Token: 0x06006B14 RID: 27412
	void TryClose(Action _onClosed, Action _onCancelled);
}
