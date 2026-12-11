using System;
using UnityEngine.Scripting;

// Token: 0x020010F7 RID: 4343
[Preserve]
public class XUiC_WorkstationOutputGrid : XUiC_WorkstationGrid
{
	// Token: 0x06008A00 RID: 35328 RVA: 0x0034CA70 File Offset: 0x0034AC70
	public void UpdateData(ItemStack[] stackList)
	{
		this.UpdateBackend(stackList);
	}

	// Token: 0x06008A01 RID: 35329 RVA: 0x0034CA79 File Offset: 0x0034AC79
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.CurrentWorkstationOutputGrid = this;
	}

	// Token: 0x06008A02 RID: 35330 RVA: 0x0034CA8D File Offset: 0x0034AC8D
	public override void OnClose()
	{
		base.OnClose();
		this.xui.CurrentWorkstationOutputGrid = null;
	}

	// Token: 0x06008A03 RID: 35331 RVA: 0x0034CAA1 File Offset: 0x0034ACA1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		base.UpdateBackend(stackList);
		this.workstationData.SetOutputStacks(stackList);
		this.windowGroup.Controller.SetAllChildrenDirty();
	}
}
