using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

// Token: 0x0200072B RID: 1835
public readonly struct FastTags<TTagGroup> where TTagGroup : TagGroup.TagsGroupAbs, new()
{
	// Token: 0x17000596 RID: 1430
	// (get) Token: 0x06003799 RID: 14233 RVA: 0x0016DF54 File Offset: 0x0016C154
	public static FastTags<TTagGroup> all
	{
		get
		{
			return FastTags<TTagGroup>.allInternal;
		}
	}

	// Token: 0x0600379A RID: 14234 RVA: 0x0016DF5B File Offset: 0x0016C15B
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags(ulong[] _bits)
	{
		this.singleBit = 0;
		this.bits = _bits;
	}

	// Token: 0x0600379B RID: 14235 RVA: 0x0016DF6B File Offset: 0x0016C16B
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags(int _singleBit)
	{
		this.singleBit = _singleBit;
		this.bits = null;
	}

	// Token: 0x0600379C RID: 14236 RVA: 0x0016DF7C File Offset: 0x0016C17C
	public FastTags(FastTags<TTagGroup> _ft)
	{
		if (_ft.bits != null)
		{
			this.bits = new ulong[_ft.bits.Length];
			_ft.bits.CopyTo(this.bits, 0);
		}
		else
		{
			this.bits = null;
		}
		this.singleBit = _ft.singleBit;
	}

	// Token: 0x0600379D RID: 14237 RVA: 0x0016DFCC File Offset: 0x0016C1CC
	public static FastTags<TTagGroup> Parse(string _str)
	{
		FastTags<TTagGroup> fastTags;
		if (_str.IndexOf(',') < 0)
		{
			fastTags = FastTags<TTagGroup>.GetTag(_str);
			return fastTags;
		}
		List<ulong> list = FastTags<TTagGroup>.maskList;
		lock (list)
		{
			string[] array = _str.Split(FastTags<TTagGroup>.tagSeparator);
			for (int i = 0; i < array.Length; i++)
			{
				int bit = FastTags<TTagGroup>.GetBit(array[i]);
				int num = bit >> 6;
				while (FastTags<TTagGroup>.maskList.Count <= num)
				{
					FastTags<TTagGroup>.maskList.Add(0UL);
				}
				List<ulong> list2 = FastTags<TTagGroup>.maskList;
				int num2 = num;
				list2[num2] |= 1UL << bit;
			}
			ulong[] array2 = ((FastTags<TTagGroup>.maskList.Count > 0) ? FastTags<TTagGroup>.maskList.ToArray() : null);
			fastTags = new FastTags<TTagGroup>(array2);
			FastTags<TTagGroup>.maskList.Clear();
		}
		return fastTags;
	}

	// Token: 0x0600379E RID: 14238 RVA: 0x0016E0BC File Offset: 0x0016C2BC
	public static int GetBit(string _tag)
	{
		_tag = _tag.Trim();
		int num;
		if (FastTags<TTagGroup>.tags.TryGetValue(_tag, out num))
		{
			return num;
		}
		num = Interlocked.Increment(ref FastTags<TTagGroup>.next);
		FastTags<TTagGroup>.tags.Add(_tag, num);
		FastTags<TTagGroup>.bitTags.Add(num, _tag);
		int num2 = (num >> 6) + 1;
		if (num2 > FastTags<TTagGroup>.allInternal.bits.Length)
		{
			ulong[] array = new ulong[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = ulong.MaxValue;
			}
			FastTags<TTagGroup>.allInternal = new FastTags<TTagGroup>(array);
		}
		return num;
	}

	// Token: 0x0600379F RID: 14239 RVA: 0x0016E140 File Offset: 0x0016C340
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SetBit(int _bit, ulong[] _extended)
	{
		int num = _bit >> 6;
		_extended[num] |= 1UL << _bit;
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x0016E163 File Offset: 0x0016C363
	public static FastTags<TTagGroup> GetTag(string _tag)
	{
		return new FastTags<TTagGroup>(FastTags<TTagGroup>.GetBit(_tag));
	}

	// Token: 0x060037A1 RID: 14241 RVA: 0x0016E170 File Offset: 0x0016C370
	public static FastTags<TTagGroup> CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2)
	{
		return _tags1 | _tags2;
	}

	// Token: 0x060037A2 RID: 14242 RVA: 0x0016E17C File Offset: 0x0016C37C
	public static FastTags<TTagGroup> CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2, FastTags<TTagGroup> _tags3)
	{
		ulong[] array = _tags1.bits;
		int num = ((array != null) ? array.Length : 0);
		ulong[] array2 = _tags2.bits;
		int num2 = ((array2 != null) ? array2.Length : 0);
		ulong[] array3 = _tags3.bits;
		int num3 = ((array3 != null) ? array3.Length : 0);
		int num4 = ((_tags1.singleBit > 0) ? (_tags1.singleBit >> 6) : (-1));
		int num5 = ((_tags2.singleBit > 0) ? (_tags2.singleBit >> 6) : (-1));
		int num6 = ((_tags3.singleBit > 0) ? (_tags3.singleBit >> 6) : (-1));
		int num7 = MathUtils.Max(num, num2, num3);
		num7 = MathUtils.Max(num7, num4 + 1, num5 + 1, num6 + 1);
		ulong[] array4 = ((num7 > 0) ? new ulong[num7] : null);
		if (num4 >= 0)
		{
			array4[num4] |= 1UL << _tags1.singleBit;
		}
		if (num5 >= 0)
		{
			array4[num5] |= 1UL << _tags2.singleBit;
		}
		if (num6 >= 0)
		{
			array4[num6] |= 1UL << _tags3.singleBit;
		}
		for (int i = 0; i < num7; i++)
		{
			if (i < num)
			{
				array4[i] |= _tags1.bits[i];
			}
			if (i < num2)
			{
				array4[i] |= _tags2.bits[i];
			}
			if (i < num3)
			{
				array4[i] |= _tags3.bits[i];
			}
		}
		return new FastTags<TTagGroup>(array4);
	}

	// Token: 0x060037A3 RID: 14243 RVA: 0x0016E2EC File Offset: 0x0016C4EC
	public static FastTags<TTagGroup> CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2, FastTags<TTagGroup> _tags3, FastTags<TTagGroup> _tags4)
	{
		ulong[] array = _tags1.bits;
		int num = ((array != null) ? array.Length : 0);
		ulong[] array2 = _tags2.bits;
		int num2 = ((array2 != null) ? array2.Length : 0);
		ulong[] array3 = _tags3.bits;
		int num3 = ((array3 != null) ? array3.Length : 0);
		ulong[] array4 = _tags4.bits;
		int num4 = ((array4 != null) ? array4.Length : 0);
		int num5 = ((_tags1.singleBit > 0) ? (_tags1.singleBit >> 6) : (-1));
		int num6 = ((_tags2.singleBit > 0) ? (_tags2.singleBit >> 6) : (-1));
		int num7 = ((_tags3.singleBit > 0) ? (_tags3.singleBit >> 6) : (-1));
		int num8 = ((_tags4.singleBit > 0) ? (_tags4.singleBit >> 6) : (-1));
		int num9 = MathUtils.Max(num, num2, num3, num4);
		num9 = MathUtils.Max(num9, num5 + 1, num6 + 1, num7 + 1);
		num9 = MathUtils.Max(num9, num8 + 1);
		ulong[] array5 = ((num9 > 0) ? new ulong[num9] : null);
		if (num5 >= 0)
		{
			array5[num5] |= 1UL << _tags1.singleBit;
		}
		if (num6 >= 0)
		{
			array5[num6] |= 1UL << _tags2.singleBit;
		}
		if (num7 >= 0)
		{
			array5[num7] |= 1UL << _tags3.singleBit;
		}
		if (num8 >= 0)
		{
			array5[num8] |= 1UL << _tags4.singleBit;
		}
		for (int i = 0; i < num9; i++)
		{
			if (i < num)
			{
				array5[i] |= _tags1.bits[i];
			}
			if (i < num2)
			{
				array5[i] |= _tags2.bits[i];
			}
			if (i < num3)
			{
				array5[i] |= _tags3.bits[i];
			}
			if (i < num4)
			{
				array5[i] |= _tags4.bits[i];
			}
		}
		return new FastTags<TTagGroup>(array5);
	}

	// Token: 0x060037A4 RID: 14244 RVA: 0x0016E4CC File Offset: 0x0016C6CC
	public static void CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2, FastTags<TTagGroup> _tags3, FastTags<TTagGroup> _tags4, ref FastTags<TTagGroup> _outTag)
	{
		ulong[] array = _tags1.bits;
		int num = ((array != null) ? array.Length : 0);
		ulong[] array2 = _tags2.bits;
		int num2 = ((array2 != null) ? array2.Length : 0);
		ulong[] array3 = _tags3.bits;
		int num3 = ((array3 != null) ? array3.Length : 0);
		ulong[] array4 = _tags4.bits;
		int num4 = ((array4 != null) ? array4.Length : 0);
		int num5 = ((_tags1.singleBit > 0) ? (_tags1.singleBit >> 6) : (-1));
		int num6 = ((_tags2.singleBit > 0) ? (_tags2.singleBit >> 6) : (-1));
		int num7 = ((_tags3.singleBit > 0) ? (_tags3.singleBit >> 6) : (-1));
		int num8 = ((_tags4.singleBit > 0) ? (_tags4.singleBit >> 6) : (-1));
		int num9 = MathUtils.Max(num, num2, num3, num4);
		num9 = MathUtils.Max(num9, num5 + 1, num6 + 1, num7 + 1);
		num9 = MathUtils.Max(num9, num8 + 1);
		ulong[] array5;
		if (_outTag.bits != null && _outTag.bits.Length == num9)
		{
			array5 = _outTag.bits;
			for (int i = 0; i < num9; i++)
			{
				array5[i] = 0UL;
			}
		}
		else
		{
			array5 = ((num9 > 0) ? new ulong[num9] : null);
		}
		if (num5 >= 0)
		{
			array5[num5] |= 1UL << _tags1.singleBit;
		}
		if (num6 >= 0)
		{
			array5[num6] |= 1UL << _tags2.singleBit;
		}
		if (num7 >= 0)
		{
			array5[num7] |= 1UL << _tags3.singleBit;
		}
		if (num8 >= 0)
		{
			array5[num8] |= 1UL << _tags4.singleBit;
		}
		for (int j = 0; j < num9; j++)
		{
			if (j < num)
			{
				array5[j] |= _tags1.bits[j];
			}
			if (j < num2)
			{
				array5[j] |= _tags2.bits[j];
			}
			if (j < num3)
			{
				array5[j] |= _tags3.bits[j];
			}
			if (j < num4)
			{
				array5[j] |= _tags4.bits[j];
			}
		}
		_outTag = new FastTags<TTagGroup>(array5);
	}

	// Token: 0x060037A5 RID: 14245 RVA: 0x0016E6EC File Offset: 0x0016C8EC
	public List<string> GetTagNames()
	{
		List<string> list = new List<string>();
		if (this.singleBit > 0)
		{
			string text;
			if (FastTags<TTagGroup>.bitTags.TryGetValue(this.singleBit, out text))
			{
				list.Add(text);
			}
			return list;
		}
		if (this.bits == null)
		{
			return list;
		}
		int num = 0;
		foreach (ulong num2 in this.bits)
		{
			for (int j = 0; j < 64; j++)
			{
				string text2;
				if ((num2 & (1UL << j)) != 0UL && FastTags<TTagGroup>.bitTags.TryGetValue(num + j, out text2))
				{
					list.Add(text2);
				}
			}
			num += 64;
		}
		return list;
	}

	// Token: 0x060037A6 RID: 14246 RVA: 0x0016E790 File Offset: 0x0016C990
	public bool Test_AnySet(FastTags<TTagGroup> _other)
	{
		if (_other.IsEmpty)
		{
			return this.IsEmpty;
		}
		if (_other.singleBit > 0)
		{
			return this.Test_Bit(_other.singleBit);
		}
		if (this.singleBit > 0)
		{
			return _other.Test_Bit(this.singleBit);
		}
		ulong[] array = this.bits;
		int num = ((array != null) ? array.Length : 0);
		ulong[] array2 = _other.bits;
		int num2 = Mathf.Min(num, (array2 != null) ? array2.Length : 0);
		for (int i = 0; i < num2; i++)
		{
			if ((this.bits[i] & _other.bits[i]) != 0UL)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x0016E820 File Offset: 0x0016CA20
	public bool Test_AllSet(FastTags<TTagGroup> _other)
	{
		if (_other.singleBit > 0)
		{
			if (this.singleBit > 0)
			{
				return this.singleBit == _other.singleBit;
			}
			return this.Test_Bit(_other.singleBit);
		}
		else
		{
			if (this.singleBit > 0)
			{
				return _other.Test_IsOnlyBit(this.singleBit);
			}
			ulong[] array = this.bits;
			int num = ((array != null) ? array.Length : 0);
			ulong[] array2 = _other.bits;
			int num2 = ((array2 != null) ? array2.Length : 0);
			int num3 = Mathf.Min(num, num2);
			for (int i = 0; i < num3; i++)
			{
				ulong num4 = _other.bits[i];
				if ((this.bits[i] & num4) != num4)
				{
					return false;
				}
			}
			if (num2 > num)
			{
				for (int j = num; j < num2; j++)
				{
					if (_other.bits[j] != 0UL)
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	// Token: 0x060037A8 RID: 14248 RVA: 0x0016E8E4 File Offset: 0x0016CAE4
	public bool Test_Bit(int _bitNum)
	{
		if (this.IsEmpty)
		{
			return false;
		}
		if (this.singleBit > 0)
		{
			return _bitNum == this.singleBit;
		}
		if (this.bits == null)
		{
			return false;
		}
		int num = _bitNum >> 6;
		return num < this.bits.Length && (this.bits[num] & (1UL << _bitNum)) > 0UL;
	}

	// Token: 0x060037A9 RID: 14249 RVA: 0x0016E940 File Offset: 0x0016CB40
	[PublicizedFrom(EAccessModifier.Private)]
	public bool Test_IsOnlyBit(int _bitNum)
	{
		if (this.IsEmpty)
		{
			return false;
		}
		if (this.singleBit > 0)
		{
			return this.singleBit == _bitNum;
		}
		if (this.bits == null)
		{
			return false;
		}
		int num = _bitNum >> 6;
		ulong num2 = 1UL << _bitNum;
		if (num >= this.bits.Length)
		{
			return false;
		}
		if (this.bits[num] != num2)
		{
			return false;
		}
		for (int i = 0; i < this.bits.Length; i++)
		{
			if (i != num && this.bits[i] != 0UL)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060037AA RID: 14250 RVA: 0x0016E9C0 File Offset: 0x0016CBC0
	public bool Equals(FastTags<TTagGroup> _other)
	{
		if (this.singleBit > 0 && _other.singleBit > 0)
		{
			return this.singleBit == _other.singleBit;
		}
		if (this.singleBit > 0)
		{
			return _other.Equals(this);
		}
		if (_other.singleBit > 0)
		{
			return this.Test_IsOnlyBit(_other.singleBit);
		}
		ulong[] array = this.bits;
		int num = ((array != null) ? array.Length : 0);
		ulong[] array2 = _other.bits;
		int num2 = ((array2 != null) ? array2.Length : 0);
		int num3 = Mathf.Min(num, num2);
		for (int i = 0; i < num3; i++)
		{
			if (this.bits[i] != _other.bits[i])
			{
				return false;
			}
		}
		if (num > num3)
		{
			for (int j = num3; j < num; j++)
			{
				if (this.bits[j] != 0UL)
				{
					return false;
				}
			}
		}
		else if (num2 > num3)
		{
			for (int k = num3; k < num2; k++)
			{
				if (_other.bits[k] != 0UL)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060037AB RID: 14251 RVA: 0x0016EAA8 File Offset: 0x0016CCA8
	public FastTags<TTagGroup> Remove(FastTags<TTagGroup> _tagsToRemove)
	{
		if (_tagsToRemove.singleBit > 0)
		{
			if (!this.Test_Bit(_tagsToRemove.singleBit))
			{
				return this;
			}
			if (this.Test_IsOnlyBit(_tagsToRemove.singleBit))
			{
				return FastTags<TTagGroup>.none;
			}
		}
		if (this.singleBit <= 0)
		{
			ulong[] array = this.bits;
			int num = ((array != null) ? array.Length : 0);
			ulong[] array2 = null;
			if (num > 0)
			{
				array2 = new ulong[num];
				ulong[] array3 = _tagsToRemove.bits;
				int num2 = ((array3 != null) ? array3.Length : 0);
				int num3 = ((_tagsToRemove.singleBit > 0) ? (_tagsToRemove.singleBit >> 6) : (-1));
				ulong num4 = ((_tagsToRemove.singleBit > 0) ? (1UL << _tagsToRemove.singleBit) : 0UL);
				for (int i = 0; i < num; i++)
				{
					array2[i] = ((i < num2) ? (this.bits[i] & ~_tagsToRemove.bits[i]) : this.bits[i]);
					if (num3 >= 0 && i == num3)
					{
						array2[i] &= ~num4;
					}
				}
			}
			return new FastTags<TTagGroup>(array2);
		}
		if (_tagsToRemove.Test_Bit(this.singleBit))
		{
			return FastTags<TTagGroup>.none;
		}
		return this;
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x0016EBC4 File Offset: 0x0016CDC4
	public static FastTags<TTagGroup>operator |(FastTags<TTagGroup> _a, FastTags<TTagGroup> _b)
	{
		if (_b.singleBit > 0)
		{
			if (_a.Test_Bit(_b.singleBit))
			{
				return _a;
			}
			int num = (_b.singleBit >> 6) + 1;
			int num2;
			if (_a.singleBit > 0)
			{
				num2 = (_a.singleBit >> 6) + 1;
			}
			else
			{
				ulong[] array = _a.bits;
				num2 = ((array != null) ? array.Length : 0);
			}
			int num3 = Mathf.Max(num2, num);
			ulong[] array2 = ((num3 > 0) ? new ulong[num3] : null);
			if (_a.singleBit > 0)
			{
				FastTags<TTagGroup>.SetBit(_a.singleBit, array2);
			}
			else if (_a.bits != null)
			{
				for (int i = 0; i < _a.bits.Length; i++)
				{
					array2[i] = _a.bits[i];
				}
			}
			FastTags<TTagGroup>.SetBit(_b.singleBit, array2);
			return new FastTags<TTagGroup>(array2);
		}
		else
		{
			if (_a.singleBit > 0)
			{
				return _b | _a;
			}
			ulong[] array3 = _a.bits;
			int num4 = ((array3 != null) ? array3.Length : 0);
			ulong[] array4 = _b.bits;
			int num5 = ((array4 != null) ? array4.Length : 0);
			int num6 = Mathf.Min(num4, num5);
			int num7 = Mathf.Max(num4, num5);
			ulong[] array5 = ((num7 > 0) ? new ulong[num7] : null);
			for (int j = 0; j < num6; j++)
			{
				array5[j] = _a.bits[j] | _b.bits[j];
			}
			if (num4 > num6)
			{
				for (int k = num6; k < num4; k++)
				{
					array5[k] = _a.bits[k];
				}
			}
			else if (num5 > num6)
			{
				for (int l = num6; l < num5; l++)
				{
					array5[l] = _b.bits[l];
				}
			}
			return new FastTags<TTagGroup>(array5);
		}
	}

	// Token: 0x060037AD RID: 14253 RVA: 0x0016ED64 File Offset: 0x0016CF64
	public static FastTags<TTagGroup>operator &(FastTags<TTagGroup> _a, FastTags<TTagGroup> _b)
	{
		if (_b.singleBit > 0)
		{
			if (_a.Test_Bit(_b.singleBit))
			{
				return _b;
			}
			return FastTags<TTagGroup>.none;
		}
		else
		{
			if (_a.singleBit > 0)
			{
				return _b & _a;
			}
			ulong[] array = _a.bits;
			int num = ((array != null) ? array.Length : 0);
			ulong[] array2 = _b.bits;
			int num2 = ((array2 != null) ? array2.Length : 0);
			int num3 = Mathf.Min(num, num2);
			ulong[] array3 = null;
			for (int i = num3 - 1; i >= 0; i--)
			{
				ulong num4 = _a.bits[i] & _b.bits[i];
				if (num4 != 0UL)
				{
					if (array3 == null)
					{
						array3 = new ulong[i + 1];
					}
					array3[i] = num4;
				}
			}
			return new FastTags<TTagGroup>(array3);
		}
	}

	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x060037AE RID: 14254 RVA: 0x0016EE04 File Offset: 0x0016D004
	public bool IsEmpty
	{
		get
		{
			if (this.singleBit > 0)
			{
				return false;
			}
			if (this.bits == null)
			{
				return true;
			}
			ulong[] array = this.bits;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x060037AF RID: 14255 RVA: 0x0016EE44 File Offset: 0x0016D044
	public override string ToString()
	{
		string text = string.Empty;
		List<string> tagNames = this.GetTagNames();
		for (int i = 0; i < tagNames.Count; i++)
		{
			text += tagNames[i];
			if (i < tagNames.Count - 1)
			{
				text += ", ";
			}
		}
		return text;
	}

	// Token: 0x04002CCE RID: 11470
	public static readonly FastTags<TTagGroup> none = new FastTags<TTagGroup>(null);

	// Token: 0x04002CCF RID: 11471
	[PublicizedFrom(EAccessModifier.Private)]
	public static FastTags<TTagGroup> allInternal = new FastTags<TTagGroup>(new ulong[] { ulong.MaxValue, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue, ulong.MaxValue });

	// Token: 0x04002CD0 RID: 11472
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cNumBitsPerField = 64;

	// Token: 0x04002CD1 RID: 11473
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFieldShift = 6;

	// Token: 0x04002CD2 RID: 11474
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly CaseInsensitiveStringDictionary<int> tags = new CaseInsensitiveStringDictionary<int>();

	// Token: 0x04002CD3 RID: 11475
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<int, string> bitTags = new Dictionary<int, string>();

	// Token: 0x04002CD4 RID: 11476
	[PublicizedFrom(EAccessModifier.Private)]
	public static int next;

	// Token: 0x04002CD5 RID: 11477
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int singleBit;

	// Token: 0x04002CD6 RID: 11478
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ulong[] bits;

	// Token: 0x04002CD7 RID: 11479
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<ulong> maskList = new List<ulong>();

	// Token: 0x04002CD8 RID: 11480
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly char[] tagSeparator = new char[] { ',' };
}
