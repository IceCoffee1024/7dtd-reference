using System;
using UnityEngine.Scripting;

// Token: 0x02000825 RID: 2085
[Preserve]
public class NetPackageParticleEffect : NetPackage
{
	// Token: 0x06003D18 RID: 15640 RVA: 0x001860B6 File Offset: 0x001842B6
	public NetPackageParticleEffect Setup(ParticleEffect _pe, int _entityThatCausedIt, bool _forceCreation = false, bool _worldSpawn = false)
	{
		this.pe = _pe;
		this.entityThatCausedIt = _entityThatCausedIt;
		this.worldSpawn = _worldSpawn;
		this.forceCreation = _forceCreation;
		return this;
	}

	// Token: 0x06003D19 RID: 15641 RVA: 0x001860D6 File Offset: 0x001842D6
	public override void read(PooledBinaryReader _br)
	{
		this.pe = new ParticleEffect();
		this.pe.Read(_br);
		this.entityThatCausedIt = _br.ReadInt32();
		this.forceCreation = _br.ReadBoolean();
		this.worldSpawn = _br.ReadBoolean();
	}

	// Token: 0x06003D1A RID: 15642 RVA: 0x00186113 File Offset: 0x00184313
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		this.pe.Write(_bw);
		_bw.Write(this.entityThatCausedIt);
		_bw.Write(this.forceCreation);
		_bw.Write(this.worldSpawn);
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x0018614C File Offset: 0x0018434C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!_world.IsRemote())
		{
			_world.GetGameManager().SpawnParticleEffectServer(this.pe, this.entityThatCausedIt, this.forceCreation, this.worldSpawn);
			return;
		}
		_world.GetGameManager().SpawnParticleEffectClient(this.pe, this.entityThatCausedIt, this.forceCreation, this.worldSpawn);
	}

	// Token: 0x040031A5 RID: 12709
	[PublicizedFrom(EAccessModifier.Private)]
	public ParticleEffect pe;

	// Token: 0x040031A6 RID: 12710
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityThatCausedIt;

	// Token: 0x040031A7 RID: 12711
	[PublicizedFrom(EAccessModifier.Private)]
	public bool forceCreation;

	// Token: 0x040031A8 RID: 12712
	[PublicizedFrom(EAccessModifier.Private)]
	public bool worldSpawn;
}
