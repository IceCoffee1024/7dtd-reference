using System;
using UnityEngine.Scripting;

// Token: 0x02000E94 RID: 3732
[Preserve]
public abstract class XUiC_ComboBox<TValue> : XUiC_ComboBoxBase
{
	// Token: 0x140000AA RID: 170
	// (add) Token: 0x060072DD RID: 29405 RVA: 0x002C178C File Offset: 0x002BF98C
	// (remove) Token: 0x060072DE RID: 29406 RVA: 0x002C17C4 File Offset: 0x002BF9C4
	public event XUiC_ComboBox<TValue>.XUiEvent_ValueChanged OnValueChanged;

	// Token: 0x17000D4D RID: 3405
	// (get) Token: 0x060072DF RID: 29407
	// (set) Token: 0x060072E0 RID: 29408
	public abstract TValue Value { get; set; }

	// Token: 0x060072E1 RID: 29409 RVA: 0x002C17F9 File Offset: 0x002BF9F9
	public void TriggerValueChangedEvent(TValue _oldVal)
	{
		base.UpdateIndexMarkerStates();
		base.invokeValueChangedGeneric();
		XUiC_ComboBox<TValue>.XUiEvent_ValueChanged onValueChanged = this.OnValueChanged;
		if (onValueChanged != null)
		{
			onValueChanged(this, _oldVal, this.currentValue);
		}
		this.IsDirty = true;
	}

	// Token: 0x060072E2 RID: 29410 RVA: 0x002C1828 File Offset: 0x002BFA28
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool TryPageUp()
	{
		bool flag = false;
		if (base.Enabled)
		{
			TValue tvalue = this.currentValue;
			this.ForwardPressed();
			this.UpdateLabel();
			flag = this.isDifferentValue(tvalue, this.currentValue);
			if (flag)
			{
				this.TriggerValueChangedEvent(tvalue);
			}
			this.IsDirty = true;
		}
		return flag;
	}

	// Token: 0x060072E3 RID: 29411 RVA: 0x002C1874 File Offset: 0x002BFA74
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool TryPageDown()
	{
		bool flag = false;
		if (base.Enabled)
		{
			TValue tvalue = this.currentValue;
			this.BackPressed();
			this.UpdateLabel();
			flag = this.isDifferentValue(tvalue, this.currentValue);
			if (flag)
			{
				this.TriggerValueChangedEvent(tvalue);
			}
			this.IsDirty = true;
		}
		return flag;
	}

	// Token: 0x060072E4 RID: 29412 RVA: 0x002C18C0 File Offset: 0x002BFAC0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void setRelativeValue(float _value)
	{
		if (!base.Enabled)
		{
			return;
		}
		TValue tvalue = this.currentValue;
		this.RelativeValue = (double)_value;
		this.UpdateLabel();
		if (this.isDifferentValue(tvalue, this.currentValue))
		{
			this.TriggerValueChangedEvent(tvalue);
		}
		this.IsDirty = true;
	}

	// Token: 0x060072E5 RID: 29413
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract bool isDifferentValue(TValue _oldVal, TValue _currentValue);

	// Token: 0x060072E6 RID: 29414 RVA: 0x002C1908 File Offset: 0x002BFB08
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_ComboBox()
	{
	}

	// Token: 0x04005681 RID: 22145
	public XUiC_ComboBox<TValue>.CustomValueFormatterDelegate CustomValueFormatter;

	// Token: 0x04005682 RID: 22146
	[PublicizedFrom(EAccessModifier.Protected)]
	public TValue currentValue;

	// Token: 0x02000E95 RID: 3733
	// (Invoke) Token: 0x060072E8 RID: 29416
	public delegate void XUiEvent_ValueChanged(XUiController _sender, TValue _oldValue, TValue _newValue);

	// Token: 0x02000E96 RID: 3734
	// (Invoke) Token: 0x060072EC RID: 29420
	public delegate string CustomValueFormatterDelegate(TValue _value);
}
