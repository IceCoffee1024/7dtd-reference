using System;

// Token: 0x020002EE RID: 750
public class BaseDialogItem
{
	// Token: 0x17000258 RID: 600
	// (get) Token: 0x0600157C RID: 5500 RVA: 0x00081079 File Offset: 0x0007F279
	// (set) Token: 0x0600157D RID: 5501 RVA: 0x00081081 File Offset: 0x0007F281
	public virtual string HeaderName
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x0600157E RID: 5502 RVA: 0x0008108A File Offset: 0x0007F28A
	// (set) Token: 0x0600157F RID: 5503 RVA: 0x00081092 File Offset: 0x0007F292
	public Dialog OwnerDialog { get; set; }

	// Token: 0x04000E77 RID: 3703
	public string ID;
}
