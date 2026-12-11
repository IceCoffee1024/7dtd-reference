using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000839 RID: 2105
[Preserve]
public class NetPackagePlayerQuestPositions : NetPackage
{
	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x06003D7B RID: 15739 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003D7C RID: 15740 RVA: 0x001878BD File Offset: 0x00185ABD
	public NetPackagePlayerQuestPositions Setup(int entityId, PersistentPlayerData ppd)
	{
		this.entityId = entityId;
		this.questPositions = new List<QuestPositionData>(ppd.QuestPositions);
		return this;
	}

	// Token: 0x06003D7D RID: 15741 RVA: 0x001878D8 File Offset: 0x00185AD8
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
		this.questPositions = new List<QuestPositionData>();
		int num = _reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			this.questPositions.Add(QuestPositionData.Read(_reader));
		}
	}

	// Token: 0x06003D7E RID: 15742 RVA: 0x00187920 File Offset: 0x00185B20
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		_writer.Write(this.questPositions.Count);
		foreach (QuestPositionData questPositionData in this.questPositions)
		{
			questPositionData.Write(_writer);
		}
	}

	// Token: 0x06003D7F RID: 15743 RVA: 0x00187998 File Offset: 0x00185B98
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!base.ValidEntityIdForSender(this.entityId, false))
		{
			return;
		}
		PersistentPlayerData playerDataFromEntityID = GameManager.Instance.persistentPlayers.GetPlayerDataFromEntityID(this.entityId);
		if (playerDataFromEntityID != null)
		{
			playerDataFromEntityID.QuestPositions.Clear();
			playerDataFromEntityID.QuestPositions.AddRange(this.questPositions);
		}
	}

	// Token: 0x040031EF RID: 12783
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x040031F0 RID: 12784
	[PublicizedFrom(EAccessModifier.Private)]
	public List<QuestPositionData> questPositions;
}
