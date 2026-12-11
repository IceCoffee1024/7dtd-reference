using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02001047 RID: 4167
[Preserve]
public class XUiC_ShapeStackGrid : XUiController
{
	// Token: 0x17000F74 RID: 3956
	// (get) Token: 0x0600833D RID: 33597 RVA: 0x0031FDF6 File Offset: 0x0031DFF6
	// (set) Token: 0x0600833E RID: 33598 RVA: 0x0031FDFE File Offset: 0x0031DFFE
	public int Length
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000F75 RID: 3957
	// (get) Token: 0x0600833F RID: 33599 RVA: 0x0031FE07 File Offset: 0x0031E007
	// (set) Token: 0x06008340 RID: 33600 RVA: 0x0031FE0F File Offset: 0x0031E00F
	public int Page
	{
		get
		{
			return this.page;
		}
		set
		{
			this.page = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06008341 RID: 33601 RVA: 0x0031FE20 File Offset: 0x0031E020
	public override void Init()
	{
		base.Init();
		XUiController[] childrenByType = base.GetChildrenByType<XUiC_ShapeStack>(null);
		this.shapeControllers = childrenByType;
		this.Length = this.shapeControllers.Length;
		Log.Out("ShapeControllers: " + this.shapeControllers.Length.ToString());
		this.bAwakeCalled = true;
		this.IsDirty = false;
	}

	// Token: 0x06008342 RID: 33602 RVA: 0x0031FE80 File Offset: 0x0031E080
	public void SetShapes(List<XUiC_ShapeStackGrid.ShapeData> shapeIndexList, int newSelectedBlock = -1)
	{
		if (GameStats.GetBool(EnumGameStats.IsCreativeMenuEnabled))
		{
			GamePrefs.GetBool(EnumGamePrefs.CreativeMenuEnabled);
		}
		XUiC_ShapeInfoWindow childByType = this.xui.GetChildByType<XUiC_ShapeInfoWindow>();
		XUiC_ShapeMaterialInfoWindow childByType2 = this.xui.GetChildByType<XUiC_ShapeMaterialInfoWindow>();
		int count = shapeIndexList.Count;
		this.currentList = shapeIndexList;
		for (int i = 0; i < this.Length; i++)
		{
			int num = i + this.Length * this.page;
			XUiC_ShapeStack xuiC_ShapeStack = (XUiC_ShapeStack)this.shapeControllers[i];
			xuiC_ShapeStack.Owner = this;
			xuiC_ShapeStack.InfoWindow = childByType;
			xuiC_ShapeStack.MaterialInfoWindow = childByType2;
			if (num < count)
			{
				xuiC_ShapeStack.BlockData = shapeIndexList[num].Block;
				xuiC_ShapeStack.ShapeIndex = shapeIndexList[num].Index;
				if (xuiC_ShapeStack.BlockData == this.selectedBlock)
				{
					xuiC_ShapeStack.IsSelected = true;
				}
				if (xuiC_ShapeStack.IsSelected && xuiC_ShapeStack.BlockData != this.selectedBlock)
				{
					xuiC_ShapeStack.IsSelected = false;
				}
			}
			else
			{
				xuiC_ShapeStack.BlockData = null;
				xuiC_ShapeStack.ShapeIndex = -1;
				if (xuiC_ShapeStack.IsSelected)
				{
					xuiC_ShapeStack.IsSelected = false;
				}
			}
		}
		if (this.selectedBlock == null && newSelectedBlock != -1)
		{
			for (int j = 0; j < this.shapeControllers.Length; j++)
			{
				XUiC_ShapeStack xuiC_ShapeStack2 = this.shapeControllers[j] as XUiC_ShapeStack;
				if (xuiC_ShapeStack2.BlockData != null && xuiC_ShapeStack2.ShapeIndex == newSelectedBlock)
				{
					xuiC_ShapeStack2.SetSelectedShapeForItem();
					xuiC_ShapeStack2.IsSelected = true;
					return;
				}
			}
		}
		this.IsDirty = false;
	}

	// Token: 0x06008343 RID: 33603 RVA: 0x00302B26 File Offset: 0x00300D26
	public override void OnOpen()
	{
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = true;
		}
	}

	// Token: 0x06008344 RID: 33604 RVA: 0x002EFFC9 File Offset: 0x002EE1C9
	public override void OnClose()
	{
		if (base.ViewComponent != null && base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = false;
		}
	}

	// Token: 0x06008345 RID: 33605 RVA: 0x0031FFFA File Offset: 0x0031E1FA
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.SetShapes(this.currentList, this.Owner.ItemValue.Meta);
			this.IsDirty = false;
		}
	}

	// Token: 0x04006150 RID: 24912
	[PublicizedFrom(EAccessModifier.Protected)]
	public int curPageIdx;

	// Token: 0x04006151 RID: 24913
	[PublicizedFrom(EAccessModifier.Protected)]
	public int numPages;

	// Token: 0x04006152 RID: 24914
	[PublicizedFrom(EAccessModifier.Private)]
	public int page;

	// Token: 0x04006154 RID: 24916
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController[] shapeControllers;

	// Token: 0x04006155 RID: 24917
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bAwakeCalled;

	// Token: 0x04006156 RID: 24918
	public XUiC_ShapesWindow Owner;

	// Token: 0x04006157 RID: 24919
	[PublicizedFrom(EAccessModifier.Private)]
	public Block selectedBlock;

	// Token: 0x04006158 RID: 24920
	[PublicizedFrom(EAccessModifier.Private)]
	public List<XUiC_ShapeStackGrid.ShapeData> currentList;

	// Token: 0x02001048 RID: 4168
	public class ShapeData
	{
		// Token: 0x04006159 RID: 24921
		public Block Block;

		// Token: 0x0400615A RID: 24922
		public int Index;
	}
}
