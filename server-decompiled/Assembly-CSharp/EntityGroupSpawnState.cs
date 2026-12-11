using System;
using System.Collections.Generic;

// Token: 0x02000AFD RID: 2813
public class EntityGroupSpawnState
{
	// Token: 0x0600538D RID: 21389 RVA: 0x002017FC File Offset: 0x001FF9FC
	public EntityGroupSpawnState(string _sEntityGroupName)
	{
		List<SEntityClassAndProb> list = EntityGroups.list[_sEntityGroupName];
		for (int i = 0; i < list.Count; i++)
		{
			this.state.Add(new EntityGroupSpawnState.State(list[i]));
		}
	}

	// Token: 0x0600538E RID: 21390 RVA: 0x00201850 File Offset: 0x001FFA50
	public int GetRandomFromGroup()
	{
		float randomFloat = GameManager.Instance.World.GetGameRandom().RandomFloat;
		float num = 0f;
		for (int i = 0; i < this.state.Count; i++)
		{
			EntityGroupSpawnState.State state = this.state[i];
			num += state.prob;
			if (randomFloat <= num && state.prob > 0f)
			{
				return state.entityClassId;
			}
		}
		return -1;
	}

	// Token: 0x0600538F RID: 21391 RVA: 0x002018C0 File Offset: 0x001FFAC0
	public void DidSpawn(int _classId)
	{
		for (int i = 0; i < this.state.Count; i++)
		{
			EntityGroupSpawnState.State state = this.state[i];
			if (state.entityClassId == _classId)
			{
				state.numSpawned++;
			}
			this.state[i] = state;
		}
	}

	// Token: 0x0400414A RID: 16714
	[PublicizedFrom(EAccessModifier.Private)]
	public List<EntityGroupSpawnState.State> state = new List<EntityGroupSpawnState.State>();

	// Token: 0x02000AFE RID: 2814
	[PublicizedFrom(EAccessModifier.Private)]
	public struct State
	{
		// Token: 0x06005390 RID: 21392 RVA: 0x00201912 File Offset: 0x001FFB12
		public State(SEntityClassAndProb _src)
		{
			this.entityClassId = _src.entityClassId;
			this.prob = _src.prob;
			this.numSpawned = 0;
		}

		// Token: 0x0400414B RID: 16715
		public readonly int entityClassId;

		// Token: 0x0400414C RID: 16716
		public readonly float prob;

		// Token: 0x0400414D RID: 16717
		public int numSpawned;
	}
}
