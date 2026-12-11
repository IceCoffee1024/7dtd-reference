using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200087D RID: 2173
[Preserve]
public class NetPackageWorldAreas : NetPackage
{
	// Token: 0x06003ED6 RID: 16086 RVA: 0x0018E04D File Offset: 0x0018C24D
	public NetPackageWorldAreas Setup(List<TraderArea> _list)
	{
		this.traders = _list;
		return this;
	}

	// Token: 0x06003ED7 RID: 16087 RVA: 0x0018E058 File Offset: 0x0018C258
	public override void read(PooledBinaryReader _reader)
	{
		_reader.ReadByte();
		int num = (int)_reader.ReadInt16();
		this.traders = new List<TraderArea>();
		for (int i = 0; i < num; i++)
		{
			TraderArea traderArea = TraderArea.Read(_reader);
			this.traders.Add(traderArea);
		}
	}

	// Token: 0x06003ED8 RID: 16088 RVA: 0x0018E0A0 File Offset: 0x0018C2A0
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(1);
		_writer.Write((short)this.traders.Count);
		for (int i = 0; i < this.traders.Count; i++)
		{
			this.traders[i].Write(_writer);
		}
	}

	// Token: 0x06003ED9 RID: 16089 RVA: 0x0018E0F5 File Offset: 0x0018C2F5
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		World.SetWorldAreas(this.traders);
	}

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x06003EDA RID: 16090 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x040032F8 RID: 13048
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte cVersion = 1;

	// Token: 0x040032F9 RID: 13049
	[PublicizedFrom(EAccessModifier.Private)]
	public List<TraderArea> traders;
}
