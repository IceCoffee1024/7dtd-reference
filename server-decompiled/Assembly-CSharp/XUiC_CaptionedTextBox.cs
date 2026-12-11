using System;
using UnityEngine.Scripting;

// Token: 0x02000E8B RID: 3723
[Preserve]
public class XUiC_CaptionedTextBox : XUiController
{
	// Token: 0x17000D22 RID: 3362
	// (get) Token: 0x06007242 RID: 29250 RVA: 0x002C0160 File Offset: 0x002BE360
	// (set) Token: 0x06007243 RID: 29251 RVA: 0x002C016D File Offset: 0x002BE36D
	public string Text
	{
		get
		{
			return this.textInput.Text;
		}
		set
		{
			this.textInput.Text = value;
		}
	}

	// Token: 0x140000A5 RID: 165
	// (add) Token: 0x06007244 RID: 29252 RVA: 0x002C017C File Offset: 0x002BE37C
	// (remove) Token: 0x06007245 RID: 29253 RVA: 0x002C01B4 File Offset: 0x002BE3B4
	public event XUiEvent_InputOnSubmitEventHandler OnSubmitHandler;

	// Token: 0x140000A6 RID: 166
	// (add) Token: 0x06007246 RID: 29254 RVA: 0x002C01EC File Offset: 0x002BE3EC
	// (remove) Token: 0x06007247 RID: 29255 RVA: 0x002C0224 File Offset: 0x002BE424
	public event XUiEvent_InputOnChangedEventHandler OnChangeHandler;

	// Token: 0x06007248 RID: 29256 RVA: 0x002C0259 File Offset: 0x002BE459
	public override void Init()
	{
		base.Init();
		this.CustomAttributes.EntryModified += this.OnCustomAttributeModified;
		this.textInput.UIInputController.OnHover += this.Event_OnHover;
	}

	// Token: 0x06007249 RID: 29257 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnCustomAttributeModified(object _sender, DictionaryChangedEventArgs<string, object> _e)
	{
		this.IsDirty = true;
	}

	// Token: 0x0600724A RID: 29258 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[XuiBindEvent("OnInteraction", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnAnyEvent(XUiController _sender, EXUiControllerInteractionType _type)
	{
		this.IsDirty = true;
	}

	// Token: 0x0600724B RID: 29259 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x0600724C RID: 29260 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void Event_OnHover(XUiController _sender, bool _isOver)
	{
		this.IsDirty = true;
	}

	// Token: 0x0600724D RID: 29261 RVA: 0x002C0294 File Offset: 0x002BE494
	[XuiBindEvent("OnInputSelectedHandler", "textInput")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void Event_OnInputSelected(XUiController _sender, bool _selected)
	{
		if (!_selected)
		{
			this.switchToButtonIfEmpty();
		}
		this.IsDirty = true;
	}

	// Token: 0x0600724E RID: 29262 RVA: 0x002C02A6 File Offset: 0x002BE4A6
	[XuiBindEvent("OnChangeHandler", "textInput")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void Event_OnInputChanged(XUiController _sender, string _text, bool _changeFromCode)
	{
		XUiEvent_InputOnChangedEventHandler onChangeHandler = this.OnChangeHandler;
		if (onChangeHandler != null)
		{
			onChangeHandler(_sender, _text, _changeFromCode);
		}
		if (!this.textInput.IsSelected)
		{
			this.switchToButtonIfEmpty();
		}
	}

	// Token: 0x0600724F RID: 29263 RVA: 0x002C02CF File Offset: 0x002BE4CF
	[XuiBindEvent("OnSubmitHandler", "textInput")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void Event_OnSubmitChanged(XUiController _sender, string _text)
	{
		XUiEvent_InputOnSubmitEventHandler onSubmitHandler = this.OnSubmitHandler;
		if (onSubmitHandler == null)
		{
			return;
		}
		onSubmitHandler(_sender, _text);
	}

	// Token: 0x06007250 RID: 29264 RVA: 0x002C02E3 File Offset: 0x002BE4E3
	[PublicizedFrom(EAccessModifier.Private)]
	public void switchToButtonIfEmpty()
	{
		if (!string.IsNullOrWhiteSpace(this.textInput.Text))
		{
			return;
		}
		this.textInput.Text = "";
		ThreadManager.RunTaskAfterFrames(delegate
		{
			this.IsDirty = true;
		}, 1);
	}

	// Token: 0x17000D23 RID: 3363
	// (get) Token: 0x06007251 RID: 29265 RVA: 0x002C031A File Offset: 0x002BE51A
	[XuiXmlBinding("box_enabled")]
	public bool BindingEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiView viewComponent = this.viewComponent;
			return viewComponent == null || viewComponent.Enabled;
		}
	}

	// Token: 0x17000D24 RID: 3364
	// (get) Token: 0x06007252 RID: 29266 RVA: 0x002C032D File Offset: 0x002BE52D
	[XuiXmlBinding("box_hovered")]
	public bool BindingHovered
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_TextInput xuiC_TextInput = this.textInput;
			return xuiC_TextInput != null && xuiC_TextInput.UIInputController.ViewComponent.IsHovered;
		}
	}

	// Token: 0x17000D25 RID: 3365
	// (get) Token: 0x06007253 RID: 29267 RVA: 0x002C034A File Offset: 0x002BE54A
	[XuiXmlBinding("box_empty")]
	public bool BindingEmpty
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_TextInput xuiC_TextInput = this.textInput;
			return string.IsNullOrEmpty((xuiC_TextInput != null) ? xuiC_TextInput.Text : null);
		}
	}

	// Token: 0x17000D26 RID: 3366
	// (get) Token: 0x06007254 RID: 29268 RVA: 0x002C0363 File Offset: 0x002BE563
	[XuiXmlBinding("box_selected")]
	public bool BindingSelected
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_TextInput xuiC_TextInput = this.textInput;
			return xuiC_TextInput != null && xuiC_TextInput.IsSelected;
		}
	}

	// Token: 0x17000D27 RID: 3367
	// (get) Token: 0x06007255 RID: 29269 RVA: 0x002C003A File Offset: 0x002BE23A
	[XuiXmlBinding("box_attributes")]
	public ObservableDictionary<string, object> BindingCustomAttributes
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.CustomAttributes;
		}
	}

	// Token: 0x04005647 RID: 22087
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput textInput;
}
