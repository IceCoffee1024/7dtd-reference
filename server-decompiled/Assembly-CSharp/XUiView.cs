using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Audio;
using InControl;
using Unity.Profiling;
using UnityEngine;

// Token: 0x02001179 RID: 4473
public abstract class XUiView : IXUiElement
{
	// Token: 0x1700107A RID: 4218
	// (get) Token: 0x06008D07 RID: 36103 RVA: 0x0035BB67 File Offset: 0x00359D67
	// (set) Token: 0x06008D08 RID: 36104 RVA: 0x0035BB6F File Offset: 0x00359D6F
	public XUiController Controller
	{
		get
		{
			return this.controller;
		}
		set
		{
			this.controller = value;
			if (this.controller.ViewComponent != this)
			{
				this.controller.ViewComponent = this;
			}
		}
	}

	// Token: 0x1700107B RID: 4219
	// (get) Token: 0x06008D09 RID: 36105
	public abstract UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
	}

	// Token: 0x1700107C RID: 4220
	// (get) Token: 0x06008D0A RID: 36106 RVA: 0x0035BB92 File Offset: 0x00359D92
	public Transform UiTransform
	{
		get
		{
			return this.uiTransform;
		}
	}

	// Token: 0x1700107D RID: 4221
	// (get) Token: 0x06008D0B RID: 36107 RVA: 0x0035BB9A File Offset: 0x00359D9A
	public bool ColliderEnabled
	{
		get
		{
			return !this.destroyed && this.collider.enabled;
		}
	}

	// Token: 0x1700107E RID: 4222
	// (get) Token: 0x06008D0C RID: 36108 RVA: 0x0035BBB4 File Offset: 0x00359DB4
	public Vector3 ColliderCenter
	{
		get
		{
			if (!this.destroyed)
			{
				return this.collider.bounds.center;
			}
			return default(Vector3);
		}
	}

	// Token: 0x1700107F RID: 4223
	// (get) Token: 0x06008D0D RID: 36109 RVA: 0x0035BBE8 File Offset: 0x00359DE8
	public float ColliderHeightExtent
	{
		get
		{
			if (!this.destroyed)
			{
				return this.collider.bounds.size.y / 2f;
			}
			return 0f;
		}
	}

	// Token: 0x17001080 RID: 4224
	// (get) Token: 0x06008D0E RID: 36110 RVA: 0x0035BC24 File Offset: 0x00359E24
	public float ColliderWidthExtent
	{
		get
		{
			if (!this.destroyed)
			{
				return this.collider.bounds.size.x / 2f;
			}
			return 0f;
		}
	}

	// Token: 0x17001081 RID: 4225
	// (get) Token: 0x06008D0F RID: 36111 RVA: 0x0035BC60 File Offset: 0x00359E60
	public Bounds ColliderBounds
	{
		get
		{
			if (!this.destroyed)
			{
				return this.collider.bounds;
			}
			return default(Bounds);
		}
	}

	// Token: 0x17001082 RID: 4226
	// (get) Token: 0x06008D10 RID: 36112 RVA: 0x0035BC8C File Offset: 0x00359E8C
	public virtual Vector3 LocalCenter
	{
		get
		{
			return (this.position + this.size / 2).AsVector2();
		}
	}

	// Token: 0x17001083 RID: 4227
	// (get) Token: 0x06008D11 RID: 36113
	public abstract Vector3[] WorldCorners { get; }

	// Token: 0x17001084 RID: 4228
	// (get) Token: 0x06008D12 RID: 36114 RVA: 0x0035BCBD File Offset: 0x00359EBD
	// (set) Token: 0x06008D13 RID: 36115 RVA: 0x0035BCC5 File Offset: 0x00359EC5
	[XuiXmlAttribute("repeat_content", false)]
	public bool RepeatContent { get; set; }

	// Token: 0x17001085 RID: 4229
	// (get) Token: 0x06008D14 RID: 36116 RVA: 0x0035BCCE File Offset: 0x00359ECE
	// (set) Token: 0x06008D15 RID: 36117 RVA: 0x0035BCD6 File Offset: 0x00359ED6
	[XuiXmlAttribute("repeat_count", false)]
	public virtual int RepeatCount { get; set; }

	// Token: 0x17001086 RID: 4230
	// (get) Token: 0x06008D16 RID: 36118 RVA: 0x0035BCDF File Offset: 0x00359EDF
	public bool UiTransformIsHovered
	{
		get
		{
			return UICamera.hoveredObject == this.uiTransform.gameObject;
		}
	}

	// Token: 0x17001087 RID: 4231
	// (get) Token: 0x06008D17 RID: 36119 RVA: 0x0035BCF6 File Offset: 0x00359EF6
	public bool IsActiveInHierarchy
	{
		get
		{
			if (!(this.uiTransform != null))
			{
				return this.isVisible;
			}
			return this.uiTransform.gameObject.activeInHierarchy;
		}
	}

	// Token: 0x17001088 RID: 4232
	// (get) Token: 0x06008D18 RID: 36120 RVA: 0x0035BD1D File Offset: 0x00359F1D
	public string ID
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x06008D19 RID: 36121 RVA: 0x0035BD25 File Offset: 0x00359F25
	[XuiXmlAttribute("name", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeName(string _value)
	{
		this.id = _value;
	}

	// Token: 0x17001089 RID: 4233
	// (get) Token: 0x06008D1A RID: 36122 RVA: 0x0035BD2E File Offset: 0x00359F2E
	// (set) Token: 0x06008D1B RID: 36123 RVA: 0x0035BD38 File Offset: 0x00359F38
	[XuiXmlAttribute("visible", false)]
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (this.isVisible == value)
			{
				return;
			}
			this.isVisible = value;
			if (this.uiTransform != null && this.isVisible != this.uiTransform.gameObject.activeSelf)
			{
				this.uiTransform.gameObject.SetActive(this.isVisible);
			}
			this.Controller.OnVisibilityChanged(this.IsActiveInHierarchy);
			if (this.xui.playerUI.CursorController.navigationTarget == this)
			{
				this.xui.playerUI.RefreshNavigationTarget();
			}
			this.SetDirty();
		}
	}

	// Token: 0x1700108A RID: 4234
	// (get) Token: 0x06008D1C RID: 36124 RVA: 0x0035BDD1 File Offset: 0x00359FD1
	// (set) Token: 0x06008D1D RID: 36125 RVA: 0x0035BDDC File Offset: 0x00359FDC
	[XuiXmlAttribute("enabled", false)]
	public virtual bool Enabled
	{
		get
		{
			return this.enabled;
		}
		set
		{
			if (value == this.enabled)
			{
				return;
			}
			this.enabled = value;
			if (!this.enabled && this.xui.playerUI.CursorController.navigationTarget == this)
			{
				this.xui.playerUI.RefreshNavigationTarget();
			}
			if (!value && this.isOver)
			{
				this.OnHover(true);
			}
			this.Controller.OnEnabledChanged(this.enabled);
			this.SetDirty();
		}
	}

	// Token: 0x1700108B RID: 4235
	// (get) Token: 0x06008D1E RID: 36126 RVA: 0x0035BE53 File Offset: 0x0035A053
	// (set) Token: 0x06008D1F RID: 36127 RVA: 0x0035BE5B File Offset: 0x0035A05B
	[XuiXmlAttribute("collider_scale", false)]
	public float ColliderScale
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	} = 1f;

	// Token: 0x1700108C RID: 4236
	// (get) Token: 0x06008D20 RID: 36128 RVA: 0x0035BE64 File Offset: 0x0035A064
	// (set) Token: 0x06008D21 RID: 36129 RVA: 0x0035BE6C File Offset: 0x0035A06C
	[XuiXmlAttribute("collider_padding", false)]
	public Vector2i ColliderPadding
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	} = Vector2i.zero;

	// Token: 0x1700108D RID: 4237
	// (get) Token: 0x06008D22 RID: 36130 RVA: 0x0035BE75 File Offset: 0x0035A075
	// (set) Token: 0x06008D23 RID: 36131 RVA: 0x0035BE7D File Offset: 0x0035A07D
	[XuiXmlAttribute("size", false)]
	public Vector2i Size
	{
		get
		{
			return this.size;
		}
		set
		{
			if (this.size == value)
			{
				return;
			}
			this.size = value;
			this.SetDirty();
		}
	}

	// Token: 0x1700108E RID: 4238
	// (get) Token: 0x06008D24 RID: 36132 RVA: 0x0035BE9B File Offset: 0x0035A09B
	// (set) Token: 0x06008D25 RID: 36133 RVA: 0x0035BEA8 File Offset: 0x0035A0A8
	[XuiXmlAttribute("width", false)]
	public int Width
	{
		get
		{
			return this.Size.x;
		}
		set
		{
			if (this.Width == value)
			{
				return;
			}
			Vector2i vector2i = this.Size;
			vector2i.x = value;
			this.Size = vector2i;
		}
	}

	// Token: 0x1700108F RID: 4239
	// (get) Token: 0x06008D26 RID: 36134 RVA: 0x0035BED5 File Offset: 0x0035A0D5
	// (set) Token: 0x06008D27 RID: 36135 RVA: 0x0035BEE4 File Offset: 0x0035A0E4
	[XuiXmlAttribute("height", false)]
	public int Height
	{
		get
		{
			return this.Size.y;
		}
		set
		{
			if (this.Height == value)
			{
				return;
			}
			Vector2i vector2i = this.Size;
			vector2i.y = value;
			this.Size = vector2i;
		}
	}

	// Token: 0x17001090 RID: 4240
	// (get) Token: 0x06008D28 RID: 36136 RVA: 0x0035BF11 File Offset: 0x0035A111
	// (set) Token: 0x06008D29 RID: 36137 RVA: 0x0035BF19 File Offset: 0x0035A119
	[XuiXmlAttribute("pos", false)]
	public Vector2i Position
	{
		get
		{
			return this.position;
		}
		set
		{
			if (this.position == value)
			{
				return;
			}
			this.position = value;
			this.SetDirty();
			this.positionDirty = true;
		}
	}

	// Token: 0x17001091 RID: 4241
	// (get) Token: 0x06008D2A RID: 36138 RVA: 0x0035BF3E File Offset: 0x0035A13E
	// (set) Token: 0x06008D2B RID: 36139 RVA: 0x0035BF46 File Offset: 0x0035A146
	[XuiXmlAttribute("ignoreparentpadding", false)]
	public bool IgnoreParentPadding
	{
		get
		{
			return this.ignoreParentPadding;
		}
		set
		{
			if (this.ignoreParentPadding == value)
			{
				return;
			}
			this.ignoreParentPadding = value;
			this.SetDirty();
		}
	}

	// Token: 0x17001092 RID: 4242
	// (get) Token: 0x06008D2C RID: 36140 RVA: 0x0035BF60 File Offset: 0x0035A160
	public Vector2i PaddedPosition
	{
		get
		{
			Vector2i vector2i = this.position;
			Vector2i vector2i3;
			if (!this.ignoreParentPadding)
			{
				XUiController parent = this.Controller.Parent;
				Vector2i? vector2i2;
				if (parent == null)
				{
					vector2i2 = null;
				}
				else
				{
					XUiView viewComponent = parent.ViewComponent;
					vector2i2 = ((viewComponent != null) ? new Vector2i?(viewComponent.InnerPosition) : null);
				}
				vector2i3 = vector2i2 ?? Vector2i.zero;
			}
			else
			{
				vector2i3 = Vector2i.zero;
			}
			return vector2i + vector2i3;
		}
	}

	// Token: 0x17001093 RID: 4243
	// (get) Token: 0x06008D2D RID: 36141 RVA: 0x0035BFD7 File Offset: 0x0035A1D7
	public virtual Vector2i InnerSize
	{
		get
		{
			return new Vector2i(this.size.x - this.padding.SumLeftRight, this.size.y - this.padding.SumTopBottom);
		}
	}

	// Token: 0x17001094 RID: 4244
	// (get) Token: 0x06008D2E RID: 36142 RVA: 0x0035C00C File Offset: 0x0035A20C
	public Vector2i InnerPosition
	{
		get
		{
			return new Vector2i(this.padding.Left, -this.padding.Top);
		}
	}

	// Token: 0x17001095 RID: 4245
	// (get) Token: 0x06008D2F RID: 36143 RVA: 0x0035C02A File Offset: 0x0035A22A
	// (set) Token: 0x06008D30 RID: 36144 RVA: 0x0035C032 File Offset: 0x0035A232
	[XuiXmlAttribute("rotation", false)]
	public float Rotation
	{
		get
		{
			return this.rotation;
		}
		set
		{
			if (Mathf.Approximately(this.rotation, value))
			{
				return;
			}
			this.rotation = value;
			this.SetDirty();
			this.rotationDirty = true;
		}
	}

	// Token: 0x17001096 RID: 4246
	// (get) Token: 0x06008D31 RID: 36145 RVA: 0x0035C057 File Offset: 0x0035A257
	// (set) Token: 0x06008D32 RID: 36146 RVA: 0x0035C05F File Offset: 0x0035A25F
	public int Depth
	{
		get
		{
			return this.depth;
		}
		set
		{
			if (this.depth == value)
			{
				return;
			}
			this.depth = value;
			this.SetDirty();
		}
	}

	// Token: 0x06008D33 RID: 36147 RVA: 0x0035C078 File Offset: 0x0035A278
	[XuiXmlAttribute("depth", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeDepth(int _value)
	{
		XUiView viewComponent = this.controller.Parent.ViewComponent;
		this.Depth = _value + ((viewComponent != null) ? viewComponent.Depth : 0);
	}

	// Token: 0x06008D34 RID: 36148 RVA: 0x0035C09E File Offset: 0x0035A29E
	[XuiXmlAttribute("padding_left", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributePaddingLeft(int _value)
	{
		this.padding = this.padding.SetLeft(_value);
	}

	// Token: 0x06008D35 RID: 36149 RVA: 0x0035C0B2 File Offset: 0x0035A2B2
	[XuiXmlAttribute("padding_right", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributePaddingRight(int _value)
	{
		this.padding = this.padding.SetRight(_value);
	}

	// Token: 0x06008D36 RID: 36150 RVA: 0x0035C0C6 File Offset: 0x0035A2C6
	[XuiXmlAttribute("padding_top", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributePaddingTop(int _value)
	{
		this.padding = this.padding.SetTop(_value);
	}

	// Token: 0x06008D37 RID: 36151 RVA: 0x0035C0DA File Offset: 0x0035A2DA
	[XuiXmlAttribute("padding_bottom", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributePaddingBottom(int _value)
	{
		this.padding = this.padding.SetBottom(_value);
	}

	// Token: 0x06008D38 RID: 36152 RVA: 0x0035C0EE File Offset: 0x0035A2EE
	[XuiXmlAttribute("padding", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributePadding(string _value)
	{
		XUiSideSizes.TryParse(_value, out this.padding, "padding");
	}

	// Token: 0x06008D39 RID: 36153 RVA: 0x0035C102 File Offset: 0x0035A302
	[XuiXmlAttribute("sound", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeSound(string _value)
	{
		this.xui.LoadData<AudioClip>(_value, delegate(AudioClip _o)
		{
			this.xuiSound = _o;
		});
	}

	// Token: 0x06008D3A RID: 36154 RVA: 0x0035C11C File Offset: 0x0035A31C
	[XuiXmlAttribute("sound_play_on_hover", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeSoundOnHover(string _value)
	{
		this.xui.LoadData<AudioClip>(_value, delegate(AudioClip _o)
		{
			this.xuiHoverSound = _o;
		});
	}

	// Token: 0x17001097 RID: 4247
	// (get) Token: 0x06008D3B RID: 36155 RVA: 0x0035C136 File Offset: 0x0035A336
	// (set) Token: 0x06008D3C RID: 36156 RVA: 0x0035C13E File Offset: 0x0035A33E
	[XuiXmlAttribute("sound_play_on_press", false)]
	public bool SoundPlayOnClick { get; set; }

	// Token: 0x17001098 RID: 4248
	// (get) Token: 0x06008D3D RID: 36157 RVA: 0x0035C147 File Offset: 0x0035A347
	// (set) Token: 0x06008D3E RID: 36158 RVA: 0x0035C14F File Offset: 0x0035A34F
	public bool SoundPlayOnHover { get; set; }

	// Token: 0x17001099 RID: 4249
	// (get) Token: 0x06008D3F RID: 36159 RVA: 0x0035C158 File Offset: 0x0035A358
	// (set) Token: 0x06008D40 RID: 36160 RVA: 0x0035C160 File Offset: 0x0035A360
	[XuiXmlAttribute("sound_play_on_open", false)]
	public bool SoundPlayOnOpen { get; set; }

	// Token: 0x1700109A RID: 4250
	// (get) Token: 0x06008D41 RID: 36161 RVA: 0x0035C169 File Offset: 0x0035A369
	// (set) Token: 0x06008D42 RID: 36162 RVA: 0x0035C171 File Offset: 0x0035A371
	[XuiXmlAttribute("sound_volume", false)]
	public float SoundVolume { get; set; }

	// Token: 0x1700109B RID: 4251
	// (get) Token: 0x06008D43 RID: 36163 RVA: 0x0035C17A File Offset: 0x0035A37A
	public bool HasHoverSound
	{
		get
		{
			return this.xuiHoverSound != null;
		}
	}

	// Token: 0x1700109C RID: 4252
	// (get) Token: 0x06008D44 RID: 36164 RVA: 0x0035C188 File Offset: 0x0035A388
	// (set) Token: 0x06008D45 RID: 36165 RVA: 0x0035C190 File Offset: 0x0035A390
	[XuiXmlAttribute("hold_delay", false)]
	public float HoldDelay
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = 0.5f;

	// Token: 0x1700109D RID: 4253
	// (get) Token: 0x06008D46 RID: 36166 RVA: 0x0035C199 File Offset: 0x0035A399
	// (set) Token: 0x06008D47 RID: 36167 RVA: 0x0035C1A1 File Offset: 0x0035A3A1
	[XuiXmlAttribute("hold_timed_initial_interval", false)]
	public float HoldEventIntervalInitial
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = 0.5f;

	// Token: 0x1700109E RID: 4254
	// (get) Token: 0x06008D48 RID: 36168 RVA: 0x0035C1AA File Offset: 0x0035A3AA
	// (set) Token: 0x06008D49 RID: 36169 RVA: 0x0035C1B2 File Offset: 0x0035A3B2
	[XuiXmlAttribute("hold_timed_final_interval", false)]
	public float HoldEventIntervalFinal
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = 0.06f;

	// Token: 0x1700109F RID: 4255
	// (get) Token: 0x06008D4A RID: 36170 RVA: 0x0035C1BB File Offset: 0x0035A3BB
	// (set) Token: 0x06008D4B RID: 36171 RVA: 0x0035C1C3 File Offset: 0x0035A3C3
	[XuiXmlAttribute("hold_timed_step_acceleration", false)]
	public float HoldEventIntervalAcceleration
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = 0.015f;

	// Token: 0x170010A0 RID: 4256
	// (get) Token: 0x06008D4C RID: 36172 RVA: 0x0035C1CC File Offset: 0x0035A3CC
	// (set) Token: 0x06008D4D RID: 36173 RVA: 0x0035C1D4 File Offset: 0x0035A3D4
	[XuiXmlAttribute("on_hover", false)]
	public bool EventOnHover
	{
		get
		{
			return this.eventOnHover;
		}
		set
		{
			if (this.eventOnHover == value)
			{
				return;
			}
			this.eventOnHover = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A1 RID: 4257
	// (get) Token: 0x06008D4E RID: 36174 RVA: 0x0035C1ED File Offset: 0x0035A3ED
	// (set) Token: 0x06008D4F RID: 36175 RVA: 0x0035C1F5 File Offset: 0x0035A3F5
	[XuiXmlAttribute("on_press", false)]
	public bool EventOnPress
	{
		get
		{
			return this.eventOnPress;
		}
		set
		{
			if (this.eventOnPress == value)
			{
				return;
			}
			this.eventOnPress = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A2 RID: 4258
	// (get) Token: 0x06008D50 RID: 36176 RVA: 0x0035C20E File Offset: 0x0035A40E
	// (set) Token: 0x06008D51 RID: 36177 RVA: 0x0035C216 File Offset: 0x0035A416
	[XuiXmlAttribute("on_doubleclick", false)]
	public bool EventOnDoubleClick
	{
		get
		{
			return this.eventOnDoubleClick;
		}
		set
		{
			if (this.eventOnDoubleClick == value)
			{
				return;
			}
			this.eventOnDoubleClick = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A3 RID: 4259
	// (get) Token: 0x06008D52 RID: 36178 RVA: 0x0035C22F File Offset: 0x0035A42F
	// (set) Token: 0x06008D53 RID: 36179 RVA: 0x0035C237 File Offset: 0x0035A437
	[XuiXmlAttribute("on_held", false)]
	public bool EventOnHeld
	{
		get
		{
			return this.eventOnHeld;
		}
		set
		{
			if (this.eventOnHeld == value)
			{
				return;
			}
			this.eventOnHeld = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A4 RID: 4260
	// (get) Token: 0x06008D54 RID: 36180 RVA: 0x0035C250 File Offset: 0x0035A450
	// (set) Token: 0x06008D55 RID: 36181 RVA: 0x0035C258 File Offset: 0x0035A458
	[XuiXmlAttribute("on_scroll", false)]
	public bool EventOnScroll
	{
		get
		{
			return this.eventOnScroll;
		}
		set
		{
			if (this.eventOnScroll == value)
			{
				return;
			}
			this.eventOnScroll = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A5 RID: 4261
	// (get) Token: 0x06008D56 RID: 36182 RVA: 0x0035C271 File Offset: 0x0035A471
	// (set) Token: 0x06008D57 RID: 36183 RVA: 0x0035C279 File Offset: 0x0035A479
	[XuiXmlAttribute("on_drag", false)]
	public bool EventOnDrag
	{
		get
		{
			return this.eventOnDrag;
		}
		set
		{
			if (this.eventOnDrag == value)
			{
				return;
			}
			this.eventOnDrag = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A6 RID: 4262
	// (get) Token: 0x06008D58 RID: 36184 RVA: 0x0035C292 File Offset: 0x0035A492
	// (set) Token: 0x06008D59 RID: 36185 RVA: 0x0035C29A File Offset: 0x0035A49A
	[XuiXmlAttribute("on_select", false)]
	public bool EventOnSelect
	{
		get
		{
			return this.eventOnSelect;
		}
		set
		{
			if (this.eventOnSelect == value)
			{
				return;
			}
			this.eventOnSelect = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010A7 RID: 4263
	// (get) Token: 0x06008D5A RID: 36186 RVA: 0x0035C2B4 File Offset: 0x0035A4B4
	public virtual bool HasAnyEvent
	{
		get
		{
			return this.EventOnPress || this.EventOnDoubleClick || this.EventOnHover || this.EventOnHeld || this.EventOnDrag || this.EventOnScroll || this.EventOnSelect || !string.IsNullOrEmpty(this.ToolTip);
		}
	}

	// Token: 0x170010A8 RID: 4264
	// (get) Token: 0x06008D5B RID: 36187 RVA: 0x0035C309 File Offset: 0x0035A509
	public bool IsHovered
	{
		get
		{
			return this.isOver;
		}
	}

	// Token: 0x170010A9 RID: 4265
	// (get) Token: 0x06008D5C RID: 36188 RVA: 0x0035C311 File Offset: 0x0035A511
	// (set) Token: 0x06008D5D RID: 36189 RVA: 0x0035C333 File Offset: 0x0035A533
	public bool IsNavigatable
	{
		get
		{
			return this.isNavigatable && this.Enabled && this.IsVisible && this.IsActiveInHierarchy;
		}
		set
		{
			this.isNavigatable = value;
		}
	}

	// Token: 0x06008D5E RID: 36190 RVA: 0x0035C33C File Offset: 0x0035A53C
	[XuiXmlAttribute("gamepad_selectable", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeGamepadSelectable(bool _value)
	{
		this.IsNavigatable = _value;
		this.gamepadSelectableSetFromAttributes = true;
	}

	// Token: 0x170010AA RID: 4266
	// (get) Token: 0x06008D5F RID: 36191 RVA: 0x0035C34C File Offset: 0x0035A54C
	// (set) Token: 0x06008D60 RID: 36192 RVA: 0x0035C354 File Offset: 0x0035A554
	public bool IsSnappable { get; set; } = true;

	// Token: 0x06008D61 RID: 36193 RVA: 0x0035C35D File Offset: 0x0035A55D
	[XuiXmlAttribute("snap", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeGamepadSnappable(bool _value)
	{
		this.IsSnappable = _value;
		this.gamepadSnappableSetFromAttributes = true;
	}

	// Token: 0x170010AB RID: 4267
	// (get) Token: 0x06008D62 RID: 36194 RVA: 0x0035C36D File Offset: 0x0035A56D
	// (set) Token: 0x06008D63 RID: 36195 RVA: 0x0035C375 File Offset: 0x0035A575
	[XuiXmlAttribute("use_selection_box", false)]
	public bool UseSelectionBox { get; set; } = true;

	// Token: 0x170010AC RID: 4268
	// (get) Token: 0x06008D64 RID: 36196 RVA: 0x0035C37E File Offset: 0x0035A57E
	// (set) Token: 0x06008D65 RID: 36197 RVA: 0x0035C386 File Offset: 0x0035A586
	[XuiXmlAttribute("nav_up", false)]
	public string NavUpTargetString
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.navUpTargetString;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.navUpTargetString == value)
			{
				return;
			}
			this.navUpTargetString = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010AD RID: 4269
	// (get) Token: 0x06008D66 RID: 36198 RVA: 0x0035C3A4 File Offset: 0x0035A5A4
	// (set) Token: 0x06008D67 RID: 36199 RVA: 0x0035C3AC File Offset: 0x0035A5AC
	public XUiView NavUpTarget
	{
		get
		{
			return this.navUpTarget;
		}
		set
		{
			this.navUpTarget = value;
			foreach (XUiController xuiController in this.Controller.Children)
			{
				xuiController.ViewComponent.NavUpTarget = value;
			}
		}
	}

	// Token: 0x170010AE RID: 4270
	// (get) Token: 0x06008D68 RID: 36200 RVA: 0x0035C410 File Offset: 0x0035A610
	// (set) Token: 0x06008D69 RID: 36201 RVA: 0x0035C418 File Offset: 0x0035A618
	[XuiXmlAttribute("nav_down", false)]
	public string NavDownTargetString
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.navDownTargetString;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.navDownTargetString == value)
			{
				return;
			}
			this.navDownTargetString = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010AF RID: 4271
	// (get) Token: 0x06008D6A RID: 36202 RVA: 0x0035C436 File Offset: 0x0035A636
	// (set) Token: 0x06008D6B RID: 36203 RVA: 0x0035C440 File Offset: 0x0035A640
	public XUiView NavDownTarget
	{
		get
		{
			return this.navDownTarget;
		}
		set
		{
			this.navDownTarget = value;
			foreach (XUiController xuiController in this.Controller.Children)
			{
				xuiController.ViewComponent.navDownTarget = value;
			}
		}
	}

	// Token: 0x170010B0 RID: 4272
	// (get) Token: 0x06008D6C RID: 36204 RVA: 0x0035C4A4 File Offset: 0x0035A6A4
	// (set) Token: 0x06008D6D RID: 36205 RVA: 0x0035C4AC File Offset: 0x0035A6AC
	[XuiXmlAttribute("nav_left", false)]
	public string NavLeftTargetString
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.navLeftTargetString;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.navLeftTargetString == value)
			{
				return;
			}
			this.navLeftTargetString = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010B1 RID: 4273
	// (get) Token: 0x06008D6E RID: 36206 RVA: 0x0035C4CA File Offset: 0x0035A6CA
	// (set) Token: 0x06008D6F RID: 36207 RVA: 0x0035C4D4 File Offset: 0x0035A6D4
	public XUiView NavLeftTarget
	{
		get
		{
			return this.navLeftTarget;
		}
		set
		{
			this.navLeftTarget = value;
			foreach (XUiController xuiController in this.Controller.Children)
			{
				xuiController.ViewComponent.navLeftTarget = value;
			}
		}
	}

	// Token: 0x170010B2 RID: 4274
	// (get) Token: 0x06008D70 RID: 36208 RVA: 0x0035C538 File Offset: 0x0035A738
	// (set) Token: 0x06008D71 RID: 36209 RVA: 0x0035C540 File Offset: 0x0035A740
	[XuiXmlAttribute("nav_right", false)]
	public string NavRightTargetString
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.navRightTargetString;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.navRightTargetString == value)
			{
				return;
			}
			this.navRightTargetString = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010B3 RID: 4275
	// (get) Token: 0x06008D72 RID: 36210 RVA: 0x0035C55E File Offset: 0x0035A75E
	// (set) Token: 0x06008D73 RID: 36211 RVA: 0x0035C568 File Offset: 0x0035A768
	public XUiView NavRightTarget
	{
		get
		{
			return this.navRightTarget;
		}
		set
		{
			this.navRightTarget = value;
			foreach (XUiController xuiController in this.Controller.Children)
			{
				xuiController.ViewComponent.navRightTarget = value;
			}
		}
	}

	// Token: 0x170010B4 RID: 4276
	// (get) Token: 0x06008D74 RID: 36212 RVA: 0x0035C5CC File Offset: 0x0035A7CC
	// (set) Token: 0x06008D75 RID: 36213 RVA: 0x0035C5D4 File Offset: 0x0035A7D4
	[XuiXmlAttribute("tooltip", false)]
	public string ToolTip
	{
		get
		{
			return this.toolTip;
		}
		set
		{
			if (this.toolTip == value)
			{
				return;
			}
			if (GameManager.Instance.GameIsFocused && this.enabled && this.isOver && this.xui.ToolTipWindow != null && this.xui.ToolTipWindow.ToolTip == this.toolTip)
			{
				this.xui.ToolTipWindow.ToolTip = value;
			}
			this.toolTip = value;
		}
	}

	// Token: 0x170010B5 RID: 4277
	// (get) Token: 0x06008D76 RID: 36214 RVA: 0x0035C64E File Offset: 0x0035A84E
	// (set) Token: 0x06008D77 RID: 36215 RVA: 0x0035C658 File Offset: 0x0035A858
	[XuiXmlAttribute("disabled_tooltip", false)]
	public string DisabledToolTip
	{
		get
		{
			return this.disabledToolTip;
		}
		set
		{
			if (this.disabledToolTip == value)
			{
				return;
			}
			if (GameManager.Instance.GameIsFocused && this.enabled && this.isOver && this.xui.ToolTipWindow != null && this.xui.ToolTipWindow.ToolTip == this.disabledToolTip)
			{
				this.xui.ToolTipWindow.ToolTip = value;
			}
			this.disabledToolTip = value;
		}
	}

	// Token: 0x06008D78 RID: 36216 RVA: 0x0035C6D2 File Offset: 0x0035A8D2
	[XuiXmlAttribute("tooltip_key", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeTooltipKey(string _value)
	{
		this.ToolTip = Localization.Get(_value, false, null);
	}

	// Token: 0x06008D79 RID: 36217 RVA: 0x0035C6E2 File Offset: 0x0035A8E2
	[XuiXmlAttribute("disabled_tooltip_key", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeDisabledTooltipKey(string _value)
	{
		this.DisabledToolTip = Localization.Get(_value, false, null);
	}

	// Token: 0x06008D7A RID: 36218 RVA: 0x0035C6F4 File Offset: 0x0035A8F4
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiView(XUi _xui, string _id)
	{
		this.xui = _xui;
		this.id = _id;
	}

	// Token: 0x06008D7B RID: 36219 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void createComponents(GameObject _go)
	{
	}

	// Token: 0x06008D7C RID: 36220 RVA: 0x0035C7B8 File Offset: 0x0035A9B8
	[PublicizedFrom(EAccessModifier.Private)]
	public void buildView()
	{
		Type type = base.GetType();
		GameObject gameObject;
		if (XUiView.componentTemplates.TryGetValue(type, out gameObject))
		{
			this.uiTransform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).transform;
			return;
		}
		if (XUiView.templatesParent == null)
		{
			Transform transform = this.xui.playerUI.uiCamera.transform;
			GameObject gameObject2 = new GameObject("_ViewTemplates");
			gameObject2.SetActive(false);
			XUiView.templatesParent = gameObject2.transform;
			XUiView.templatesParent.parent = transform;
		}
		GameObject gameObject3 = new GameObject(type.Name)
		{
			layer = 12,
			transform = 
			{
				parent = XUiView.templatesParent
			}
		};
		gameObject3.AddComponent<BoxCollider>().enabled = false;
		UIEventListener.Get(gameObject3);
		this.createComponents(gameObject3);
		XUiView.componentTemplates[type] = gameObject3;
		this.uiTransform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3).transform;
	}

	// Token: 0x06008D7D RID: 36221 RVA: 0x0035C891 File Offset: 0x0035AA91
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void captureComponents()
	{
		this.collider = this.uiTransform.gameObject.GetComponent<BoxCollider>();
	}

	// Token: 0x06008D7E RID: 36222 RVA: 0x0035C8AC File Offset: 0x0035AAAC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void addTweeners()
	{
		for (int i = 0; i < this.Tweeners.Count; i++)
		{
			this.Tweeners[i].CreateTween(this.uiTransform.gameObject);
		}
	}

	// Token: 0x06008D7F RID: 36223 RVA: 0x0035C8EC File Offset: 0x0035AAEC
	public virtual void InitView()
	{
		this.buildView();
		this.uiTransform.name = this.id;
		this.captureComponents();
		this.addTweeners();
		XUiController parent = this.controller.Parent;
		if (((parent != null) ? parent.ViewComponent : null) != null)
		{
			XUiView viewComponent = this.controller.Parent.ViewComponent;
			this.uiTransform.parent = viewComponent.uiTransform;
			this.uiTransform.localScale = Vector3.one;
			this.uiTransform.localPosition = new Vector3((float)this.PaddedPosition.x, (float)this.PaddedPosition.y, 0f);
			this.uiTransform.localEulerAngles = new Vector3(0f, 0f, this.rotation);
		}
		if (this.HasAnyEvent)
		{
			this.collider.enabled = true;
			this.refreshBoxCollider();
			UIEventListener uieventListener = UIEventListener.Get(this.uiTransform.gameObject);
			uieventListener.onHover = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onHover, new UIEventListener.BoolDelegate(delegate(GameObject _, bool _state)
			{
				this.OnHover(_state);
			}));
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
			uieventListener.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onDoubleClick, new UIEventListener.VoidDelegate(this.OnDoubleClick));
			uieventListener.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener.onDrag, new UIEventListener.VectorDelegate(this.OnDrag));
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.OnPress));
			uieventListener.onScroll = (UIEventListener.FloatDelegate)Delegate.Combine(uieventListener.onScroll, new UIEventListener.FloatDelegate(this.OnScroll));
			uieventListener.onSelect = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onSelect, new UIEventListener.BoolDelegate(this.OnSelect));
			uieventListener.onDragOut = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onDragOut, new UIEventListener.VoidDelegate(this.OnHeldDragOut));
		}
		if (this.uiTransform.gameObject.activeSelf != this.isVisible)
		{
			this.uiTransform.gameObject.SetActive(this.isVisible);
		}
		if (!this.gamepadSelectableSetFromAttributes)
		{
			this.IsNavigatable = this.EventOnPress;
		}
		if (!this.gamepadSnappableSetFromAttributes)
		{
			this.IsSnappable = this.EventOnPress;
		}
	}

	// Token: 0x06008D80 RID: 36224 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetRepeatContentTemplateParams(Dictionary<string, object> _templateParams, int _curRepeatNum)
	{
	}

	// Token: 0x06008D81 RID: 36225 RVA: 0x0035CB46 File Offset: 0x0035AD46
	public virtual void Cleanup()
	{
		this.destroyed = true;
	}

	// Token: 0x06008D82 RID: 36226 RVA: 0x0035CB50 File Offset: 0x0035AD50
	public virtual void Update(float _dt)
	{
		if (this.isOver && !this.UiTransformIsHovered)
		{
			using (this.pmUpdateHover.Auto())
			{
				this.OnHover(false);
			}
		}
		if (this.isPressed && this.enabled)
		{
			using (this.pmUpdatePress.Auto())
			{
				float unscaledTime = Time.unscaledTime;
				if (!this.isHold)
				{
					this.isHold = unscaledTime - this.pressStartTime >= this.HoldDelay;
					if (this.isHold)
					{
						this.holdStartTime = unscaledTime;
						this.controller.Held(EHoldType.HoldStart, 0f, -1f);
						this.holdEventNextTime = 0f;
						this.holdEventLastTime = unscaledTime;
						this.holdEventIntervalChangeSpeed = 0f;
						this.holdEventIntervalCurrent = this.HoldEventIntervalInitial;
					}
				}
				else
				{
					this.controller.Held(EHoldType.Hold, unscaledTime - this.holdStartTime, -1f);
				}
				if (this.isHold && unscaledTime >= this.holdEventNextTime)
				{
					this.holdEventIntervalCurrent = Mathf.SmoothDamp(this.holdEventIntervalCurrent, this.HoldEventIntervalFinal, ref this.holdEventIntervalChangeSpeed, this.HoldEventIntervalAcceleration, float.PositiveInfinity, _dt);
					this.holdEventNextTime = unscaledTime + this.holdEventIntervalCurrent;
					this.controller.Held(EHoldType.HoldTimed, unscaledTime - this.holdStartTime, unscaledTime - this.holdEventLastTime);
					this.holdEventLastTime = unscaledTime;
				}
			}
		}
		if (this.isDirty)
		{
			using (this.pmUpdateData.Auto())
			{
				this.updateData();
				this.isDirty = false;
			}
		}
	}

	// Token: 0x06008D83 RID: 36227 RVA: 0x0035CD18 File Offset: 0x0035AF18
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void updateData()
	{
		if (this.positionDirty)
		{
			this.uiTransform.localPosition = new Vector3((float)this.PaddedPosition.x, (float)this.PaddedPosition.y, this.uiTransform.localPosition.z);
			this.positionDirty = false;
		}
		if (this.rotationDirty)
		{
			this.uiTransform.localEulerAngles = new Vector3(0f, 0f, this.rotation);
			this.rotationDirty = false;
		}
		this.parseAnchors();
		this.parseNavigationTargets();
	}

	// Token: 0x06008D84 RID: 36228 RVA: 0x0035CDA8 File Offset: 0x0035AFA8
	public void TryUpdatePosition()
	{
		if (this.positionDirty)
		{
			this.uiTransform.localPosition = new Vector3((float)this.PaddedPosition.x, (float)this.PaddedPosition.y, this.uiTransform.localPosition.z);
		}
	}

	// Token: 0x06008D85 RID: 36229 RVA: 0x0035CDF8 File Offset: 0x0035AFF8
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void refreshBoxCollider()
	{
		this.collider.center = new Vector3((float)this.size.x * 0.5f, 0f - (float)this.size.y * 0.5f, 0f);
		this.collider.size = new Vector3((float)this.size.x * this.ColliderScale + (float)(2 * this.ColliderPadding.x), (float)this.size.y * this.ColliderScale + (float)(2 * this.ColliderPadding.y), 0f);
	}

	// Token: 0x06008D86 RID: 36230 RVA: 0x0035CE9D File Offset: 0x0035B09D
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetDirty()
	{
		this.isDirty = true;
	}

	// Token: 0x170010B6 RID: 4278
	// (get) Token: 0x06008D87 RID: 36231 RVA: 0x0035CEA6 File Offset: 0x0035B0A6
	// (set) Token: 0x06008D88 RID: 36232 RVA: 0x0035CEAE File Offset: 0x0035B0AE
	[XuiXmlAttribute("anchor_left", false)]
	public string AnchorLeft
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.anchorLeft;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.anchorLeft == value)
			{
				return;
			}
			this.anchorLeft = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010B7 RID: 4279
	// (get) Token: 0x06008D89 RID: 36233 RVA: 0x0035CECC File Offset: 0x0035B0CC
	// (set) Token: 0x06008D8A RID: 36234 RVA: 0x0035CED4 File Offset: 0x0035B0D4
	[XuiXmlAttribute("anchor_right", false)]
	public string AnchorRight
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.anchorRight;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.anchorRight == value)
			{
				return;
			}
			this.anchorRight = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010B8 RID: 4280
	// (get) Token: 0x06008D8B RID: 36235 RVA: 0x0035CEF2 File Offset: 0x0035B0F2
	// (set) Token: 0x06008D8C RID: 36236 RVA: 0x0035CEFA File Offset: 0x0035B0FA
	[XuiXmlAttribute("anchor_bottom", false)]
	public string AnchorBottom
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.anchorBottom;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.anchorBottom == value)
			{
				return;
			}
			this.anchorBottom = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010B9 RID: 4281
	// (get) Token: 0x06008D8D RID: 36237 RVA: 0x0035CF18 File Offset: 0x0035B118
	// (set) Token: 0x06008D8E RID: 36238 RVA: 0x0035CF20 File Offset: 0x0035B120
	[XuiXmlAttribute("anchor_top", false)]
	public string AnchorTop
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.anchorTop;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.anchorTop == value)
			{
				return;
			}
			this.anchorTop = value;
			this.SetDirty();
		}
	}

	// Token: 0x170010BA RID: 4282
	// (get) Token: 0x06008D8F RID: 36239 RVA: 0x0035CF3E File Offset: 0x0035B13E
	public bool HasAnchorStringLeft
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return !string.IsNullOrEmpty(this.anchorLeft);
		}
	}

	// Token: 0x170010BB RID: 4283
	// (get) Token: 0x06008D90 RID: 36240 RVA: 0x0035CF4E File Offset: 0x0035B14E
	public bool HasAnchorStringRight
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return !string.IsNullOrEmpty(this.anchorRight);
		}
	}

	// Token: 0x170010BC RID: 4284
	// (get) Token: 0x06008D91 RID: 36241 RVA: 0x0035CF5E File Offset: 0x0035B15E
	public bool HasAnchorStringTop
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return !string.IsNullOrEmpty(this.anchorTop);
		}
	}

	// Token: 0x170010BD RID: 4285
	// (get) Token: 0x06008D92 RID: 36242 RVA: 0x0035CF6E File Offset: 0x0035B16E
	public bool HasAnchorStringBottom
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return !string.IsNullOrEmpty(this.anchorBottom);
		}
	}

	// Token: 0x170010BE RID: 4286
	// (get) Token: 0x06008D93 RID: 36243 RVA: 0x0035CF7E File Offset: 0x0035B17E
	public bool HasAnchorStringLeftAndRight
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.HasAnchorStringLeft && this.HasAnchorStringRight;
		}
	}

	// Token: 0x170010BF RID: 4287
	// (get) Token: 0x06008D94 RID: 36244 RVA: 0x0035CF90 File Offset: 0x0035B190
	public bool HasAnchorStringTopAndBottom
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.HasAnchorStringTop && this.HasAnchorStringBottom;
		}
	}

	// Token: 0x06008D95 RID: 36245 RVA: 0x0035CFA4 File Offset: 0x0035B1A4
	[PublicizedFrom(EAccessModifier.Protected)]
	public void parseAnchors()
	{
		UIRect uiRect = this.UiRect;
		if (uiRect == null)
		{
			return;
		}
		if (this.<parseAnchors>g__ParseAnchorString|281_0(this.anchorLeft, ref this.anchorLeftParsed, uiRect, uiRect.leftAnchor) | this.<parseAnchors>g__ParseAnchorString|281_0(this.anchorRight, ref this.anchorRightParsed, uiRect, uiRect.rightAnchor) | this.<parseAnchors>g__ParseAnchorString|281_0(this.anchorBottom, ref this.anchorBottomParsed, uiRect, uiRect.bottomAnchor) | this.<parseAnchors>g__ParseAnchorString|281_0(this.anchorTop, ref this.anchorTopParsed, uiRect, uiRect.topAnchor))
		{
			this.anchoredLeftAndRight = uiRect.leftAnchor.target && uiRect.rightAnchor.target;
			this.anchoredTopAndBottom = uiRect.bottomAnchor.target && uiRect.topAnchor.target;
			this.SetDirty();
			uiRect.ResetAnchors();
		}
		this.anchorsParsed();
	}

	// Token: 0x06008D96 RID: 36246 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void anchorsParsed()
	{
	}

	// Token: 0x06008D97 RID: 36247 RVA: 0x0035D093 File Offset: 0x0035B293
	public virtual void OnOpen()
	{
		if (this.xuiSound != null && this.SoundPlayOnOpen)
		{
			Manager.PlayXUiSound(this.xuiSound, this.SoundVolume);
		}
		this.isPressed = false;
		this.isHold = false;
	}

	// Token: 0x06008D98 RID: 36248 RVA: 0x0035D0CC File Offset: 0x0035B2CC
	public virtual void OnClose()
	{
		this.isPressed = false;
		this.isHold = false;
		if (!GameManager.Instance.IsQuitting)
		{
			CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
			if (cursorController.HoverTarget == this)
			{
				cursorController.HoverTarget = null;
			}
			if (cursorController.navigationTarget == this)
			{
				this.controller.Hovered(false);
				cursorController.SetNavigationTarget(null);
			}
			if (cursorController.lockNavigationToView == this)
			{
				cursorController.SetNavigationLockView(null, null);
			}
		}
	}

	// Token: 0x06008D99 RID: 36249 RVA: 0x0035D141 File Offset: 0x0035B341
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnScroll(GameObject _go, float _delta)
	{
		if (this.EventOnScroll)
		{
			this.controller.Scrolled(_delta);
		}
	}

	// Token: 0x06008D9A RID: 36250 RVA: 0x0035D157 File Offset: 0x0035B357
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSelect(GameObject _go, bool _selected)
	{
		if (this.EventOnSelect && this.enabled)
		{
			this.controller.Selected(_selected);
		}
	}

	// Token: 0x06008D9B RID: 36251 RVA: 0x0035D178 File Offset: 0x0035B378
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDrag(GameObject _go, Vector2 _delta)
	{
		if (this.EventOnDrag && this.enabled)
		{
			EDragType edragType = (this.wasDragging ? EDragType.Dragging : EDragType.DragStart);
			this.wasDragging = true;
			this.controller.Dragged(_delta, edragType);
		}
	}

	// Token: 0x06008D9C RID: 36252 RVA: 0x0035D1B8 File Offset: 0x0035B3B8
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPress(GameObject _go, bool _pressed)
	{
		if (this.EventOnPress && this.enabled)
		{
			this.controller.MouseUpDown(_pressed);
		}
		if (this.EventOnDrag && this.enabled && !_pressed && this.wasDragging)
		{
			this.wasDragging = false;
			this.controller.Dragged(default(Vector2), EDragType.DragEnd);
		}
		if (this.EventOnHeld)
		{
			if (_pressed && !this.isPressed && this.enabled)
			{
				this.isPressed = true;
				this.isHold = false;
				this.pressStartTime = Time.unscaledTime;
				this.holdStartTime = -1f;
				return;
			}
			if (!_pressed)
			{
				this.isPressed = false;
				bool flag = this.isHold;
				this.isHold = false;
				if (flag)
				{
					this.controller.Held(EHoldType.HoldEnd, Time.unscaledTime - this.holdStartTime, -1f);
				}
			}
		}
	}

	// Token: 0x06008D9D RID: 36253 RVA: 0x0035D290 File Offset: 0x0035B490
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnHeldDragOut(GameObject _go)
	{
		if (this.EventOnHeld && this.isPressed)
		{
			this.isPressed = false;
			bool flag = this.isHold;
			this.isHold = false;
			if (flag)
			{
				this.controller.Held(EHoldType.HoldEnd, Time.unscaledTime - this.holdStartTime, -1f);
			}
		}
	}

	// Token: 0x06008D9E RID: 36254 RVA: 0x0035D2E0 File Offset: 0x0035B4E0
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnClick(GameObject _go)
	{
		if (this.EventOnPress && this.enabled)
		{
			if (this.xuiSound != null && this.SoundPlayOnClick && UICamera.currentTouchID == -1)
			{
				Manager.PlayXUiSound(this.xuiSound, this.SoundVolume);
			}
			this.controller.Pressed(UICamera.currentTouchID);
		}
	}

	// Token: 0x06008D9F RID: 36255 RVA: 0x0035D33C File Offset: 0x0035B53C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDoubleClick(GameObject _go)
	{
		if (this.EventOnDoubleClick && this.enabled)
		{
			if (this.xuiSound != null && this.SoundPlayOnClick && UICamera.currentTouchID == -1)
			{
				Manager.PlayXUiSound(this.xuiSound, this.SoundVolume);
			}
			this.controller.DoubleClicked(UICamera.currentTouchID);
		}
	}

	// Token: 0x06008DA0 RID: 36256 RVA: 0x0035D398 File Offset: 0x0035B598
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnHover(bool _isOver)
	{
		PlayerActionsLocal playerInput = this.xui.playerUI.playerInput;
		if (playerInput != null && playerInput.LastDeviceClass == InputDeviceClass.Keyboard && !Cursor.visible)
		{
			_isOver = false;
		}
		bool flag = _isOver;
		bool flag2 = _isOver && !this.enabled && !string.IsNullOrEmpty(this.DisabledToolTip);
		_isOver &= this.enabled;
		bool flag3 = _isOver && !string.IsNullOrEmpty(this.ToolTip);
		if (_isOver != this.isOver && _isOver)
		{
			this.PlayHoverSound();
		}
		this.isOver = _isOver;
		if (this.EventOnHover)
		{
			this.controller.Hovered(_isOver);
		}
		if (this.xui.ToolTipWindow != null)
		{
			if (flag3)
			{
				this.xui.ToolTipWindow.ToolTip = this.ToolTip;
			}
			else if (flag2)
			{
				this.xui.ToolTipWindow.ToolTip = this.DisabledToolTip;
			}
			else
			{
				this.xui.ToolTipWindow.ToolTip = "";
			}
		}
		this.xui.playerUI.CursorController.HoverTarget = (flag ? this : null);
	}

	// Token: 0x06008DA1 RID: 36257 RVA: 0x0035D4B3 File Offset: 0x0035B6B3
	public void PlayHoverSound()
	{
		if (this.xuiHoverSound != null && this.SoundPlayOnHover && this.enabled && GameManager.Instance.GameIsFocused)
		{
			Manager.PlayXUiSound(this.xuiHoverSound, this.SoundVolume);
		}
	}

	// Token: 0x06008DA2 RID: 36258 RVA: 0x0035D4F0 File Offset: 0x0035B6F0
	public void PlayClickSound()
	{
		if (this.xuiSound != null)
		{
			Manager.PlayXUiSound(this.xuiSound, this.SoundVolume);
		}
	}

	// Token: 0x06008DA3 RID: 36259 RVA: 0x0035D511 File Offset: 0x0035B711
	public Rect GetXUiRect()
	{
		return this.GetXUiRect(Vector2.zero);
	}

	// Token: 0x06008DA4 RID: 36260 RVA: 0x0035D520 File Offset: 0x0035B720
	public Rect GetXUiRect(Vector2 _padding)
	{
		XUiController parent = this.controller;
		Vector3 vector = this.uiTransform.localPosition;
		vector.x -= _padding.x;
		vector.y += _padding.y;
		while (parent.Parent != null && parent.Parent.ViewComponent != null)
		{
			parent = parent.Parent;
			vector += parent.ViewComponent.uiTransform.localPosition;
		}
		vector += parent.ViewComponent.uiTransform.parent.localPosition;
		Vector2 vector2 = this.Size.AsVector2() + 2f * _padding;
		XUiV_Window xuiV_Window = parent.ViewComponent as XUiV_Window;
		if (xuiV_Window != null && xuiV_Window.IsInStackPanel)
		{
			Transform parent2 = xuiV_Window.uiTransform.parent.parent;
			vector *= parent2.localScale.x;
			vector2 *= parent2.localScale.x;
			vector += parent2.localPosition;
		}
		return new Rect(new Vector2(vector.x, vector.y - vector2.y), vector2);
	}

	// Token: 0x06008DA5 RID: 36261 RVA: 0x0035D64E File Offset: 0x0035B84E
	public string GetXuiHierarchy()
	{
		return XUiUtils.GetXuiHierarchy(this.Controller);
	}

	// Token: 0x06008DA6 RID: 36262 RVA: 0x0035D65B File Offset: 0x0035B85B
	public Vector2 GetClosestPoint(Vector3 _point)
	{
		return this.collider.ClosestPointOnBounds(_point);
	}

	// Token: 0x06008DA7 RID: 36263 RVA: 0x0035D670 File Offset: 0x0035B870
	public void ClearNavigationTargets()
	{
		this.NavUpTarget = (this.NavDownTarget = (this.NavLeftTarget = (this.NavRightTarget = null)));
	}

	// Token: 0x06008DA8 RID: 36264 RVA: 0x0035D6A0 File Offset: 0x0035B8A0
	[PublicizedFrom(EAccessModifier.Private)]
	public void parseNavigationTargets()
	{
		if (!string.IsNullOrEmpty(this.navUpTargetString))
		{
			this.NavUpTarget = this.<parseNavigationTargets>g__FindView|310_0(this.navUpTargetString);
		}
		if (!string.IsNullOrEmpty(this.navDownTargetString))
		{
			this.NavDownTarget = this.<parseNavigationTargets>g__FindView|310_0(this.navDownTargetString);
		}
		if (!string.IsNullOrEmpty(this.navLeftTargetString))
		{
			this.NavLeftTarget = this.<parseNavigationTargets>g__FindView|310_0(this.navLeftTargetString);
		}
		if (!string.IsNullOrEmpty(this.navRightTargetString))
		{
			this.NavRightTarget = this.<parseNavigationTargets>g__FindView|310_0(this.navRightTargetString);
		}
	}

	// Token: 0x06008DA9 RID: 36265 RVA: 0x0035D72C File Offset: 0x0035B92C
	public virtual void SetDefaults(XUiController _parent)
	{
		this.RepeatContent = false;
		this.RepeatCount = 1;
		this.Size = Vector2i.min;
		int? num;
		if (_parent == null)
		{
			num = null;
		}
		else
		{
			XUiView viewComponent = _parent.ViewComponent;
			num = ((viewComponent != null) ? new int?(viewComponent.Depth) : null);
		}
		int? num2 = num;
		this.Depth = num2.GetValueOrDefault();
		this.ToolTip = "";
		this.SoundPlayOnClick = true;
		this.SoundPlayOnOpen = false;
		this.SoundPlayOnHover = true;
		this.SoundVolume = 1f;
	}

	// Token: 0x06008DAA RID: 36266 RVA: 0x0035D7B8 File Offset: 0x0035B9B8
	public virtual void SetPostParsingDefaults(XUiController _parent)
	{
		XUiView xuiView = ((_parent != null) ? _parent.ViewComponent : null);
		Vector2i vector2i = this.Size;
		if (vector2i.x == -2147483648)
		{
			vector2i.x = (this.ignoreParentPadding ? ((xuiView != null) ? xuiView.Size.x : 0) : ((xuiView != null) ? xuiView.InnerSize.x : 0));
		}
		if (vector2i.y == -2147483648)
		{
			vector2i.y = (this.ignoreParentPadding ? ((xuiView != null) ? xuiView.Size.y : 0) : ((xuiView != null) ? xuiView.InnerSize.y : 0));
		}
		this.Size = vector2i;
	}

	// Token: 0x06008DAB RID: 36267 RVA: 0x0035D860 File Offset: 0x0035BA60
	public void ParseInitialAttributeValue(string _attribute, string _value)
	{
		if (_value.Contains("{"))
		{
			BindingsManager.CreateBinding(this, _attribute, _value);
			return;
		}
		if (ParsingMethodCache.Instance.TryParseDirect(this, _attribute, _value))
		{
			return;
		}
		if (this.Controller != null && ParsingMethodCache.Instance.TryParseDirect(this.Controller, _attribute, _value))
		{
			return;
		}
		this.ParseAttributeViewAndController(_attribute, _value);
	}

	// Token: 0x06008DAC RID: 36268 RVA: 0x0035D8BC File Offset: 0x0035BABC
	public bool ParseAttributeViewAndController(string _attribute, string _value)
	{
		if (_value.Contains("{") && XUiFromXml.DebugXuiLoading == XUiFromXml.DebugLevel.Verbose)
		{
			Log.Warning(string.Concat(new string[] { "[XUi] Refreshed binding contained '{': ", _attribute, "='", _value, "' on ", this.id }));
		}
		if (this.Controller != null)
		{
			if (!this.Controller.ParseAttribute(_attribute, _value))
			{
				this.Controller.CustomAttributes[_attribute] = _value;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06008DAD RID: 36269 RVA: 0x0035D943 File Offset: 0x0035BB43
	public virtual void OnVisibilityChanged(bool _visibleInScene)
	{
		if (this.isOver && !_visibleInScene)
		{
			this.OnHover(false);
		}
	}

	// Token: 0x06008DB2 RID: 36274 RVA: 0x0035D980 File Offset: 0x0035BB80
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public bool <parseAnchors>g__ParseAnchorString|281_0(string _anchorString, ref string _parsedString, UIRect _uiRect, UIRect.AnchorPoint _anchor)
	{
		if (string.IsNullOrEmpty(_anchorString))
		{
			return false;
		}
		if (_anchorString == _parsedString && _anchor.target != null)
		{
			return false;
		}
		_parsedString = _anchorString;
		int num = _anchorString.IndexOf(',');
		if (num < 0)
		{
			throw new ArgumentException("Invalid anchor string '" + _anchorString + "', expected '<target>,<relative>,<absolute>'");
		}
		string text = _anchorString.Substring(0, num);
		int num2 = _anchorString.IndexOf(',', num + 1);
		if (num2 < 0)
		{
			throw new ArgumentException("Invalid anchor string '" + _anchorString + "', expected '<target>,<relative>,<absolute>'");
		}
		float num3 = StringParsers.ParseFloat(_anchorString, num + 1, num2 - 1, NumberStyles.Any);
		int num4 = StringParsers.ParseSInt32(_anchorString, num2 + 1, -1, NumberStyles.Integer);
		if (text.Length == 0)
		{
			throw new ArgumentException("Invalid anchor string '" + _anchorString + "', expected '<target>,<relative>,<absolute>'");
		}
		if (text.EqualsCaseInsensitive("#parent"))
		{
			_anchor.target = this.uiTransform.parent;
		}
		else if (text.EqualsCaseInsensitive("#cam"))
		{
			UICamera componentInParent = this.uiTransform.gameObject.GetComponentInParent<UICamera>();
			if (componentInParent == null)
			{
				throw new Exception("UICamera not found");
			}
			_anchor.target = componentInParent.transform;
		}
		else if (text[0] == '#')
		{
			string text2 = text.Substring(1);
			UIAnchor.Side side;
			if (!EnumUtils.TryParse<UIAnchor.Side>(text2, out side, true))
			{
				throw new ArgumentException("Invalid anchor side name '" + text2 + "', expected any of '\tBottomLeft,Left,TopLeft,Top,TopRight,Right,BottomRight,Bottom,Center'");
			}
			_anchor.target = this.xui.GetAnchor(side).transform;
		}
		else
		{
			XUiView xuiView = XUiUtils.FindHierarchyClosestView(this.Controller, text);
			if (xuiView == null)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Invalid anchor string '",
					_anchorString,
					"', view component with name '",
					text,
					"' not found.\nOn: ",
					this.GetXuiHierarchy()
				}));
			}
			_anchor.target = xuiView.UiTransform;
			XUiV_Grid xuiV_Grid = xuiView as XUiV_Grid;
			if (xuiV_Grid != null)
			{
				xuiV_Grid.OnSizeChanged += delegate(Vector2Int _, Vector2 _)
				{
					_uiRect.UpdateAnchors();
				};
			}
		}
		_anchor.relative = num3;
		_anchor.absolute = num4;
		return true;
	}

	// Token: 0x06008DB3 RID: 36275 RVA: 0x0035DB9C File Offset: 0x0035BD9C
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView <parseNavigationTargets>g__FindView|310_0(string _name)
	{
		if (string.IsNullOrEmpty(_name))
		{
			return null;
		}
		XUiView xuiView = XUiUtils.FindHierarchyClosestView(this.Controller, _name);
		if (xuiView != null)
		{
			return xuiView;
		}
		XUiController childById = this.controller.WindowGroup.Controller.GetChildById(_name);
		xuiView = ((childById != null) ? childById.ViewComponent : null);
		if (xuiView != null)
		{
			return xuiView;
		}
		Log.Error("Invalid navigation target, view component with name '" + _name + "' not found.\nOn: " + this.GetXuiHierarchy());
		return null;
	}

	// Token: 0x04006824 RID: 26660
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<Type, GameObject> componentTemplates = new Dictionary<Type, GameObject>();

	// Token: 0x04006825 RID: 26661
	[PublicizedFrom(EAccessModifier.Private)]
	public static Transform templatesParent;

	// Token: 0x04006826 RID: 26662
	public readonly XUi xui;

	// Token: 0x04006827 RID: 26663
	[PublicizedFrom(EAccessModifier.Private)]
	public bool destroyed;

	// Token: 0x04006828 RID: 26664
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController controller;

	// Token: 0x04006829 RID: 26665
	[PublicizedFrom(EAccessModifier.Protected)]
	public Transform uiTransform;

	// Token: 0x0400682A RID: 26666
	[PublicizedFrom(EAccessModifier.Protected)]
	public BoxCollider collider;

	// Token: 0x0400682B RID: 26667
	public readonly List<XUiTweenAbs> Tweeners = new List<XUiTweenAbs>();

	// Token: 0x0400682E RID: 26670
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDirty;

	// Token: 0x0400682F RID: 26671
	[PublicizedFrom(EAccessModifier.Protected)]
	public string id;

	// Token: 0x04006830 RID: 26672
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isVisible = true;

	// Token: 0x04006831 RID: 26673
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool enabled = true;

	// Token: 0x04006834 RID: 26676
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector2i size;

	// Token: 0x04006835 RID: 26677
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector2i position;

	// Token: 0x04006836 RID: 26678
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool positionDirty;

	// Token: 0x04006837 RID: 26679
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool ignoreParentPadding;

	// Token: 0x04006838 RID: 26680
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiSideSizes padding;

	// Token: 0x04006839 RID: 26681
	[PublicizedFrom(EAccessModifier.Protected)]
	public float rotation;

	// Token: 0x0400683A RID: 26682
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool rotationDirty;

	// Token: 0x0400683B RID: 26683
	[PublicizedFrom(EAccessModifier.Protected)]
	public int depth;

	// Token: 0x0400683C RID: 26684
	[PublicizedFrom(EAccessModifier.Private)]
	public AudioClip xuiSound;

	// Token: 0x0400683D RID: 26685
	[PublicizedFrom(EAccessModifier.Private)]
	public AudioClip xuiHoverSound;

	// Token: 0x04006846 RID: 26694
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnHover;

	// Token: 0x04006847 RID: 26695
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnPress;

	// Token: 0x04006848 RID: 26696
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnDoubleClick;

	// Token: 0x04006849 RID: 26697
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnHeld;

	// Token: 0x0400684A RID: 26698
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnScroll;

	// Token: 0x0400684B RID: 26699
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnDrag;

	// Token: 0x0400684C RID: 26700
	[PublicizedFrom(EAccessModifier.Private)]
	public bool eventOnSelect;

	// Token: 0x0400684D RID: 26701
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isNavigatable = true;

	// Token: 0x04006850 RID: 26704
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool gamepadSelectableSetFromAttributes;

	// Token: 0x04006851 RID: 26705
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool gamepadSnappableSetFromAttributes;

	// Token: 0x04006852 RID: 26706
	[PublicizedFrom(EAccessModifier.Private)]
	public string navUpTargetString;

	// Token: 0x04006853 RID: 26707
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView navUpTarget;

	// Token: 0x04006854 RID: 26708
	[PublicizedFrom(EAccessModifier.Private)]
	public string navDownTargetString;

	// Token: 0x04006855 RID: 26709
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView navDownTarget;

	// Token: 0x04006856 RID: 26710
	[PublicizedFrom(EAccessModifier.Private)]
	public string navLeftTargetString;

	// Token: 0x04006857 RID: 26711
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView navLeftTarget;

	// Token: 0x04006858 RID: 26712
	[PublicizedFrom(EAccessModifier.Private)]
	public string navRightTargetString;

	// Token: 0x04006859 RID: 26713
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView navRightTarget;

	// Token: 0x0400685A RID: 26714
	[PublicizedFrom(EAccessModifier.Private)]
	public string toolTip;

	// Token: 0x0400685B RID: 26715
	[PublicizedFrom(EAccessModifier.Private)]
	public string disabledToolTip;

	// Token: 0x0400685C RID: 26716
	[PublicizedFrom(EAccessModifier.Private)]
	public ProfilerMarker pmUpdateHover = new ProfilerMarker("XV.U-Hover");

	// Token: 0x0400685D RID: 26717
	[PublicizedFrom(EAccessModifier.Private)]
	public ProfilerMarker pmUpdatePress = new ProfilerMarker("XV.U-Press");

	// Token: 0x0400685E RID: 26718
	[PublicizedFrom(EAccessModifier.Private)]
	public ProfilerMarker pmUpdateData = new ProfilerMarker("XV.U-UpdateData");

	// Token: 0x0400685F RID: 26719
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorLeft;

	// Token: 0x04006860 RID: 26720
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorRight;

	// Token: 0x04006861 RID: 26721
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorBottom;

	// Token: 0x04006862 RID: 26722
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorTop;

	// Token: 0x04006863 RID: 26723
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorLeftParsed;

	// Token: 0x04006864 RID: 26724
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorRightParsed;

	// Token: 0x04006865 RID: 26725
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorBottomParsed;

	// Token: 0x04006866 RID: 26726
	[PublicizedFrom(EAccessModifier.Private)]
	public string anchorTopParsed;

	// Token: 0x04006867 RID: 26727
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool anchoredLeftAndRight;

	// Token: 0x04006868 RID: 26728
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool anchoredTopAndBottom;

	// Token: 0x04006869 RID: 26729
	[PublicizedFrom(EAccessModifier.Private)]
	public bool wasDragging;

	// Token: 0x0400686A RID: 26730
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isPressed;

	// Token: 0x0400686B RID: 26731
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isHold;

	// Token: 0x0400686C RID: 26732
	[PublicizedFrom(EAccessModifier.Private)]
	public float pressStartTime;

	// Token: 0x0400686D RID: 26733
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdStartTime;

	// Token: 0x0400686E RID: 26734
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdEventIntervalCurrent;

	// Token: 0x0400686F RID: 26735
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdEventIntervalChangeSpeed;

	// Token: 0x04006870 RID: 26736
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdEventNextTime;

	// Token: 0x04006871 RID: 26737
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdEventLastTime;

	// Token: 0x04006872 RID: 26738
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isOver;
}
