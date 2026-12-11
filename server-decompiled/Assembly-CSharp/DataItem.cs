using System;
using System.Collections.Generic;
using MemoryPack;

// Token: 0x02001422 RID: 5154
public class DataItem<T> : IDataItem
{
	// Token: 0x14000101 RID: 257
	// (add) Token: 0x0600A128 RID: 41256 RVA: 0x003CB9E8 File Offset: 0x003C9BE8
	// (remove) Token: 0x0600A129 RID: 41257 RVA: 0x003CBA20 File Offset: 0x003C9C20
	public event DataItem<T>.OnChangeDelegate OnChangeDelegates;

	// Token: 0x17001338 RID: 4920
	// (get) Token: 0x0600A12A RID: 41258 RVA: 0x003CBA55 File Offset: 0x003C9C55
	public string Name
	{
		get
		{
			return this.name;
		}
	}

	// Token: 0x0600A12B RID: 41259 RVA: 0x003CBA60 File Offset: 0x003C9C60
	[MemoryPackConstructor]
	public DataItem()
		: this(default(T))
	{
	}

	// Token: 0x0600A12C RID: 41260 RVA: 0x003CBA7C File Offset: 0x003C9C7C
	public DataItem(T _startValue)
		: this(null, _startValue)
	{
	}

	// Token: 0x0600A12D RID: 41261 RVA: 0x003CBA86 File Offset: 0x003C9C86
	public DataItem(string _name, T _startValue)
	{
		this.name = _name;
		this.internalValue = _startValue;
	}

	// Token: 0x17001339 RID: 4921
	// (get) Token: 0x0600A12F RID: 41263 RVA: 0x003CBACC File Offset: 0x003C9CCC
	// (set) Token: 0x0600A12E RID: 41262 RVA: 0x003CBA9C File Offset: 0x003C9C9C
	public T Value
	{
		get
		{
			return this.internalValue;
		}
		set
		{
			T t = this.internalValue;
			this.internalValue = value;
			if (this.OnChangeDelegates != null)
			{
				this.OnChangeDelegates(t, value);
			}
		}
	}

	// Token: 0x0600A130 RID: 41264 RVA: 0x003CBAD4 File Offset: 0x003C9CD4
	public override string ToString()
	{
		if (this.Formatter != null)
		{
			return this.Formatter.ToString(this.internalValue);
		}
		if (this.internalValue == null)
		{
			return "null";
		}
		return this.internalValue.ToString();
	}

	// Token: 0x0600A131 RID: 41265 RVA: 0x003CBB24 File Offset: 0x003C9D24
	public static bool operator ==(DataItem<T> v1, T v2)
	{
		if (v1 != null)
		{
			return EqualityComparer<T>.Default.Equals(v1.internalValue, v2);
		}
		return v2 == null;
	}

	// Token: 0x0600A132 RID: 41266 RVA: 0x003CBB44 File Offset: 0x003C9D44
	public static bool operator !=(DataItem<T> v1, T v2)
	{
		if (v1 != null)
		{
			return !EqualityComparer<T>.Default.Equals(v1.internalValue, v2);
		}
		return v2 != null;
	}

	// Token: 0x0600A133 RID: 41267 RVA: 0x003CBB67 File Offset: 0x003C9D67
	public override bool Equals(object obj)
	{
		return obj != null && this.internalValue.Equals(obj);
	}

	// Token: 0x0600A134 RID: 41268 RVA: 0x003CBB80 File Offset: 0x003C9D80
	public override int GetHashCode()
	{
		return this.internalValue.GetHashCode();
	}

	// Token: 0x040079D7 RID: 31191
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;

	// Token: 0x040079D8 RID: 31192
	[PublicizedFrom(EAccessModifier.Private)]
	public T internalValue;

	// Token: 0x040079D9 RID: 31193
	public IDataItemFormatter Formatter;

	// Token: 0x02001423 RID: 5155
	// (Invoke) Token: 0x0600A136 RID: 41270
	public delegate void OnChangeDelegate(T _oldValue, T _newValue);
}
