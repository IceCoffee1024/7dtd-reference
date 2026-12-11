using System;

// Token: 0x02000FD1 RID: 4049
public class ToolTipEvent
{
	// Token: 0x17000F03 RID: 3843
	// (get) Token: 0x06007F56 RID: 32598 RVA: 0x0030845E File Offset: 0x0030665E
	// (set) Token: 0x06007F57 RID: 32599 RVA: 0x00308466 File Offset: 0x00306666
	public object Parameter { get; set; }

	// Token: 0x140000D6 RID: 214
	// (add) Token: 0x06007F58 RID: 32600 RVA: 0x00308470 File Offset: 0x00306670
	// (remove) Token: 0x06007F59 RID: 32601 RVA: 0x003084A8 File Offset: 0x003066A8
	public event ToolTipEventHandler EventHandler;

	// Token: 0x06007F5A RID: 32602 RVA: 0x003084DD File Offset: 0x003066DD
	public void HandleEvent()
	{
		ToolTipEventHandler eventHandler = this.EventHandler;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this.Parameter);
	}
}
