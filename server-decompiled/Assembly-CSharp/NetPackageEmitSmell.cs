using System;
using UnityEngine.Scripting;

// Token: 0x020007DF RID: 2015
[Preserve]
public class NetPackageEmitSmell : NetPackage
{
	// Token: 0x06003BA3 RID: 15267 RVA: 0x001807C3 File Offset: 0x0017E9C3
	public NetPackageEmitSmell Setup(int entityId, string smellName)
	{
		this.EntityId = entityId;
		this.SmellName = smellName;
		return this;
	}

	// Token: 0x06003BA4 RID: 15268 RVA: 0x001807D4 File Offset: 0x0017E9D4
	public override void read(PooledBinaryReader _reader)
	{
		this.EntityId = _reader.ReadInt32();
		this.SmellName = _reader.ReadString();
		if (string.IsNullOrEmpty(this.SmellName))
		{
			this.SmellName = null;
		}
	}

	// Token: 0x06003BA5 RID: 15269 RVA: 0x00180802 File Offset: 0x0017EA02
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.EntityId);
		_writer.Write((this.SmellName != null) ? this.SmellName : "");
	}

	// Token: 0x06003BA6 RID: 15270 RVA: 0x000027FC File Offset: 0x000009FC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
	}

	// Token: 0x04003091 RID: 12433
	public int EntityId;

	// Token: 0x04003092 RID: 12434
	public string SmellName;
}
