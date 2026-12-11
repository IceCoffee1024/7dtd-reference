using System;

// Token: 0x02000B0E RID: 2830
public abstract class SpawnManagerAbstract
{
	// Token: 0x060053D5 RID: 21461 RVA: 0x0020310A File Offset: 0x0020130A
	public SpawnManagerAbstract(World _world)
	{
		this.world = _world;
	}

	// Token: 0x060053D6 RID: 21462
	public abstract void Update(string _spawnerName, bool _bSpawnEnemyEntities, object _userData);

	// Token: 0x040041AE RID: 16814
	[PublicizedFrom(EAccessModifier.Protected)]
	public World world;
}
