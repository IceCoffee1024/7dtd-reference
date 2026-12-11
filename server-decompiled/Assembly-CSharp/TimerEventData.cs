using System;

// Token: 0x020010A8 RID: 4264
public class TimerEventData
{
	// Token: 0x140000DC RID: 220
	// (add) Token: 0x06008718 RID: 34584 RVA: 0x0033A8A8 File Offset: 0x00338AA8
	// (remove) Token: 0x06008719 RID: 34585 RVA: 0x0033A8E0 File Offset: 0x00338AE0
	public event TimerEventHandler FullTimeFinishEvent;

	// Token: 0x140000DD RID: 221
	// (add) Token: 0x0600871A RID: 34586 RVA: 0x0033A918 File Offset: 0x00338B18
	// (remove) Token: 0x0600871B RID: 34587 RVA: 0x0033A950 File Offset: 0x00338B50
	public event TimerEventHandler CloseEvent;

	// Token: 0x140000DE RID: 222
	// (add) Token: 0x0600871C RID: 34588 RVA: 0x0033A988 File Offset: 0x00338B88
	// (remove) Token: 0x0600871D RID: 34589 RVA: 0x0033A9C0 File Offset: 0x00338BC0
	public event TimerEventHandler AlternateEvent;

	// Token: 0x0600871E RID: 34590 RVA: 0x0033A9F5 File Offset: 0x00338BF5
	public void HandleFullTimeFinished()
	{
		TimerEventHandler fullTimeFinishEvent = this.FullTimeFinishEvent;
		if (fullTimeFinishEvent == null)
		{
			return;
		}
		fullTimeFinishEvent(this);
	}

	// Token: 0x0600871F RID: 34591 RVA: 0x0033AA08 File Offset: 0x00338C08
	public void HandleAlternateEvent()
	{
		TimerEventHandler alternateEvent = this.AlternateEvent;
		if (alternateEvent == null)
		{
			return;
		}
		alternateEvent(this);
	}

	// Token: 0x06008720 RID: 34592 RVA: 0x0033AA1B File Offset: 0x00338C1B
	public void HandleClosed()
	{
		TimerEventHandler closeEvent = this.CloseEvent;
		if (closeEvent == null)
		{
			return;
		}
		closeEvent(this);
	}

	// Token: 0x0400646B RID: 25707
	public object Data;

	// Token: 0x0400646F RID: 25711
	public bool CancelWithActivateButton;

	// Token: 0x04006470 RID: 25712
	public bool CloseOnHit;

	// Token: 0x04006471 RID: 25713
	public float AlternateTime = -1f;

	// Token: 0x04006472 RID: 25714
	public float Completion = -1f;
}
