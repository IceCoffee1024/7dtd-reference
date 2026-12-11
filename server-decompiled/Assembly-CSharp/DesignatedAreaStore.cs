using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000933 RID: 2355
public class DesignatedAreaStore<T> where T : class, IDesignatedArea
{
	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x060043DB RID: 17371 RVA: 0x001A9B84 File Offset: 0x001A7D84
	public List<T> Areas
	{
		get
		{
			return this.areas;
		}
	}

	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x060043DC RID: 17372 RVA: 0x001A9B8C File Offset: 0x001A7D8C
	public int Count
	{
		get
		{
			return this.areas.Count;
		}
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x001A9B99 File Offset: 0x001A7D99
	public void Clear()
	{
		this.areas.Clear();
		this.maxSizeX = int.MinValue;
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x001A9BB4 File Offset: 0x001A7DB4
	public void Add(T _area)
	{
		this.maxSizeX = Utils.FastMax(this.maxSizeX, _area.AreaBounds.size.x);
		this.areas.Add(_area);
		this.areas.Sort(DesignatedAreaStore<T>.sortByMinX);
	}

	// Token: 0x060043DF RID: 17375 RVA: 0x001A9C0C File Offset: 0x001A7E0C
	public bool OverlapsBounds(Vector3i _min, Vector3i _max)
	{
		for (int i = 0; i < this.areas.Count; i++)
		{
			BoundsInt areaBounds = this.areas[i].AreaBounds;
			if (_max.x >= areaBounds.xMin && _min.x < areaBounds.xMax && _max.z >= areaBounds.zMin && _min.z < areaBounds.zMax)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x001A9C88 File Offset: 0x001A7E88
	public T GetAt(int _x, int _z, int _padding = 0)
	{
		T t = default(T);
		int num = _x - this.maxSizeX - _padding;
		int i = 0;
		int num2 = this.areas.Count;
		while (i < num2)
		{
			int num3 = (i + num2) / 2;
			if (this.areas[num3].AreaBounds.xMin < num)
			{
				i = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		for (int j = i; j < this.areas.Count; j++)
		{
			T t2 = this.areas[j];
			if (t2.AreaBounds.xMin > _x + _padding)
			{
				break;
			}
			if (_x <= t2.AreaBounds.xMax + _padding && _z >= t2.AreaBounds.zMin - _padding && _z <= t2.AreaBounds.zMax + _padding)
			{
				t = t2;
				break;
			}
		}
		return t;
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x001A9D90 File Offset: 0x001A7F90
	public T GetOuterAt(int _x, int _z, int _depth = 0)
	{
		T t = default(T);
		int num = _x - this.maxSizeX;
		int i = 0;
		int num2 = this.areas.Count;
		while (i < num2)
		{
			int num3 = (i + num2) / 2;
			if (this.areas[num3].AreaBounds.xMin < num)
			{
				i = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		for (int j = i; j < this.areas.Count; j++)
		{
			T t2 = this.areas[j];
			if (t2.AreaBounds.xMin > _x)
			{
				break;
			}
			if (_x <= t2.AreaBounds.xMax && _z >= t2.AreaBounds.zMin && _z <= t2.AreaBounds.zMax && (_x <= t2.AreaBounds.xMin + _depth || _x >= t2.AreaBounds.xMax - _depth || _z <= t2.AreaBounds.zMin + _depth || _z >= t2.AreaBounds.zMax - _depth))
			{
				t = t2;
				break;
			}
		}
		return t;
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x001A9EFC File Offset: 0x001A80FC
	public bool ContainsPoint(int _x, int _z, int _padding = 0)
	{
		return this.GetAt(_x, _z, _padding) != null;
	}

	// Token: 0x04003702 RID: 14082
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<T> areas = new List<T>();

	// Token: 0x04003703 RID: 14083
	[PublicizedFrom(EAccessModifier.Private)]
	public int maxSizeX = int.MinValue;

	// Token: 0x04003704 RID: 14084
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Comparison<T> sortByMinX = (T a, T b) => a.AreaBounds.xMin - b.AreaBounds.xMin;
}
