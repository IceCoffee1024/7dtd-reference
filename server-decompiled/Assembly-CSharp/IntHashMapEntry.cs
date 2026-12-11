using System;

// Token: 0x02001459 RID: 5209
[PublicizedFrom(EAccessModifier.Internal)]
public class IntHashMapEntry
{
	// Token: 0x0600A33E RID: 41790 RVA: 0x003D5422 File Offset: 0x003D3622
	public IntHashMapEntry(int _i1, int _i2, object _obj, IntHashMapEntry _entry)
	{
		this.valueEntry = _obj;
		this.nextEntry = _entry;
		this.hashEntry = _i2;
		this.slotHash = _i1;
	}

	// Token: 0x0600A33F RID: 41791 RVA: 0x003D5447 File Offset: 0x003D3647
	public int getHash()
	{
		return this.hashEntry;
	}

	// Token: 0x0600A340 RID: 41792 RVA: 0x003D544F File Offset: 0x003D364F
	public object getValue()
	{
		return this.valueEntry;
	}

	// Token: 0x0600A341 RID: 41793 RVA: 0x003D5458 File Offset: 0x003D3658
	public bool equals(object _obj)
	{
		if (!(_obj is IntHashMapEntry))
		{
			return false;
		}
		IntHashMapEntry intHashMapEntry = (IntHashMapEntry)_obj;
		int hash = this.getHash();
		int hash2 = intHashMapEntry.getHash();
		if (hash == hash2)
		{
			object value = this.getValue();
			object value2 = intHashMapEntry.getValue();
			if (value == value2 || (value != null && value.Equals(value2)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600A342 RID: 41794 RVA: 0x003D54A7 File Offset: 0x003D36A7
	public int hashCode()
	{
		return IntHashMap.getHash(this.hashEntry);
	}

	// Token: 0x0600A343 RID: 41795 RVA: 0x003D54B4 File Offset: 0x003D36B4
	public string toString()
	{
		string text = this.getHash().ToString();
		string text2 = "=";
		object value = this.getValue();
		return text + text2 + ((value != null) ? value.ToString() : null);
	}

	// Token: 0x04007A95 RID: 31381
	public int hashEntry;

	// Token: 0x04007A96 RID: 31382
	public object valueEntry;

	// Token: 0x04007A97 RID: 31383
	public IntHashMapEntry nextEntry;

	// Token: 0x04007A98 RID: 31384
	public int slotHash;
}
