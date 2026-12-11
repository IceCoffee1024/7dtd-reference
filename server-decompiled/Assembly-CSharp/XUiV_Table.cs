using System;
using UnityEngine;

// Token: 0x0200118C RID: 4492
public class XUiV_Table : XUiView
{
	// Token: 0x17001134 RID: 4404
	// (get) Token: 0x06008F10 RID: 36624 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return null;
		}
	}

	// Token: 0x17001135 RID: 4405
	// (get) Token: 0x06008F11 RID: 36625 RVA: 0x003611AF File Offset: 0x0035F3AF
	// (set) Token: 0x06008F12 RID: 36626 RVA: 0x003611B7 File Offset: 0x0035F3B7
	[XuiXmlAttribute("sorting", false)]
	public UITable.Sorting Sorting { get; set; }

	// Token: 0x17001136 RID: 4406
	// (get) Token: 0x06008F13 RID: 36627 RVA: 0x003611C0 File Offset: 0x0035F3C0
	// (set) Token: 0x06008F14 RID: 36628 RVA: 0x003611C8 File Offset: 0x0035F3C8
	[XuiXmlAttribute("cols", false)]
	public int Columns { get; set; } = 1;

	// Token: 0x17001137 RID: 4407
	// (get) Token: 0x06008F15 RID: 36629 RVA: 0x003611D1 File Offset: 0x0035F3D1
	// (set) Token: 0x06008F16 RID: 36630 RVA: 0x003611D9 File Offset: 0x0035F3D9
	[XuiXmlAttribute("padding", true)]
	public Vector2 Padding { get; set; }

	// Token: 0x17001138 RID: 4408
	// (get) Token: 0x06008F17 RID: 36631 RVA: 0x003611E2 File Offset: 0x0035F3E2
	// (set) Token: 0x06008F18 RID: 36632 RVA: 0x003611EA File Offset: 0x0035F3EA
	[XuiXmlAttribute("hide_inactive", false)]
	public bool HideInactive { get; set; } = true;

	// Token: 0x17001139 RID: 4409
	// (get) Token: 0x06008F19 RID: 36633 RVA: 0x003611F3 File Offset: 0x0035F3F3
	// (set) Token: 0x06008F1A RID: 36634 RVA: 0x003611FB File Offset: 0x0035F3FB
	[XuiXmlAttribute("always_reposition", false)]
	public bool AlwaysReposition { get; set; }

	// Token: 0x1700113A RID: 4410
	// (get) Token: 0x06008F1B RID: 36635 RVA: 0x00361204 File Offset: 0x0035F404
	// (set) Token: 0x06008F1C RID: 36636 RVA: 0x0036120C File Offset: 0x0035F40C
	[XuiXmlAttribute("reposition_twice", false)]
	public bool RepositionTwice { get; set; }

	// Token: 0x1700113B RID: 4411
	// (get) Token: 0x06008F1D RID: 36637 RVA: 0x00361215 File Offset: 0x0035F415
	// (set) Token: 0x06008F1E RID: 36638 RVA: 0x0036121D File Offset: 0x0035F41D
	[XuiXmlAttribute("pivot", false)]
	public UIWidget.Pivot Pivot
	{
		get
		{
			return this.pivot;
		}
		set
		{
			if (this.pivot == value)
			{
				return;
			}
			this.pivot = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700113C RID: 4412
	// (get) Token: 0x06008F1F RID: 36639 RVA: 0x00361236 File Offset: 0x0035F436
	// (set) Token: 0x06008F20 RID: 36640 RVA: 0x0036123E File Offset: 0x0035F43E
	[XuiXmlAttribute("cell_alignment", false)]
	public UIWidget.Pivot CellAlignment
	{
		get
		{
			return this.cellAlignment;
		}
		set
		{
			if (this.cellAlignment == value)
			{
				return;
			}
			this.cellAlignment = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700113D RID: 4413
	// (get) Token: 0x06008F21 RID: 36641 RVA: 0x0035E515 File Offset: 0x0035C715
	public override Vector3[] WorldCorners
	{
		get
		{
			return XUiV_Empty.WorldCornersEmpty;
		}
	}

	// Token: 0x06008F22 RID: 36642 RVA: 0x00361257 File Offset: 0x0035F457
	public XUiV_Table(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008F23 RID: 36643 RVA: 0x00361276 File Offset: 0x0035F476
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UITable>();
	}

	// Token: 0x06008F24 RID: 36644 RVA: 0x0036127F File Offset: 0x0035F47F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.table = this.uiTransform.gameObject.GetComponent<UITable>();
	}

	// Token: 0x06008F25 RID: 36645 RVA: 0x003612A0 File Offset: 0x0035F4A0
	public override void InitView()
	{
		base.InitView();
		this.table.hideInactive = this.HideInactive;
		this.table.sorting = this.Sorting;
		this.table.direction = UITable.Direction.Down;
		this.table.columns = this.Columns;
		this.table.padding = this.Padding;
		this.table.pivot = this.pivot;
		this.table.cellAlignment = this.cellAlignment;
		this.table.Reposition();
	}

	// Token: 0x06008F26 RID: 36646 RVA: 0x00361330 File Offset: 0x0035F530
	public override void OnOpen()
	{
		base.OnOpen();
		this.table.repositionNow = true;
		if (this.RepositionTwice)
		{
			this.repositionNextFrame = true;
		}
	}

	// Token: 0x06008F27 RID: 36647 RVA: 0x00361354 File Offset: 0x0035F554
	public override void Update(float _dt)
	{
		if (this.firstUpdate || this.AlwaysReposition)
		{
			this.firstUpdate = false;
			this.table.Reposition();
		}
		if (this.repositionNextFrame && !this.table.enabled)
		{
			this.table.repositionNow = true;
			this.repositionNextFrame = false;
		}
		base.Update(_dt);
	}

	// Token: 0x06008F28 RID: 36648 RVA: 0x003613B2 File Offset: 0x0035F5B2
	public void Reposition()
	{
		this.repositionNextFrame = true;
	}

	// Token: 0x040068FD RID: 26877
	[PublicizedFrom(EAccessModifier.Private)]
	public UITable table;

	// Token: 0x04006904 RID: 26884
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIWidget.Pivot pivot;

	// Token: 0x04006905 RID: 26885
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIWidget.Pivot cellAlignment;

	// Token: 0x04006906 RID: 26886
	[PublicizedFrom(EAccessModifier.Private)]
	public bool firstUpdate = true;

	// Token: 0x04006907 RID: 26887
	[PublicizedFrom(EAccessModifier.Private)]
	public bool repositionNextFrame;
}
