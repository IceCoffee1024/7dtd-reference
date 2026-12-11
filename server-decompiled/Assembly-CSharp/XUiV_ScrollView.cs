using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200118A RID: 4490
public class XUiV_ScrollView : XUiV_Panel
{
	// Token: 0x17001123 RID: 4387
	// (get) Token: 0x06008ED1 RID: 36561 RVA: 0x003604C1 File Offset: 0x0035E6C1
	// (set) Token: 0x06008ED2 RID: 36562 RVA: 0x003604C9 File Offset: 0x0035E6C9
	[XuiXmlAttribute("movement", false)]
	public UIScrollView.Movement Movement
	{
		get
		{
			return this.movement;
		}
		set
		{
			if (value == this.movement)
			{
				return;
			}
			this.movement = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001124 RID: 4388
	// (get) Token: 0x06008ED3 RID: 36563 RVA: 0x003604E2 File Offset: 0x0035E6E2
	// (set) Token: 0x06008ED4 RID: 36564 RVA: 0x003604EA File Offset: 0x0035E6EA
	[XuiXmlAttribute("drageffect", false)]
	public UIScrollView.DragEffect DragEffect
	{
		get
		{
			return this.dragEffect;
		}
		set
		{
			if (value == this.dragEffect)
			{
				return;
			}
			this.dragEffect = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001125 RID: 4389
	// (get) Token: 0x06008ED5 RID: 36565 RVA: 0x00360503 File Offset: 0x0035E703
	// (set) Token: 0x06008ED6 RID: 36566 RVA: 0x0036050B File Offset: 0x0035E70B
	[XuiXmlAttribute("showcondition", false)]
	public UIScrollView.ShowCondition ShowCondition
	{
		get
		{
			return this.showCondition;
		}
		set
		{
			if (value == this.showCondition)
			{
				return;
			}
			this.showCondition = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001126 RID: 4390
	// (get) Token: 0x06008ED7 RID: 36567 RVA: 0x00360524 File Offset: 0x0035E724
	// (set) Token: 0x06008ED8 RID: 36568 RVA: 0x0036052C File Offset: 0x0035E72C
	[XuiXmlAttribute("scrollfactor", false)]
	public float ScrollFactor
	{
		get
		{
			return this.scrollFactor;
		}
		set
		{
			if (Mathf.Approximately(value, this.scrollFactor))
			{
				return;
			}
			this.scrollFactor = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001127 RID: 4391
	// (get) Token: 0x06008ED9 RID: 36569 RVA: 0x0036054A File Offset: 0x0035E74A
	// (set) Token: 0x06008EDA RID: 36570 RVA: 0x00360552 File Offset: 0x0035E752
	[XuiXmlAttribute("scrollwithoutfocus", false)]
	public bool ScrollWithoutFocus
	{
		get
		{
			return this.scrollWithoutFocus;
		}
		set
		{
			if (value == this.scrollWithoutFocus)
			{
				return;
			}
			this.scrollWithoutFocus = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001128 RID: 4392
	// (get) Token: 0x06008EDB RID: 36571 RVA: 0x0036056B File Offset: 0x0035E76B
	// (set) Token: 0x06008EDC RID: 36572 RVA: 0x00360573 File Offset: 0x0035E773
	[XuiXmlAttribute("resetpositiononopen", false)]
	public bool ResetPositionOnOpen { get; set; } = true;

	// Token: 0x17001129 RID: 4393
	// (get) Token: 0x06008EDD RID: 36573 RVA: 0x0036057C File Offset: 0x0035E77C
	// (set) Token: 0x06008EDE RID: 36574 RVA: 0x00360584 File Offset: 0x0035E784
	[XuiXmlAttribute("updatepositiononopen", false)]
	public bool UpdatePositionOnOpen { get; set; } = true;

	// Token: 0x1700112A RID: 4394
	// (get) Token: 0x06008EDF RID: 36575 RVA: 0x0036058D File Offset: 0x0035E78D
	// (set) Token: 0x06008EE0 RID: 36576 RVA: 0x00360595 File Offset: 0x0035E795
	[XuiXmlAttribute("maxboundsdepth", false)]
	public int MaxBoundsDepth
	{
		get
		{
			return this.maxBoundsDepth;
		}
		set
		{
			if (value == this.maxBoundsDepth)
			{
				return;
			}
			this.maxBoundsDepth = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008EE1 RID: 36577 RVA: 0x003605AE File Offset: 0x0035E7AE
	public XUiV_ScrollView(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008EE2 RID: 36578 RVA: 0x003605E6 File Offset: 0x0035E7E6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		base.createComponents(_go);
		_go.AddComponent<UIScrollView>();
	}

	// Token: 0x06008EE3 RID: 36579 RVA: 0x003605F6 File Offset: 0x0035E7F6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.scrollView = this.uiTransform.gameObject.GetComponent<UIScrollView>();
	}

	// Token: 0x06008EE4 RID: 36580 RVA: 0x00360614 File Offset: 0x0035E814
	public override void InitView()
	{
		base.InitView();
		this.controller.Parent.OnScroll += this.OnScrolled;
		this.xui.OnBuilt += this.OnXuiLoadDone;
		base.SetDirty();
	}

	// Token: 0x06008EE5 RID: 36581 RVA: 0x00360660 File Offset: 0x0035E860
	public override void Cleanup()
	{
		base.Cleanup();
		this.xui.OnBuilt -= this.OnXuiLoadDone;
	}

	// Token: 0x06008EE6 RID: 36582 RVA: 0x00360680 File Offset: 0x0035E880
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnXuiLoadDone()
	{
		this.xui.OnBuilt -= this.OnXuiLoadDone;
		this.applyScrollEventToChildren(this.controller);
		this.controller.Parent.TryGetChildView<XUiV_ScrollBar>("", out this.scrollBar);
		XUiV_ScrollBar xuiV_ScrollBar = this.scrollBar;
		if (xuiV_ScrollBar == null)
		{
			return;
		}
		xuiV_ScrollBar.Connect(new XUiEvent_OnScrollEventHandler(this.OnScrolled), new EventDelegate.Callback(this.scrollbarChanged));
	}

	// Token: 0x06008EE7 RID: 36583 RVA: 0x003606F4 File Offset: 0x0035E8F4
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyScrollEventToChildren(XUiController _controller)
	{
		foreach (XUiController xuiController in _controller.Children)
		{
			this.applyScrollEventToChildren(xuiController);
			xuiController.ViewComponent.EventOnScroll = true;
			xuiController.OnScroll += this.OnScrolled;
		}
	}

	// Token: 0x06008EE8 RID: 36584 RVA: 0x00360768 File Offset: 0x0035E968
	[PublicizedFrom(EAccessModifier.Private)]
	public void scrollbarChanged()
	{
		this.updateScrollbarsNextUpdate = true;
	}

	// Token: 0x06008EE9 RID: 36585 RVA: 0x00360774 File Offset: 0x0035E974
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.controllerScroll(Time.unscaledDeltaTime);
		if (Time.frameCount <= this.openFrame + 1)
		{
			this.scrollView.CheckScrollbars();
			this.UpdateScrollbarsRequired();
			if (this.ResetPositionOnOpen)
			{
				this.ResetPosition();
			}
			if (this.UpdatePositionOnOpen)
			{
				this.UpdatePosition();
			}
		}
		if (this.updateScrollbarsNextUpdate)
		{
			this.updateScrollbarsNextUpdate = false;
			this.scrollView.RestrictWithinBounds(true, this.scrollView.canMoveHorizontally, this.scrollView.canMoveVertically);
			if (!this.UpdateScrollbarsRequired())
			{
				this.ResetPosition();
			}
		}
	}

	// Token: 0x06008EEA RID: 36586 RVA: 0x00360810 File Offset: 0x0035EA10
	[PublicizedFrom(EAccessModifier.Private)]
	public void controllerScroll(float _dt)
	{
		if (!XUiUtils.HotkeysAllowedFor(this.controller.Parent.ViewComponent, false))
		{
			return;
		}
		XUiView currentTarget = this.xui.playerUI.CursorController.CurrentTarget;
		if (!this.ScrollWithoutFocus && (currentTarget == null || !currentTarget.Controller.IsSelfOrChildOf(this.controller.Parent)))
		{
			return;
		}
		Vector2 vector = this.xui.playerUI.playerInput.GUIActions.Camera.Vector;
		float num = Mathf.Abs(vector.x);
		float num2 = Mathf.Abs(vector.y);
		if (this.movement == UIScrollView.Movement.Vertical)
		{
			if ((double)num2 < (double)num * 1.8)
			{
				return;
			}
			if ((double)num2 > 0.1)
			{
				this.scrollView.Scroll(vector.y * _dt);
				return;
			}
		}
		else
		{
			if ((double)num < (double)num2 * 1.8)
			{
				return;
			}
			if ((double)num > 0.1)
			{
				this.scrollView.Scroll(vector.x * _dt);
			}
		}
	}

	// Token: 0x06008EEB RID: 36587 RVA: 0x00360914 File Offset: 0x0035EB14
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		base.Clipping = UIDrawCall.Clipping.SoftClip;
		this.scrollView.movement = this.movement;
		this.scrollView.dragEffect = this.dragEffect;
		this.scrollView.showScrollBars = this.showCondition;
		this.scrollView.scrollWheelFactor = this.scrollFactor;
		this.scrollView.constrainOnDrag = true;
		this.scrollView.disableDragIfFits = true;
		this.scrollView.smoothDragStart = true;
		this.scrollView.maxBoundsDepth = this.MaxBoundsDepth;
		XUiV_ScrollBar xuiV_ScrollBar = this.scrollBar;
		UIScrollBar uiscrollBar = ((xuiV_ScrollBar != null) ? xuiV_ScrollBar.ScrollBar : null);
		if (uiscrollBar != null)
		{
			uiscrollBar.fillDirection = ((this.movement == UIScrollView.Movement.Horizontal) ? UIProgressBar.FillDirection.LeftToRight : UIProgressBar.FillDirection.TopToBottom);
			UIScrollView.Movement movement = this.movement;
			if (movement != UIScrollView.Movement.Horizontal)
			{
				if (movement == UIScrollView.Movement.Vertical)
				{
					this.scrollView.horizontalScrollBar = null;
					this.scrollView.verticalScrollBar = uiscrollBar;
				}
			}
			else
			{
				this.scrollView.horizontalScrollBar = uiscrollBar;
				this.scrollView.verticalScrollBar = null;
			}
			this.scrollView.CheckScrollbars();
		}
		base.updateData();
	}

	// Token: 0x1700112B RID: 4395
	// (get) Token: 0x06008EEC RID: 36588 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool updateClippingOffset
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return false;
		}
	}

	// Token: 0x06008EED RID: 36589 RVA: 0x00360A22 File Offset: 0x0035EC22
	public override void OnOpen()
	{
		base.OnOpen();
		this.openFrame = Time.frameCount;
	}

	// Token: 0x06008EEE RID: 36590 RVA: 0x00360A35 File Offset: 0x0035EC35
	public override void OnVisibilityChanged(bool _visibleInScene)
	{
		base.OnVisibilityChanged(_visibleInScene);
		if (_visibleInScene)
		{
			this.openFrame = Time.frameCount;
		}
	}

	// Token: 0x06008EEF RID: 36591 RVA: 0x00360A4C File Offset: 0x0035EC4C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnScrolled(XUiController _sender, float _delta)
	{
		if (InputUtils.ShiftKeyPressed)
		{
			return;
		}
		this.scrollView.Scroll(_delta);
	}

	// Token: 0x06008EF0 RID: 36592 RVA: 0x00360A62 File Offset: 0x0035EC62
	public void ResetPosition()
	{
		this.scrollView.ResetPosition();
		this.UpdateScrollbarsRequired();
	}

	// Token: 0x06008EF1 RID: 36593 RVA: 0x00360A76 File Offset: 0x0035EC76
	public void UpdatePosition()
	{
		this.scrollView.UpdatePosition();
		this.UpdateScrollbarsRequired();
	}

	// Token: 0x06008EF2 RID: 36594 RVA: 0x00360A8C File Offset: 0x0035EC8C
	public bool UpdateScrollbarsRequired()
	{
		return this.scrollBar.BarRequired = ((this.Movement == UIScrollView.Movement.Vertical) ? this.scrollView.shouldMoveVertically : this.scrollView.shouldMoveHorizontally);
	}

	// Token: 0x06008EF3 RID: 36595 RVA: 0x00360AC8 File Offset: 0x0035ECC8
	public void MakeVisible(XUiView _viewComponent)
	{
		if (_viewComponent == null)
		{
			return;
		}
		Vector3[] worldCorners = _viewComponent.WorldCorners;
		this.MakeVisible(worldCorners);
	}

	// Token: 0x06008EF4 RID: 36596 RVA: 0x00360AE8 File Offset: 0x0035ECE8
	public void MakeVisible(IList<Vector3> _worldCorners)
	{
		if (_worldCorners == null || _worldCorners.Count < 4)
		{
			return;
		}
		Transform cachedTransform = this.panel.cachedTransform;
		Vector3[] worldCorners = this.panel.worldCorners;
		Vector3 vector = cachedTransform.InverseTransformPoint(worldCorners[1]);
		Vector3 vector2 = cachedTransform.InverseTransformPoint(worldCorners[3]);
		Vector3 vector3 = cachedTransform.InverseTransformPoint(_worldCorners[1]);
		Vector3 vector4 = cachedTransform.InverseTransformPoint(_worldCorners[3]);
		Vector3 zero = Vector3.zero;
		if (!this.scrollView.canMoveHorizontally)
		{
			zero.x = 0f;
		}
		else if (vector3.x < vector.x)
		{
			zero.x = vector.x - vector3.x + base.ClippingSoftness.x;
		}
		else if (vector4.x > vector2.x)
		{
			zero.x = vector2.x - vector4.x - base.ClippingSoftness.x;
		}
		if (!this.scrollView.canMoveVertically)
		{
			zero.y = 0f;
		}
		else if (vector3.y > vector.y)
		{
			zero.y = vector.y - vector3.y - base.ClippingSoftness.y;
		}
		else if (vector4.y < vector2.y)
		{
			zero.y = vector2.y - vector4.y + base.ClippingSoftness.y;
		}
		zero.z = 0f;
		cachedTransform.localPosition += zero;
		Vector2 clipOffset = this.panel.clipOffset;
		clipOffset.x -= zero.x;
		clipOffset.y -= zero.y;
		this.panel.clipOffset = clipOffset;
		this.scrollView.UpdateScrollbars();
	}

	// Token: 0x06008EF5 RID: 36597 RVA: 0x00360CB8 File Offset: 0x0035EEB8
	public void CenterOn(XUiView _target)
	{
		if (_target == null)
		{
			return;
		}
		Vector3[] worldCorners = this.panel.worldCorners;
		Vector3 vector = (worldCorners[2] + worldCorners[0]) * 0.5f;
		Transform cachedTransform = this.panel.cachedTransform;
		Vector3 vector2 = cachedTransform.InverseTransformPoint(_target.UiTransform.position);
		Vector3 vector3 = cachedTransform.InverseTransformPoint(vector);
		Vector3 vector4 = vector2 - vector3;
		if (!this.scrollView.canMoveHorizontally)
		{
			vector4.x = 0f;
		}
		if (!this.scrollView.canMoveVertically)
		{
			vector4.y = 0f;
		}
		vector4.z = 0f;
		cachedTransform.localPosition -= vector4;
		Vector2 clipOffset = this.panel.clipOffset;
		clipOffset.x += vector4.x;
		clipOffset.y += vector4.y;
		this.panel.clipOffset = clipOffset;
		this.scrollView.UpdateScrollbars();
	}

	// Token: 0x040068E6 RID: 26854
	[PublicizedFrom(EAccessModifier.Private)]
	public UIScrollView scrollView;

	// Token: 0x040068E7 RID: 26855
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_ScrollBar scrollBar;

	// Token: 0x040068E8 RID: 26856
	[PublicizedFrom(EAccessModifier.Private)]
	public UIScrollView.Movement movement = UIScrollView.Movement.Vertical;

	// Token: 0x040068E9 RID: 26857
	[PublicizedFrom(EAccessModifier.Private)]
	public UIScrollView.DragEffect dragEffect;

	// Token: 0x040068EA RID: 26858
	[PublicizedFrom(EAccessModifier.Private)]
	public UIScrollView.ShowCondition showCondition = UIScrollView.ShowCondition.OnlyIfNeeded;

	// Token: 0x040068EB RID: 26859
	[PublicizedFrom(EAccessModifier.Private)]
	public float scrollFactor = 2f;

	// Token: 0x040068EC RID: 26860
	[PublicizedFrom(EAccessModifier.Private)]
	public bool scrollWithoutFocus;

	// Token: 0x040068EF RID: 26863
	[PublicizedFrom(EAccessModifier.Private)]
	public int maxBoundsDepth = -1;

	// Token: 0x040068F0 RID: 26864
	[PublicizedFrom(EAccessModifier.Private)]
	public int openFrame;

	// Token: 0x040068F1 RID: 26865
	[PublicizedFrom(EAccessModifier.Private)]
	public bool updateScrollbarsNextUpdate;
}
