using System;
using System.Collections.Generic;

// Token: 0x0200012B RID: 299
public class BlockTracker
{
	// Token: 0x060007EE RID: 2030 RVA: 0x00037F1B File Offset: 0x0003611B
	public BlockTracker(int _limit)
	{
		this.limit = _limit;
		this.blockLocations = new List<Vector3i>();
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00037F35 File Offset: 0x00036135
	public bool TryAddBlock(Vector3i _position)
	{
		if (this.blockLocations.Contains(_position))
		{
			return true;
		}
		if (this.blockLocations.Count >= this.limit)
		{
			return false;
		}
		this.blockLocations.Add(_position);
		return true;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00037F69 File Offset: 0x00036169
	public bool RemoveBlock(Vector3i _position)
	{
		if (this.blockLocations.Contains(_position))
		{
			this.blockLocations.Remove(_position);
			return true;
		}
		return false;
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00037F89 File Offset: 0x00036189
	public bool CanAdd(Vector3i _position)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return this.blockLocations.Count < this.limit || this.blockLocations.Contains(_position);
		}
		return this.clientAmount < this.limit;
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x00037FC7 File Offset: 0x000361C7
	public void Clear()
	{
		this.blockLocations.Clear();
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00037FD4 File Offset: 0x000361D4
	public void Read(PooledBinaryReader _reader)
	{
		this.blockLocations = new List<Vector3i>();
		int num = _reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			this.blockLocations.Add(new Vector3i(_reader.ReadInt32(), _reader.ReadInt32(), _reader.ReadInt32()));
		}
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x00038024 File Offset: 0x00036224
	public void Write(PooledBinaryWriter _writer)
	{
		_writer.Write(this.blockLocations.Count);
		foreach (Vector3i vector3i in this.blockLocations)
		{
			_writer.Write(vector3i.x);
			_writer.Write(vector3i.y);
			_writer.Write(vector3i.z);
		}
	}

	// Token: 0x04000923 RID: 2339
	public int limit;

	// Token: 0x04000924 RID: 2340
	public List<Vector3i> blockLocations;

	// Token: 0x04000925 RID: 2341
	public int clientAmount;
}
