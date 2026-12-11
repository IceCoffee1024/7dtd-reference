using System;
using UnityEngine.Scripting;

// Token: 0x02000E98 RID: 3736
[Preserve]
public abstract class XUiC_ComboBoxOrdinal<TValue> : XUiC_ComboBox<TValue> where TValue : struct, IEquatable<TValue>, IComparable<TValue>, IFormattable, IConvertible
{
	// Token: 0x17000D5A RID: 3418
	// (get) Token: 0x06007311 RID: 29457 RVA: 0x002C205F File Offset: 0x002C025F
	// (set) Token: 0x06007312 RID: 29458 RVA: 0x002C2067 File Offset: 0x002C0267
	[XuiXmlAttribute("format_string", false)]
	public string FormatString { get; set; }

	// Token: 0x17000D5B RID: 3419
	// (get) Token: 0x06007313 RID: 29459 RVA: 0x002C1AB4 File Offset: 0x002BFCB4
	// (set) Token: 0x06007314 RID: 29460 RVA: 0x002C2070 File Offset: 0x002C0270
	public override TValue Value
	{
		get
		{
			return this.currentValue;
		}
		set
		{
			if (!this.currentValue.Equals(value))
			{
				if (value.CompareTo(this.Max) > 0)
				{
					value = this.Max;
				}
				else if (value.CompareTo(this.Min) < 0)
				{
					value = this.Min;
				}
				this.currentValue = value;
				this.IsDirty = true;
				this.UpdateLabel();
			}
		}
	}

	// Token: 0x17000D5C RID: 3420
	// (get) Token: 0x06007315 RID: 29461 RVA: 0x00100D71 File Offset: 0x000FEF71
	public override int IndexElementCount
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return -1;
		}
	}

	// Token: 0x17000D5D RID: 3421
	// (get) Token: 0x06007316 RID: 29462 RVA: 0x00100D71 File Offset: 0x000FEF71
	public override int IndexMarkerIndex
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return -1;
		}
	}

	// Token: 0x17000D5E RID: 3422
	// (get) Token: 0x06007317 RID: 29463 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsNumber
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return true;
		}
	}

	// Token: 0x06007318 RID: 29464 RVA: 0x002C20E4 File Offset: 0x002C02E4
	public override void OnOpen()
	{
		if (this.currentValue.CompareTo(this.Max) > 0)
		{
			this.Value = this.Max;
		}
		else if (this.currentValue.CompareTo(this.Min) < 0)
		{
			this.Value = this.Min;
		}
		base.OnOpen();
	}

	// Token: 0x06007319 RID: 29465 RVA: 0x002C2145 File Offset: 0x002C0345
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateLabel()
	{
		base.ValueText = ((this.CustomValueFormatter != null) ? this.CustomValueFormatter(this.currentValue) : this.currentValue.ToString(this.FormatString, Utils.StandardCulture));
	}

	// Token: 0x0600731A RID: 29466 RVA: 0x002C2184 File Offset: 0x002C0384
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isDifferentValue(TValue _oldVal, TValue _currentValue)
	{
		return !_oldVal.Equals(_currentValue);
	}

	// Token: 0x0600731B RID: 29467 RVA: 0x002C2197 File Offset: 0x002C0397
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void BackPressed()
	{
		if (this.currentValue.CompareTo(this.Min) < 0)
		{
			this.currentValue = (this.Wrap ? this.Max : this.Min);
		}
	}

	// Token: 0x0600731C RID: 29468 RVA: 0x002C21CF File Offset: 0x002C03CF
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ForwardPressed()
	{
		if (this.currentValue.CompareTo(this.Max) > 0)
		{
			this.currentValue = (this.Wrap ? this.Min : this.Max);
		}
	}

	// Token: 0x0600731D RID: 29469 RVA: 0x002C2207 File Offset: 0x002C0407
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMax()
	{
		return this.currentValue.CompareTo(this.Max) == 0;
	}

	// Token: 0x0600731E RID: 29470 RVA: 0x002C2223 File Offset: 0x002C0423
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMin()
	{
		return this.currentValue.CompareTo(this.Min) == 0;
	}

	// Token: 0x0600731F RID: 29471 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isEmpty()
	{
		return false;
	}

	// Token: 0x06007320 RID: 29472 RVA: 0x002C223F File Offset: 0x002C043F
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_ComboBoxOrdinal()
	{
	}

	// Token: 0x04005688 RID: 22152
	public TValue Min;

	// Token: 0x04005689 RID: 22153
	public TValue Max;
}
