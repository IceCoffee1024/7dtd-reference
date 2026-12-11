using System;
using System.Globalization;
using UnityEngine.Scripting;

// Token: 0x02000E9A RID: 3738
[Preserve]
public class XUiC_ComboBoxFloat : XUiC_ComboBoxOrdinal<double>
{
	// Token: 0x17000D63 RID: 3427
	// (get) Token: 0x06007330 RID: 29488 RVA: 0x002C2453 File Offset: 0x002C0653
	// (set) Token: 0x06007331 RID: 29489 RVA: 0x002C245B File Offset: 0x002C065B
	public override long ValueGeneric { get; set; }

	// Token: 0x17000D64 RID: 3428
	// (get) Token: 0x06007332 RID: 29490 RVA: 0x002C2464 File Offset: 0x002C0664
	// (set) Token: 0x06007333 RID: 29491 RVA: 0x002C246C File Offset: 0x002C066C
	public override long ValueMinGeneric { get; set; }

	// Token: 0x17000D65 RID: 3429
	// (get) Token: 0x06007334 RID: 29492 RVA: 0x002C2475 File Offset: 0x002C0675
	// (set) Token: 0x06007335 RID: 29493 RVA: 0x002C247D File Offset: 0x002C067D
	public override long ValueMaxGeneric { get; set; }

	// Token: 0x17000D66 RID: 3430
	// (get) Token: 0x06007336 RID: 29494 RVA: 0x002C2486 File Offset: 0x002C0686
	// (set) Token: 0x06007337 RID: 29495 RVA: 0x002C24A3 File Offset: 0x002C06A3
	public override double RelativeValue
	{
		get
		{
			return (this.Value - this.Min) / (this.Max - this.Min);
		}
		set
		{
			this.Value = (this.Max - this.Min) * value + this.Min;
		}
	}

	// Token: 0x06007338 RID: 29496 RVA: 0x002C24C1 File Offset: 0x002C06C1
	public XUiC_ComboBoxFloat()
	{
		this.Max = 1.0;
		this.Min = 0.0;
	}

	// Token: 0x06007339 RID: 29497 RVA: 0x002C24F6 File Offset: 0x002C06F6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void BackPressed()
	{
		this.currentValue -= this.incrementSize;
		base.BackPressed();
	}

	// Token: 0x0600733A RID: 29498 RVA: 0x002C2511 File Offset: 0x002C0711
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ForwardPressed()
	{
		this.currentValue += this.incrementSize;
		base.ForwardPressed();
	}

	// Token: 0x0600733B RID: 29499 RVA: 0x002C252C File Offset: 0x002C072C
	[XuiXmlAttribute("value_min", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueMin(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Min = StringParsers.ParseDouble(_value, 0, -1, NumberStyles.Any);
		}
	}

	// Token: 0x0600733C RID: 29500 RVA: 0x002C254E File Offset: 0x002C074E
	[XuiXmlAttribute("value_max", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueMax(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Max = StringParsers.ParseDouble(_value, 0, -1, NumberStyles.Any);
		}
	}

	// Token: 0x0600733D RID: 29501 RVA: 0x002C2570 File Offset: 0x002C0770
	[XuiXmlAttribute("value_increment", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueIncrement(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.incrementSize = StringParsers.ParseDouble(_value, 0, -1, NumberStyles.Any);
		}
	}

	// Token: 0x0600733E RID: 29502 RVA: 0x002C2594 File Offset: 0x002C0794
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void incrementalChangeValue(double _value)
	{
		double num = (this.Max - this.Min) * _value * 0.5;
		if (num > this.incrementSize)
		{
			num = this.incrementSize;
		}
		else if (num < -this.incrementSize)
		{
			num = -this.incrementSize;
		}
		double value = this.Value;
		double num2 = this.Value + num;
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

	// Token: 0x0400568B RID: 22155
	[PublicizedFrom(EAccessModifier.Private)]
	public double incrementSize = 1.0;
}
