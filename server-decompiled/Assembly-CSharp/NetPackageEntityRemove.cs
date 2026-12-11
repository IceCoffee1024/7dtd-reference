using System;
using UnityEngine.Scripting;

// Token: 0x020007F3 RID: 2035
[Preserve]
public class NetPackageEntityRemove : NetPackageEntityTargeted
{
	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x06003C0F RID: 15375 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003C10 RID: 15376 RVA: 0x00181EDA File Offset: 0x001800DA
	public NetPackageEntityRemove Setup(int _entityId, EnumRemoveEntityReason _reason)
	{
		base.Setup(_entityId);
		this.reason = (byte)_reason;
		return this;
	}

	// Token: 0x06003C11 RID: 15377 RVA: 0x00181EEC File Offset: 0x001800EC
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.reason = _reader.ReadByte();
	}

	// Token: 0x06003C12 RID: 15378 RVA: 0x00181F01 File Offset: 0x00180101
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.reason);
	}

	// Token: 0x06003C13 RID: 15379 RVA: 0x00181F18 File Offset: 0x00180118
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (_world.GetEntity(this.entityId) == null)
		{
			Log.Error(string.Format("NetPackageEntityRemove entity {0} missing", this.entityId));
		}
		_world.RemoveEntity(this.entityId, (EnumRemoveEntityReason)this.reason);
	}

	// Token: 0x040030D8 RID: 12504
	[PublicizedFrom(EAccessModifier.Private)]
	public byte reason;
}
