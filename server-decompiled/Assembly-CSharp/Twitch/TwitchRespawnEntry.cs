using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x020018CD RID: 6349
	public class TwitchRespawnEntry
	{
		// Token: 0x0600C384 RID: 50052 RVA: 0x0047FA7A File Offset: 0x0047DC7A
		public TwitchRespawnEntry(string username, int respawnsLeft, EntityPlayer target, TwitchAction action)
		{
			this.UserName = username;
			this.Target = target;
			this.Action = action;
			this.RespawnsLeft = respawnsLeft;
		}

		// Token: 0x0600C385 RID: 50053 RVA: 0x0047FAB5 File Offset: 0x0047DCB5
		public bool CheckRespawn(string username, EntityPlayer target, TwitchAction action)
		{
			return this.UserName == username && this.Target == target && this.Action == action;
		}

		// Token: 0x0600C386 RID: 50054 RVA: 0x0047FAE0 File Offset: 0x0047DCE0
		public bool RemoveSpawnedEntry(int entityID, bool checkForRemove)
		{
			bool flag = false;
			for (int i = this.SpawnedEntities.Count - 1; i >= 0; i--)
			{
				if (this.SpawnedEntities[i] == entityID)
				{
					flag = true;
					this.SpawnedEntities.RemoveAt(i);
				}
			}
			if (checkForRemove)
			{
				this.CheckReadyForRemove();
			}
			return flag;
		}

		// Token: 0x0600C387 RID: 50055 RVA: 0x0047FB30 File Offset: 0x0047DD30
		public bool RemoveSpawnedBlock(Vector3i pos, bool checkForRemove)
		{
			bool flag = false;
			for (int i = this.SpawnedBlocks.Count - 1; i >= 0; i--)
			{
				if (this.SpawnedBlocks[i] == pos)
				{
					flag = true;
					this.SpawnedBlocks.RemoveAt(i);
				}
			}
			if (checkForRemove)
			{
				this.CheckReadyForRemove();
			}
			return flag;
		}

		// Token: 0x0600C388 RID: 50056 RVA: 0x0047FB84 File Offset: 0x0047DD84
		public bool RemoveAllSpawnedBlock(bool checkForRemove)
		{
			bool flag = false;
			if (this.SpawnedBlocks.Count > 0)
			{
				flag = true;
				this.SpawnedBlocks.Clear();
			}
			if (checkForRemove)
			{
				this.CheckReadyForRemove();
			}
			return flag;
		}

		// Token: 0x0600C389 RID: 50057 RVA: 0x0047FBB8 File Offset: 0x0047DDB8
		public void CheckReadyForRemove()
		{
			TwitchAction.RespawnCountTypes respawnCountType = this.Action.RespawnCountType;
			if (respawnCountType == TwitchAction.RespawnCountTypes.SpawnsOnly)
			{
				this.ReadyForRemove = this.SpawnedEntities.Count == 0;
				return;
			}
			if (respawnCountType == TwitchAction.RespawnCountTypes.BlocksOnly)
			{
				this.ReadyForRemove = this.SpawnedBlocks.Count == 0;
				return;
			}
			this.ReadyForRemove = this.SpawnedEntities.Count == 0 && this.SpawnedBlocks.Count == 0;
		}

		// Token: 0x0600C38A RID: 50058 RVA: 0x0047FC28 File Offset: 0x0047DE28
		public TwitchActionEntry RespawnAction()
		{
			TwitchActionEntry twitchActionEntry = this.Action.SetupActionEntry();
			twitchActionEntry.UserName = this.UserName;
			twitchActionEntry.Target = this.Target;
			twitchActionEntry.Action = this.Action;
			twitchActionEntry.IsRespawn = true;
			twitchActionEntry.IsBitAction = this.Action.PointType == TwitchAction.PointTypes.Bits;
			this.RespawnsLeft--;
			this.NeedsRespawn = false;
			if (this.RespawnsLeft <= 0)
			{
				this.ReadyForRemove = true;
			}
			return twitchActionEntry;
		}

		// Token: 0x0600C38B RID: 50059 RVA: 0x0047FCA4 File Offset: 0x0047DEA4
		public bool CanRespawn(TwitchManager tm)
		{
			return this.NeedsRespawn && tm.CheckCanRespawnEvent(this.Target);
		}

		// Token: 0x04009361 RID: 37729
		public string UserName;

		// Token: 0x04009362 RID: 37730
		public EntityPlayer Target;

		// Token: 0x04009363 RID: 37731
		public TwitchAction Action;

		// Token: 0x04009364 RID: 37732
		public int RespawnsLeft;

		// Token: 0x04009365 RID: 37733
		public bool NeedsRespawn;

		// Token: 0x04009366 RID: 37734
		public bool ReadyForRemove;

		// Token: 0x04009367 RID: 37735
		public List<int> SpawnedEntities = new List<int>();

		// Token: 0x04009368 RID: 37736
		public List<Vector3i> SpawnedBlocks = new List<Vector3i>();
	}
}
