using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E97 RID: 3735
[Preserve]
public class XUiC_ComboBoxEnum<TEnum> : XUiC_ComboBox<TEnum> where TEnum : struct, IConvertible
{
	// Token: 0x17000D4E RID: 3406
	// (get) Token: 0x060072EF RID: 29423 RVA: 0x002C1910 File Offset: 0x002BFB10
	// (set) Token: 0x060072F0 RID: 29424 RVA: 0x002C1918 File Offset: 0x002BFB18
	[XuiXmlAttribute("localization_prefix", false)]
	public string LocalizationPrefix { get; set; }

	// Token: 0x17000D4F RID: 3407
	// (get) Token: 0x060072F1 RID: 29425 RVA: 0x002C1924 File Offset: 0x002BFB24
	// (set) Token: 0x060072F2 RID: 29426 RVA: 0x002C1954 File Offset: 0x002BFB54
	public TEnum? Min
	{
		get
		{
			return new TEnum?(this.min ?? EnumUtils.MinValue<TEnum>());
		}
		set
		{
			if (value != null == (this.min != null) && (value == null || value.Value.Ordinal<TEnum>() == this.min.Value.Ordinal<TEnum>()))
			{
				return;
			}
			this.min = value;
			if (this.min != null && this.Value.Ordinal<TEnum>() < this.min.Value.Ordinal<TEnum>())
			{
				this.Value = this.min.Value;
			}
			base.UpdateIndexMarkerPositions();
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D50 RID: 3408
	// (get) Token: 0x060072F3 RID: 29427 RVA: 0x002C19EC File Offset: 0x002BFBEC
	// (set) Token: 0x060072F4 RID: 29428 RVA: 0x002C1A1C File Offset: 0x002BFC1C
	public TEnum? Max
	{
		get
		{
			return new TEnum?(this.max ?? EnumUtils.MaxValue<TEnum>());
		}
		set
		{
			if (value != null == (this.max != null) && (value == null || value.Value.Ordinal<TEnum>() == this.max.Value.Ordinal<TEnum>()))
			{
				return;
			}
			this.max = value;
			if (this.max != null && this.Value.Ordinal<TEnum>() > this.max.Value.Ordinal<TEnum>())
			{
				this.Value = this.max.Value;
			}
			base.UpdateIndexMarkerPositions();
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D51 RID: 3409
	// (get) Token: 0x060072F5 RID: 29429 RVA: 0x002C1AB4 File Offset: 0x002BFCB4
	// (set) Token: 0x060072F6 RID: 29430 RVA: 0x002C1ABC File Offset: 0x002BFCBC
	public override TEnum Value
	{
		get
		{
			return this.currentValue;
		}
		set
		{
			if (this.currentValue.Ordinal<TEnum>() == value.Ordinal<TEnum>())
			{
				return;
			}
			if (this.max != null && value.Ordinal<TEnum>() > this.max.Value.Ordinal<TEnum>())
			{
				value = this.max.Value;
			}
			if (this.min != null && value.Ordinal<TEnum>() < this.min.Value.Ordinal<TEnum>())
			{
				value = this.min.Value;
			}
			this.currentValue = value;
			this.IsDirty = true;
			this.UpdateLabel();
		}
	}

	// Token: 0x17000D52 RID: 3410
	// (get) Token: 0x060072F7 RID: 29431 RVA: 0x002C1B55 File Offset: 0x002BFD55
	public int MinIndex
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (this.min == null)
			{
				return 0;
			}
			return this.Elements.IndexOf(this.min.Value);
		}
	}

	// Token: 0x17000D53 RID: 3411
	// (get) Token: 0x060072F8 RID: 29432 RVA: 0x002C1B7C File Offset: 0x002BFD7C
	public int MaxIndex
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (this.max == null)
			{
				return this.Elements.Count - 1;
			}
			return this.Elements.IndexOf(this.max.Value);
		}
	}

	// Token: 0x17000D54 RID: 3412
	// (get) Token: 0x060072F9 RID: 29433 RVA: 0x002C1BAF File Offset: 0x002BFDAF
	// (set) Token: 0x060072FA RID: 29434 RVA: 0x002C1BE8 File Offset: 0x002BFDE8
	public override double RelativeValue
	{
		get
		{
			return ((double)((float)this.Elements.IndexOf(this.Value)) + 0.5 - (double)this.MinIndex) / (double)(this.MaxIndex - this.MinIndex + 1);
		}
		set
		{
			if (!this.UsesIndexMarkers)
			{
				return;
			}
			int num;
			if (value >= 1.0)
			{
				num = this.MaxIndex;
			}
			else if (value <= 0.0)
			{
				num = this.MinIndex;
			}
			else
			{
				num = Mathf.RoundToInt((float)value * (float)(this.MaxIndex - this.MinIndex + 1) + (float)this.MinIndex - 0.5f);
			}
			this.Value = this.Elements[num];
		}
	}

	// Token: 0x17000D55 RID: 3413
	// (get) Token: 0x060072FB RID: 29435 RVA: 0x002C1C61 File Offset: 0x002BFE61
	// (set) Token: 0x060072FC RID: 29436 RVA: 0x002C1C70 File Offset: 0x002BFE70
	public override long ValueGeneric
	{
		get
		{
			return (long)this.Value.Ordinal<TEnum>();
		}
		set
		{
			TEnum tenum;
			if (EnumUtils.TryFromOrdinal<TEnum>((int)value, out tenum))
			{
				this.Value = tenum;
			}
		}
	}

	// Token: 0x17000D56 RID: 3414
	// (get) Token: 0x060072FD RID: 29437 RVA: 0x002C1C90 File Offset: 0x002BFE90
	// (set) Token: 0x060072FE RID: 29438 RVA: 0x002C1CB4 File Offset: 0x002BFEB4
	public override long ValueMinGeneric
	{
		get
		{
			return (long)this.Min.Value.Ordinal<TEnum>();
		}
		set
		{
			TEnum tenum;
			if (EnumUtils.TryFromOrdinal<TEnum>((int)value, out tenum))
			{
				this.Min = new TEnum?(tenum);
			}
		}
	}

	// Token: 0x17000D57 RID: 3415
	// (get) Token: 0x060072FF RID: 29439 RVA: 0x002C1CD8 File Offset: 0x002BFED8
	// (set) Token: 0x06007300 RID: 29440 RVA: 0x002C1CFC File Offset: 0x002BFEFC
	public override long ValueMaxGeneric
	{
		get
		{
			return (long)this.Max.Value.Ordinal<TEnum>();
		}
		set
		{
			TEnum tenum;
			if (EnumUtils.TryFromOrdinal<TEnum>((int)value, out tenum))
			{
				this.Max = new TEnum?(tenum);
			}
		}
	}

	// Token: 0x17000D58 RID: 3416
	// (get) Token: 0x06007301 RID: 29441 RVA: 0x002C1D20 File Offset: 0x002BFF20
	public override int IndexElementCount
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.Elements.Count;
		}
	}

	// Token: 0x17000D59 RID: 3417
	// (get) Token: 0x06007302 RID: 29442 RVA: 0x002C1D2D File Offset: 0x002BFF2D
	public override int IndexMarkerIndex
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.Elements.IndexOf(this.Value);
		}
	}

	// Token: 0x06007303 RID: 29443 RVA: 0x002C1D40 File Offset: 0x002BFF40
	public override void Init()
	{
		base.Init();
		if (this.Elements.Count == 0)
		{
			this.Elements.AddRange(EnumUtils.Values<TEnum>());
			if (this.Elements.Count > 0)
			{
				this.Value = this.Elements[0];
			}
		}
	}

	// Token: 0x06007304 RID: 29444 RVA: 0x002C1D90 File Offset: 0x002BFF90
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateLabel()
	{
		if (this.CustomValueFormatter != null)
		{
			base.ValueText = this.CustomValueFormatter(this.currentValue);
			return;
		}
		base.ValueText = ((!string.IsNullOrEmpty(this.LocalizationPrefix)) ? Localization.Get(this.LocalizationPrefix + this.currentValue.ToStringCached<TEnum>(), false, null) : this.currentValue.ToStringCached<TEnum>());
	}

	// Token: 0x06007305 RID: 29445 RVA: 0x002C1DFA File Offset: 0x002BFFFA
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isDifferentValue(TEnum _oldVal, TEnum _currentValue)
	{
		return _oldVal.Ordinal<TEnum>() != _currentValue.Ordinal<TEnum>();
	}

	// Token: 0x06007306 RID: 29446 RVA: 0x002C1E0D File Offset: 0x002C000D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void BackPressed()
	{
		this.changeIndex(-1);
	}

	// Token: 0x06007307 RID: 29447 RVA: 0x002C1E16 File Offset: 0x002C0016
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ForwardPressed()
	{
		this.changeIndex(1);
	}

	// Token: 0x06007308 RID: 29448 RVA: 0x002C1E20 File Offset: 0x002C0020
	[PublicizedFrom(EAccessModifier.Private)]
	public void changeIndex(int _direction)
	{
		int num = this.Elements.IndexOf(this.Value);
		int num2 = num + _direction;
		if (num2 < 0 || num2 < this.MinIndex)
		{
			if (this.Wrap)
			{
				num2 = this.Elements.IndexOf(this.Max.Value);
			}
			else
			{
				num2 = num;
			}
		}
		if (num2 >= this.Elements.Count || num2 > this.MaxIndex)
		{
			if (this.Wrap)
			{
				num2 = this.Elements.IndexOf(this.Min.Value);
			}
			else
			{
				num2 = num;
			}
		}
		this.Value = this.Elements[num2];
	}

	// Token: 0x06007309 RID: 29449 RVA: 0x002C1EC8 File Offset: 0x002C00C8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMax()
	{
		return this.currentValue.Ordinal<TEnum>() == this.Max.Value.Ordinal<TEnum>();
	}

	// Token: 0x0600730A RID: 29450 RVA: 0x002C1EF8 File Offset: 0x002C00F8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMin()
	{
		return this.currentValue.Ordinal<TEnum>() == this.Min.Value.Ordinal<TEnum>();
	}

	// Token: 0x0600730B RID: 29451 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isEmpty()
	{
		return false;
	}

	// Token: 0x0600730C RID: 29452 RVA: 0x002C1F28 File Offset: 0x002C0128
	[XuiXmlAttribute("values", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValues(string _value)
	{
		if (_value.EqualsCaseInsensitive("@def"))
		{
			return;
		}
		this.Elements.Clear();
		foreach (string text in _value.Split(',', StringSplitOptions.None))
		{
			TEnum tenum;
			if (!EnumUtils.TryParse<TEnum>(text, out tenum, true))
			{
				Log.Error(string.Concat(new string[]
				{
					"[XUi] Value \"",
					text,
					"\" is not a member of the ",
					typeof(TEnum).FullName,
					" enum."
				}));
			}
			else
			{
				this.Elements.Add(tenum);
			}
		}
		if (this.Elements.Count > 0)
		{
			this.Value = this.Elements[0];
		}
	}

	// Token: 0x0600730D RID: 29453 RVA: 0x002C1FE1 File Offset: 0x002C01E1
	[XuiXmlAttribute("value_min", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueMin(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Min = new TEnum?(EnumUtils.Parse<TEnum>(_value, false));
		}
	}

	// Token: 0x0600730E RID: 29454 RVA: 0x002C2002 File Offset: 0x002C0202
	[XuiXmlAttribute("value_max", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueMax(string _value)
	{
		if (!_value.EqualsCaseInsensitive("@def"))
		{
			this.Max = new TEnum?(EnumUtils.Parse<TEnum>(_value, false));
		}
	}

	// Token: 0x0600730F RID: 29455 RVA: 0x002C2023 File Offset: 0x002C0223
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void incrementalChangeValue(double _value)
	{
		if (_value > 0.0)
		{
			this.TryPageUp();
			return;
		}
		if (_value < 0.0)
		{
			this.TryPageDown();
		}
	}

	// Token: 0x04005684 RID: 22148
	[PublicizedFrom(EAccessModifier.Private)]
	public TEnum? min;

	// Token: 0x04005685 RID: 22149
	[PublicizedFrom(EAccessModifier.Private)]
	public TEnum? max;

	// Token: 0x04005686 RID: 22150
	public readonly List<TEnum> Elements = new List<TEnum>();
}
