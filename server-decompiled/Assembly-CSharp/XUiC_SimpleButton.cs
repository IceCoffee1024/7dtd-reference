using System;
using UnityEngine.Scripting;

// Token: 0x02000EB0 RID: 3760
[Preserve]
public class XUiC_SimpleButton : XUiController
{
	// Token: 0x140000B4 RID: 180
	// (add) Token: 0x06007467 RID: 29799 RVA: 0x002C5360 File Offset: 0x002C3560
	// (remove) Token: 0x06007468 RID: 29800 RVA: 0x002C5398 File Offset: 0x002C3598
	public event XUiEvent_OnPressEventHandler OnPressed;

	// Token: 0x140000B5 RID: 181
	// (add) Token: 0x06007469 RID: 29801 RVA: 0x002C53D0 File Offset: 0x002C35D0
	// (remove) Token: 0x0600746A RID: 29802 RVA: 0x002C5408 File Offset: 0x002C3608
	public new event XUiEvent_OnHoverEventHandler OnHovered;

	// Token: 0x17000DB1 RID: 3505
	// (get) Token: 0x0600746B RID: 29803 RVA: 0x002C543D File Offset: 0x002C363D
	// (set) Token: 0x0600746C RID: 29804 RVA: 0x002C5450 File Offset: 0x002C3650
	public string Text
	{
		get
		{
			XUiV_Label xuiV_Label = this.label;
			if (xuiV_Label == null)
			{
				return null;
			}
			return xuiV_Label.Text;
		}
		set
		{
			if (this.label != null)
			{
				this.label.Text = value;
			}
		}
	}

	// Token: 0x17000DB2 RID: 3506
	// (get) Token: 0x0600746D RID: 29805 RVA: 0x002C5466 File Offset: 0x002C3666
	// (set) Token: 0x0600746E RID: 29806 RVA: 0x002C5473 File Offset: 0x002C3673
	public string Tooltip
	{
		get
		{
			return this.button.ToolTip;
		}
		set
		{
			if (this.button.ToolTip != value)
			{
				this.button.ToolTip = value;
			}
		}
	}

	// Token: 0x17000DB3 RID: 3507
	// (get) Token: 0x0600746F RID: 29807 RVA: 0x002C5494 File Offset: 0x002C3694
	// (set) Token: 0x06007470 RID: 29808 RVA: 0x002C54A1 File Offset: 0x002C36A1
	public string DisabledToolTip
	{
		get
		{
			return this.button.DisabledToolTip;
		}
		set
		{
			if (this.button.DisabledToolTip != value)
			{
				this.button.DisabledToolTip = value;
			}
		}
	}

	// Token: 0x17000DB4 RID: 3508
	// (get) Token: 0x06007471 RID: 29809 RVA: 0x002C54C2 File Offset: 0x002C36C2
	public XUiV_Button Button
	{
		get
		{
			return this.button;
		}
	}

	// Token: 0x17000DB5 RID: 3509
	// (get) Token: 0x06007472 RID: 29810 RVA: 0x002C54CA File Offset: 0x002C36CA
	// (set) Token: 0x06007473 RID: 29811 RVA: 0x002C54D4 File Offset: 0x002C36D4
	[XuiXmlAttribute("button_enabled", false)]
	[XuiXmlBinding("enabled")]
	public bool Enabled
	{
		get
		{
			return this.isEnabled;
		}
		set
		{
			if (value == this.isEnabled && (this.button == null || value == this.button.Enabled))
			{
				return;
			}
			this.isEnabled = value;
			if (this.button != null)
			{
				this.button.Enabled = value;
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DB6 RID: 3510
	// (get) Token: 0x06007474 RID: 29812 RVA: 0x002C5523 File Offset: 0x002C3723
	[XuiXmlBinding("selected")]
	public bool ButtonSelected
	{
		get
		{
			XUiV_Button xuiV_Button = this.Button;
			return xuiV_Button != null && xuiV_Button.Selected;
		}
	}

	// Token: 0x17000DB7 RID: 3511
	// (get) Token: 0x06007475 RID: 29813 RVA: 0x002C5536 File Offset: 0x002C3736
	[XuiXmlBinding("hovered")]
	public bool ButtonHovered
	{
		get
		{
			return this.isOver && this.isEnabled;
		}
	}

	// Token: 0x06007476 RID: 29814 RVA: 0x002C5548 File Offset: 0x002C3748
	public override void Init()
	{
		base.Init();
		XUiV_Button xuiV_Button = base.ViewComponent as XUiV_Button;
		if (xuiV_Button != null)
		{
			this.button = xuiV_Button;
		}
		else
		{
			XUiController childById = base.GetChildById("clickable");
			XUiV_Button xuiV_Button2 = ((childById != null) ? childById.ViewComponent : null) as XUiV_Button;
			if (xuiV_Button2 == null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"SimpleButton requires a Button view (itself or as a child named 'clickable'). WindowGroup: '",
					base.WindowGroup.Id,
					"', element: '",
					base.ViewComponent.ID,
					"'"
				}));
			}
			this.button = xuiV_Button2;
		}
		this.button.Controller.OnPress += this.Btn_OnPress;
		this.button.Controller.OnHover += this.Btn_OnHover;
	}

	// Token: 0x06007477 RID: 29815 RVA: 0x002C5619 File Offset: 0x002C3819
	[PublicizedFrom(EAccessModifier.Private)]
	public void Btn_OnHover(XUiController _sender, bool _isOver)
	{
		this.isOver = _isOver;
		this.IsDirty = true;
		XUiEvent_OnHoverEventHandler onHovered = this.OnHovered;
		if (onHovered == null)
		{
			return;
		}
		onHovered(this, _isOver);
	}

	// Token: 0x06007478 RID: 29816 RVA: 0x002C563B File Offset: 0x002C383B
	[PublicizedFrom(EAccessModifier.Private)]
	public void Btn_OnPress(XUiController _sender, int _mouseButton)
	{
		if (!this.isEnabled)
		{
			return;
		}
		XUiEvent_OnPressEventHandler onPressed = this.OnPressed;
		if (onPressed != null)
		{
			onPressed(this, _mouseButton);
		}
		this.IsDirty = true;
	}

	// Token: 0x06007479 RID: 29817 RVA: 0x0008AD05 File Offset: 0x00088F05
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x040056EC RID: 22252
	[XuiBindComponent("btnLabel", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label label;

	// Token: 0x040056ED RID: 22253
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Button button;

	// Token: 0x040056EE RID: 22254
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isEnabled = true;

	// Token: 0x040056EF RID: 22255
	public string Tag;

	// Token: 0x040056F0 RID: 22256
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;
}
