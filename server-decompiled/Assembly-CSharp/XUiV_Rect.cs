using System;
using UnityEngine;

// Token: 0x02001188 RID: 4488
public class XUiV_Rect : XUiView_WidgetBased
{
	// Token: 0x06008EA7 RID: 36519 RVA: 0x0035EE24 File Offset: 0x0035D024
	public XUiV_Rect(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x17001114 RID: 4372
	// (get) Token: 0x06008EA8 RID: 36520 RVA: 0x0035FF5B File Offset: 0x0035E15B
	// (set) Token: 0x06008EA9 RID: 36521 RVA: 0x0035FF63 File Offset: 0x0035E163
	[XuiXmlAttribute("disablefallthrough", false)]
	public bool DisableFallthrough
	{
		get
		{
			return this.disableFallthrough;
		}
		set
		{
			this.disableFallthrough = value;
		}
	}

	// Token: 0x17001115 RID: 4373
	// (get) Token: 0x06008EAA RID: 36522 RVA: 0x0035FF6C File Offset: 0x0035E16C
	public override bool HasAnyEvent
	{
		get
		{
			return this.disableFallthrough || base.HasAnyEvent;
		}
	}

	// Token: 0x06008EAB RID: 36523 RVA: 0x0035FF7E File Offset: 0x0035E17E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UIWidget>();
	}

	// Token: 0x06008EAC RID: 36524 RVA: 0x0035FF87 File Offset: 0x0035E187
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.widget = this.uiTransform.gameObject.GetComponent<UIWidget>();
	}

	// Token: 0x06008EAD RID: 36525 RVA: 0x0035FFA5 File Offset: 0x0035E1A5
	public override void InitView()
	{
		base.InitView();
		UIWidget widget = this.widget;
		widget.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(widget.onChange, new UIWidget.OnDimensionsChanged(base.SetDirty));
		this.updateData();
	}

	// Token: 0x06008EAE RID: 36526 RVA: 0x0035FFDC File Offset: 0x0035E1DC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void refreshBoxCollider()
	{
		base.refreshBoxCollider();
		if (!this.disableFallthrough)
		{
			return;
		}
		Vector3 center = this.collider.center;
		center.z = 100f;
		this.collider.center = center;
	}

	// Token: 0x040068D6 RID: 26838
	[PublicizedFrom(EAccessModifier.Private)]
	public bool disableFallthrough;
}
