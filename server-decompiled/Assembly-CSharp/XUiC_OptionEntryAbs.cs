using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

// Token: 0x02000DAE RID: 3502
[Preserve]
public abstract class XUiC_OptionEntryAbs : XUiController
{
	// Token: 0x14000092 RID: 146
	// (add) Token: 0x060069E2 RID: 27106 RVA: 0x0029ED68 File Offset: 0x0029CF68
	// (remove) Token: 0x060069E3 RID: 27107 RVA: 0x0029EDA0 File Offset: 0x0029CFA0
	public event Action<XUiC_OptionEntryAbs> ValueChanged;

	// Token: 0x060069E4 RID: 27108 RVA: 0x0029EDD5 File Offset: 0x0029CFD5
	[PublicizedFrom(EAccessModifier.Protected)]
	public void invokeValueChanged()
	{
		Action<XUiC_OptionEntryAbs> valueChanged = this.ValueChanged;
		if (valueChanged == null)
		{
			return;
		}
		valueChanged(this);
	}

	// Token: 0x17000B6B RID: 2923
	// (get) Token: 0x060069E5 RID: 27109 RVA: 0x0029EDE8 File Offset: 0x0029CFE8
	// (set) Token: 0x060069E6 RID: 27110 RVA: 0x0029EDF0 File Offset: 0x0029CFF0
	[XuiXmlAttribute("prefname", false)]
	public string PrefName
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000B6C RID: 2924
	// (get) Token: 0x060069E7 RID: 27111 RVA: 0x0029EDF9 File Offset: 0x0029CFF9
	// (set) Token: 0x060069E8 RID: 27112 RVA: 0x0029EE01 File Offset: 0x0029D001
	[XuiXmlAttribute("apply_immediately", false)]
	public bool ApplyImmediately
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17000B6D RID: 2925
	// (get) Token: 0x060069E9 RID: 27113 RVA: 0x0029EE0A File Offset: 0x0029D00A
	// (set) Token: 0x060069EA RID: 27114 RVA: 0x0029EE12 File Offset: 0x0029D012
	[XuiXmlAttribute("apply_defaults", false)]
	public bool ApplyDefaults
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get;
		[PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17000B6E RID: 2926
	// (get) Token: 0x060069EB RID: 27115
	[XuiXmlBinding("option_changed")]
	public abstract bool IsChanged { get; }

	// Token: 0x17000B6F RID: 2927
	// (get) Token: 0x060069EC RID: 27116
	[XuiXmlBinding("option_is_default")]
	public abstract bool IsDefault { get; }

	// Token: 0x17000B70 RID: 2928
	// (get) Token: 0x060069ED RID: 27117 RVA: 0x0029EE1B File Offset: 0x0029D01B
	// (set) Token: 0x060069EE RID: 27118 RVA: 0x0029EE23 File Offset: 0x0029D023
	[XuiXmlBinding("option_hovered")]
	public bool OptionHovered
	{
		get
		{
			return this.optionHovered;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			if (this.optionHovered == value)
			{
				return;
			}
			this.optionHovered = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x060069EF RID: 27119
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void initCurrentValue();

	// Token: 0x060069F0 RID: 27120
	public abstract void DiscardCurrentChange();

	// Token: 0x060069F1 RID: 27121
	public abstract void ApplySelection();

	// Token: 0x060069F2 RID: 27122
	public abstract void ResetToDefault();

	// Token: 0x060069F3 RID: 27123 RVA: 0x0029EE3D File Offset: 0x0029D03D
	public override void OnOpen()
	{
		base.OnOpen();
		this.initHovering();
		this.initCurrentValue();
	}

	// Token: 0x060069F4 RID: 27124 RVA: 0x0029EE51 File Offset: 0x0029D051
	public override void OnClose()
	{
		base.OnClose();
		this.DiscardCurrentChange();
	}

	// Token: 0x060069F5 RID: 27125 RVA: 0x0029EE5F File Offset: 0x0029D05F
	[PublicizedFrom(EAccessModifier.Private)]
	public void initHovering()
	{
		if (this.hoveringInitialized)
		{
			return;
		}
		this.hoveringInitialized = true;
		this.<initHovering>g__ApplyEventToChildren|33_0(this);
	}

	// Token: 0x060069F6 RID: 27126 RVA: 0x0029EE78 File Offset: 0x0029D078
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.IsDirty = false;
			base.RefreshBindings();
		}
	}

	// Token: 0x060069F7 RID: 27127 RVA: 0x0029EE96 File Offset: 0x0029D096
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnHoveredElementChanged(XUiController _sender, bool _state)
	{
		this.OptionHovered = _state;
		this.parentOptionsDialog.HoveredOption = (_state ? this : null);
	}

	// Token: 0x060069F8 RID: 27128 RVA: 0x000027FC File Offset: 0x000009FC
	public static void DebugLog(string _s)
	{
	}

	// Token: 0x060069F9 RID: 27129 RVA: 0x00089A49 File Offset: 0x00087C49
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_OptionEntryAbs()
	{
	}

	// Token: 0x060069FA RID: 27130 RVA: 0x0029EEB4 File Offset: 0x0029D0B4
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public void <initHovering>g__ApplyEventToChildren|33_0(XUiController _controller)
	{
		if (_controller.ViewComponent.HasAnyEvent)
		{
			_controller.ViewComponent.EventOnHover = true;
			_controller.OnHover += this.OnHoveredElementChanged;
		}
		foreach (XUiController xuiController in _controller.Children)
		{
			this.<initHovering>g__ApplyEventToChildren|33_0(xuiController);
		}
	}

	// Token: 0x04005185 RID: 20869
	[XuiBindParent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_OptionsDialogBase parentOptionsDialog;

	// Token: 0x04005186 RID: 20870
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly XUiC_ComboBoxBase comboGeneric;

	// Token: 0x0400518A RID: 20874
	[PublicizedFrom(EAccessModifier.Private)]
	public bool optionHovered;

	// Token: 0x0400518B RID: 20875
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hoveringInitialized;
}
