using System;
using UnityEngine.Scripting;

// Token: 0x02000843 RID: 2115
[Preserve]
public class NetPackageQuestEntitySpawn : NetPackage
{
	// Token: 0x06003DB0 RID: 15792 RVA: 0x001882BC File Offset: 0x001864BC
	public NetPackageQuestEntitySpawn Setup(int _entityType, int _entityThatPlaced = -1)
	{
		this.entityType = _entityType;
		this.gamestageGroup = "";
		this.entityIDQuestHolder = _entityThatPlaced;
		return this;
	}

	// Token: 0x06003DB1 RID: 15793 RVA: 0x001882D8 File Offset: 0x001864D8
	public NetPackageQuestEntitySpawn Setup(string _gamestageGroup, int _entityThatPlaced = -1)
	{
		this.entityType = -1;
		this.gamestageGroup = _gamestageGroup;
		this.entityIDQuestHolder = _entityThatPlaced;
		return this;
	}

	// Token: 0x06003DB2 RID: 15794 RVA: 0x001882F0 File Offset: 0x001864F0
	public override void read(PooledBinaryReader _reader)
	{
		this.entityType = _reader.ReadInt32();
		this.gamestageGroup = _reader.ReadString();
		this.entityIDQuestHolder = _reader.ReadInt32();
	}

	// Token: 0x06003DB3 RID: 15795 RVA: 0x00188316 File Offset: 0x00186516
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityType);
		_writer.Write(this.gamestageGroup);
		_writer.Write(this.entityIDQuestHolder);
	}

	// Token: 0x17000697 RID: 1687
	// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003DB5 RID: 15797 RVA: 0x00188344 File Offset: 0x00186544
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (this.entityType == -1)
		{
			EntityPlayer entityPlayer = GameManager.Instance.World.GetEntity(this.entityIDQuestHolder) as EntityPlayer;
			GameStageDefinition gameStage = GameStageDefinition.GetGameStage(this.gamestageGroup);
			this.entityType = EntityGroups.GetRandomFromGroup(gameStage.GetStage(entityPlayer.PartyGameStage).GetSpawnGroup(0).groupName, ref NetPackageQuestEntitySpawn.lastClassId, null);
		}
		QuestActionSpawnEnemy.SpawnQuestEntity(this.entityType, this.entityIDQuestHolder, null);
	}

	// Token: 0x04003208 RID: 12808
	public int entityType = -1;

	// Token: 0x04003209 RID: 12809
	public string gamestageGroup;

	// Token: 0x0400320A RID: 12810
	public ItemValue itemValue;

	// Token: 0x0400320B RID: 12811
	public int entityIDQuestHolder;

	// Token: 0x0400320C RID: 12812
	[PublicizedFrom(EAccessModifier.Private)]
	public static int lastClassId = -1;
}
