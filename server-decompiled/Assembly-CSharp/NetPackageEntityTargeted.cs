using System;
using UnityEngine.Scripting;

// Token: 0x020007FB RID: 2043
[Preserve]
public abstract class NetPackageEntityTargeted : NetPackage
{
	// Token: 0x06003C3B RID: 15419 RVA: 0x0018286A File Offset: 0x00180A6A
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Setup(int _entityId)
	{
		this.entityId = _entityId;
	}

	// Token: 0x06003C3C RID: 15420 RVA: 0x00182873 File Offset: 0x00180A73
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
	}

	// Token: 0x06003C3D RID: 15421 RVA: 0x00182881 File Offset: 0x00180A81
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
	}

	// Token: 0x06003C3E RID: 15422 RVA: 0x00182898 File Offset: 0x00180A98
	public override bool ShouldProcess(World _world, GameManager _callbacks)
	{
		return _world == null || (_world.netEntityPackageQueue == null || _world.entityAsyncManager == null) || (!_world.netEntityPackageQueue.HasPackagesForEntity(this.entityId) && !_world.entityAsyncManager.IsEntityPending(this.entityId));
	}

	// Token: 0x06003C3F RID: 15423 RVA: 0x001828E5 File Offset: 0x00180AE5
	public override void HandleSkipped(World _world, GameManager _callbacks)
	{
		_world.netEntityPackageQueue.EnqueueNetPackageForEntity(this.entityId, this);
	}

	// Token: 0x06003C40 RID: 15424 RVA: 0x0005F95C File Offset: 0x0005DB5C
	[PublicizedFrom(EAccessModifier.Protected)]
	public NetPackageEntityTargeted()
	{
	}

	// Token: 0x040030EE RID: 12526
	[PublicizedFrom(EAccessModifier.Protected)]
	public int entityId;
}
