using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001182 RID: 4482
public class XUiV_Grid : XUiView_WidgetBased
{
	// Token: 0x170010E0 RID: 4320
	// (get) Token: 0x06008E11 RID: 36369 RVA: 0x0035ED0D File Offset: 0x0035CF0D
	// (set) Token: 0x06008E12 RID: 36370 RVA: 0x0035ED15 File Offset: 0x0035CF15
	[XuiXmlAttribute("arrangement", false)]
	public UIGrid.Arrangement Arrangement { get; set; }

	// Token: 0x140000EB RID: 235
	// (add) Token: 0x06008E13 RID: 36371 RVA: 0x0035ED20 File Offset: 0x0035CF20
	// (remove) Token: 0x06008E14 RID: 36372 RVA: 0x0035ED58 File Offset: 0x0035CF58
	public event UIGrid.OnSizeChanged OnSizeChanged;

	// Token: 0x170010E1 RID: 4321
	// (get) Token: 0x06008E15 RID: 36373 RVA: 0x0035ED8D File Offset: 0x0035CF8D
	// (set) Token: 0x06008E16 RID: 36374 RVA: 0x0035ED95 File Offset: 0x0035CF95
	[XuiXmlAttribute("cols", false)]
	public int Columns
	{
		get
		{
			return this.columns;
		}
		set
		{
			if (this.columns == value)
			{
				return;
			}
			this.columns = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010E2 RID: 4322
	// (get) Token: 0x06008E17 RID: 36375 RVA: 0x0035EDAE File Offset: 0x0035CFAE
	// (set) Token: 0x06008E18 RID: 36376 RVA: 0x0035EDB6 File Offset: 0x0035CFB6
	[XuiXmlAttribute("rows", false)]
	public int Rows
	{
		get
		{
			return this.rows;
		}
		set
		{
			if (this.rows == value)
			{
				return;
			}
			this.rows = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010E3 RID: 4323
	// (get) Token: 0x06008E19 RID: 36377 RVA: 0x0035EDCF File Offset: 0x0035CFCF
	// (set) Token: 0x06008E1A RID: 36378 RVA: 0x000027FC File Offset: 0x000009FC
	public override int RepeatCount
	{
		get
		{
			return this.Columns * this.Rows;
		}
		set
		{
		}
	}

	// Token: 0x170010E4 RID: 4324
	// (get) Token: 0x06008E1B RID: 36379 RVA: 0x0035EDDE File Offset: 0x0035CFDE
	// (set) Token: 0x06008E1C RID: 36380 RVA: 0x0035EDE6 File Offset: 0x0035CFE6
	[XuiXmlAttribute("cell_width", false)]
	public int CellWidth { get; set; }

	// Token: 0x170010E5 RID: 4325
	// (get) Token: 0x06008E1D RID: 36381 RVA: 0x0035EDEF File Offset: 0x0035CFEF
	// (set) Token: 0x06008E1E RID: 36382 RVA: 0x0035EDF7 File Offset: 0x0035CFF7
	[XuiXmlAttribute("cell_height", false)]
	public int CellHeight { get; set; }

	// Token: 0x170010E6 RID: 4326
	// (get) Token: 0x06008E1F RID: 36383 RVA: 0x0035EE00 File Offset: 0x0035D000
	// (set) Token: 0x06008E20 RID: 36384 RVA: 0x0035EE08 File Offset: 0x0035D008
	[XuiXmlAttribute("hide_inactive", false)]
	public bool HideInactive { get; set; }

	// Token: 0x170010E7 RID: 4327
	// (get) Token: 0x06008E21 RID: 36385 RVA: 0x0035EE11 File Offset: 0x0035D011
	public override Vector2i InnerSize
	{
		get
		{
			return new Vector2i(this.CellWidth, this.CellHeight);
		}
	}

	// Token: 0x06008E22 RID: 36386 RVA: 0x0035EE24 File Offset: 0x0035D024
	public XUiV_Grid(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008E23 RID: 36387 RVA: 0x0035EE2E File Offset: 0x0035D02E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UIWidget>();
		_go.AddComponent<UIGrid>();
	}

	// Token: 0x06008E24 RID: 36388 RVA: 0x0035EE3E File Offset: 0x0035D03E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.widget = this.uiTransform.gameObject.GetComponent<UIWidget>();
		this.grid = this.uiTransform.gameObject.GetComponent<UIGrid>();
	}

	// Token: 0x06008E25 RID: 36389 RVA: 0x0035EE74 File Offset: 0x0035D074
	public override void InitView()
	{
		base.InitView();
		this.widget.autoResizeBoxCollider = true;
		this.grid.hideInactive = this.HideInactive;
		this.grid.arrangement = this.Arrangement;
		this.grid.pivot = this.pivot;
		this.grid.onSizeChanged = new UIGrid.OnSizeChanged(this.OnGridSizeChanged);
		this.grid.maxPerLine = ((this.Arrangement == UIGrid.Arrangement.Horizontal) ? this.Columns : this.Rows);
		this.grid.cellWidth = (float)this.CellWidth;
		this.grid.cellHeight = (float)this.CellHeight;
	}

	// Token: 0x06008E26 RID: 36390 RVA: 0x0035EF24 File Offset: 0x0035D124
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnGridSizeChanged(Vector2Int _cells, Vector2 _size)
	{
		this.widget.width = Mathf.RoundToInt(_size.x);
		this.widget.height = Mathf.RoundToInt(_size.y);
		this.size = new Vector2i(this.widget.width, this.widget.height);
		if (this.Arrangement == UIGrid.Arrangement.Horizontal)
		{
			this.Rows = _cells.y;
		}
		else
		{
			this.Columns = _cells.x;
		}
		UIGrid.OnSizeChanged onSizeChanged = this.OnSizeChanged;
		if (onSizeChanged == null)
		{
			return;
		}
		onSizeChanged(_cells, _size);
	}

	// Token: 0x06008E27 RID: 36391 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void refreshBoxCollider()
	{
	}

	// Token: 0x06008E28 RID: 36392 RVA: 0x0035EFB4 File Offset: 0x0035D1B4
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.grid.repositionNow = true;
	}

	// Token: 0x06008E29 RID: 36393 RVA: 0x0035EFCC File Offset: 0x0035D1CC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.grid.maxPerLine = ((this.Arrangement == UIGrid.Arrangement.Horizontal) ? this.Columns : this.Rows);
		this.grid.cellWidth = (float)this.CellWidth;
		this.grid.cellHeight = (float)this.CellHeight;
		base.updateData();
	}

	// Token: 0x06008E2A RID: 36394 RVA: 0x0035F024 File Offset: 0x0035D224
	public override void SetDefaults(XUiController _parent)
	{
		base.SetDefaults(_parent);
		this.Columns = 0;
		this.Rows = 0;
		this.CellWidth = int.MinValue;
		this.CellHeight = int.MinValue;
		this.Arrangement = UIGrid.Arrangement.Horizontal;
		this.HideInactive = true;
	}

	// Token: 0x06008E2B RID: 36395 RVA: 0x0035F05F File Offset: 0x0035D25F
	public override void SetPostParsingDefaults(XUiController _parent)
	{
		base.SetPostParsingDefaults(_parent);
		if (this.CellWidth == -2147483648)
		{
			this.CellWidth = base.Width;
		}
		if (this.CellHeight == -2147483648)
		{
			this.CellHeight = base.Height;
		}
	}

	// Token: 0x06008E2C RID: 36396 RVA: 0x0035F09C File Offset: 0x0035D29C
	public override void SetRepeatContentTemplateParams(Dictionary<string, object> _templateParams, int _curRepeatNum)
	{
		base.SetRepeatContentTemplateParams(_templateParams, _curRepeatNum);
		int num;
		int num2;
		if (this.Arrangement == UIGrid.Arrangement.Horizontal)
		{
			num = _curRepeatNum % this.Columns;
			num2 = _curRepeatNum / this.Columns;
		}
		else
		{
			num = _curRepeatNum / this.Rows;
			num2 = _curRepeatNum % this.Rows;
		}
		_templateParams["repeat_col"] = num;
		_templateParams["repeat_row"] = num2;
	}

	// Token: 0x0400689E RID: 26782
	[PublicizedFrom(EAccessModifier.Private)]
	public int columns;

	// Token: 0x0400689F RID: 26783
	[PublicizedFrom(EAccessModifier.Private)]
	public int rows;

	// Token: 0x040068A0 RID: 26784
	[PublicizedFrom(EAccessModifier.Private)]
	public UIGrid grid;
}
