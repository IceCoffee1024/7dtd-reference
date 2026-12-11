using System;
using System.Collections.Generic;
using System.Globalization;
using Audio;
using GameEvent.GameEventHelpers;
using SandboxOptions;
using UnityEngine;

// Token: 0x02000536 RID: 1334
public class GameEventManager
{
	// Token: 0x1700049E RID: 1182
	// (get) Token: 0x06002B96 RID: 11158 RVA: 0x00113460 File Offset: 0x00111660
	public static GameEventManager Current
	{
		get
		{
			if (GameEventManager.instance == null)
			{
				GameEventManager.instance = new GameEventManager();
			}
			return GameEventManager.instance;
		}
	}

	// Token: 0x06002B97 RID: 11159 RVA: 0x00113478 File Offset: 0x00111678
	[PublicizedFrom(EAccessModifier.Private)]
	public GameEventManager()
	{
		this.Random = GameRandomManager.Instance.CreateGameRandom();
	}

	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x06002B98 RID: 11160 RVA: 0x00113532 File Offset: 0x00111732
	public static bool HasInstance
	{
		get
		{
			return GameEventManager.instance != null;
		}
	}

	// Token: 0x06002B99 RID: 11161 RVA: 0x0011353C File Offset: 0x0011173C
	public void AddSequence(GameEventActionSequence action)
	{
		if (!GameEventManager.GameEventSequences.ContainsKey(action.Name))
		{
			GameEventManager.GameEventSequences.Add(action.Name, action);
		}
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x00113561 File Offset: 0x00111761
	public void Cleanup()
	{
		this.ClearActions();
		this.GameEventFlags.Clear();
		this.BossGroups.Clear();
		this.CurrentBossGroup = null;
		this.HomerunManager.Cleanup();
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x00113591 File Offset: 0x00111791
	public void ClearActions()
	{
		this.ActionSequenceUpdates.Clear();
		GameEventManager.GameEventSequences.Clear();
		this.CategoryList.Clear();
		this.spawnEntries.Clear();
		this.blockEntries.Clear();
	}

	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x06002B9C RID: 11164 RVA: 0x001135C9 File Offset: 0x001117C9
	// (set) Token: 0x06002B9D RID: 11165 RVA: 0x001135D4 File Offset: 0x001117D4
	public BossGroup CurrentBossGroup
	{
		get
		{
			return this.currentBossGroup;
		}
		set
		{
			if (this.currentBossGroup == value)
			{
				return;
			}
			if (this.currentBossGroup != null)
			{
				this.currentBossGroup.IsCurrent = false;
				this.currentBossGroup.RemoveNavObjects();
				if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
				{
					this.currentBossGroup.MinionEntities = null;
				}
			}
			this.currentBossGroup = value;
			if (this.currentBossGroup != null)
			{
				this.currentBossGroup.IsCurrent = true;
				this.currentBossGroup.RequestStatRefresh();
				this.currentBossGroup.AddNavObjects();
			}
		}
	}

	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x06002B9E RID: 11166 RVA: 0x00113653 File Offset: 0x00111853
	public int CurrentCount
	{
		get
		{
			return this.spawnEntries.Count + this.ReservedCount;
		}
	}

	// Token: 0x06002B9F RID: 11167 RVA: 0x00113667 File Offset: 0x00111867
	public GameEventActionSequence.TargetTypes GetTargetType(string gameEventName)
	{
		if (GameEventManager.GameEventSequences.ContainsKey(gameEventName))
		{
			return GameEventManager.GameEventSequences[gameEventName].TargetType;
		}
		return GameEventActionSequence.TargetTypes.Entity;
	}

	// Token: 0x06002BA0 RID: 11168 RVA: 0x00113688 File Offset: 0x00111888
	public bool HandleAction(string name, EntityPlayer requester, Entity entity, bool twitchActivated, string extraData = "", string tag = "", bool crateShare = false, bool allowRefunds = true, string sequenceLink = "", GameEventActionSequence ownerSeq = null)
	{
		return this.HandleAction(name, requester, entity, twitchActivated, ActionTarget.None, extraData, tag, crateShare, allowRefunds, sequenceLink, ownerSeq, null);
	}

	// Token: 0x06002BA1 RID: 11169 RVA: 0x001136B4 File Offset: 0x001118B4
	public bool HandleAction(string name, EntityPlayer requester, Entity entity, bool twitchActivated, ActionTarget target, string extraData = "", string tag = "", bool crateShare = false, bool allowRefunds = true, string sequenceLink = "", GameEventActionSequence ownerSeq = null, List<Tuple<string, string>> variables = null)
	{
		if (name != null && name.Contains(','))
		{
			string[] array = name.Split(',', StringSplitOptions.None);
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				if (this.HandleAction(array[i], requester, entity, twitchActivated, extraData, tag, crateShare, allowRefunds, sequenceLink, ownerSeq))
				{
					flag = true;
				}
			}
			return flag;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			return this.HandleActionClient(name, entity, twitchActivated, target, variables, extraData, tag, crateShare, allowRefunds, sequenceLink);
		}
		if (GameEventManager.GameEventSequences.ContainsKey(name))
		{
			GameEventActionSequence gameEventActionSequence = GameEventManager.GameEventSequences[name];
			if (variables != null)
			{
				foreach (Tuple<string, string> tuple in variables)
				{
					gameEventActionSequence.EventVariables.EventVariables[tuple.Item1] = tuple.Item2;
				}
			}
			if (gameEventActionSequence.CanPerform(entity))
			{
				if (gameEventActionSequence.SingleInstance)
				{
					for (int j = 0; j < this.ActionSequenceUpdates.Count; j++)
					{
						if (this.ActionSequenceUpdates[j].Name == name)
						{
							return false;
						}
					}
				}
				GameEventActionSequence gameEventActionSequence2 = gameEventActionSequence.Clone();
				gameEventActionSequence2.Target = entity;
				gameEventActionSequence2.TargetPosition = target;
				if (ownerSeq == null && sequenceLink != "" && requester != null)
				{
					ownerSeq = this.GetSequenceLink(requester, sequenceLink);
				}
				if (ownerSeq != null)
				{
					gameEventActionSequence2.Requester = ownerSeq.Requester;
					gameEventActionSequence2.ExtraData = ownerSeq.ExtraData;
					gameEventActionSequence2.CrateShare = ownerSeq.CrateShare;
					gameEventActionSequence2.Tag = ownerSeq.Tag;
					gameEventActionSequence2.AllowRefunds = ownerSeq.AllowRefunds;
					gameEventActionSequence2.TwitchActivated = ownerSeq.TwitchActivated;
				}
				else
				{
					gameEventActionSequence2.Requester = requester;
					gameEventActionSequence2.ExtraData = extraData;
					gameEventActionSequence2.CrateShare = crateShare;
					gameEventActionSequence2.Tag = tag;
					gameEventActionSequence2.AllowRefunds = allowRefunds;
					gameEventActionSequence2.TwitchActivated = twitchActivated;
				}
				gameEventActionSequence2.OwnerSequence = ownerSeq;
				if (gameEventActionSequence2.TargetType != GameEventActionSequence.TargetTypes.Entity)
				{
					gameEventActionSequence2.POIPosition = target;
				}
				gameEventActionSequence2.SetupTarget();
				this.ActionSequenceUpdates.Add(gameEventActionSequence2);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002BA2 RID: 11170 RVA: 0x001138FC File Offset: 0x00111AFC
	public bool HandleActionClient(string name, Entity entity, bool twitchActivated, ActionTarget target, List<Tuple<string, string>> variables, string extraData = "", string tag = "", bool crateShare = false, bool allowRefunds = true, string sequenceLink = "")
	{
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageGameEventRequest>().Setup(name, entity ? entity.entityId : (-1), twitchActivated, target, variables, extraData, tag, crateShare, allowRefunds, sequenceLink), false);
		return true;
	}

	// Token: 0x06002BA3 RID: 11171 RVA: 0x00113940 File Offset: 0x00111B40
	public void Update(float deltaTime)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && GameManager.Instance.World != null)
		{
			this.HandleSpawnUpdates(deltaTime);
			this.HandleActionUpdates();
			this.HandleBlockUpdates(deltaTime);
			this.HandleEventFlagUpdates(deltaTime);
			this.HandleBossGroupUpdates(deltaTime);
			this.HomerunManager.Update(deltaTime);
		}
	}

	// Token: 0x06002BA4 RID: 11172 RVA: 0x00113994 File Offset: 0x00111B94
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleSpawnUpdates(float deltaTime)
	{
		bool flag = false;
		if (this.spawnEntries.Count > 0)
		{
			this.attackTimerUpdate -= deltaTime;
			if (this.attackTimerUpdate <= 0f)
			{
				flag = true;
				this.attackTimerUpdate = 2f;
			}
		}
		for (int i = this.spawnEntries.Count - 1; i >= 0; i--)
		{
			GameEventManager.SpawnEntry spawnEntry = this.spawnEntries[i];
			if (spawnEntry.SpawnedEntity.IsDespawned)
			{
				spawnEntry.GameEvent.HasDespawn = true;
				this.spawnEntries.RemoveAt(i);
				if (spawnEntry.Requester != null)
				{
					if (spawnEntry.Requester is EntityPlayerLocal)
					{
						GameEventManager.Current.HandleGameEntityDespawned(spawnEntry.SpawnedEntity.entityId);
					}
					else
					{
						SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(NetPackageGameEventResponse.ResponseTypes.EntityDespawned, spawnEntry.SpawnedEntity.entityId, -1, "", false), false, spawnEntry.Requester.entityId, -1, -1, null, 192, false);
					}
				}
			}
			else if (!spawnEntry.SpawnedEntity.IsAlive() || spawnEntry.SpawnedEntity.emodel == null)
			{
				this.spawnEntries.RemoveAt(i);
				if (spawnEntry.Requester != null)
				{
					if (spawnEntry.Requester is EntityPlayerLocal)
					{
						GameEventManager.Current.HandleGameEntityKilled(spawnEntry.SpawnedEntity.entityId);
					}
					else
					{
						SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(NetPackageGameEventResponse.ResponseTypes.EntityKilled, spawnEntry.SpawnedEntity.entityId, -1, "", false), false, spawnEntry.Requester.entityId, -1, -1, null, 192, false);
					}
				}
			}
			else if (flag)
			{
				spawnEntry.HandleUpdate();
			}
		}
	}

	// Token: 0x06002BA5 RID: 11173 RVA: 0x00113B60 File Offset: 0x00111D60
	public void RemoveSpawnedEntry(Entity spawnedEntity)
	{
		for (int i = this.spawnEntries.Count - 1; i >= 0; i--)
		{
			if (this.spawnEntries[i].SpawnedEntity == spawnedEntity)
			{
				GameEventManager.SpawnEntry spawnEntry = this.spawnEntries[i];
				spawnEntry.GameEvent.HasDespawn = true;
				this.spawnEntries.RemoveAt(i);
				if (spawnEntry.Requester != null)
				{
					if (spawnEntry.Requester is EntityPlayerLocal)
					{
						GameEventManager.Current.HandleGameEntityDespawned(spawnEntry.SpawnedEntity.entityId);
					}
					else
					{
						SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(NetPackageGameEventResponse.ResponseTypes.EntityDespawned, spawnEntry.SpawnedEntity.entityId, -1, "", false), false, spawnEntry.Requester.entityId, -1, -1, null, 192, false);
					}
				}
			}
		}
	}

	// Token: 0x06002BA6 RID: 11174 RVA: 0x00113C44 File Offset: 0x00111E44
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleActionUpdates()
	{
		for (int i = 0; i < this.ActionSequenceUpdates.Count; i++)
		{
			GameEventActionSequence gameEventActionSequence = this.ActionSequenceUpdates[i];
			try
			{
				if (gameEventActionSequence.StartTime <= 0f)
				{
					gameEventActionSequence.StartSequence(this);
				}
				gameEventActionSequence.Update();
			}
			catch
			{
				if (gameEventActionSequence != null)
				{
					Log.Error("Exception while updating action sequence " + gameEventActionSequence.Name);
				}
				throw;
			}
		}
		for (int j = this.ActionSequenceUpdates.Count - 1; j >= 0; j--)
		{
			GameEventActionSequence gameEventActionSequence2 = this.ActionSequenceUpdates[j];
			if (!gameEventActionSequence2.HasTarget() && gameEventActionSequence2.AllowRefunds)
			{
				gameEventActionSequence2.IsComplete = true;
			}
			if (gameEventActionSequence2.IsComplete)
			{
				this.ReservedCount -= gameEventActionSequence2.ReservedSpawnCount;
				this.ActionSequenceUpdates.RemoveAt(j);
			}
		}
	}

	// Token: 0x06002BA7 RID: 11175 RVA: 0x00113D20 File Offset: 0x00111F20
	public void RegisterSpawnedEntity(Entity spawned, Entity target, EntityPlayer requester, GameEventActionSequence gameEvent, bool isAggressive = true)
	{
		this.spawnEntries.Add(new GameEventManager.SpawnEntry
		{
			SpawnedEntity = (spawned as EntityAlive),
			Target = (target as EntityAlive),
			Requester = requester,
			GameEvent = gameEvent
		});
	}

	// Token: 0x06002BA8 RID: 11176 RVA: 0x00113D5C File Offset: 0x00111F5C
	public GameEventManager.SpawnedBlocksEntry RegisterSpawnedBlocks(List<Vector3i> blockList, Entity target, EntityPlayer requester, GameEventActionSequence gameEvent, float timeAlive, string removeSound, Vector3 center, bool refundOnRemove)
	{
		GameEventManager.SpawnedBlocksEntry spawnedBlocksEntry = new GameEventManager.SpawnedBlocksEntry
		{
			BlockList = blockList,
			Target = target,
			Requester = requester,
			GameEvent = gameEvent,
			TimeAlive = timeAlive,
			RemoveSound = removeSound,
			Center = center,
			RefundOnRemove = refundOnRemove
		};
		this.blockEntries.Add(spawnedBlocksEntry);
		return spawnedBlocksEntry;
	}

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x06002BA9 RID: 11177 RVA: 0x00113DBC File Offset: 0x00111FBC
	// (remove) Token: 0x06002BAA RID: 11178 RVA: 0x00113DF4 File Offset: 0x00111FF4
	public event OnGameEventAccessApproved GameEventAccessApproved;

	// Token: 0x06002BAB RID: 11179 RVA: 0x00113E29 File Offset: 0x00112029
	public void HandleGameEventAccessApproved()
	{
		if (this.GameEventAccessApproved != null)
		{
			this.GameEventAccessApproved();
		}
	}

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x06002BAC RID: 11180 RVA: 0x00113E40 File Offset: 0x00112040
	// (remove) Token: 0x06002BAD RID: 11181 RVA: 0x00113E78 File Offset: 0x00112078
	public event OnGameEntityAdded GameEntitySpawned;

	// Token: 0x06002BAE RID: 11182 RVA: 0x00113EAD File Offset: 0x001120AD
	public void HandleGameEntitySpawned(string gameEventID, int entityID, string tag)
	{
		if (this.GameEntitySpawned != null)
		{
			this.GameEntitySpawned(gameEventID, entityID, tag);
		}
	}

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x06002BAF RID: 11183 RVA: 0x00113EC8 File Offset: 0x001120C8
	// (remove) Token: 0x06002BB0 RID: 11184 RVA: 0x00113F00 File Offset: 0x00112100
	public event OnGameEntityChanged GameEntityDespawned;

	// Token: 0x06002BB1 RID: 11185 RVA: 0x00113F35 File Offset: 0x00112135
	public void HandleGameEntityDespawned(int entityID)
	{
		if (this.GameEntityDespawned != null)
		{
			this.GameEntityDespawned(entityID);
		}
	}

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x06002BB2 RID: 11186 RVA: 0x00113F4C File Offset: 0x0011214C
	// (remove) Token: 0x06002BB3 RID: 11187 RVA: 0x00113F84 File Offset: 0x00112184
	public event OnGameEntityChanged GameEntityKilled;

	// Token: 0x06002BB4 RID: 11188 RVA: 0x00113FB9 File Offset: 0x001121B9
	public void HandleGameEntityKilled(int entityID)
	{
		if (this.GameEntityKilled != null)
		{
			this.GameEntityKilled(entityID);
		}
	}

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x06002BB5 RID: 11189 RVA: 0x00113FD0 File Offset: 0x001121D0
	// (remove) Token: 0x06002BB6 RID: 11190 RVA: 0x00114008 File Offset: 0x00112208
	public event OnGameBlocksAdded GameBlocksAdded;

	// Token: 0x06002BB7 RID: 11191 RVA: 0x0011403D File Offset: 0x0011223D
	public void HandleGameBlocksAdded(string gameEventID, int blockGroupID, List<Vector3i> blockList, string tag)
	{
		if (this.GameBlocksAdded != null)
		{
			this.GameBlocksAdded(gameEventID, blockGroupID, blockList, tag);
		}
	}

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x06002BB8 RID: 11192 RVA: 0x00114058 File Offset: 0x00112258
	// (remove) Token: 0x06002BB9 RID: 11193 RVA: 0x00114090 File Offset: 0x00112290
	public event OnGameBlockRemoved GameBlockRemoved;

	// Token: 0x06002BBA RID: 11194 RVA: 0x001140C8 File Offset: 0x001122C8
	public void BlockRemoved(Vector3i blockPos)
	{
		for (int i = 0; i < this.blockEntries.Count; i++)
		{
			if (this.blockEntries[i].RemoveBlock(blockPos))
			{
				if (this.blockEntries[i].Requester is EntityPlayerLocal)
				{
					GameEventManager.Current.HandleGameBlockRemoved(blockPos);
				}
				else
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(NetPackageGameEventResponse.ResponseTypes.BlockRemoved, blockPos), false, this.blockEntries[i].Requester.entityId, -1, -1, null, 192, false);
				}
				if (this.blockEntries[i].BlockList.Count == 0)
				{
					this.blockEntries.RemoveAt(i);
				}
				return;
			}
		}
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x00114191 File Offset: 0x00112391
	public void HandleGameBlockRemoved(Vector3i blockPos)
	{
		if (this.GameBlockRemoved != null)
		{
			this.GameBlockRemoved(blockPos);
		}
	}

	// Token: 0x14000030 RID: 48
	// (add) Token: 0x06002BBC RID: 11196 RVA: 0x001141A8 File Offset: 0x001123A8
	// (remove) Token: 0x06002BBD RID: 11197 RVA: 0x001141E0 File Offset: 0x001123E0
	public event OnGameBlocksRemoved GameBlocksRemoved;

	// Token: 0x06002BBE RID: 11198 RVA: 0x00114215 File Offset: 0x00112415
	public void HandleGameBlocksRemoved(int blockGroupID, bool isDespawn)
	{
		if (this.GameBlocksRemoved != null)
		{
			this.GameBlocksRemoved(blockGroupID, isDespawn);
		}
	}

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x06002BBF RID: 11199 RVA: 0x0011422C File Offset: 0x0011242C
	// (remove) Token: 0x06002BC0 RID: 11200 RVA: 0x00114264 File Offset: 0x00112464
	public event OnGameEventStatus GameEventApproved;

	// Token: 0x06002BC1 RID: 11201 RVA: 0x00114299 File Offset: 0x00112499
	public void HandleGameEventApproved(string gameEventID, int targetEntityID, string extraData, string tag)
	{
		if (this.GameEventApproved != null)
		{
			this.GameEventApproved(gameEventID, targetEntityID, extraData, tag);
		}
	}

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x06002BC2 RID: 11202 RVA: 0x001142B4 File Offset: 0x001124B4
	// (remove) Token: 0x06002BC3 RID: 11203 RVA: 0x001142EC File Offset: 0x001124EC
	public event OnGameEventStatus GameEventDenied;

	// Token: 0x06002BC4 RID: 11204 RVA: 0x00114321 File Offset: 0x00112521
	public void HandleGameEventDenied(string gameEventID, int targetEntityID, string extraData, string tag)
	{
		if (this.GameEventDenied != null)
		{
			this.GameEventDenied(gameEventID, targetEntityID, extraData, tag);
		}
	}

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x06002BC5 RID: 11205 RVA: 0x0011433C File Offset: 0x0011253C
	// (remove) Token: 0x06002BC6 RID: 11206 RVA: 0x00114374 File Offset: 0x00112574
	public event OnGameEventStatus TwitchPartyGameEventApproved;

	// Token: 0x06002BC7 RID: 11207 RVA: 0x001143A9 File Offset: 0x001125A9
	public void HandleTwitchPartyGameEventApproved(string gameEventID, int targetEntityID, string extraData, string tag)
	{
		if (this.TwitchPartyGameEventApproved != null)
		{
			this.TwitchPartyGameEventApproved(gameEventID, targetEntityID, extraData, tag);
		}
	}

	// Token: 0x14000034 RID: 52
	// (add) Token: 0x06002BC8 RID: 11208 RVA: 0x001143C4 File Offset: 0x001125C4
	// (remove) Token: 0x06002BC9 RID: 11209 RVA: 0x001143FC File Offset: 0x001125FC
	public event OnGameEventStatus TwitchRefundNeeded;

	// Token: 0x06002BCA RID: 11210 RVA: 0x00114431 File Offset: 0x00112631
	public void HandleTwitchRefundNeeded(string gameEventID, int targetEntityID, string extraData, string tag)
	{
		if (this.TwitchRefundNeeded != null)
		{
			this.TwitchRefundNeeded(gameEventID, targetEntityID, extraData, tag);
		}
	}

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x06002BCB RID: 11211 RVA: 0x0011444C File Offset: 0x0011264C
	// (remove) Token: 0x06002BCC RID: 11212 RVA: 0x00114484 File Offset: 0x00112684
	public event OnGameEventStatus GameEventCompleted;

	// Token: 0x06002BCD RID: 11213 RVA: 0x001144B9 File Offset: 0x001126B9
	public void HandleGameEventCompleted(string gameEventID, int targetEntityID, string extraData, string tag)
	{
		if (this.GameEventCompleted != null)
		{
			this.GameEventCompleted(gameEventID, targetEntityID, extraData, tag);
		}
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x001144D4 File Offset: 0x001126D4
	public void HandleGameEventSequenceItemForClient(string gameEventID, string key)
	{
		EntityPlayer player = XUiM_Player.GetPlayer();
		GameEventManager.GameEventSequences[gameEventID].HandleClientPerform(player, key);
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x001144FC File Offset: 0x001126FC
	public void HandleTwitchSetOwner(int targetEntityID, int entitySpawnedID, string extraData)
	{
		EntityAlive entityAlive = GameManager.Instance.World.GetEntity(entitySpawnedID) as EntityAlive;
		if (entityAlive != null)
		{
			entityAlive.SetSpawnByData(targetEntityID, extraData);
		}
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x00114530 File Offset: 0x00112730
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleBlockUpdates(float deltaTime)
	{
		for (int i = this.blockEntries.Count - 1; i >= 0; i--)
		{
			GameEventManager.SpawnedBlocksEntry spawnedBlocksEntry = this.blockEntries[i];
			if (spawnedBlocksEntry.TimeAlive > 0f)
			{
				spawnedBlocksEntry.TimeAlive -= deltaTime;
			}
			else if (spawnedBlocksEntry.TimeAlive != -1f)
			{
				if (spawnedBlocksEntry.TryRemoveBlocks())
				{
					this.blockEntries.RemoveAt(i);
				}
				else
				{
					spawnedBlocksEntry.TimeAlive = 5f;
				}
			}
			if (spawnedBlocksEntry.IsRefunded)
			{
				this.blockEntries.RemoveAt(i);
			}
		}
	}

	// Token: 0x06002BD1 RID: 11217 RVA: 0x001145C4 File Offset: 0x001127C4
	public void RefundSpawnedBlock(Vector3i blockPos)
	{
		for (int i = 0; i < this.blockEntries.Count; i++)
		{
			GameEventManager.SpawnedBlocksEntry spawnedBlocksEntry = this.blockEntries[i];
			if (spawnedBlocksEntry.BlockList.Contains(blockPos) && !spawnedBlocksEntry.IsRefunded)
			{
				spawnedBlocksEntry.GameEvent.SetRefundNeeded();
				spawnedBlocksEntry.IsRefunded = true;
			}
		}
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x0011461C File Offset: 0x0011281C
	public void SendBlockDamageUpdate(Vector3i blockPos)
	{
		for (int i = 0; i < this.blockEntries.Count; i++)
		{
			GameEventManager.SpawnedBlocksEntry spawnedBlocksEntry = this.blockEntries[i];
			if (spawnedBlocksEntry.BlockList.Contains(blockPos))
			{
				spawnedBlocksEntry.GameEvent.EventVariables.ModifyEventVariable("Damaged", GameEventVariables.OperationTypes.Add, 1, int.MinValue, int.MaxValue);
			}
		}
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x0011467C File Offset: 0x0011287C
	public void SetGameEventFlag(GameEventManager.GameEventFlagTypes flag, bool value, float duration, bool isPermanent)
	{
		if (!value)
		{
			for (int i = 0; i < this.GameEventFlags.Count; i++)
			{
				if (this.GameEventFlags[i].FlagType == flag)
				{
					this.GameEventFlags.RemoveAt(i);
					this.HandleFlagChanged(flag, true, false);
					return;
				}
			}
			return;
		}
		bool flag2 = false;
		for (int j = 0; j < this.GameEventFlags.Count; j++)
		{
			GameEventManager.GameEventFlag gameEventFlag = this.GameEventFlags[j];
			if (gameEventFlag.FlagType == flag)
			{
				if (!gameEventFlag.IsPermanent)
				{
					gameEventFlag.Duration = duration;
				}
				else if (!value)
				{
					gameEventFlag.Duration = 0f;
					gameEventFlag.IsPermanent = false;
				}
				flag2 = true;
			}
		}
		if (flag2)
		{
			return;
		}
		this.GameEventFlags.Add(new GameEventManager.GameEventFlag
		{
			FlagType = flag,
			Duration = duration,
			IsPermanent = isPermanent
		});
		this.HandleFlagChanged(flag, false, true);
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x0011475C File Offset: 0x0011295C
	public bool CheckGameEventFlag(GameEventManager.GameEventFlagTypes flag)
	{
		for (int i = 0; i < this.GameEventFlags.Count; i++)
		{
			if (this.GameEventFlags[i].FlagType == flag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x00114798 File Offset: 0x00112998
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleEventFlagUpdates(float deltaTime)
	{
		for (int i = this.GameEventFlags.Count - 1; i >= 0; i--)
		{
			GameEventManager.GameEventFlag gameEventFlag = this.GameEventFlags[i];
			if (gameEventFlag.Duration > 0f || gameEventFlag.IsPermanent)
			{
				gameEventFlag.Duration -= deltaTime;
				if (!gameEventFlag.IsPermanent)
				{
					this.HandleFlagBuffUpdates(gameEventFlag.FlagType, deltaTime);
				}
				if (gameEventFlag.Duration <= 0f && !gameEventFlag.IsPermanent)
				{
					this.GameEventFlags.RemoveAt(i);
					this.HandleFlagChanged(gameEventFlag.FlagType, true, false);
				}
			}
		}
	}

	// Token: 0x06002BD6 RID: 11222 RVA: 0x00114834 File Offset: 0x00112A34
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleFlagBuffUpdates(GameEventManager.GameEventFlagTypes flag, float deltaTime)
	{
		this.gameFlagCheckTime -= deltaTime;
		if (this.gameFlagCheckTime <= 0f)
		{
			string text = "";
			switch (flag)
			{
			case GameEventManager.GameEventFlagTypes.BigHead:
				text = "twitch_buffBigHead";
				break;
			case GameEventManager.GameEventFlagTypes.Dancing:
				text = "twitch_buffDance";
				break;
			case GameEventManager.GameEventFlagTypes.BucketHead:
				text = "twitch_buffBucketHead";
				break;
			case GameEventManager.GameEventFlagTypes.TinyZombies:
				text = "twitch_buffTinyZombies";
				break;
			}
			foreach (EntityPlayer entityPlayer in GameManager.Instance.World.Players.dict.Values)
			{
				if (text != "" && !entityPlayer.Buffs.HasBuff(text))
				{
					entityPlayer.Buffs.AddBuff(text, -1, true, false, -1f, null);
				}
			}
			this.gameFlagCheckTime = 1f;
		}
	}

	// Token: 0x06002BD7 RID: 11223 RVA: 0x0011492C File Offset: 0x00112B2C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void HandleFlagChanged(GameEventManager.GameEventFlagTypes flag, bool oldValue, bool newValue)
	{
		if (GameManager.Instance == null || GameManager.Instance.World == null)
		{
			return;
		}
		switch (flag)
		{
		case GameEventManager.GameEventFlagTypes.BigHeadSandbox:
		{
			using (Dictionary<int, Entity>.ValueCollection.Enumerator enumerator = GameManager.Instance.World.Entities.dict.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Entity entity = enumerator.Current;
					EntityAlive entityAlive = entity as EntityAlive;
					if (entityAlive != null && !(entityAlive is EntityPlayer))
					{
						if (newValue)
						{
							entityAlive.Buffs.AddBuff("sandbox_bighead", -1, true, false, -1f, null);
						}
						else
						{
							entityAlive.Buffs.RemoveBuff("sandbox_bighead", -1, true);
						}
					}
				}
				return;
			}
			break;
		}
		case GameEventManager.GameEventFlagTypes.BigHead:
			break;
		case GameEventManager.GameEventFlagTypes.Dancing:
			goto IL_01C7;
		case GameEventManager.GameEventFlagTypes.BucketHead:
			goto IL_02CE;
		case GameEventManager.GameEventFlagTypes.TinyZombies:
			goto IL_03DE;
		case GameEventManager.GameEventFlagTypes.TinyZombiesSandbox:
			goto IL_04E5;
		default:
			return;
		}
		foreach (Entity entity2 in GameManager.Instance.World.Entities.dict.Values)
		{
			EntityAlive entityAlive2 = entity2 as EntityAlive;
			if (entityAlive2 != null && !(entityAlive2 is EntityPlayer))
			{
				if (newValue)
				{
					entityAlive2.Buffs.AddBuff("twitch_bighead", -1, true, false, -1f, null);
				}
				else
				{
					entityAlive2.Buffs.RemoveBuff("twitch_bighead", -1, true);
				}
			}
		}
		using (Dictionary<int, EntityPlayer>.ValueCollection.Enumerator enumerator2 = GameManager.Instance.World.Players.dict.Values.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				EntityPlayer entityPlayer = enumerator2.Current;
				if (newValue)
				{
					entityPlayer.Buffs.AddBuff("twitch_buffBigHead", -1, true, false, -1f, null);
				}
				else
				{
					entityPlayer.Buffs.RemoveBuff("twitch_buffBigHead", -1, true);
				}
			}
			return;
		}
		IL_01C7:
		foreach (Entity entity3 in GameManager.Instance.World.Entities.dict.Values)
		{
			EntityAlive entityAlive3 = entity3 as EntityAlive;
			if (entityAlive3 != null && !(entityAlive3 is EntityPlayer))
			{
				if (newValue)
				{
					entityAlive3.Buffs.AddBuff("twitch_dance", -1, true, false, -1f, null);
				}
				else
				{
					entityAlive3.Buffs.RemoveBuff("twitch_dance", -1, true);
				}
			}
		}
		using (Dictionary<int, EntityPlayer>.ValueCollection.Enumerator enumerator2 = GameManager.Instance.World.Players.dict.Values.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				EntityPlayer entityPlayer2 = enumerator2.Current;
				if (newValue)
				{
					entityPlayer2.Buffs.AddBuff("twitch_buffDance", -1, true, false, -1f, null);
				}
				else
				{
					entityPlayer2.Buffs.RemoveBuff("twitch_buffDance", -1, true);
				}
			}
			return;
		}
		IL_02CE:
		foreach (Entity entity4 in GameManager.Instance.World.Entities.dict.Values)
		{
			EntityAlive entityAlive4 = entity4 as EntityAlive;
			if (entityAlive4 != null && !(entityAlive4 is EntityPlayer) && !(entityAlive4 is EntityVehicle))
			{
				if (newValue)
				{
					entityAlive4.Buffs.AddBuff("twitch_buckethead", -1, true, false, -1f, null);
				}
				else
				{
					entityAlive4.Buffs.RemoveBuff("twitch_buckethead", -1, true);
				}
			}
		}
		using (Dictionary<int, EntityPlayer>.ValueCollection.Enumerator enumerator2 = GameManager.Instance.World.Players.dict.Values.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				EntityPlayer entityPlayer3 = enumerator2.Current;
				if (newValue)
				{
					entityPlayer3.Buffs.AddBuff("twitch_buffBucketHead", -1, true, false, -1f, null);
				}
				else
				{
					entityPlayer3.Buffs.RemoveBuff("twitch_buffBucketHead", -1, true);
				}
			}
			return;
		}
		IL_03DE:
		foreach (Entity entity5 in GameManager.Instance.World.Entities.dict.Values)
		{
			EntityAlive entityAlive5 = entity5 as EntityAlive;
			if (entityAlive5 != null && entityAlive5 is EntityZombie)
			{
				if (newValue)
				{
					entityAlive5.Buffs.AddBuff("twitch_tiny", -1, true, false, -1f, null);
				}
				else
				{
					entityAlive5.Buffs.RemoveBuff("twitch_tiny", -1, true);
				}
			}
		}
		using (Dictionary<int, EntityPlayer>.ValueCollection.Enumerator enumerator2 = GameManager.Instance.World.Players.dict.Values.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				EntityPlayer entityPlayer4 = enumerator2.Current;
				if (newValue)
				{
					entityPlayer4.Buffs.AddBuff("twitch_buffTinyZombies", -1, true, false, -1f, null);
				}
				else
				{
					entityPlayer4.Buffs.RemoveBuff("twitch_buffTinyZombies", -1, true);
				}
			}
			return;
		}
		IL_04E5:
		foreach (Entity entity6 in GameManager.Instance.World.Entities.dict.Values)
		{
			EntityAlive entityAlive6 = entity6 as EntityAlive;
			if (entityAlive6 != null && entityAlive6 is EntityZombie)
			{
				if (newValue)
				{
					entityAlive6.Buffs.AddBuff("sandbox_tiny", -1, true, false, -1f, null);
				}
				else
				{
					entityAlive6.Buffs.RemoveBuff("sandbox_tiny", -1, true);
				}
			}
		}
	}

	// Token: 0x06002BD8 RID: 11224 RVA: 0x00114F28 File Offset: 0x00113128
	public void HandleSpawnModifier(EntityAlive alive)
	{
		for (int i = 0; i < this.GameEventFlags.Count; i++)
		{
			switch (this.GameEventFlags[i].FlagType)
			{
			case GameEventManager.GameEventFlagTypes.BigHeadSandbox:
				if (alive != null && !(alive is EntityPlayer))
				{
					alive.Buffs.AddBuff("sandbox_bighead", -1, true, false, -1f, null);
				}
				break;
			case GameEventManager.GameEventFlagTypes.BigHead:
				if (alive != null && !(alive is EntityPlayer))
				{
					alive.Buffs.AddBuff("twitch_bighead", -1, true, false, -1f, null);
				}
				break;
			case GameEventManager.GameEventFlagTypes.Dancing:
				if (alive != null && !(alive is EntityPlayer))
				{
					alive.Buffs.AddBuff("twitch_dance", -1, true, false, -1f, null);
				}
				break;
			case GameEventManager.GameEventFlagTypes.BucketHead:
				if (alive != null && !(alive is EntityPlayer) && !(alive is EntityVehicle))
				{
					alive.Buffs.AddBuff("twitch_buckethead", -1, true, false, -1f, null);
				}
				break;
			case GameEventManager.GameEventFlagTypes.TinyZombies:
				if (alive != null && alive is EntityZombie)
				{
					alive.Buffs.AddBuff("twitch_tiny", -1, true, false, -1f, null);
				}
				break;
			case GameEventManager.GameEventFlagTypes.TinyZombiesSandbox:
				if (alive != null && alive is EntityZombie)
				{
					alive.Buffs.AddBuff("sandbox_tiny", -1, true, false, -1f, null);
				}
				break;
			}
		}
	}

	// Token: 0x06002BD9 RID: 11225 RVA: 0x001150B8 File Offset: 0x001132B8
	public void HandleForceBossDespawn(EntityPlayer player)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			if (this.BossGroups[i].TargetPlayer == player)
			{
				this.BossGroups[i].RemoveNavObjects();
				this.BossGroups[i].DespawnAll();
			}
		}
	}

	// Token: 0x06002BDA RID: 11226 RVA: 0x00115118 File Offset: 0x00113318
	public int SetupBossGroup(EntityPlayer target, EntityAlive boss, List<EntityAlive> minions, BossGroup.BossGroupTypes bossGroupType, string bossIcon)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			if (this.BossGroups[i].BossEntity == boss)
			{
				return this.BossGroups[i].BossGroupID;
			}
		}
		BossGroup bossGroup = new BossGroup(target, boss, minions, bossGroupType, bossIcon);
		this.BossGroups.Add(bossGroup);
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageBossEvent>().Setup(NetPackageBossEvent.BossEventTypes.AddGroup, bossGroup.BossGroupID, bossGroup.CurrentGroupType, bossGroup.BossEntityID, bossGroup.MinionEntityIDs, bossGroup.BossIcon), false, -1, -1, -1, null, 192, false);
		return bossGroup.BossGroupID;
	}

	// Token: 0x06002BDB RID: 11227 RVA: 0x001151CC File Offset: 0x001133CC
	public void UpdateBossGroupType(int bossGroupID, BossGroup.BossGroupTypes bossGroupType)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			if (bossGroupID == this.BossGroups[i].BossGroupID)
			{
				BossGroup bossGroup = this.BossGroups[i];
				bossGroup.CurrentGroupType = bossGroupType;
				if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageBossEvent>().Setup(NetPackageBossEvent.BossEventTypes.UpdateGroupType, bossGroupID, bossGroupType), false, -1, -1, -1, null, 192, false);
				}
				if (bossGroup.IsCurrent)
				{
					bossGroup.RemoveNavObjects();
					bossGroup.AddNavObjects();
				}
			}
		}
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x00115264 File Offset: 0x00113464
	public void SetupClientBossGroup(int bossGroupID, BossGroup.BossGroupTypes bossGroupType, int bossID, List<int> minionIDs, string bossIcon1)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			if (bossGroupID == this.BossGroups[i].BossGroupID)
			{
				this.BossGroups[i].CurrentGroupType = bossGroupType;
				return;
			}
		}
		this.BossGroups.Add(new BossGroup(bossGroupID, bossGroupType, bossID, minionIDs, bossIcon1));
	}

	// Token: 0x06002BDD RID: 11229 RVA: 0x001152C8 File Offset: 0x001134C8
	public void RemoveClientBossGroup(int bossGroupID)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			if (bossGroupID == this.BossGroups[i].BossGroupID)
			{
				this.BossGroups[i].RemoveNavObjects();
				this.BossGroups.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x00115320 File Offset: 0x00113520
	public void RemoveEntityFromBossGroup(int bossGroupID, int entityID)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			if (bossGroupID == this.BossGroups[i].BossGroupID)
			{
				this.BossGroups[i].RemoveMinion(entityID);
			}
		}
	}

	// Token: 0x06002BDF RID: 11231 RVA: 0x0011536C File Offset: 0x0011356C
	public void SendBossGroups(int entityID)
	{
		for (int i = 0; i < this.BossGroups.Count; i++)
		{
			BossGroup bossGroup = this.BossGroups[i];
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageBossEvent>().Setup(NetPackageBossEvent.BossEventTypes.AddGroup, bossGroup.BossGroupID, bossGroup.CurrentGroupType, bossGroup.BossEntityID, bossGroup.MinionEntityIDs, bossGroup.BossIcon), false, entityID, -1, -1, null, 192, false);
		}
	}

	// Token: 0x06002BE0 RID: 11232 RVA: 0x001153E2 File Offset: 0x001135E2
	public void RequestBossGroupStatRefresh(int bossGroupID, int playerID)
	{
		if (this.BossGroups.Count > 0)
		{
			this.BossGroups[0].RefreshStats(playerID);
		}
	}

	// Token: 0x06002BE1 RID: 11233 RVA: 0x00115404 File Offset: 0x00113604
	public void HandleBossGroupUpdates(float deltaTime)
	{
		if (GameManager.Instance.World == null)
		{
			return;
		}
		this.bossCheckTime -= deltaTime;
		for (int i = this.BossGroups.Count - 1; i >= 0; i--)
		{
			this.BossGroups[i].HandleAutoPull();
			this.BossGroups[i].HandleLiveHandling();
			if (this.bossCheckTime <= 0f && this.BossGroups[i].ServerUpdate())
			{
				if (this.CurrentBossGroup == this.BossGroups[i])
				{
					this.CurrentBossGroup = null;
				}
				this.BossGroups.RemoveAt(i);
			}
		}
		if (this.bossCheckTime <= 0f)
		{
			this.bossCheckTime = 1f;
		}
	}

	// Token: 0x06002BE2 RID: 11234 RVA: 0x001154C8 File Offset: 0x001136C8
	public void UpdateCurrentBossGroup(EntityPlayerLocal player)
	{
		this.serverBossGroupCheckTime -= Time.deltaTime;
		if (!this.BossGroupInitialized)
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageBossEvent>().Setup(NetPackageBossEvent.BossEventTypes.RequestGroups, -1), false);
			}
			this.BossGroupInitialized = true;
			return;
		}
		if (this.serverBossGroupCheckTime <= 0f)
		{
			if (this.CurrentBossGroup != null)
			{
				this.CurrentBossGroup.Update(player);
				if (this.CurrentBossGroup.ReadyForRemove || !this.CurrentBossGroup.IsPlayerWithinRange(player))
				{
					this.CurrentBossGroup = null;
				}
			}
			else
			{
				for (int i = 0; i < this.BossGroups.Count; i++)
				{
					this.BossGroups[i].Update(player);
					if (!this.BossGroups[i].ReadyForRemove && this.BossGroups[i].IsPlayerWithinRange(player))
					{
						this.CurrentBossGroup = this.BossGroups[i];
						this.serverBossGroupCheckTime = 1f;
						return;
					}
				}
				this.CurrentBossGroup = null;
			}
			this.serverBossGroupCheckTime = 1f;
		}
	}

	// Token: 0x06002BE3 RID: 11235 RVA: 0x001155E4 File Offset: 0x001137E4
	public void RegisterLink(EntityPlayer player, GameEventActionSequence seq, string tag)
	{
		for (int i = 0; i < this.SequenceLinks.Count; i++)
		{
			if (this.SequenceLinks[i].CheckLink(player, tag))
			{
				return;
			}
		}
		this.SequenceLinks.Add(new GameEventManager.SequenceLink
		{
			Owner = player,
			OwnerSeq = seq,
			Tag = tag
		});
	}

	// Token: 0x06002BE4 RID: 11236 RVA: 0x00115644 File Offset: 0x00113844
	public bool HasSequenceLink(GameEventActionSequence seq)
	{
		for (int i = 0; i < this.SequenceLinks.Count; i++)
		{
			if (this.SequenceLinks[i].OwnerSeq == seq)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002BE5 RID: 11237 RVA: 0x00115680 File Offset: 0x00113880
	public GameEventActionSequence GetSequenceLink(EntityPlayer player, string tag)
	{
		if (player == null || tag == "")
		{
			return null;
		}
		for (int i = 0; i < this.SequenceLinks.Count; i++)
		{
			if (this.SequenceLinks[i].CheckLink(player, tag))
			{
				return this.SequenceLinks[i].OwnerSeq;
			}
		}
		return null;
	}

	// Token: 0x06002BE6 RID: 11238 RVA: 0x001156E4 File Offset: 0x001138E4
	public void UnRegisterLink(EntityPlayer player, string tag)
	{
		for (int i = 0; i < this.SequenceLinks.Count; i++)
		{
			if (this.SequenceLinks[i].CheckLink(player, tag))
			{
				this.SequenceLinks.RemoveAt(i);
			}
		}
	}

	// Token: 0x06002BE7 RID: 11239 RVA: 0x00115728 File Offset: 0x00113928
	public static int GetIntValue(EntityAlive alive, string value, int defaultValue = 0)
	{
		if (string.IsNullOrEmpty(value))
		{
			return defaultValue;
		}
		if (value.StartsWith("@"))
		{
			if (alive != null)
			{
				return (int)alive.Buffs.GetCustomVar(value.Substring(1));
			}
			return defaultValue;
		}
		else if (value.StartsWith("{") && value.EndsWith("}"))
		{
			value.IndexOf('{');
			string[] array = value.Substring(1, value.Length - 2).ToLower().Split('.', StringSplitOptions.None);
			global::SandboxOptions.SandboxOptions sandboxOptions;
			if (array.Length == 2 && array[0] == "sandbox" && Enum.TryParse<global::SandboxOptions.SandboxOptions>(array[1], true, out sandboxOptions))
			{
				return SandboxOptionManager.GetInt(sandboxOptions);
			}
			return 0;
		}
		else
		{
			if (value.Contains("-"))
			{
				string[] array2 = value.Split('-', StringSplitOptions.None);
				int num = StringParsers.ParseSInt32(array2[0], 0, -1, NumberStyles.Integer);
				int num2 = StringParsers.ParseSInt32(array2[1], 0, -1, NumberStyles.Integer) + 1;
				return GameEventManager.instance.Random.RandomRange(num, num2);
			}
			int num3 = 0;
			StringParsers.TryParseSInt32(value, out num3);
			return num3;
		}
	}

	// Token: 0x06002BE8 RID: 11240 RVA: 0x00115828 File Offset: 0x00113A28
	public static float GetFloatValue(EntityAlive alive, string value, float defaultValue = 0f)
	{
		if (string.IsNullOrEmpty(value))
		{
			return defaultValue;
		}
		if (value.StartsWith("@"))
		{
			if (alive != null)
			{
				return alive.Buffs.GetCustomVar(value.Substring(1));
			}
			return defaultValue;
		}
		else if (value.StartsWith("{") && value.EndsWith("}"))
		{
			value.IndexOf('{');
			string[] array = value.Substring(1, value.Length - 2).ToLower().Split('.', StringSplitOptions.None);
			global::SandboxOptions.SandboxOptions sandboxOptions;
			if (array.Length == 2 && array[0] == "sandbox" && Enum.TryParse<global::SandboxOptions.SandboxOptions>(array[1], true, out sandboxOptions))
			{
				return SandboxOptionManager.GetFloat(sandboxOptions);
			}
			return 0f;
		}
		else
		{
			if (value.Contains("-"))
			{
				string[] array2 = value.Split('-', StringSplitOptions.None);
				float num = (float)StringParsers.ParseSInt32(array2[0], 0, -1, NumberStyles.Integer);
				float num2 = (float)(StringParsers.ParseSInt32(array2[1], 0, -1, NumberStyles.Integer) + 1);
				return GameEventManager.instance.Random.RandomRange(num, num2);
			}
			float num3 = 0f;
			StringParsers.TryParseFloat(value, out num3);
			return num3;
		}
	}

	// Token: 0x0400214D RID: 8525
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameEventManager instance = null;

	// Token: 0x0400214E RID: 8526
	public static Dictionary<string, GameEventActionSequence> GameEventSequences = new Dictionary<string, GameEventActionSequence>();

	// Token: 0x0400214F RID: 8527
	public GameRandom Random;

	// Token: 0x04002150 RID: 8528
	public List<string> ActiveRecipients = new List<string>();

	// Token: 0x04002151 RID: 8529
	public List<GameEventActionSequence> ActionSequenceUpdates = new List<GameEventActionSequence>();

	// Token: 0x04002152 RID: 8530
	public List<GameEventManager.SpawnEntry> spawnEntries = new List<GameEventManager.SpawnEntry>();

	// Token: 0x04002153 RID: 8531
	public List<GameEventManager.SpawnedBlocksEntry> blockEntries = new List<GameEventManager.SpawnedBlocksEntry>();

	// Token: 0x04002154 RID: 8532
	public List<GameEventManager.Category> CategoryList = new List<GameEventManager.Category>();

	// Token: 0x04002155 RID: 8533
	public HomerunManager HomerunManager = new HomerunManager();

	// Token: 0x04002156 RID: 8534
	public int MaxSpawnCount = 20;

	// Token: 0x04002157 RID: 8535
	public int ReservedCount;

	// Token: 0x04002158 RID: 8536
	public const int AttackTime = 12000;

	// Token: 0x04002159 RID: 8537
	[PublicizedFrom(EAccessModifier.Private)]
	public List<GameEventManager.GameEventFlag> GameEventFlags = new List<GameEventManager.GameEventFlag>();

	// Token: 0x0400215A RID: 8538
	public bool BossGroupInitialized;

	// Token: 0x0400215B RID: 8539
	public List<BossGroup> BossGroups = new List<BossGroup>();

	// Token: 0x0400215C RID: 8540
	[PublicizedFrom(EAccessModifier.Private)]
	public BossGroup currentBossGroup;

	// Token: 0x0400215D RID: 8541
	[PublicizedFrom(EAccessModifier.Private)]
	public float serverBossGroupCheckTime = 1f;

	// Token: 0x0400215E RID: 8542
	[PublicizedFrom(EAccessModifier.Private)]
	public float bossCheckTime = 1f;

	// Token: 0x0400215F RID: 8543
	[PublicizedFrom(EAccessModifier.Private)]
	public float gameFlagCheckTime = 1f;

	// Token: 0x04002160 RID: 8544
	[PublicizedFrom(EAccessModifier.Private)]
	public float attackTimerUpdate = 2f;

	// Token: 0x0400216D RID: 8557
	public List<GameEventManager.SequenceLink> SequenceLinks = new List<GameEventManager.SequenceLink>();

	// Token: 0x02000537 RID: 1335
	public class Category
	{
		// Token: 0x0400216E RID: 8558
		public string Name;

		// Token: 0x0400216F RID: 8559
		public string DisplayName;

		// Token: 0x04002170 RID: 8560
		public string Icon;
	}

	// Token: 0x02000538 RID: 1336
	public enum GameEventFlagTypes
	{
		// Token: 0x04002172 RID: 8562
		Invalid = -1,
		// Token: 0x04002173 RID: 8563
		BigHeadSandbox,
		// Token: 0x04002174 RID: 8564
		BigHead,
		// Token: 0x04002175 RID: 8565
		Dancing,
		// Token: 0x04002176 RID: 8566
		BucketHead,
		// Token: 0x04002177 RID: 8567
		TinyZombies,
		// Token: 0x04002178 RID: 8568
		TinyZombiesSandbox
	}

	// Token: 0x02000539 RID: 1337
	public class SpawnEntry
	{
		// Token: 0x06002BEB RID: 11243 RVA: 0x00115944 File Offset: 0x00113B44
		public void HandleUpdate()
		{
			if (!this.IsAggressive)
			{
				return;
			}
			EntityPlayer entityPlayer = this.SpawnedEntity.GetAttackTarget() as EntityPlayer;
			if (entityPlayer == null)
			{
				this.SpawnedEntity.SetAttackTarget(this.SpawnedEntity.world.GetClosestPlayer(this.SpawnedEntity, 500f, false), 1000);
				return;
			}
			this.SpawnedEntity.SetAttackTarget(entityPlayer, 1000);
		}

		// Token: 0x04002179 RID: 8569
		public EntityAlive SpawnedEntity;

		// Token: 0x0400217A RID: 8570
		public EntityAlive Target;

		// Token: 0x0400217B RID: 8571
		public EntityPlayer Requester;

		// Token: 0x0400217C RID: 8572
		public GameEventActionSequence GameEvent;

		// Token: 0x0400217D RID: 8573
		public bool IsAggressive;
	}

	// Token: 0x0200053A RID: 1338
	public class SpawnedBlocksEntry
	{
		// Token: 0x06002BED RID: 11245 RVA: 0x001159B2 File Offset: 0x00113BB2
		public SpawnedBlocksEntry()
		{
			this.BlockGroupID = ++GameEventManager.SpawnedBlocksEntry.newID;
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x001159E4 File Offset: 0x00113BE4
		public bool RemoveBlock(Vector3i blockPos)
		{
			bool flag = false;
			for (int i = this.BlockList.Count - 1; i >= 0; i--)
			{
				if (this.BlockList[i] == blockPos)
				{
					this.BlockList.RemoveAt(i);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x00115A30 File Offset: 0x00113C30
		[PublicizedFrom(EAccessModifier.Internal)]
		public bool TryRemoveBlocks()
		{
			List<BlockChangeInfo> list = null;
			World world = GameManager.Instance.World;
			IChunk chunk = null;
			for (int i = this.BlockList.Count - 1; i >= 0; i--)
			{
				if (world.GetChunkFromWorldPos(this.BlockList[i], ref chunk))
				{
					if (list == null)
					{
						list = new List<BlockChangeInfo>();
					}
					list.Add(new BlockChangeInfo(this.BlockList[i], BlockValue.Air, false));
					this.BlockList.RemoveAt(i);
				}
			}
			if (list != null)
			{
				GameManager.Instance.World.SetBlocksRPC(list);
			}
			if (this.BlockList.Count == 0)
			{
				if (!string.IsNullOrEmpty(this.RemoveSound))
				{
					Manager.BroadcastPlayByLocalPlayer(this.Center, this.RemoveSound);
				}
				if (this.RefundOnRemove)
				{
					this.GameEvent.SetRefundNeeded();
				}
				if (this.Requester is EntityPlayerLocal)
				{
					GameEventManager.Current.HandleGameBlocksRemoved(this.BlockGroupID, this.IsDespawn);
				}
				else
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageGameEventResponse>().Setup(NetPackageGameEventResponse.ResponseTypes.BlocksRemoved, -1, this.BlockGroupID, "", this.IsDespawn), false, this.Requester.entityId, -1, -1, null, 192, false);
				}
			}
			return this.BlockList.Count == 0;
		}

		// Token: 0x0400217E RID: 8574
		public int BlockGroupID;

		// Token: 0x0400217F RID: 8575
		[PublicizedFrom(EAccessModifier.Private)]
		public static int newID;

		// Token: 0x04002180 RID: 8576
		public List<Vector3i> BlockList = new List<Vector3i>();

		// Token: 0x04002181 RID: 8577
		public Vector3 Center;

		// Token: 0x04002182 RID: 8578
		public Entity Target;

		// Token: 0x04002183 RID: 8579
		public EntityPlayer Requester;

		// Token: 0x04002184 RID: 8580
		public GameEventActionSequence GameEvent;

		// Token: 0x04002185 RID: 8581
		public float TimeAlive = -1f;

		// Token: 0x04002186 RID: 8582
		public string RemoveSound;

		// Token: 0x04002187 RID: 8583
		public bool RefundOnRemove;

		// Token: 0x04002188 RID: 8584
		public bool IsDespawn;

		// Token: 0x04002189 RID: 8585
		public bool IsRefunded;
	}

	// Token: 0x0200053B RID: 1339
	[PublicizedFrom(EAccessModifier.Private)]
	public class GameEventFlag
	{
		// Token: 0x0400218A RID: 8586
		public GameEventManager.GameEventFlagTypes FlagType;

		// Token: 0x0400218B RID: 8587
		public float Duration = -1f;

		// Token: 0x0400218C RID: 8588
		public bool IsPermanent;
	}

	// Token: 0x0200053C RID: 1340
	public class SequenceLink
	{
		// Token: 0x06002BF1 RID: 11249 RVA: 0x00115B91 File Offset: 0x00113D91
		public bool CheckLink(EntityPlayer player, string tag)
		{
			return this.Owner == player && this.Tag == tag;
		}

		// Token: 0x0400218D RID: 8589
		public EntityPlayer Owner;

		// Token: 0x0400218E RID: 8590
		public GameEventActionSequence OwnerSeq;

		// Token: 0x0400218F RID: 8591
		public string Tag = "";
	}
}
