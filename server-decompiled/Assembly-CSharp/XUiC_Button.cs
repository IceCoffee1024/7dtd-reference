using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E88 RID: 3720
[Preserve]
public class XUiC_Button : XUiController
{
	// Token: 0x06007222 RID: 29218 RVA: 0x002BFEB8 File Offset: 0x002BE0B8
	public override void Init()
	{
		base.Init();
		if (!base.ViewComponent.HasAnyEvent)
		{
			throw new Exception("[XUi] Button requires the view to listen to events. Hierarchy: " + base.GetXuiHierarchy());
		}
		this.CustomAttributes.EntryModified += this.OnCustomAttributeModified;
	}

	// Token: 0x06007223 RID: 29219 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnCustomAttributeModified(object _sender, DictionaryChangedEventArgs<string, object> _e)
	{
		this.IsDirty = true;
	}

	// Token: 0x06007224 RID: 29220 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[XuiBindEvent("OnInteraction", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnAnyEvent(XUiController _sender, EXUiControllerInteractionType _type)
	{
		this.IsDirty = true;
	}

	// Token: 0x06007225 RID: 29221 RVA: 0x002BFF05 File Offset: 0x002BE105
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.HoldToActivate && this.isPressed)
		{
			this.HoldToActivateElapsed += Time.deltaTime;
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06007226 RID: 29222 RVA: 0x002BFF37 File Offset: 0x002BE137
	public override void Pressed(int _mouseButton)
	{
		if (this.HoldToActivate)
		{
			return;
		}
		base.Pressed(_mouseButton);
	}

	// Token: 0x06007227 RID: 29223 RVA: 0x002BFF49 File Offset: 0x002BE149
	[XuiBindEvent("OnVisiblity", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void onVisibilityChanged(XUiController _sender, bool _visibleSelf, bool _visibleInScene)
	{
		if (_visibleInScene)
		{
			return;
		}
		this.isPressed = false;
		this.HoldToActivateElapsed = 0f;
	}

	// Token: 0x06007228 RID: 29224 RVA: 0x002BFF61 File Offset: 0x002BE161
	[XuiBindEvent("OnMouseUpDown", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void onMouse(XUiController _sender, bool _mouseDown)
	{
		if (!this.HoldToActivate)
		{
			return;
		}
		this.isPressed = _mouseDown;
		if (_mouseDown)
		{
			return;
		}
		if (this.HoldToActivateState >= 1f)
		{
			base.ViewComponent.PlayClickSound();
			base.Pressed(-1);
		}
		this.HoldToActivateElapsed = 0f;
	}

	// Token: 0x17000D18 RID: 3352
	// (get) Token: 0x06007229 RID: 29225 RVA: 0x002BFFA1 File Offset: 0x002BE1A1
	public bool HoldToActivate
	{
		get
		{
			return this.holdToActivateTime > 0f;
		}
	}

	// Token: 0x17000D19 RID: 3353
	// (get) Token: 0x0600722A RID: 29226 RVA: 0x002BFFB0 File Offset: 0x002BE1B0
	// (set) Token: 0x0600722B RID: 29227 RVA: 0x002BFFB8 File Offset: 0x002BE1B8
	[XuiXmlAttribute("hold_to_activate_time", false)]
	public float HoldToActivateTime
	{
		get
		{
			return this.holdToActivateTime;
		}
		set
		{
			if (Mathf.Approximately(this.holdToActivateTime, value))
			{
				return;
			}
			this.holdToActivateTime = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D1A RID: 3354
	// (get) Token: 0x0600722C RID: 29228 RVA: 0x002BFFD7 File Offset: 0x002BE1D7
	// (set) Token: 0x0600722D RID: 29229 RVA: 0x002BFFDF File Offset: 0x002BE1DF
	public float HoldToActivateElapsed
	{
		get
		{
			return this.holdToActivateElapsed;
		}
		set
		{
			if (Mathf.Approximately(this.holdToActivateElapsed, value))
			{
				return;
			}
			this.holdToActivateElapsed = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D1B RID: 3355
	// (get) Token: 0x0600722E RID: 29230 RVA: 0x002BFFFE File Offset: 0x002BE1FE
	[XuiXmlBinding("hold_to_activate_state")]
	public float HoldToActivateState
	{
		get
		{
			if (!this.HoldToActivate)
			{
				return 0f;
			}
			return Mathf.Clamp01(this.holdToActivateElapsed / this.holdToActivateTime);
		}
	}

	// Token: 0x17000D1C RID: 3356
	// (get) Token: 0x0600722F RID: 29231 RVA: 0x002C0020 File Offset: 0x002BE220
	[XuiXmlBinding("btn_enabled")]
	public bool BindingEnabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.viewComponent.Enabled;
		}
	}

	// Token: 0x17000D1D RID: 3357
	// (get) Token: 0x06007230 RID: 29232 RVA: 0x002C002D File Offset: 0x002BE22D
	[XuiXmlBinding("btn_hovered")]
	public bool BindingHovered
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.viewComponent.IsHovered;
		}
	}

	// Token: 0x17000D1E RID: 3358
	// (get) Token: 0x06007231 RID: 29233 RVA: 0x002C003A File Offset: 0x002BE23A
	[XuiXmlBinding("btn_attributes")]
	public ObservableDictionary<string, object> BindingCustomAttributes
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.CustomAttributes;
		}
	}

	// Token: 0x04005640 RID: 22080
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isPressed;

	// Token: 0x04005641 RID: 22081
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdToActivateTime;

	// Token: 0x04005642 RID: 22082
	[PublicizedFrom(EAccessModifier.Private)]
	public float holdToActivateElapsed;
}
