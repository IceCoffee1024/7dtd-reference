using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020010D3 RID: 4307
public class XUiC_VariableHeightGrid : XUiC_ItemStackGrid
{
	// Token: 0x17001027 RID: 4135
	// (get) Token: 0x06008904 RID: 35076 RVA: 0x0006046D File Offset: 0x0005E66D
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Workstation;
		}
	}

	// Token: 0x06008905 RID: 35077 RVA: 0x003480AD File Offset: 0x003462AD
	public void SetHeight(int height)
	{
		this.gridHeight = height;
		this.heightChanged = true;
	}

	// Token: 0x06008906 RID: 35078 RVA: 0x003480BD File Offset: 0x003462BD
	public void InitVariableHeightGrids(XUiV_Grid[] _grids)
	{
		this.grids = _grids;
	}

	// Token: 0x06008907 RID: 35079 RVA: 0x003480C6 File Offset: 0x003462C6
	public override void OnOpen()
	{
		base.OnOpen();
	}

	// Token: 0x06008908 RID: 35080 RVA: 0x003480D0 File Offset: 0x003462D0
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.heightChanged)
		{
			this.heightChanged = false;
			foreach (XUiV_Grid xuiV_Grid in this.grids)
			{
				this.updateGridHeight(xuiV_Grid, this.gridHeight);
			}
		}
	}

	// Token: 0x06008909 RID: 35081 RVA: 0x0034811C File Offset: 0x0034631C
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateGridHeight(XUiV_Grid grid, int height)
	{
		grid.Rows = height;
		List<XUiController> children = grid.Controller.Children;
		for (int i = 0; i < children.Count; i++)
		{
			int num = i / 3;
			children[i].ViewComponent.IsVisible = num < height;
		}
	}

	// Token: 0x0600890A RID: 35082 RVA: 0x00348168 File Offset: 0x00346368
	public override XUiC_ItemStack[] GetItemStackControllers()
	{
		int num = 3 * this.gridHeight;
		return this.itemControllers.Take<XUiC_ItemStack>(num).ToArray<XUiC_ItemStack>();
	}

	// Token: 0x04006614 RID: 26132
	[PublicizedFrom(EAccessModifier.Private)]
	public TileEntityCollector tileEntity;

	// Token: 0x04006615 RID: 26133
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRowWidth = 3;

	// Token: 0x04006616 RID: 26134
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Grid[] grids;

	// Token: 0x04006617 RID: 26135
	[PublicizedFrom(EAccessModifier.Private)]
	public int gridHeight = 1;

	// Token: 0x04006618 RID: 26136
	[PublicizedFrom(EAccessModifier.Private)]
	public bool heightChanged = true;
}
