using System;
using UnityEngine;

// Token: 0x02001187 RID: 4487
public class XUiV_Panel : XUiView
{
	// Token: 0x1700110B RID: 4363
	// (get) Token: 0x06008E92 RID: 36498 RVA: 0x0035FC69 File Offset: 0x0035DE69
	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.panel;
		}
	}

	// Token: 0x1700110C RID: 4364
	// (get) Token: 0x06008E93 RID: 36499 RVA: 0x0035FC71 File Offset: 0x0035DE71
	// (set) Token: 0x06008E94 RID: 36500 RVA: 0x0035FC79 File Offset: 0x0035DE79
	[XuiXmlAttribute("clipping", false)]
	public UIDrawCall.Clipping Clipping
	{
		get
		{
			return this.clipping;
		}
		set
		{
			if (value == this.clipping)
			{
				return;
			}
			this.clipping = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700110D RID: 4365
	// (get) Token: 0x06008E95 RID: 36501 RVA: 0x0035FC92 File Offset: 0x0035DE92
	// (set) Token: 0x06008E96 RID: 36502 RVA: 0x0035FC9A File Offset: 0x0035DE9A
	[XuiXmlAttribute("clippingsize", false)]
	public Vector2 ClippingSize
	{
		get
		{
			return this.clippingSize;
		}
		set
		{
			if (value == this.clippingSize)
			{
				return;
			}
			this.clippingSize = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700110E RID: 4366
	// (get) Token: 0x06008E97 RID: 36503 RVA: 0x0035FCB8 File Offset: 0x0035DEB8
	// (set) Token: 0x06008E98 RID: 36504 RVA: 0x0035FCC0 File Offset: 0x0035DEC0
	[XuiXmlAttribute("clippingcenter", false)]
	public Vector2 ClippingCenter
	{
		get
		{
			return this.clippingCenter;
		}
		set
		{
			if (value == this.clippingCenter)
			{
				return;
			}
			this.clippingCenter = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700110F RID: 4367
	// (get) Token: 0x06008E99 RID: 36505 RVA: 0x0035FCDE File Offset: 0x0035DEDE
	// (set) Token: 0x06008E9A RID: 36506 RVA: 0x0035FCE6 File Offset: 0x0035DEE6
	[XuiXmlAttribute("clippingsoftness", false)]
	public Vector2 ClippingSoftness
	{
		get
		{
			return this.clippingSoftness;
		}
		set
		{
			if (value == this.clippingSoftness)
			{
				return;
			}
			this.clippingSoftness = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001110 RID: 4368
	// (get) Token: 0x06008E9B RID: 36507 RVA: 0x0035FD04 File Offset: 0x0035DF04
	// (set) Token: 0x06008E9C RID: 36508 RVA: 0x0035FD0C File Offset: 0x0035DF0C
	[XuiXmlAttribute("clippingoffset", false)]
	public Vector2 ClipOffset
	{
		get
		{
			return this.clippingOffset;
		}
		set
		{
			if (value == this.clippingOffset)
			{
				return;
			}
			this.clippingOffset = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001111 RID: 4369
	// (get) Token: 0x06008E9D RID: 36509 RVA: 0x0035FD2A File Offset: 0x0035DF2A
	// (set) Token: 0x06008E9E RID: 36510 RVA: 0x0035FD37 File Offset: 0x0035DF37
	public bool StaticWidgets
	{
		get
		{
			return this.panel.widgetsAreStatic;
		}
		set
		{
			this.panel.widgetsAreStatic = value;
		}
	}

	// Token: 0x17001112 RID: 4370
	// (get) Token: 0x06008E9F RID: 36511 RVA: 0x0035FD45 File Offset: 0x0035DF45
	public override Vector3[] WorldCorners
	{
		get
		{
			return this.panel.worldCorners;
		}
	}

	// Token: 0x06008EA0 RID: 36512 RVA: 0x0035FD54 File Offset: 0x0035DF54
	public XUiV_Panel(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008EA1 RID: 36513 RVA: 0x0035FDA8 File Offset: 0x0035DFA8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UIPanel>();
	}

	// Token: 0x06008EA2 RID: 36514 RVA: 0x0035FDB1 File Offset: 0x0035DFB1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.panel = this.uiTransform.gameObject.GetComponent<UIPanel>();
	}

	// Token: 0x06008EA3 RID: 36515 RVA: 0x0035FDCF File Offset: 0x0035DFCF
	public override void InitView()
	{
		base.InitView();
		this.panel.depth = this.depth;
		this.updateClipping();
		base.SetDirty();
	}

	// Token: 0x06008EA4 RID: 36516 RVA: 0x0035FDF4 File Offset: 0x0035DFF4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		base.updateData();
		this.updateClipping();
		this.refreshBoxCollider();
	}

	// Token: 0x17001113 RID: 4371
	// (get) Token: 0x06008EA5 RID: 36517 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool updateClippingOffset
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return true;
		}
	}

	// Token: 0x06008EA6 RID: 36518 RVA: 0x0035FE08 File Offset: 0x0035E008
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateClipping()
	{
		if (this.clipping == UIDrawCall.Clipping.None)
		{
			return;
		}
		this.panel.clipping = this.clipping;
		Vector2 zero = this.clippingOffset;
		Vector2 vector = this.clippingCenter;
		Vector2 vector2 = this.clippingSize;
		Vector2 vector3 = this.clippingSoftness;
		if (vector == new Vector2(-10000f, -10000f))
		{
			vector = new Vector2((float)this.size.x / 2f, (float)(-(float)this.size.y) / 2f);
		}
		if (vector2 == new Vector2(-10000f, -10000f))
		{
			vector2 = new Vector2((float)this.size.x, (float)this.size.y);
		}
		if (vector2.x < 0f)
		{
			vector2.x = 0f;
		}
		if (vector2.y < 0f)
		{
			vector2.y = 0f;
		}
		this.panel.clipSoftness = vector3;
		this.panel.baseClipRegion = new Vector4(vector.x, vector.y, vector2.x, vector2.y);
		if (this.updateClippingOffset)
		{
			if (zero == new Vector2(-10000f, -10000f))
			{
				zero = Vector2.zero;
			}
			this.panel.clipOffset = zero;
		}
	}

	// Token: 0x040068D0 RID: 26832
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIPanel panel;

	// Token: 0x040068D1 RID: 26833
	[PublicizedFrom(EAccessModifier.Private)]
	public UIDrawCall.Clipping clipping;

	// Token: 0x040068D2 RID: 26834
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 clippingOffset = new Vector2(-10000f, -10000f);

	// Token: 0x040068D3 RID: 26835
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 clippingSize = new Vector2(-10000f, -10000f);

	// Token: 0x040068D4 RID: 26836
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 clippingCenter = new Vector2(-10000f, -10000f);

	// Token: 0x040068D5 RID: 26837
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 clippingSoftness;
}
