using System;
using UnityEngine.Scripting;

// Token: 0x020007F5 RID: 2037
[Preserve]
public class NetPackageEntitySetPartActive : NetPackage
{
	// Token: 0x06003C1B RID: 15387 RVA: 0x00182164 File Offset: 0x00180364
	public NetPackageEntitySetPartActive Setup(Entity entity, string partName, bool active)
	{
		this.id = entity.entityId;
		this.active = active;
		this.partName = partName;
		return this;
	}

	// Token: 0x06003C1C RID: 15388 RVA: 0x00182181 File Offset: 0x00180381
	public override void read(PooledBinaryReader _br)
	{
		this.id = _br.ReadInt32();
		this.active = _br.ReadBoolean();
		this.partName = _br.ReadString();
	}

	// Token: 0x06003C1D RID: 15389 RVA: 0x001821A7 File Offset: 0x001803A7
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.id);
		_bw.Write(this.active);
		_bw.Write(this.partName ?? "");
	}

	// Token: 0x06003C1E RID: 15390 RVA: 0x001821E0 File Offset: 0x001803E0
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		Entity entity = _world.GetEntity(this.id);
		if (entity == null)
		{
			Log.Out("Discarding " + base.GetType().Name);
			return;
		}
		if (string.IsNullOrEmpty(this.partName))
		{
			Log.Out("Discarding " + base.GetType().Name + " unexpected no part name");
			return;
		}
		entity.SetTransformActive(this.partName, this.active);
	}

	// Token: 0x040030DC RID: 12508
	[PublicizedFrom(EAccessModifier.Private)]
	public int id;

	// Token: 0x040030DD RID: 12509
	[PublicizedFrom(EAccessModifier.Private)]
	public bool active;

	// Token: 0x040030DE RID: 12510
	[PublicizedFrom(EAccessModifier.Private)]
	public string partName;
}
