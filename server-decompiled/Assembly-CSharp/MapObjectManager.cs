using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200063A RID: 1594
public class MapObjectManager
{
	// Token: 0x1400003E RID: 62
	// (add) Token: 0x060033E0 RID: 13280 RVA: 0x0014E9FC File Offset: 0x0014CBFC
	// (remove) Token: 0x060033E1 RID: 13281 RVA: 0x0014EA34 File Offset: 0x0014CC34
	public event MapObjectManager.MapObjectListChangedDelegate ChangedDelegates;

	// Token: 0x060033E2 RID: 13282 RVA: 0x0014EA69 File Offset: 0x0014CC69
	public static void Reset()
	{
		MapObjectManager.entityList.Clear();
	}

	// Token: 0x060033E3 RID: 13283 RVA: 0x0014EA78 File Offset: 0x0014CC78
	public MapObjectManager()
	{
		for (int i = 0; i < 17; i++)
		{
			this.mapObjects.Add(new DictionaryList<int, MapObject>());
		}
		foreach (MapObject mapObject in MapObjectManager.entityList)
		{
			if (mapObject is MapObjectVehicle)
			{
				this.Add(new MapObjectVehicle(mapObject as MapObjectVehicle));
			}
			else
			{
				this.Add(new MapObject(mapObject));
			}
		}
	}

	// Token: 0x060033E4 RID: 13284 RVA: 0x0014EA69 File Offset: 0x0014CC69
	public static void ClearEntityList()
	{
		MapObjectManager.entityList.Clear();
	}

	// Token: 0x060033E5 RID: 13285 RVA: 0x0014EB18 File Offset: 0x0014CD18
	public void Add(MapObject _mapObject)
	{
		if (this.mapObjects[(int)_mapObject.type].dict.ContainsKey((int)_mapObject.key))
		{
			this.Remove(_mapObject.type, (int)_mapObject.key);
		}
		this.mapObjects[(int)_mapObject.type].Add((int)_mapObject.key, _mapObject);
		if (this.ChangedDelegates != null)
		{
			this.ChangedDelegates(_mapObject.type, _mapObject, true);
		}
		if (_mapObject.type == EnumMapObjectType.Entity && !MapObjectManager.entityList.Contains(_mapObject))
		{
			MapObjectManager.entityList.Add(_mapObject);
		}
	}

	// Token: 0x060033E6 RID: 13286 RVA: 0x0014EBB8 File Offset: 0x0014CDB8
	public void Remove(EnumMapObjectType _type, int _key)
	{
		if (this.mapObjects[(int)_type].dict.ContainsKey(_key))
		{
			MapObject mapObject = this.mapObjects[(int)_type].dict[_key];
			if (mapObject.type == EnumMapObjectType.Entity && MapObjectManager.entityList.Contains(mapObject))
			{
				MapObjectManager.entityList.Remove(mapObject);
			}
			this.mapObjects[(int)_type].Remove(_key);
			if (this.ChangedDelegates != null)
			{
				this.ChangedDelegates(_type, mapObject, false);
			}
		}
	}

	// Token: 0x060033E7 RID: 13287 RVA: 0x0014EC40 File Offset: 0x0014CE40
	public void RemoveByPosition(EnumMapObjectType _type, Vector3 _position)
	{
		for (int i = this.mapObjects[(int)_type].list.Count - 1; i >= 0; i--)
		{
			Vector3 position = this.mapObjects[(int)_type].list[i].GetPosition();
			if (position.x == _position.x && position.z == _position.z)
			{
				this.mapObjects[(int)_type].list.RemoveAt(i);
			}
		}
	}

	// Token: 0x060033E8 RID: 13288 RVA: 0x0014ECC0 File Offset: 0x0014CEC0
	public void RemoveByType(EnumMapObjectType _type)
	{
		for (int i = this.mapObjects[(int)_type].list.Count - 1; i >= 0; i--)
		{
			if (this.mapObjects[(int)_type].list[i].type == _type)
			{
				this.mapObjects[(int)_type].list.RemoveAt(i);
			}
		}
	}

	// Token: 0x060033E9 RID: 13289 RVA: 0x0014ED26 File Offset: 0x0014CF26
	public void Clear()
	{
		this.mapObjects.Clear();
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x0014ED33 File Offset: 0x0014CF33
	public List<MapObject> GetList(EnumMapObjectType _type)
	{
		return this.mapObjects[(int)_type].list;
	}

	// Token: 0x04002921 RID: 10529
	[PublicizedFrom(EAccessModifier.Private)]
	public List<DictionaryList<int, MapObject>> mapObjects = new List<DictionaryList<int, MapObject>>();

	// Token: 0x04002923 RID: 10531
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<MapObject> entityList = new List<MapObject>();

	// Token: 0x0200063B RID: 1595
	// (Invoke) Token: 0x060033ED RID: 13293
	public delegate void MapObjectListChangedDelegate(EnumMapObjectType _type, MapObject _mapObject, bool _bAdded);
}
