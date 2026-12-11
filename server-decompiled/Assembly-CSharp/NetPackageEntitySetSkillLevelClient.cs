using System;
using UnityEngine.Scripting;

// Token: 0x020007E1 RID: 2017
[Preserve]
public class NetPackageEntitySetSkillLevelClient : NetPackage
{
	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x06003BAE RID: 15278 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BAF RID: 15279 RVA: 0x00180977 File Offset: 0x0017EB77
	public NetPackageEntitySetSkillLevelClient Setup(int _entityId, string _skill, int _level)
	{
		this.entityId = _entityId;
		this.skill = _skill;
		this.level = _level;
		return this;
	}

	// Token: 0x06003BB0 RID: 15280 RVA: 0x0018098F File Offset: 0x0017EB8F
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
		this.skill = _reader.ReadString();
		this.level = _reader.ReadInt32();
	}

	// Token: 0x06003BB1 RID: 15281 RVA: 0x001809B5 File Offset: 0x0017EBB5
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		_writer.Write(this.skill);
		_writer.Write(this.level);
	}

	// Token: 0x06003BB2 RID: 15282 RVA: 0x001809E4 File Offset: 0x0017EBE4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayer entityPlayer = (EntityPlayer)_world.GetEntity(this.entityId);
		if (entityPlayer != null)
		{
			entityPlayer.Progression.GetProgressionValue(this.skill).Level = this.level;
		}
	}

	// Token: 0x04003098 RID: 12440
	[PublicizedFrom(EAccessModifier.Protected)]
	public int entityId;

	// Token: 0x04003099 RID: 12441
	[PublicizedFrom(EAccessModifier.Protected)]
	public string skill;

	// Token: 0x0400309A RID: 12442
	[PublicizedFrom(EAccessModifier.Protected)]
	public int level;
}
