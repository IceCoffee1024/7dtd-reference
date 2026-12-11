using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000818 RID: 2072
[Preserve]
public class NetPackageMapChunks : NetPackage
{
	// Token: 0x17000679 RID: 1657
	// (get) Token: 0x06003CD6 RID: 15574 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override int Channel
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700067A RID: 1658
	// (get) Token: 0x06003CD7 RID: 15575 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700067B RID: 1659
	// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003CD9 RID: 15577 RVA: 0x00184D89 File Offset: 0x00182F89
	public NetPackageMapChunks Setup(int _entityId, List<int> _chunks, List<ushort[]> _mapPieces)
	{
		this.entityId = _entityId;
		this.chunks = new List<int>(_chunks);
		this.mapPieces = new List<ushort[]>(_mapPieces);
		return this;
	}

	// Token: 0x06003CDA RID: 15578 RVA: 0x00184DAC File Offset: 0x00182FAC
	public override void read(PooledBinaryReader _reader)
	{
		this.chunks = new List<int>();
		this.mapPieces = new List<ushort[]>();
		this.entityId = _reader.ReadInt32();
		int num = (int)_reader.ReadUInt16();
		for (int i = 0; i < num; i++)
		{
			this.chunks.Add(_reader.ReadInt32());
			ushort[] array = new ushort[256];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = _reader.ReadUInt16();
			}
			this.mapPieces.Add(array);
		}
	}

	// Token: 0x06003CDB RID: 15579 RVA: 0x00184E30 File Offset: 0x00183030
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		bool flag = true;
		ushort num = (ushort)this.chunks.Count;
		long position = _writer.BaseStream.Position;
		_writer.Write(num);
		for (int i = 0; i < this.chunks.Count; i++)
		{
			ushort[] array = this.mapPieces[i];
			if (array.Length != 256)
			{
				Log.Warning("Player map data for entityid {0} of invalid size {1}", new object[] { this.entityId, array.Length });
				num -= 1;
				flag = false;
			}
			else
			{
				_writer.Write(this.chunks[i]);
				for (int j = 0; j < array.Length; j++)
				{
					_writer.Write(array[j]);
				}
			}
		}
		if (!flag)
		{
			long position2 = _writer.BaseStream.Position;
			_writer.BaseStream.Position = position;
			_writer.Write(num);
			_writer.BaseStream.Position = position2;
		}
	}

	// Token: 0x06003CDC RID: 15580 RVA: 0x00184F3C File Offset: 0x0018313C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayer entityPlayer = _world.GetEntity(this.entityId) as EntityPlayer;
		if (entityPlayer != null && entityPlayer.ChunkObserver.mapDatabase != null)
		{
			entityPlayer.ChunkObserver.mapDatabase.Add(this.chunks, this.mapPieces);
		}
	}

	// Token: 0x04003167 RID: 12647
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x04003168 RID: 12648
	[PublicizedFrom(EAccessModifier.Private)]
	public List<int> chunks;

	// Token: 0x04003169 RID: 12649
	[PublicizedFrom(EAccessModifier.Private)]
	public List<ushort[]> mapPieces;
}
