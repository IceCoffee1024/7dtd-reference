using System;
using UnityEngine.Scripting;

// Token: 0x02000861 RID: 2145
[Preserve]
public class NetPackageSimpleRPC : NetPackage
{
	// Token: 0x06003E44 RID: 15940 RVA: 0x0018BAF4 File Offset: 0x00189CF4
	public NetPackageSimpleRPC Setup(int _entityId, SimpleRPCType _type)
	{
		this.entityId = _entityId;
		this.type = _type;
		return this;
	}

	// Token: 0x06003E45 RID: 15941 RVA: 0x0018BB05 File Offset: 0x00189D05
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
		this.type = (SimpleRPCType)_reader.ReadByte();
	}

	// Token: 0x06003E46 RID: 15942 RVA: 0x0018BB1F File Offset: 0x00189D1F
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		_writer.Write((byte)this.type);
	}

	// Token: 0x06003E47 RID: 15943 RVA: 0x0018BB40 File Offset: 0x00189D40
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!base.ValidEntityIdForSender(this.entityId, false))
		{
			return;
		}
		_callbacks.SimpleRPC(this.entityId, this.type, true, _world.IsRemote());
	}

	// Token: 0x040032A4 RID: 12964
	public int entityId;

	// Token: 0x040032A5 RID: 12965
	public SimpleRPCType type;
}
