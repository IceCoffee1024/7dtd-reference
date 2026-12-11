using System;
using UnityEngine.Scripting;

// Token: 0x020007BD RID: 1981
[Preserve]
public class NetPackageBlockTrigger : NetPackage
{
	// Token: 0x06003AF7 RID: 15095 RVA: 0x0017DEF6 File Offset: 0x0017C0F6
	public NetPackageBlockTrigger Setup(Vector3i _blockPos, BlockValue _blockValue)
	{
		this.blockPos = _blockPos;
		this.blockValue = _blockValue;
		return this;
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x0017DF07 File Offset: 0x0017C107
	public override void read(PooledBinaryReader _br)
	{
		this.blockPos = StreamUtils.ReadVector3i(_br);
		this.blockValue = new BlockValue(_br.ReadUInt32());
	}

	// Token: 0x06003AF9 RID: 15097 RVA: 0x0017DF26 File Offset: 0x0017C126
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		StreamUtils.Write(_bw, this.blockPos);
		_bw.Write(this.blockValue.rawData);
	}

	// Token: 0x06003AFA RID: 15098 RVA: 0x0017DF4C File Offset: 0x0017C14C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (base.Sender.bAttachedToEntity)
		{
			EntityPlayer entityPlayer = _world.GetEntity(base.Sender.entityId) as EntityPlayer;
			this.blockValue.Block.HandleTrigger(entityPlayer, _world, this.blockPos, this.blockValue);
		}
	}

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x06003AFB RID: 15099 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x04002FFE RID: 12286
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i blockPos;

	// Token: 0x04002FFF RID: 12287
	[PublicizedFrom(EAccessModifier.Private)]
	public BlockValue blockValue;
}
