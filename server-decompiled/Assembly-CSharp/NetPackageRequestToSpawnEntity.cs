using System;
using UnityEngine.Scripting;

// Token: 0x0200084E RID: 2126
[Preserve]
public class NetPackageRequestToSpawnEntity : NetPackage
{
	// Token: 0x1700069A RID: 1690
	// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003DE9 RID: 15849 RVA: 0x0018A451 File Offset: 0x00188651
	public NetPackageRequestToSpawnEntity Setup(EntityCreationData _es)
	{
		this.ecd = _es;
		return this;
	}

	// Token: 0x06003DEA RID: 15850 RVA: 0x0018A45B File Offset: 0x0018865B
	public override void read(PooledBinaryReader _reader)
	{
		this.ecd = new EntityCreationData();
		this.ecd.read(_reader, StreamModeRead.FromClient);
	}

	// Token: 0x06003DEB RID: 15851 RVA: 0x0018A475 File Offset: 0x00188675
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		this.ecd.write(_writer, StreamModeWrite.ToServer);
	}

	// Token: 0x06003DEC RID: 15852 RVA: 0x0018A48B File Offset: 0x0018868B
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_world.GetGameManager().RequestToSpawnEntityServer(this.ecd);
	}

	// Token: 0x0400326E RID: 12910
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityCreationData ecd;
}
