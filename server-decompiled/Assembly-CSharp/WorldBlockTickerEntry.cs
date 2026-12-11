using System;
using System.IO;

// Token: 0x02000C24 RID: 3108
public class WorldBlockTickerEntry
{
	// Token: 0x06005E37 RID: 24119 RVA: 0x0024D678 File Offset: 0x0024B878
	public WorldBlockTickerEntry(Vector3i _pos, int _id, ulong _scheduledTime)
	{
		long num = WorldBlockTickerEntry.nextTickEntryID;
		WorldBlockTickerEntry.nextTickEntryID = num + 1L;
		this.tickEntryID = num;
		this.worldPos = _pos;
		this.blockID = _id;
		this.scheduledTime = _scheduledTime;
	}

	// Token: 0x06005E38 RID: 24120 RVA: 0x0024D6AC File Offset: 0x0024B8AC
	public static WorldBlockTickerEntry Read(BinaryReader _br, int _chunkX, int _chunkZ, int _version)
	{
		Vector3i vector3i = new Vector3i((int)_br.ReadByte() + _chunkX * 16, (int)_br.ReadByte(), (int)_br.ReadByte() + _chunkZ * 16);
		int num = (int)_br.ReadUInt16();
		ulong num2 = _br.ReadUInt64();
		_br.ReadUInt16();
		return new WorldBlockTickerEntry(vector3i, num, num2);
	}

	// Token: 0x06005E39 RID: 24121 RVA: 0x0024D6F8 File Offset: 0x0024B8F8
	public void Write(BinaryWriter _bw)
	{
		_bw.Write((byte)World.toBlockXZ(this.worldPos.x));
		_bw.Write((byte)this.worldPos.y);
		_bw.Write((byte)World.toBlockXZ(this.worldPos.z));
		_bw.Write((ushort)this.blockID);
		_bw.Write(this.scheduledTime);
		_bw.Write(0);
	}

	// Token: 0x06005E3A RID: 24122 RVA: 0x0024D768 File Offset: 0x0024B968
	public override bool Equals(object _obj)
	{
		WorldBlockTickerEntry worldBlockTickerEntry = _obj as WorldBlockTickerEntry;
		return worldBlockTickerEntry != null && (this.worldPos.Equals(worldBlockTickerEntry.worldPos) && this.blockID == worldBlockTickerEntry.blockID) && worldBlockTickerEntry.tickEntryID == this.tickEntryID;
	}

	// Token: 0x06005E3B RID: 24123 RVA: 0x0024D7B5 File Offset: 0x0024B9B5
	public override int GetHashCode()
	{
		return WorldBlockTickerEntry.ToHashCode(this.worldPos, this.blockID);
	}

	// Token: 0x06005E3C RID: 24124 RVA: 0x0024D7C8 File Offset: 0x0024B9C8
	public static int ToHashCode(Vector3i _pos, int _blockID)
	{
		return (_pos.GetHashCode() * 397) ^ _blockID;
	}

	// Token: 0x06005E3D RID: 24125 RVA: 0x0024D7DF File Offset: 0x0024B9DF
	public long GetChunkKey()
	{
		return WorldChunkCache.MakeChunkKey(World.toChunkXZ(this.worldPos.x), World.toChunkXZ(this.worldPos.z));
	}

	// Token: 0x04004919 RID: 18713
	public readonly Vector3i worldPos;

	// Token: 0x0400491A RID: 18714
	public readonly int blockID;

	// Token: 0x0400491B RID: 18715
	public readonly ulong scheduledTime;

	// Token: 0x0400491C RID: 18716
	[PublicizedFrom(EAccessModifier.Private)]
	public static long nextTickEntryID;

	// Token: 0x0400491D RID: 18717
	public readonly long tickEntryID;
}
