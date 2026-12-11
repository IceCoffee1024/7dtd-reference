using System;
using System.Collections.Generic;

// Token: 0x020002EF RID: 751
public class BaseStatement : BaseDialogItem
{
	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06001581 RID: 5505 RVA: 0x0008109B File Offset: 0x0007F29B
	// (set) Token: 0x06001582 RID: 5506 RVA: 0x000810A3 File Offset: 0x0007F2A3
	public string NextStatementID
	{
		get; [PublicizedFrom(EAccessModifier.Internal)]
		set;
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x000810AC File Offset: 0x0007F2AC
	public override string ToString()
	{
		return this.Text;
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x000810B4 File Offset: 0x0007F2B4
	[PublicizedFrom(EAccessModifier.Internal)]
	public void AddAction(BaseDialogAction action)
	{
		this.Actions.Add(action);
	}

	// Token: 0x04000E79 RID: 3705
	public string Text;

	// Token: 0x04000E7B RID: 3707
	public List<BaseDialogAction> Actions = new List<BaseDialogAction>();
}
