using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E9C RID: 3740
[Preserve]
public class XUiC_ComboBoxList<TElement> : XUiC_ComboBox<TElement>
{
	// Token: 0x17000D6F RID: 3439
	// (get) Token: 0x06007356 RID: 29526 RVA: 0x002C277A File Offset: 0x002C097A
	// (set) Token: 0x06007357 RID: 29527 RVA: 0x002C2782 File Offset: 0x002C0982
	[XuiXmlAttribute("localization_prefix", false)]
	public string LocalizationPrefix
	{
		get
		{
			return this.localizationPrefix;
		}
		set
		{
			this.localizationPrefix = value;
			this.UpdateLabel();
		}
	}

	// Token: 0x17000D70 RID: 3440
	// (get) Token: 0x06007358 RID: 29528 RVA: 0x002C2791 File Offset: 0x002C0991
	// (set) Token: 0x06007359 RID: 29529 RVA: 0x002C2799 File Offset: 0x002C0999
	[XuiXmlAttribute("localization_key_caseinsensitive", false)]
	public bool LocalizationKeyCaseInsensitive { get; set; }

	// Token: 0x17000D71 RID: 3441
	// (get) Token: 0x0600735A RID: 29530 RVA: 0x002C1AB4 File Offset: 0x002BFCB4
	// (set) Token: 0x0600735B RID: 29531 RVA: 0x002C27A4 File Offset: 0x002C09A4
	public override TElement Value
	{
		get
		{
			return this.currentValue;
		}
		set
		{
			if (this.Elements.Contains(value))
			{
				int num = this.Elements.IndexOf(value);
				this.SelectedIndex = num;
				this.useCustomValue = false;
				return;
			}
			if (value != null)
			{
				this.CustomValue = value;
				this.useCustomValue = true;
				this.SelectedIndex = -1;
			}
		}
	}

	// Token: 0x17000D72 RID: 3442
	// (get) Token: 0x0600735C RID: 29532 RVA: 0x002C27F8 File Offset: 0x002C09F8
	// (set) Token: 0x0600735D RID: 29533 RVA: 0x002C2848 File Offset: 0x002C0A48
	public override double RelativeValue
	{
		get
		{
			if (this.MaxIndex <= this.MinIndex)
			{
				return 0.0;
			}
			return ((double)((float)this.SelectedIndex) + 0.5 - (double)this.MinIndex) / (double)(this.MaxIndex - this.MinIndex + 1);
		}
		set
		{
			if (!this.UsesIndexMarkers)
			{
				return;
			}
			if (value >= 1.0)
			{
				this.SelectedIndex = this.MaxIndex;
				return;
			}
			if (value <= 0.0)
			{
				this.SelectedIndex = this.MinIndex;
				return;
			}
			this.SelectedIndex = Mathf.RoundToInt((float)value * (float)(this.MaxIndex - this.MinIndex + 1) + (float)this.MinIndex - 0.5f);
		}
	}

	// Token: 0x17000D73 RID: 3443
	// (get) Token: 0x0600735E RID: 29534 RVA: 0x002C28BC File Offset: 0x002C0ABC
	// (set) Token: 0x0600735F RID: 29535 RVA: 0x002C28C5 File Offset: 0x002C0AC5
	public override long ValueGeneric
	{
		get
		{
			return (long)this.SelectedIndex;
		}
		set
		{
			this.SelectedIndex = (int)value;
		}
	}

	// Token: 0x17000D74 RID: 3444
	// (get) Token: 0x06007360 RID: 29536 RVA: 0x002C28CF File Offset: 0x002C0ACF
	// (set) Token: 0x06007361 RID: 29537 RVA: 0x002C28D8 File Offset: 0x002C0AD8
	public override long ValueMinGeneric
	{
		get
		{
			return (long)this.MinIndex;
		}
		set
		{
			this.MinIndex = (int)value;
		}
	}

	// Token: 0x17000D75 RID: 3445
	// (get) Token: 0x06007362 RID: 29538 RVA: 0x002C28E2 File Offset: 0x002C0AE2
	// (set) Token: 0x06007363 RID: 29539 RVA: 0x002C28EB File Offset: 0x002C0AEB
	public override long ValueMaxGeneric
	{
		get
		{
			return (long)this.MaxIndex;
		}
		set
		{
			this.MaxIndex = (int)value;
		}
	}

	// Token: 0x17000D76 RID: 3446
	// (get) Token: 0x06007364 RID: 29540 RVA: 0x002C28F5 File Offset: 0x002C0AF5
	public override int IndexElementCount
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.MaxIndex - this.MinIndex + 1;
		}
	}

	// Token: 0x17000D77 RID: 3447
	// (get) Token: 0x06007365 RID: 29541 RVA: 0x002C2906 File Offset: 0x002C0B06
	public override int IndexMarkerIndex
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (!this.reverseList)
			{
				return this.SelectedIndex - this.MinIndex;
			}
			return this.MaxIndex - this.SelectedIndex;
		}
	}

	// Token: 0x17000D78 RID: 3448
	// (get) Token: 0x06007366 RID: 29542 RVA: 0x002C292B File Offset: 0x002C0B2B
	// (set) Token: 0x06007367 RID: 29543 RVA: 0x002C2934 File Offset: 0x002C0B34
	public int SelectedIndex
	{
		get
		{
			return this.currentIndex;
		}
		set
		{
			if (value < 0)
			{
				if (this.useCustomValue)
				{
					this.currentIndex = value;
					this.currentValue = this.CustomValue;
				}
				else
				{
					this.currentIndex = this.MinIndex;
					this.currentValue = ((this.currentIndex < 0 || this.currentIndex >= this.Elements.Count) ? default(TElement) : this.Elements[this.currentIndex]);
				}
			}
			else
			{
				if (value >= this.Elements.Count)
				{
					value = this.Elements.Count - 1;
				}
				if (value < this.MinIndex)
				{
					value = this.MinIndex;
				}
				else if (value > this.MaxIndex)
				{
					value = this.MaxIndex;
				}
				this.currentIndex = value;
				this.currentValue = ((this.currentIndex < 0 || this.currentIndex >= this.Elements.Count) ? default(TElement) : this.Elements[this.currentIndex]);
			}
			this.IsDirty = true;
			this.UpdateLabel();
		}
	}

	// Token: 0x17000D79 RID: 3449
	// (get) Token: 0x06007368 RID: 29544 RVA: 0x002C2A47 File Offset: 0x002C0C47
	// (set) Token: 0x06007369 RID: 29545 RVA: 0x002C2A5A File Offset: 0x002C0C5A
	[XuiXmlAttribute("index_min", false)]
	public int MinIndex
	{
		get
		{
			if (this.minIndex >= 0)
			{
				return this.minIndex;
			}
			return 0;
		}
		set
		{
			if (value != this.minIndex)
			{
				this.minIndex = value;
				if (this.SelectedIndex < this.minIndex)
				{
					this.SelectedIndex = this.minIndex;
				}
				base.UpdateIndexMarkerPositions();
				this.IsDirty = true;
			}
		}
	}

	// Token: 0x17000D7A RID: 3450
	// (get) Token: 0x0600736A RID: 29546 RVA: 0x002C2A93 File Offset: 0x002C0C93
	// (set) Token: 0x0600736B RID: 29547 RVA: 0x002C2AC8 File Offset: 0x002C0CC8
	[XuiXmlAttribute("index_max", false)]
	public int MaxIndex
	{
		get
		{
			if (this.maxIndex < this.Elements.Count && this.maxIndex >= 0)
			{
				return this.maxIndex;
			}
			return this.Elements.Count - 1;
		}
		set
		{
			if (value != this.maxIndex)
			{
				this.maxIndex = value;
				if (this.maxIndex >= 0 && this.SelectedIndex > this.maxIndex)
				{
					this.SelectedIndex = this.maxIndex;
				}
				base.UpdateIndexMarkerPositions();
				this.IsDirty = true;
			}
		}
	}

	// Token: 0x0600736C RID: 29548 RVA: 0x002C2B18 File Offset: 0x002C0D18
	public override void OnOpen()
	{
		if (this.Elements.Count > 0 && !this.useCustomValue)
		{
			if (this.SelectedIndex < 0 && !this.useCustomValue)
			{
				this.SelectedIndex = 0;
			}
			if (this.SelectedIndex > this.Elements.Count)
			{
				this.SelectedIndex = this.Elements.Count - 1;
			}
			if (this.SelectedIndex < this.MinIndex)
			{
				this.SelectedIndex = this.MinIndex;
			}
			if (this.SelectedIndex > this.MaxIndex)
			{
				this.SelectedIndex = this.MaxIndex;
			}
			if (!this.useCustomValue)
			{
				this.currentValue = ((this.SelectedIndex < this.Elements.Count) ? this.Elements[this.SelectedIndex] : default(TElement));
			}
		}
		base.OnOpen();
	}

	// Token: 0x0600736D RID: 29549 RVA: 0x002C2BF8 File Offset: 0x002C0DF8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateLabel()
	{
		if (this.isEmpty())
		{
			base.ValueText = "";
			return;
		}
		TElement currentValue = this.currentValue;
		if (this.CustomValueFormatter != null)
		{
			base.ValueText = this.CustomValueFormatter(this.currentValue);
			return;
		}
		string text = ((currentValue == null) ? "" : currentValue.ToString());
		base.ValueText = ((!string.IsNullOrEmpty(this.LocalizationPrefix)) ? Localization.Get(this.LocalizationPrefix + text, this.LocalizationKeyCaseInsensitive, null) : text);
	}

	// Token: 0x0600736E RID: 29550 RVA: 0x002C2C8B File Offset: 0x002C0E8B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isDifferentValue(TElement _oldVal, TElement _currentValue)
	{
		return (_oldVal != null || _currentValue != null) && (_oldVal == null || _currentValue == null || !_oldVal.Equals(_currentValue));
	}

	// Token: 0x0600736F RID: 29551 RVA: 0x002C2CC7 File Offset: 0x002C0EC7
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void BackPressed()
	{
		this.ChangeIndex(this.reverseList ? 1 : (-1));
	}

	// Token: 0x06007370 RID: 29552 RVA: 0x002C2CDB File Offset: 0x002C0EDB
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ForwardPressed()
	{
		this.ChangeIndex(this.reverseList ? (-1) : 1);
	}

	// Token: 0x06007371 RID: 29553 RVA: 0x002C2CF0 File Offset: 0x002C0EF0
	public void ChangeIndex(int _direction)
	{
		int num = this.SelectedIndex + _direction;
		if (num < this.MinIndex)
		{
			num = (this.Wrap ? Utils.FastMin(this.Elements.Count - 1, this.MaxIndex) : this.MinIndex);
		}
		if (num > this.MaxIndex)
		{
			num = (this.Wrap ? Utils.FastMax(0, this.MinIndex) : this.MaxIndex);
		}
		if (num < 0)
		{
			num = (this.Wrap ? (this.Elements.Count - 1) : 0);
		}
		if (num >= this.Elements.Count)
		{
			num = (this.Wrap ? 0 : (this.Elements.Count - 1));
		}
		this.SelectedIndex = num;
	}

	// Token: 0x06007372 RID: 29554 RVA: 0x002C2DA9 File Offset: 0x002C0FA9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMax()
	{
		if (!this.reverseList)
		{
			return this.isMaxIndex();
		}
		return this.isMinIndex();
	}

	// Token: 0x06007373 RID: 29555 RVA: 0x002C2DC0 File Offset: 0x002C0FC0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isMin()
	{
		if (!this.reverseList)
		{
			return this.isMinIndex();
		}
		return this.isMaxIndex();
	}

	// Token: 0x06007374 RID: 29556 RVA: 0x002C2DD7 File Offset: 0x002C0FD7
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool isEmpty()
	{
		return this.Elements.Count == 0;
	}

	// Token: 0x06007375 RID: 29557 RVA: 0x002C2DE7 File Offset: 0x002C0FE7
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isMaxIndex()
	{
		return this.SelectedIndex == this.MaxIndex || this.SelectedIndex == this.Elements.Count - 1;
	}

	// Token: 0x06007376 RID: 29558 RVA: 0x002C2E0E File Offset: 0x002C100E
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isMinIndex()
	{
		return this.SelectedIndex == this.MinIndex || this.SelectedIndex == 0;
	}

	// Token: 0x06007377 RID: 29559 RVA: 0x002C2023 File Offset: 0x002C0223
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

	// Token: 0x06007378 RID: 29560 RVA: 0x002C2E2C File Offset: 0x002C102C
	[XuiXmlAttribute("values", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValues(string _value)
	{
		if (_value.EqualsCaseInsensitive("@def"))
		{
			return;
		}
		string[] array = _value.Split(',', StringSplitOptions.None);
		Type typeFromHandle = typeof(TElement);
		if (typeFromHandle == typeof(string))
		{
			foreach (string text in array)
			{
				this.Elements.Add((TElement)((object)text.Trim()));
			}
			return;
		}
		if (typeof(IConvertible).IsAssignableFrom(typeFromHandle))
		{
			foreach (string text2 in array)
			{
				try
				{
					this.Elements.Add((TElement)((object)Convert.ChangeType(text2, typeFromHandle)));
				}
				catch (Exception ex)
				{
					Log.Exception(ex, string.Format("[XUi] Value \"{0}\" not supported for the ComboBox type {1}", text2, typeFromHandle), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiComboBoxError));
				}
			}
			return;
		}
		ConstructorInfo constructor = typeFromHandle.GetConstructor(new Type[] { typeof(string) });
		if (constructor == null)
		{
			Log.Error(string.Format("[XUi] ComboBox type {0} does not support values from string elements", typeFromHandle));
			return;
		}
		foreach (string text3 in array)
		{
			object[] array3 = new object[1];
			try
			{
				array3[0] = text3;
				this.Elements.Add((TElement)((object)constructor.Invoke(array3)));
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, string.Format("[XUi] Value \"{0}\" not supported for the ComboBox type {1}", text3, typeFromHandle), "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiComboBoxError));
			}
		}
	}

	// Token: 0x06007379 RID: 29561 RVA: 0x002C2FB4 File Offset: 0x002C11B4
	[XuiXmlAttribute("reverse_list", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeReverseList(string _value)
	{
		if (_value.EqualsCaseInsensitive("@def"))
		{
			return;
		}
		this.reverseList = StringParsers.ParseBool(_value, 0, -1, true);
	}

	// Token: 0x04005690 RID: 22160
	[PublicizedFrom(EAccessModifier.Private)]
	public string localizationPrefix;

	// Token: 0x04005692 RID: 22162
	public readonly List<TElement> Elements = new List<TElement>();

	// Token: 0x04005693 RID: 22163
	[PublicizedFrom(EAccessModifier.Private)]
	public int currentIndex = int.MinValue;

	// Token: 0x04005694 RID: 22164
	public TElement CustomValue;

	// Token: 0x04005695 RID: 22165
	[PublicizedFrom(EAccessModifier.Private)]
	public bool useCustomValue;

	// Token: 0x04005696 RID: 22166
	[PublicizedFrom(EAccessModifier.Private)]
	public int minIndex = int.MinValue;

	// Token: 0x04005697 RID: 22167
	[PublicizedFrom(EAccessModifier.Private)]
	public int maxIndex = int.MaxValue;

	// Token: 0x04005698 RID: 22168
	[PublicizedFrom(EAccessModifier.Private)]
	public bool reverseList;
}
