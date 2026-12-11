using System;
using System.Collections.Generic;

// Token: 0x02000B06 RID: 2822
public class EntitySpawnerClassForDay
{
	// Token: 0x060053AF RID: 21423 RVA: 0x002025D8 File Offset: 0x002007D8
	public void AddForDay(int _day, EntitySpawnerClass _class)
	{
		if (_day != 0 && this.days.Count == 0)
		{
			this.days.Add(_class);
		}
		while (this.days.Count <= _day)
		{
			this.days.Add(null);
		}
		this.days[_day] = _class;
	}

	// Token: 0x060053B0 RID: 21424 RVA: 0x0020262C File Offset: 0x0020082C
	public EntitySpawnerClass Day(int _day)
	{
		if (this.days.Count == 0)
		{
			return null;
		}
		if (this.bWrapDays && _day > 0 && _day >= this.days.Count)
		{
			if (this.days.Count > 1)
			{
				_day %= this.days.Count - 1;
				if (_day == 0)
				{
					_day = this.days.Count - 1;
				}
			}
			else
			{
				_day = 1;
			}
			if (_day == 0)
			{
				_day++;
			}
		}
		else if (this.bClampDays && _day >= this.days.Count && this.days.Count > 0)
		{
			_day = this.days.Count - 1;
		}
		if (_day >= this.days.Count || this.days[_day] == null)
		{
			return this.days[0];
		}
		return this.days[_day];
	}

	// Token: 0x060053B1 RID: 21425 RVA: 0x0020270A File Offset: 0x0020090A
	public int Count()
	{
		return this.days.Count;
	}

	// Token: 0x0400416A RID: 16746
	public bool bDynamicSpawner;

	// Token: 0x0400416B RID: 16747
	public bool bWrapDays;

	// Token: 0x0400416C RID: 16748
	public bool bClampDays;

	// Token: 0x0400416D RID: 16749
	[PublicizedFrom(EAccessModifier.Private)]
	public List<EntitySpawnerClass> days = new List<EntitySpawnerClass>();
}
