using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200117B RID: 4475
public abstract class XUiView_WidgetBased : XUiView
{
	// Token: 0x170010C0 RID: 4288
	// (get) Token: 0x06008DB6 RID: 36278 RVA: 0x0035DC16 File Offset: 0x0035BE16
	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.widget;
		}
	}

	// Token: 0x170010C1 RID: 4289
	// (get) Token: 0x06008DB7 RID: 36279 RVA: 0x0035DC1E File Offset: 0x0035BE1E
	public override Vector3 LocalCenter
	{
		get
		{
			return this.widget.localCenter;
		}
	}

	// Token: 0x170010C2 RID: 4290
	// (get) Token: 0x06008DB8 RID: 36280 RVA: 0x0035DC2B File Offset: 0x0035BE2B
	public override Vector3[] WorldCorners
	{
		get
		{
			return this.widget.worldCorners;
		}
	}

	// Token: 0x170010C3 RID: 4291
	// (get) Token: 0x06008DB9 RID: 36281 RVA: 0x0035DC38 File Offset: 0x0035BE38
	// (set) Token: 0x06008DBA RID: 36282 RVA: 0x0035DC40 File Offset: 0x0035BE40
	[XuiXmlAttribute("keep_aspect_ratio", false)]
	public UIWidget.AspectRatioSource KeepAspectRatio
	{
		get
		{
			return this.keepAspectRatio;
		}
		set
		{
			if (this.keepAspectRatio == value)
			{
				return;
			}
			this.keepAspectRatio = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010C4 RID: 4292
	// (get) Token: 0x06008DBB RID: 36283 RVA: 0x0035DC59 File Offset: 0x0035BE59
	// (set) Token: 0x06008DBC RID: 36284 RVA: 0x0035DC61 File Offset: 0x0035BE61
	[XuiXmlAttribute("aspect_ratio", false)]
	public float AspectRatio
	{
		get
		{
			return this.aspectRatio;
		}
		set
		{
			if (Mathf.Approximately(this.aspectRatio, value))
			{
				return;
			}
			this.aspectRatio = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010C5 RID: 4293
	// (get) Token: 0x06008DBD RID: 36285 RVA: 0x0035DC7F File Offset: 0x0035BE7F
	// (set) Token: 0x06008DBE RID: 36286 RVA: 0x0035DC87 File Offset: 0x0035BE87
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

	// Token: 0x170010C6 RID: 4294
	// (get) Token: 0x06008DBF RID: 36287 RVA: 0x0035DCA0 File Offset: 0x0035BEA0
	// (set) Token: 0x06008DC0 RID: 36288 RVA: 0x0035DCA8 File Offset: 0x0035BEA8
	[XuiXmlAttribute("auto_resize_collider", false)]
	public bool AutoResizeCollider
	{
		get
		{
			return this.autoResizeCollider;
		}
		set
		{
			if (this.autoResizeCollider == value)
			{
				return;
			}
			this.autoResizeCollider = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008DC1 RID: 36289 RVA: 0x0035DCC1 File Offset: 0x0035BEC1
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiView_WidgetBased(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008DC2 RID: 36290 RVA: 0x0035DCCC File Offset: 0x0035BECC
	public override void InitView()
	{
		base.InitView();
		this.widget.pivot = this.pivot;
		this.widget.depth = this.depth;
		this.uiTransform.localScale = Vector3.one;
		this.uiTransform.localPosition = new Vector3((float)base.PaddedPosition.x, (float)base.PaddedPosition.y, 0f);
	}

	// Token: 0x06008DC3 RID: 36291 RVA: 0x0035DD3E File Offset: 0x0035BF3E
	public override void SetDefaults(XUiController _parent)
	{
		this.Pivot = UIWidget.Pivot.TopLeft;
		base.SetDefaults(_parent);
	}

	// Token: 0x06008DC4 RID: 36292 RVA: 0x0035DD50 File Offset: 0x0035BF50
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void refreshBoxCollider()
	{
		if (this.AutoResizeCollider || this.widget.isAnchored)
		{
			this.widget.autoResizeBoxCollider = true;
			return;
		}
		this.collider.center = this.widget.localCenter;
		this.collider.size = new Vector3(this.widget.localSize.x * base.ColliderScale + (float)(2 * base.ColliderPadding.x), this.widget.localSize.y * base.ColliderScale + (float)(2 * base.ColliderPadding.y), 0f);
	}

	// Token: 0x06008DC5 RID: 36293 RVA: 0x0035DDF8 File Offset: 0x0035BFF8
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.anchoredLeftAndRight)
		{
			this.size.x = Mathf.RoundToInt(this.widget.localSize.x);
		}
		if (this.anchoredTopAndBottom)
		{
			this.size.y = Mathf.RoundToInt(this.widget.localSize.y);
		}
	}

	// Token: 0x06008DC6 RID: 36294 RVA: 0x0035DE5C File Offset: 0x0035C05C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.widget.keepAspectRatio = this.keepAspectRatio;
		this.widget.aspectRatio = this.aspectRatio;
		base.updateData();
		this.refreshBoxCollider();
	}

	// Token: 0x170010C7 RID: 4295
	// (get) Token: 0x06008DC7 RID: 36295 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool anchorsKeepSize
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return true;
		}
	}

	// Token: 0x06008DC8 RID: 36296 RVA: 0x0035DE8C File Offset: 0x0035C08C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void anchorsParsed()
	{
		base.anchorsParsed();
		if (this.anchorsKeepSize)
		{
			if (!this.anchoredLeftAndRight && this.widget.width != this.size.x)
			{
				this.widget.width = this.size.x;
			}
			if (!this.anchoredTopAndBottom && this.widget.height != this.size.y)
			{
				this.widget.height = this.size.y;
			}
		}
		ThreadManager.StartCoroutine(this.<anchorsParsed>g__MarkAsChangedLater|31_0());
	}

	// Token: 0x06008DC9 RID: 36297 RVA: 0x0035DF1F File Offset: 0x0035C11F
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator <anchorsParsed>g__MarkAsChangedLater|31_0()
	{
		yield return new WaitForEndOfFrame();
		this.widget.MarkAsChanged();
		yield break;
	}

	// Token: 0x04006874 RID: 26740
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIWidget widget;

	// Token: 0x04006875 RID: 26741
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIWidget.AspectRatioSource keepAspectRatio;

	// Token: 0x04006876 RID: 26742
	[PublicizedFrom(EAccessModifier.Protected)]
	public float aspectRatio;

	// Token: 0x04006877 RID: 26743
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool autoResizeCollider;

	// Token: 0x04006878 RID: 26744
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIWidget.Pivot pivot;
}
