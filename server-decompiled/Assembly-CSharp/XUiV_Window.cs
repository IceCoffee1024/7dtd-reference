using System;
using UnityEngine;

// Token: 0x02001197 RID: 4503
public class XUiV_Window : XUiView
{
	// Token: 0x1700115C RID: 4444
	// (get) Token: 0x06008FA7 RID: 36775 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return null;
		}
	}

	// Token: 0x1700115D RID: 4445
	// (get) Token: 0x06008FA8 RID: 36776 RVA: 0x003625EB File Offset: 0x003607EB
	// (set) Token: 0x06008FA9 RID: 36777 RVA: 0x003625F3 File Offset: 0x003607F3
	[XuiXmlAttribute("anchor", false)]
	public string Anchor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.anchor;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.anchor = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700115E RID: 4446
	// (get) Token: 0x06008FAA RID: 36778 RVA: 0x00362602 File Offset: 0x00360802
	// (set) Token: 0x06008FAB RID: 36779 RVA: 0x0036260A File Offset: 0x0036080A
	[XuiXmlAttribute("cursor_area", false)]
	public bool IsCursorArea
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700115F RID: 4447
	// (get) Token: 0x06008FAC RID: 36780 RVA: 0x00362613 File Offset: 0x00360813
	// (set) Token: 0x06008FAD RID: 36781 RVA: 0x0036261B File Offset: 0x0036081B
	[XuiXmlAttribute("lock_navigation", false)]
	public bool LockNavigation
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17001160 RID: 4448
	// (get) Token: 0x06008FAE RID: 36782 RVA: 0x00362624 File Offset: 0x00360824
	// (set) Token: 0x06008FAF RID: 36783 RVA: 0x0036262C File Offset: 0x0036082C
	public bool IsOpen
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17001161 RID: 4449
	// (get) Token: 0x06008FB0 RID: 36784 RVA: 0x00362635 File Offset: 0x00360835
	public bool IsInStackPanel
	{
		get
		{
			return this.stackPanel != null;
		}
	}

	// Token: 0x17001162 RID: 4450
	// (get) Token: 0x06008FB1 RID: 36785 RVA: 0x00362640 File Offset: 0x00360840
	public override Vector3[] WorldCorners
	{
		get
		{
			return this.panel.worldCorners;
		}
	}

	// Token: 0x06008FB2 RID: 36786 RVA: 0x0036264D File Offset: 0x0036084D
	public XUiV_Window(XUi _xui, string _id)
		: base(_xui, _id)
	{
		this.xui.AddWindow(this);
	}

	// Token: 0x06008FB3 RID: 36787 RVA: 0x0035FDA8 File Offset: 0x0035DFA8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UIPanel>();
	}

	// Token: 0x06008FB4 RID: 36788 RVA: 0x00362680 File Offset: 0x00360880
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.panel = this.uiTransform.gameObject.GetComponent<UIPanel>();
	}

	// Token: 0x06008FB5 RID: 36789 RVA: 0x003626A0 File Offset: 0x003608A0
	public override void InitView()
	{
		base.InitView();
		this.setRootNode();
		base.Controller.OnVisiblity += this.updateVisibility;
		this.panel.depth = base.Depth + 1;
		this.panel.alpha = 0f;
	}

	// Token: 0x06008FB6 RID: 36790 RVA: 0x003626F3 File Offset: 0x003608F3
	public override void Cleanup()
	{
		base.Cleanup();
		if (this.uiTransform != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.uiTransform.gameObject);
		}
		this.xui.RemoveWindow(this);
	}

	// Token: 0x06008FB7 RID: 36791 RVA: 0x00362728 File Offset: 0x00360928
	[PublicizedFrom(EAccessModifier.Protected)]
	public void setRootNode()
	{
		Transform transform;
		if (this.stackPanel != null)
		{
			transform = this.stackPanel.Transform;
		}
		else if (!string.IsNullOrEmpty(this.Anchor))
		{
			transform = this.xui.GetAnchor(this.Anchor);
			if (transform == null)
			{
				Log.Error(string.Concat(new string[] { "Specified window anchor \"", this.Anchor, "\" not found for window \"", base.ID, "\"" }));
				throw new Exception();
			}
		}
		else
		{
			transform = this.xui.transform;
		}
		this.uiTransform.parent = transform;
		this.uiTransform.gameObject.layer = 12;
		this.uiTransform.localScale = Vector3.one;
		this.uiTransform.localPosition = new Vector3((float)base.PaddedPosition.x, (float)base.PaddedPosition.y, 0f);
		this.uiTransform.localEulerAngles = new Vector3(0f, 0f, this.rotation);
	}

	// Token: 0x17001163 RID: 4451
	// (get) Token: 0x06008FB8 RID: 36792 RVA: 0x0036283A File Offset: 0x00360A3A
	public float PanelAlpha
	{
		get
		{
			return this.panel.alpha;
		}
	}

	// Token: 0x17001164 RID: 4452
	// (get) Token: 0x06008FB9 RID: 36793 RVA: 0x00362847 File Offset: 0x00360A47
	// (set) Token: 0x06008FBA RID: 36794 RVA: 0x0036284F File Offset: 0x00360A4F
	[XuiXmlAttribute("fade_window", false)]
	public bool Fade
	{
		get
		{
			return this.fade;
		}
		set
		{
			this.fade = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001165 RID: 4453
	// (get) Token: 0x06008FBB RID: 36795 RVA: 0x0036285E File Offset: 0x00360A5E
	// (set) Token: 0x06008FBC RID: 36796 RVA: 0x00362866 File Offset: 0x00360A66
	[XuiXmlAttribute("fade_time", false)]
	public float FadeInTime
	{
		get
		{
			return this.fadeInTime;
		}
		set
		{
			this.fadeInTime = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001166 RID: 4454
	// (get) Token: 0x06008FBD RID: 36797 RVA: 0x00362875 File Offset: 0x00360A75
	// (set) Token: 0x06008FBE RID: 36798 RVA: 0x0036287D File Offset: 0x00360A7D
	[XuiXmlAttribute("fade_delay", false)]
	public float DelayToFadeTime
	{
		get
		{
			return this.delayToFadeTime;
		}
		set
		{
			this.delayToFadeTime = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008FBF RID: 36799 RVA: 0x0036288C File Offset: 0x00360A8C
	public override void Update(float _dt)
	{
		if ((double)Time.timeScale < 0.01 || !this.fade)
		{
			this.delayTimer = this.delayToFadeTime + 1f;
			this.fadeTimer = this.fadeInTime;
		}
		if (this.delayTimer < this.delayToFadeTime)
		{
			this.delayTimer += _dt;
		}
		if (this.delayTimer < this.delayToFadeTime)
		{
			base.Update(_dt);
			return;
		}
		this.panel.alpha = Mathf.Lerp(this.panel.alpha, this.targetAlpha, this.fadeTimer / this.fadeInTime);
		this.fadeTimer += _dt;
		if (this.IsCursorArea && this.oldTransformPosition != this.uiTransform.position && base.IsVisible)
		{
			this.xui.UpdateWindowSoftCursorBounds(this);
			this.oldTransformPosition = this.uiTransform.position;
		}
		base.Update(_dt);
	}

	// Token: 0x06008FC0 RID: 36800 RVA: 0x0036298A File Offset: 0x00360B8A
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.setRootNode();
		base.updateData();
		this.panel.SetDirty();
	}

	// Token: 0x06008FC1 RID: 36801 RVA: 0x003629A4 File Offset: 0x00360BA4
	public override void OnOpen()
	{
		base.OnOpen();
		base.IsVisible = true;
		if (this.frameClosed == Time.frameCount)
		{
			this.panel.alpha = 1f;
			this.targetAlpha = 1f;
			this.fadeTimer = this.fadeInTime + 1f;
			this.delayTimer = this.delayToFadeTime + 1f;
		}
		else
		{
			this.panel.alpha = 0f;
			this.targetAlpha = 1f;
			this.fadeTimer = 0f;
			this.delayTimer = 0f;
		}
		if (this.IsCursorArea)
		{
			this.oldTransformPosition = Vector3.zero;
		}
		this.applyNavigationChanges();
		this.IsOpen = true;
	}

	// Token: 0x06008FC2 RID: 36802 RVA: 0x00362A60 File Offset: 0x00360C60
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyNavigationChanges()
	{
		CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
		this.previousNavigationTarget = cursorController.navigationTargetLater ?? cursorController.CurrentTarget;
		if (this.LockNavigation)
		{
			this.previousNavigationLockView = cursorController.lockNavigationToView;
			cursorController.SetNavigationLockView(this, null);
		}
	}

	// Token: 0x06008FC3 RID: 36803 RVA: 0x00362AB0 File Offset: 0x00360CB0
	public override void OnClose()
	{
		base.OnClose();
		base.IsVisible = false;
		this.panel.alpha = 0f;
		this.targetAlpha = 0f;
		this.fadeTimer = this.fadeInTime + 1f;
		this.delayTimer = this.delayToFadeTime + 1f;
		this.frameClosed = Time.frameCount;
		this.IsOpen = false;
		if (this.LockNavigation)
		{
			this.xui.playerUI.CursorController.SetNavigationLockView(this.previousNavigationLockView, this.previousNavigationTarget);
		}
		this.previousNavigationTarget = null;
		this.previousNavigationLockView = null;
	}

	// Token: 0x06008FC4 RID: 36804 RVA: 0x00362B54 File Offset: 0x00360D54
	public void ForceVisible(float _alpha = -1f)
	{
		this.delayTimer = this.delayToFadeTime + 1f;
		this.fadeTimer = this.fadeInTime + 1f;
		if (_alpha >= 0f)
		{
			this.targetAlpha = _alpha;
		}
		this.panel.alpha = this.targetAlpha;
	}

	// Token: 0x06008FC5 RID: 36805 RVA: 0x00362BA5 File Offset: 0x00360DA5
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateVisibility(XUiController _sender, bool _visibleSelf, bool _visibleInScene)
	{
		if (!this.IsCursorArea)
		{
			return;
		}
		if (_visibleInScene)
		{
			this.xui.UpdateWindowSoftCursorBounds(this);
			return;
		}
		this.xui.RemoveWindowFromSoftCursorBounds(this);
	}

	// Token: 0x06008FC6 RID: 36806 RVA: 0x00362BCC File Offset: 0x00360DCC
	[XuiXmlAttribute("panel", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributePanel(string _value)
	{
		if (string.IsNullOrEmpty(_value))
		{
			return;
		}
		if (!this.xui.StackPanels.dict.TryGetValue(_value, out this.stackPanel))
		{
			Log.Error(string.Concat(new string[]
			{
				"[XUi] Could not find StackPanel '",
				_value,
				"' for view '",
				this.id,
				"' in window group '",
				this.controller.WindowGroup.Id,
				"'"
			}));
		}
	}

	// Token: 0x04006934 RID: 26932
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchor;

	// Token: 0x04006935 RID: 26933
	[PublicizedFrom(EAccessModifier.Private)]
	public UIPanel panel;

	// Token: 0x04006937 RID: 26935
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView previousNavigationTarget;

	// Token: 0x04006938 RID: 26936
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView previousNavigationLockView;

	// Token: 0x0400693A RID: 26938
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 oldTransformPosition;

	// Token: 0x0400693C RID: 26940
	[PublicizedFrom(EAccessModifier.Private)]
	public XUi.StackPanel stackPanel;

	// Token: 0x0400693D RID: 26941
	[PublicizedFrom(EAccessModifier.Private)]
	public float targetAlpha;

	// Token: 0x0400693E RID: 26942
	[PublicizedFrom(EAccessModifier.Private)]
	public bool fade = true;

	// Token: 0x0400693F RID: 26943
	[PublicizedFrom(EAccessModifier.Private)]
	public int frameClosed;

	// Token: 0x04006940 RID: 26944
	[PublicizedFrom(EAccessModifier.Private)]
	public float fadeInTime = 0.05f;

	// Token: 0x04006941 RID: 26945
	[PublicizedFrom(EAccessModifier.Private)]
	public float fadeTimer;

	// Token: 0x04006942 RID: 26946
	[PublicizedFrom(EAccessModifier.Private)]
	public float delayToFadeTime = 0.1f;

	// Token: 0x04006943 RID: 26947
	[PublicizedFrom(EAccessModifier.Private)]
	public float delayTimer;
}
