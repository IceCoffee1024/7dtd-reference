using System;
using UnityEngine.Scripting;

// Token: 0x020007CF RID: 1999
[Preserve]
public class NetPackageDebug : NetPackage
{
	// Token: 0x06003B58 RID: 15192 RVA: 0x0017F7EE File Offset: 0x0017D9EE
	public NetPackageDebug Setup(NetPackageDebug.Type _type, int _entityId = -1, byte[] _data = null)
	{
		this.type = _type;
		this.entityId = _entityId;
		this.data = _data;
		return this;
	}

	// Token: 0x06003B59 RID: 15193 RVA: 0x0017F808 File Offset: 0x0017DA08
	public override void read(PooledBinaryReader _reader)
	{
		this.type = (NetPackageDebug.Type)_reader.ReadInt16();
		this.entityId = _reader.ReadInt32();
		int num = _reader.ReadInt32();
		if (num > 0)
		{
			this.data = _reader.ReadBytes(num);
		}
	}

	// Token: 0x06003B5A RID: 15194 RVA: 0x0017F848 File Offset: 0x0017DA48
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((short)this.type);
		_writer.Write(this.entityId);
		if (this.data == null || this.data.Length == 0)
		{
			_writer.Write(0);
			return;
		}
		_writer.Write(this.data.Length);
		_writer.Write(this.data);
	}

	// Token: 0x06003B5B RID: 15195 RVA: 0x0017F8A8 File Offset: 0x0017DAA8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		switch (this.type)
		{
		case NetPackageDebug.Type.AILatency:
			AIDirector.DebugReceiveLatency(this.entityId, this.data);
			return;
		case NetPackageDebug.Type.AILatencyClientOff:
			AIDirector.DebugLatencyOff();
			return;
		case NetPackageDebug.Type.AINameInfo:
			AIDirector.DebugReceiveNameInfo(this.entityId, this.data);
			return;
		case NetPackageDebug.Type.AINameInfoClientOff:
			EntityAlive.SetupAllDebugNameHUDs(false);
			return;
		case NetPackageDebug.Type.AINameInfoServerToggle:
			AIDirector.DebugToggleSendNameInfo(base.Sender.entityId);
			return;
		default:
			return;
		}
	}

	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x06003B5C RID: 15196 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.Both;
		}
	}

	// Token: 0x0400305A RID: 12378
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageDebug.Type type;

	// Token: 0x0400305B RID: 12379
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x0400305C RID: 12380
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;

	// Token: 0x020007D0 RID: 2000
	public enum Type
	{
		// Token: 0x0400305E RID: 12382
		AILatency,
		// Token: 0x0400305F RID: 12383
		AILatencyClientOff,
		// Token: 0x04003060 RID: 12384
		AINameInfo,
		// Token: 0x04003061 RID: 12385
		AINameInfoClientOff,
		// Token: 0x04003062 RID: 12386
		AINameInfoServerToggle
	}
}
