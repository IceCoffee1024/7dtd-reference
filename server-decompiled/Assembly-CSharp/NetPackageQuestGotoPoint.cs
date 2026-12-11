using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000846 RID: 2118
[Preserve]
public class NetPackageQuestGotoPoint : NetPackage
{
	// Token: 0x06003DC8 RID: 15816 RVA: 0x00188E38 File Offset: 0x00187038
	public NetPackageQuestGotoPoint Setup(int _traderId, int _playerId, FastTags<TagGroup.Global> _questTags, int _questCode, NetPackageQuestGotoPoint.QuestGotoTypes _gotoType, byte _difficulty, int posX = 0, int posZ = -1, float sizeX = 0f, float sizeY = 0f, float sizeZ = 0f, float offset = -1f, BiomeFilterTypes _biomeFilterType = BiomeFilterTypes.SameBiome, string _biomeFilter = "")
	{
		this.traderId = _traderId;
		this.playerId = _playerId;
		this.questCode = _questCode;
		this.GotoType = _gotoType;
		this.questTags = _questTags;
		this.position = new Vector2((float)posX, (float)posZ);
		this.size = new Vector3(sizeX, sizeY, sizeZ);
		this.difficulty = _difficulty;
		this.biomeFilterType = _biomeFilterType;
		this.biomeFilter = _biomeFilter;
		return this;
	}

	// Token: 0x06003DC9 RID: 15817 RVA: 0x00188EA8 File Offset: 0x001870A8
	public override void read(PooledBinaryReader _br)
	{
		this.playerId = _br.ReadInt32();
		this.questCode = _br.ReadInt32();
		this.GotoType = (NetPackageQuestGotoPoint.QuestGotoTypes)_br.ReadByte();
		this.questTags = FastTags<TagGroup.Global>.Parse(_br.ReadString());
		this.position = new Vector2((float)_br.ReadInt32(), (float)_br.ReadInt32());
		this.size = StreamUtils.ReadVector3(_br);
		this.difficulty = _br.ReadByte();
		this.biomeFilterType = (BiomeFilterTypes)_br.ReadByte();
		this.biomeFilter = _br.ReadString();
	}

	// Token: 0x06003DCA RID: 15818 RVA: 0x00188F34 File Offset: 0x00187134
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.playerId);
		_bw.Write(this.questCode);
		_bw.Write((byte)this.GotoType);
		_bw.Write(this.questTags.ToString());
		_bw.Write((int)this.position.x);
		_bw.Write((int)this.position.y);
		StreamUtils.Write(_bw, this.size);
		_bw.Write(this.difficulty);
		_bw.Write((byte)this.biomeFilterType);
		_bw.Write(this.biomeFilter);
	}

	// Token: 0x06003DCB RID: 15819 RVA: 0x00188FDC File Offset: 0x001871DC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			for (int i = 0; i < 5; i++)
			{
				EntityAlive entityAlive = GameManager.Instance.World.GetEntity(this.playerId) as EntityAlive;
				PrefabInstance prefabInstance = null;
				if (this.GotoType == NetPackageQuestGotoPoint.QuestGotoTypes.Trader)
				{
					prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().GetClosestPOIToWorldPos(this.questTags, new Vector2(entityAlive.position.x, entityAlive.position.z), null, -1, false, this.biomeFilterType, this.biomeFilter, "");
					if (prefabInstance == null)
					{
						prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().GetClosestPOIToWorldPos(this.questTags, new Vector2(entityAlive.position.x, entityAlive.position.z), null, -1, false, BiomeFilterTypes.SameBiome, "", "");
					}
				}
				else if (this.GotoType == NetPackageQuestGotoPoint.QuestGotoTypes.Closest)
				{
					prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().GetClosestPOIToWorldPos(this.questTags, new Vector2(entityAlive.position.x, entityAlive.position.z), null, -1, false, BiomeFilterTypes.SameBiome, "", "");
				}
				else if (this.GotoType == NetPackageQuestGotoPoint.QuestGotoTypes.RandomPOI)
				{
					prefabInstance = DynamicPrefabDecorator.GetRandomPOINearWorldPos(new Vector2(entityAlive.position.x, entityAlive.position.z), 100, 50000000, this.questTags, this.difficulty, null, -1, BiomeFilterTypes.SameBiome, "");
				}
				new Vector2((float)prefabInstance.boundingBoxPosition.x + (float)prefabInstance.boundingBoxSize.x / 2f, (float)prefabInstance.boundingBoxPosition.z + (float)prefabInstance.boundingBoxSize.z / 2f);
				if (prefabInstance != null)
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestGotoPoint>().Setup(this.traderId, this.playerId, this.questTags, this.questCode, this.GotoType, this.difficulty, prefabInstance.boundingBoxPosition.x, prefabInstance.boundingBoxPosition.z, (float)prefabInstance.boundingBoxSize.x, (float)prefabInstance.boundingBoxSize.y, (float)prefabInstance.boundingBoxSize.z, -1f, BiomeFilterTypes.SameBiome, ""), false, this.playerId, -1, -1, null, 192, false);
					return;
				}
			}
			return;
		}
		EntityPlayer primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		Quest quest = primaryPlayer.QuestJournal.FindActiveQuest(this.questCode);
		if (quest != null)
		{
			for (int j = 0; j < quest.Objectives.Count; j++)
			{
				if (quest.Objectives[j] is ObjectiveGoto && this.GotoType == NetPackageQuestGotoPoint.QuestGotoTypes.Trader)
				{
					((ObjectiveGoto)quest.Objectives[j]).FinalizePoint(new Vector3(this.position.x, primaryPlayer.position.y, this.position.y), this.size);
				}
				else if (quest.Objectives[j] is ObjectiveClosestPOIGoto && this.GotoType == NetPackageQuestGotoPoint.QuestGotoTypes.Closest)
				{
					((ObjectiveClosestPOIGoto)quest.Objectives[j]).FinalizePoint(new Vector3(this.position.x, primaryPlayer.position.y, this.position.y), this.size);
				}
				else if (quest.Objectives[j] is ObjectiveRandomPOIGoto && this.GotoType == NetPackageQuestGotoPoint.QuestGotoTypes.RandomPOI)
				{
					((ObjectiveRandomPOIGoto)quest.Objectives[j]).FinalizePoint(new Vector3(this.position.x, primaryPlayer.position.y, this.position.y), this.size);
				}
			}
		}
	}

	// Token: 0x0400322E RID: 12846
	[PublicizedFrom(EAccessModifier.Private)]
	public int traderId;

	// Token: 0x0400322F RID: 12847
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;

	// Token: 0x04003230 RID: 12848
	[PublicizedFrom(EAccessModifier.Private)]
	public int questCode;

	// Token: 0x04003231 RID: 12849
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global> questTags;

	// Token: 0x04003232 RID: 12850
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 position;

	// Token: 0x04003233 RID: 12851
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 size;

	// Token: 0x04003234 RID: 12852
	[PublicizedFrom(EAccessModifier.Private)]
	public byte difficulty;

	// Token: 0x04003235 RID: 12853
	public NetPackageQuestGotoPoint.QuestGotoTypes GotoType;

	// Token: 0x04003236 RID: 12854
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeFilterTypes biomeFilterType = BiomeFilterTypes.SameBiome;

	// Token: 0x04003237 RID: 12855
	[PublicizedFrom(EAccessModifier.Private)]
	public string biomeFilter;

	// Token: 0x02000847 RID: 2119
	public enum QuestGotoTypes
	{
		// Token: 0x04003239 RID: 12857
		Trader,
		// Token: 0x0400323A RID: 12858
		Closest,
		// Token: 0x0400323B RID: 12859
		RandomPOI
	}
}
