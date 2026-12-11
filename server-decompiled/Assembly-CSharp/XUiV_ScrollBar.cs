using System;
using UnityEngine;

// Token: 0x02001189 RID: 4489
public class XUiV_ScrollBar : XUiView
{
	// Token: 0x17001116 RID: 4374
	// (get) Token: 0x06008EAF RID: 36527 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return null;
		}
	}

	// Token: 0x17001117 RID: 4375
	// (get) Token: 0x06008EB0 RID: 36528 RVA: 0x0036001C File Offset: 0x0035E21C
	public UIScrollBar ScrollBar
	{
		get
		{
			return this.scrollBar;
		}
	}

	// Token: 0x17001118 RID: 4376
	// (get) Token: 0x06008EB1 RID: 36529 RVA: 0x00360024 File Offset: 0x0035E224
	// (set) Token: 0x06008EB2 RID: 36530 RVA: 0x0036002C File Offset: 0x0035E22C
	[XuiXmlAttribute("thumb_color_hover", false)]
	public Color32 ThumbColorHover
	{
		get
		{
			return this.thumbColorHover;
		}
		set
		{
			if (this.thumbColorHover.ColorEquals(value))
			{
				return;
			}
			this.thumbColorHover = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001119 RID: 4377
	// (get) Token: 0x06008EB3 RID: 36531 RVA: 0x0036004A File Offset: 0x0035E24A
	// (set) Token: 0x06008EB4 RID: 36532 RVA: 0x00360052 File Offset: 0x0035E252
	[XuiXmlAttribute("thumb_color_active", false)]
	public Color32 ThumbColorActive
	{
		get
		{
			return this.thumbColorActive;
		}
		set
		{
			if (this.thumbColorActive.ColorEquals(value))
			{
				return;
			}
			this.thumbColorActive = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700111A RID: 4378
	// (get) Token: 0x06008EB5 RID: 36533 RVA: 0x00360070 File Offset: 0x0035E270
	// (set) Token: 0x06008EB6 RID: 36534 RVA: 0x00360078 File Offset: 0x0035E278
	[XuiXmlAttribute("thumb_color_inactive", false)]
	public Color32 ThumbColorInactive
	{
		get
		{
			return this.thumbColorInactive;
		}
		set
		{
			if (this.thumbColorInactive.ColorEquals(value))
			{
				return;
			}
			this.thumbColorInactive = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700111B RID: 4379
	// (get) Token: 0x06008EB7 RID: 36535 RVA: 0x00360096 File Offset: 0x0035E296
	// (set) Token: 0x06008EB8 RID: 36536 RVA: 0x0036009E File Offset: 0x0035E29E
	[XuiXmlAttribute("border_color_active", false)]
	public Color32 BorderColorActive
	{
		get
		{
			return this.borderColorActive;
		}
		set
		{
			if (this.borderColorActive.ColorEquals(value))
			{
				return;
			}
			this.borderColorActive = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700111C RID: 4380
	// (get) Token: 0x06008EB9 RID: 36537 RVA: 0x003600BC File Offset: 0x0035E2BC
	// (set) Token: 0x06008EBA RID: 36538 RVA: 0x003600C4 File Offset: 0x0035E2C4
	[XuiXmlAttribute("border_color_inactive", false)]
	public Color32 BorderColorInactive
	{
		get
		{
			return this.borderColorInactive;
		}
		set
		{
			if (this.borderColorInactive.ColorEquals(value))
			{
				return;
			}
			this.borderColorInactive = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700111D RID: 4381
	// (get) Token: 0x06008EBB RID: 36539 RVA: 0x003600E2 File Offset: 0x0035E2E2
	// (set) Token: 0x06008EBC RID: 36540 RVA: 0x003600EA File Offset: 0x0035E2EA
	[XuiXmlAttribute("background_color_active", false)]
	public Color32 BackgroundColorActive
	{
		get
		{
			return this.backgroundColorActive;
		}
		set
		{
			if (this.backgroundColorActive.ColorEquals(value))
			{
				return;
			}
			this.backgroundColorActive = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700111E RID: 4382
	// (get) Token: 0x06008EBD RID: 36541 RVA: 0x00360108 File Offset: 0x0035E308
	// (set) Token: 0x06008EBE RID: 36542 RVA: 0x00360110 File Offset: 0x0035E310
	[XuiXmlAttribute("background_color_inactive", false)]
	public Color32 BackgroundColorInactive
	{
		get
		{
			return this.backgroundColorInactive;
		}
		set
		{
			if (this.backgroundColorInactive.ColorEquals(value))
			{
				return;
			}
			this.backgroundColorInactive = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700111F RID: 4383
	// (get) Token: 0x06008EBF RID: 36543 RVA: 0x0036012E File Offset: 0x0035E32E
	// (set) Token: 0x06008EC0 RID: 36544 RVA: 0x0036013B File Offset: 0x0035E33B
	public float ScrollPosition
	{
		get
		{
			return this.scrollBar.value;
		}
		set
		{
			this.scrollBar.value = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001120 RID: 4384
	// (get) Token: 0x06008EC1 RID: 36545 RVA: 0x0036014F File Offset: 0x0035E34F
	public override Vector3[] WorldCorners
	{
		get
		{
			if (this.border != null)
			{
				return this.border.WorldCorners;
			}
			XUiV_Sprite xuiV_Sprite = this.thumb;
			if (xuiV_Sprite == null)
			{
				return null;
			}
			return xuiV_Sprite.WorldCorners;
		}
	}

	// Token: 0x17001121 RID: 4385
	// (get) Token: 0x06008EC2 RID: 36546 RVA: 0x00360176 File Offset: 0x0035E376
	// (set) Token: 0x06008EC3 RID: 36547 RVA: 0x0036017E File Offset: 0x0035E37E
	public bool BarRequired
	{
		get
		{
			return this.barRequired;
		}
		set
		{
			if (this.barRequired == value)
			{
				return;
			}
			this.barRequired = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001122 RID: 4386
	// (get) Token: 0x06008EC4 RID: 36548 RVA: 0x00360197 File Offset: 0x0035E397
	// (set) Token: 0x06008EC5 RID: 36549 RVA: 0x0036019F File Offset: 0x0035E39F
	public bool ThumbHovered
	{
		get
		{
			return this.thumbHovered;
		}
		set
		{
			if (this.thumbHovered == value)
			{
				return;
			}
			this.thumbHovered = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008EC6 RID: 36550 RVA: 0x0035DCC1 File Offset: 0x0035BEC1
	public XUiV_ScrollBar(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008EC7 RID: 36551 RVA: 0x003601B8 File Offset: 0x0035E3B8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		base.createComponents(_go);
		_go.AddComponent<UIScrollBar>();
	}

	// Token: 0x06008EC8 RID: 36552 RVA: 0x003601C8 File Offset: 0x0035E3C8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.scrollBar = this.uiTransform.gameObject.GetComponent<UIScrollBar>();
		this.scrollBar.value = 0f;
	}

	// Token: 0x06008EC9 RID: 36553 RVA: 0x003601F8 File Offset: 0x0035E3F8
	public override void InitView()
	{
		base.InitView();
		if (!base.Controller.TryGetChildView<XUiV_Sprite>("scrollbarthumb", out this.thumb))
		{
			Log.Error("[XUi] XUiV_ScrollBar without child sprite 'scrollbarthumb'. Hierarchy: " + base.GetXuiHierarchy());
			return;
		}
		if (!this.thumb.HasAnyEvent)
		{
			Log.Error("[XUi] XUiV_ScrollBar child sprite 'scrollbarthumb' has no events enabled. Hierarchy: " + base.GetXuiHierarchy());
			return;
		}
		if (base.Controller.TryGetChildView<XUiV_Sprite>("scrollbarborder", out this.border) && !this.border.HasAnyEvent)
		{
			Log.Out("[XUi] XUiV_ScrollBar child sprite 'scrollbarborder' has no events enabled. Hierarchy: " + base.GetXuiHierarchy());
		}
		this.thumb.Controller.OnHover += this.onHovered;
		if (this.border != null)
		{
			this.border.Controller.OnHover += this.onHovered;
		}
		base.Controller.TryGetChildView<XUiV_Sprite>("scrollbarbackground", out this.background);
		base.SetDirty();
	}

	// Token: 0x06008ECA RID: 36554 RVA: 0x003602F3 File Offset: 0x0035E4F3
	[PublicizedFrom(EAccessModifier.Private)]
	public void onHovered(XUiController _sender, bool _isOver)
	{
		this.ThumbHovered = _isOver;
	}

	// Token: 0x06008ECB RID: 36555 RVA: 0x003602FC File Offset: 0x0035E4FC
	public override void OnOpen()
	{
		base.OnOpen();
		this.onOpenValue = this.scrollBar.value;
		this.openFrame = Time.frameCount;
	}

	// Token: 0x06008ECC RID: 36556 RVA: 0x00360320 File Offset: 0x0035E520
	public override void OnVisibilityChanged(bool _visibleInScene)
	{
		base.OnVisibilityChanged(_visibleInScene);
		if (_visibleInScene)
		{
			this.onOpenValue = this.scrollBar.value;
			this.openFrame = Time.frameCount;
		}
	}

	// Token: 0x06008ECD RID: 36557 RVA: 0x00360348 File Offset: 0x0035E548
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (Time.frameCount <= this.openFrame + 1)
		{
			float value = this.scrollBar.value;
			if (!Mathf.Approximately(this.onOpenValue, value))
			{
				this.scrollBar.value = this.onOpenValue;
			}
		}
	}

	// Token: 0x06008ECE RID: 36558 RVA: 0x00360396 File Offset: 0x0035E596
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.refreshBoxCollider();
		this.updateScrollColors();
		base.updateData();
	}

	// Token: 0x06008ECF RID: 36559 RVA: 0x003603AC File Offset: 0x0035E5AC
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateScrollColors()
	{
		this.thumb.Color = ((!this.BarRequired) ? this.thumbColorInactive : (this.ThumbHovered ? this.thumbColorHover : this.thumbColorActive));
		if (this.border != null)
		{
			this.border.Color = (this.BarRequired ? this.borderColorActive : this.borderColorInactive);
		}
		if (this.background != null)
		{
			this.background.Color = (this.BarRequired ? this.backgroundColorActive : this.backgroundColorInactive);
		}
	}

	// Token: 0x06008ED0 RID: 36560 RVA: 0x0036044C File Offset: 0x0035E64C
	public void Connect(XUiEvent_OnScrollEventHandler _onScrolled, EventDelegate.Callback scrollbarChanged)
	{
		EventDelegate.Add(this.scrollBar.onChange, scrollbarChanged);
		this.scrollBar.foregroundWidget = this.thumb.Sprite;
		this.thumb.Controller.OnScroll += _onScrolled;
		if (this.border != null)
		{
			this.scrollBar.backgroundWidget = this.border.Sprite;
			this.border.Controller.OnScroll += _onScrolled;
		}
	}

	// Token: 0x040068D7 RID: 26839
	[PublicizedFrom(EAccessModifier.Private)]
	public UIScrollBar scrollBar;

	// Token: 0x040068D8 RID: 26840
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite thumb;

	// Token: 0x040068D9 RID: 26841
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite border;

	// Token: 0x040068DA RID: 26842
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite background;

	// Token: 0x040068DB RID: 26843
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 thumbColorHover;

	// Token: 0x040068DC RID: 26844
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 thumbColorActive;

	// Token: 0x040068DD RID: 26845
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 thumbColorInactive;

	// Token: 0x040068DE RID: 26846
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 borderColorActive;

	// Token: 0x040068DF RID: 26847
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 borderColorInactive;

	// Token: 0x040068E0 RID: 26848
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 backgroundColorActive;

	// Token: 0x040068E1 RID: 26849
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 backgroundColorInactive;

	// Token: 0x040068E2 RID: 26850
	[PublicizedFrom(EAccessModifier.Private)]
	public bool barRequired;

	// Token: 0x040068E3 RID: 26851
	[PublicizedFrom(EAccessModifier.Private)]
	public bool thumbHovered;

	// Token: 0x040068E4 RID: 26852
	[PublicizedFrom(EAccessModifier.Private)]
	public float onOpenValue;

	// Token: 0x040068E5 RID: 26853
	[PublicizedFrom(EAccessModifier.Private)]
	public int openFrame;
}
