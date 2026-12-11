using System;
using System.Globalization;
using UnityEngine.Scripting;

// Token: 0x02000E99 RID: 3737
[Preserve]
public class XUiC_ComboBoxInt : XUiC_ComboBoxOrdinal<long>
{
	// Token: 0x17000D5F RID: 3423
	// (get) Token: 0x06007321 RID: 29473 RVA: 0x002C2247 File Offset: 0x002C0447
	// (set) Token: 0x06007322 RID: 29474 RVA: 0x002C224F File Offset: 0x002C044F
	public override long ValueGeneric
	{
		get
		{
			return this.Value;
		}
		set
		{
			this.Value = value;
		}
	}

	// Token: 0x17000D60 RID: 3424
	// (get) Token: 0x06007323 RID: 29475 RVA: 0x002C2258 File Offset: 0x002C0458
	// (set) Token: 0x06007324 RID: 29476 RVA: 0x002C2260 File Offset: 0x002C0460
	public override long ValueMinGeneric
	{
		get
		{
			return this.Min;
		}
		set
		{
			this.Min = value;
		}
	}

	// Token: 0x17000D61 RID: 3425
	// (get) Token: 0x06007325 RID: 29477 RVA: 0x002C2269 File Offset: 0x002C0469
	// (set) Token: 0x06007326 RID: 29478 RVA: 0x002C2271 File Offset: 0x002C0471
	public override long ValueMaxGeneric
	{
		get
		{
			return this.Max;
		}
		set
		{
			this.Max = value;
		}
	}

	// Token: 0x17000D62 RID: 3426
	// (get) Token: 0x06007327 RID: 29479 RVA: 0x002C227A File Offset: 0x002C047A
	// (set) Token: 0x06007328 RID: 29480 RVA: 0x002C2299 File Offset: 0x002C0499
	public override double RelativeValue
	{
		get
		{
			return (double)(this.Value - this.Min) / (double)(this.Max - this.Min);
		}
		set
		{
			this.Value = (long)((double)(this.Max - this.Min) * value) + this.Min;
		}
	}

	// Token: 0x06007329 RID: 29481 RVA: 0x002C22B9 File Offset: 0x002C04B9
	public XUiC_ComboBoxInt()
	{
		this.Max = long.MaxValue;
		this.Min = long.MinValue;
	}

	// Token: 0x0600732A RID: 29482 RVA: 0x002C22E7 File Offset: 0x002C04E7
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void BackPressed()
	{
		this.currentValue -= this.incrementSize;
		base.BackPressed();
	}

	// Token: 0x0600732B RID: 29483 RVA: 0x002C2302 File Offset: 0x002C0502
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ForwardPressed()
	{
		this.currentValue += this.incrementSize;
		base.ForwardPressed();
	}

	// Token: 0x0600732C RID: 29484 RVA: 0x002C231D File Offset: 0x002C051D
	[XuiXmlAttribute("value_min", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueMin(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Min = StringParsers.ParseSInt64(_value, 0, -1, NumberStyles.Integer);
		}
	}

	// Token: 0x0600732D RID: 29485 RVA: 0x002C233B File Offset: 0x002C053B
	[XuiXmlAttribute("value_max", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueMax(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Max = StringParsers.ParseSInt64(_value, 0, -1, NumberStyles.Integer);
		}
	}

	// Token: 0x0600732E RID: 29486 RVA: 0x002C2359 File Offset: 0x002C0559
	[XuiXmlAttribute("value_increment", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueIncrement(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.incrementSize = StringParsers.ParseSInt64(_value, 0, -1, NumberStyles.Integer);
		}
	}

	// Token: 0x0600732F RID: 29487 RVA: 0x002C2378 File Offset: 0x002C0578
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void incrementalChangeValue(double _value)
	{
		long num = (long)((double)(this.Max - this.Min) * _value * 0.5);
		if (_value > 0.0 && num == 0L)
		{
			num = 1L;
		}
		else if (_value < 0.0 && num == 0L)
		{
			num = -1L;
		}
		if (num > this.incrementSize)
		{
			num = this.incrementSize;
		}
		else if (num < -this.incrementSize)
		{
			num = -this.incrementSize;
		}
		long value = this.Value;
		long num2 = this.Value + num;
		if (_value < 0.0 && num2 < this.Min && this.Wrap)
		{
			num2 = this.Max;
		}
		else if (_value > 0.0 && num2 > this.Max && this.Wrap)
		{
			num2 = this.Min;
		}
		this.Value = num2;
		base.TriggerValueChangedEvent(value);
	}

	// Token: 0x0400568A RID: 22154
	[PublicizedFrom(EAccessModifier.Private)]
	public long incrementSize = 1L;
}
