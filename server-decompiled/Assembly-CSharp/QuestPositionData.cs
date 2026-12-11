using System;

// Token: 0x02000901 RID: 2305
public class QuestPositionData
{
	// Token: 0x0600422B RID: 16939 RVA: 0x0000640C File Offset: 0x0000460C
	public QuestPositionData()
	{
	}

	// Token: 0x0600422C RID: 16940 RVA: 0x0019F706 File Offset: 0x0019D906
	public QuestPositionData(int questCode, Quest.PositionDataTypes positionDataType, Vector3i blockPosition)
	{
		this.questCode = questCode;
		this.positionDataType = positionDataType;
		this.blockPosition = blockPosition;
	}

	// Token: 0x0600422D RID: 16941 RVA: 0x0019F723 File Offset: 0x0019D923
	public static QuestPositionData Read(PooledBinaryReader reader)
	{
		return new QuestPositionData
		{
			questCode = reader.ReadInt32(),
			positionDataType = (Quest.PositionDataTypes)reader.ReadInt32(),
			blockPosition = StreamUtils.ReadVector3i(reader)
		};
	}

	// Token: 0x0600422E RID: 16942 RVA: 0x0019F74E File Offset: 0x0019D94E
	public void Write(PooledBinaryWriter writer)
	{
		writer.Write(this.questCode);
		writer.Write((int)this.positionDataType);
		StreamUtils.Write(writer, this.blockPosition);
	}

	// Token: 0x040035E2 RID: 13794
	public int questCode;

	// Token: 0x040035E3 RID: 13795
	public Quest.PositionDataTypes positionDataType;

	// Token: 0x040035E4 RID: 13796
	public Vector3i blockPosition;
}
