using System;

// Token: 0x02000448 RID: 1096
public readonly struct AIFocus<T> where T : struct, IFocusTarget
{
	// Token: 0x0600215F RID: 8543 RVA: 0x000C97A7 File Offset: 0x000C79A7
	public AIFocus(bool thisIsDumb)
	{
		this.FocusTargets = new T[4];
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x000C97B5 File Offset: 0x000C79B5
	public void SetFocus(FocusPriority priority, T newTarget)
	{
		this.FocusTargets[(int)priority] = newTarget;
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x000C97C4 File Offset: 0x000C79C4
	public void ClearFocus(FocusPriority priority)
	{
		this.FocusTargets[(int)priority] = new T();
	}

	// Token: 0x04001704 RID: 5892
	public readonly T[] FocusTargets;
}
