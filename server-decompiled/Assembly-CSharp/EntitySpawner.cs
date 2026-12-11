using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000AFF RID: 2815
public class EntitySpawner
{
	// Token: 0x1700092F RID: 2351
	// (get) Token: 0x06005391 RID: 21393 RVA: 0x00201933 File Offset: 0x001FFB33
	public int CurrentWave
	{
		get
		{
			return this.currentWave;
		}
	}

	// Token: 0x06005392 RID: 21394 RVA: 0x0020193B File Offset: 0x001FFB3B
	public static int ModifySpawnCountByGameDifficulty(int count)
	{
		if (!EntityFactory.EnemySpawnMode)
		{
			return 0;
		}
		return count;
	}

	// Token: 0x06005393 RID: 21395 RVA: 0x00201948 File Offset: 0x001FFB48
	public EntitySpawner()
	{
		this.position = Vector3i.zero;
		this.size = Vector3i.one;
		this.totalSpawnedThisWave = 0;
		this.timeDelayToNextWave = 0f;
		this.timeDelayBetweenSpawns = 0f;
		this.currentWave = 0;
		this.numberToSpawnThisWave = 0;
		this.lastDaySpawnCalled = -1;
		this.bCaveSpawn = false;
		PList<int> plist = new PList<int>();
		plist.writeElement = delegate(BinaryWriter _bw, int _el)
		{
			_bw.Write(_el);
		};
		plist.readElement = (BinaryReader _br, uint _version) => _br.ReadInt32();
		this.entityIdSpawned = plist;
	}

	// Token: 0x06005394 RID: 21396 RVA: 0x00201A00 File Offset: 0x001FFC00
	public EntitySpawner(string _esClassname, Vector3i _position, Vector3i _size, int _triggerDiameter, ICollection<int> _entityIdsAlreadySpawned = null)
		: this()
	{
		this.position = _position;
		this.size = _size;
		this.triggerDiameter = _triggerDiameter;
		this.entitySpawnerClassName = _esClassname;
		if (_entityIdsAlreadySpawned != null)
		{
			this.entityIdSpawned.AddRange(_entityIdsAlreadySpawned);
		}
		this.timeDelayBetweenSpawns = (EntitySpawnerClass.list.ContainsKey(this.entitySpawnerClassName) ? EntitySpawnerClass.list[this.entitySpawnerClassName].Day(0).delayBetweenSpawns : 0f);
	}

	// Token: 0x06005395 RID: 21397 RVA: 0x00201A7B File Offset: 0x001FFC7B
	public ICollection<int> GetEntityIdsSpaned()
	{
		return this.entityIdSpawned;
	}

	// Token: 0x06005396 RID: 21398 RVA: 0x00201A84 File Offset: 0x001FFC84
	public void Write(BinaryWriter _bw)
	{
		_bw.Write(3);
		_bw.Write(this.position.x);
		_bw.Write(this.position.y);
		_bw.Write(this.position.z);
		_bw.Write((short)this.size.x);
		_bw.Write((short)this.size.y);
		_bw.Write((short)this.size.z);
		_bw.Write((ushort)this.triggerDiameter);
		_bw.Write(this.entitySpawnerClassName);
		_bw.Write((short)this.totalSpawnedThisWave);
		_bw.Write(this.timeDelayToNextWave);
		_bw.Write(this.timeDelayBetweenSpawns);
		this.entityIdSpawned.Write(_bw);
		_bw.Write((short)this.currentWave);
		_bw.Write(this.lastDaySpawnCalled);
		_bw.Write(this.numberToSpawnThisWave);
		_bw.Write(this.worldTimeNextWave);
		_bw.Write(this.bCaveSpawn);
	}

	// Token: 0x06005397 RID: 21399 RVA: 0x00201B8C File Offset: 0x001FFD8C
	public void Read(BinaryReader _br)
	{
		byte b = _br.ReadByte();
		this.position = new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32());
		this.size = new Vector3i((int)_br.ReadInt16(), (int)_br.ReadInt16(), (int)_br.ReadInt16());
		this.triggerDiameter = (int)_br.ReadUInt16();
		this.entitySpawnerClassName = _br.ReadString();
		if (!EntitySpawnerClass.list.ContainsKey(this.entitySpawnerClassName))
		{
			string[] array = new string[5];
			array[0] = "Entity spawner at pos ";
			int num = 1;
			Vector3i vector3i = this.position;
			array[num] = vector3i.ToString();
			array[2] = " contains invalid spawner class reference '";
			array[3] = this.entitySpawnerClassName;
			array[4] = "'";
			Log.Warning(string.Concat(array));
			this.entitySpawnerClassName = EntitySpawnerClass.DefaultClassName.name;
		}
		this.totalSpawnedThisWave = (int)_br.ReadInt16();
		this.timeDelayToNextWave = _br.ReadSingle();
		this.timeDelayBetweenSpawns = _br.ReadSingle();
		this.entityIdSpawned.Read(_br);
		this.currentWave = (int)_br.ReadInt16();
		this.lastDaySpawnCalled = _br.ReadInt32();
		this.numberToSpawnThisWave = _br.ReadInt32();
		if (b > 1)
		{
			this.worldTimeNextWave = _br.ReadUInt64();
		}
		if (b > 2)
		{
			this.bCaveSpawn = _br.ReadBoolean();
		}
	}

	// Token: 0x06005398 RID: 21400 RVA: 0x00201CD0 File Offset: 0x001FFED0
	public void Spawn(World _world, int _day, bool _bSpawnEnemies)
	{
		if (!AIDirector.CanSpawn(1f))
		{
			return;
		}
		this.SpawnManually(_world, _day, _bSpawnEnemies, delegate(EntitySpawner _es, out EntityPlayer _outPlayerToAttack)
		{
			_outPlayerToAttack = null;
			EntitySpawnerClass entitySpawnerClass = EntitySpawnerClass.list[_es.entitySpawnerClassName].Day(_day);
			if (entitySpawnerClass.bIgnoreTrigger)
			{
				if (entitySpawnerClass.bAttackPlayerImmediately)
				{
					_outPlayerToAttack = _world.GetClosestPlayer((float)this.position.x, (float)this.position.y, (float)this.position.z, 0, 160.0);
				}
				return true;
			}
			for (int i = 0; i < _world.Players.list.Count; i++)
			{
				if (_outPlayerToAttack == null)
				{
					Vector3 vector = _world.Players.list[i].GetPosition();
					if (Mathf.Abs(vector.x - (float)this.position.x) <= (float)(_es.triggerDiameter / 2) && Mathf.Abs(vector.y - (float)this.position.y) <= (float)(_es.triggerDiameter / 2) && Mathf.Abs(vector.z - (float)this.position.z) <= (float)(_es.triggerDiameter / 2))
					{
						_outPlayerToAttack = _world.Players.list[i];
					}
				}
				for (int j = 0; j < _world.Players.list[i].SpawnPoints.Count; j++)
				{
					Vector3 vector2 = _world.Players.list[i].SpawnPoints[j].ToVector3();
					if (Mathf.Abs(vector2.x - (float)this.position.x) <= (float)(_es.triggerDiameter / 2) && Mathf.Abs(vector2.y - (float)this.position.y) <= (float)(_es.triggerDiameter / 2) && Mathf.Abs(vector2.z - (float)this.position.z) <= (float)(_es.triggerDiameter / 2))
					{
						_outPlayerToAttack = null;
						return false;
					}
				}
			}
			return _outPlayerToAttack != null;
		}, delegate(EntitySpawner _es, EntityPlayer _inPlayerToAttack, out EntityPlayer _outPlayerToAttack, out Vector3 _pos)
		{
			_outPlayerToAttack = _inPlayerToAttack;
			int num;
			int num2;
			int num3;
			if (this.bCaveSpawn)
			{
				if (!_world.FindRandomSpawnPointNearPositionUnderground(_es.position.ToVector3(), 16, out num, out num2, out num3, _es.size.ToVector3()))
				{
					_pos = Vector3.zero;
					return false;
				}
			}
			else
			{
				bool bSpawnOnGround = EntitySpawnerClass.list[_es.entitySpawnerClassName].Day(_day).bSpawnOnGround;
				if (!_world.FindRandomSpawnPointNearPosition(_es.position.ToVector3(), 16, out num, out num2, out num3, _es.size.ToVector3(), bSpawnOnGround, true))
				{
					_pos = Vector3.zero;
					return false;
				}
			}
			_pos = new Vector3((float)num, (float)num2, (float)num3);
			return true;
		}, null, null);
	}

	// Token: 0x06005399 RID: 21401 RVA: 0x00201D32 File Offset: 0x001FFF32
	public void ResetSpawner()
	{
		this.resetRuntimeVariables();
	}

	// Token: 0x0600539A RID: 21402 RVA: 0x00201D3A File Offset: 0x001FFF3A
	[PublicizedFrom(EAccessModifier.Private)]
	public void resetRuntimeVariables()
	{
		this.totalSpawnedThisWave = 0;
		this.timeDelayToNextWave = 0f;
		this.timeDelayBetweenSpawns = 0f;
		this.entityIdSpawned.Clear();
		this.currentWave = 0;
		this.numberToSpawnThisWave = 0;
	}

	// Token: 0x0600539B RID: 21403 RVA: 0x00201D74 File Offset: 0x001FFF74
	public void SpawnManually(World _world, int _day, bool _bSpawnEnemyEntities, EntitySpawner.ES_CheckSpawnPrecondition _checkSpawnPrecondition, EntitySpawner.ES_GetSpawnPosition _getSpawnPosition, EntitySpawner.ES_ModifySpawnCount _checkSpawnCount, List<Entity> _spawned)
	{
		if (this.entitySpawnerClassName == null)
		{
			return;
		}
		EntitySpawnerClassForDay entitySpawnerClassForDay = EntitySpawnerClass.list[this.entitySpawnerClassName];
		if (entitySpawnerClassForDay == null)
		{
			return;
		}
		EntitySpawnerClass entitySpawnerClass = entitySpawnerClassForDay.Day(_day);
		if (this.lastDaySpawnCalled != -1 && this.lastDaySpawnCalled != _day && entitySpawnerClass.bPropResetToday)
		{
			this.resetRuntimeVariables();
		}
		this.lastDaySpawnCalled = _day;
		if (entitySpawnerClass.numberOfWaves > 0 && this.currentWave >= entitySpawnerClass.numberOfWaves)
		{
			return;
		}
		if (entitySpawnerClass.spawnAtTimeOfDay != EDaytime.Any && !(_world.IsDaytime() ? (entitySpawnerClass.spawnAtTimeOfDay == EDaytime.Day) : (entitySpawnerClass.spawnAtTimeOfDay == EDaytime.Night)))
		{
			return;
		}
		float num = Time.time - this.lastTimeSpawnCalled;
		this.lastTimeSpawnCalled = Time.time;
		if (this.timeDelayToNextWave > 0f)
		{
			this.timeDelayToNextWave -= num;
			return;
		}
		if (this.timeDelayBetweenSpawns > 0f)
		{
			this.timeDelayBetweenSpawns -= num;
			if (this.timeDelayBetweenSpawns > 0f)
			{
				return;
			}
		}
		EntityPlayer entityPlayer;
		bool flag = _checkSpawnPrecondition(this, out entityPlayer);
		if (entityPlayer != null && entitySpawnerClass.daysToRespawnIfPlayerLeft != 0 && this.worldTimeNextWave != 0UL && this.worldTimeNextWave < _world.worldTime)
		{
			this.worldTimeNextWave = _world.worldTime + (ulong)((long)entitySpawnerClass.daysToRespawnIfPlayerLeft * 24000L);
		}
		if (this.worldTimeNextWave != 0UL && this.worldTimeNextWave >= _world.worldTime)
		{
			return;
		}
		this.worldTimeNextWave = 0UL;
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < this.entityIdSpawned.Count; i++)
		{
			Entity entity;
			if ((entity = _world.GetEntity(this.entityIdSpawned[i])) == null || entity.IsDead())
			{
				this.entityIdSpawned.MarkToRemove(this.entityIdSpawned[i]);
			}
		}
		this.entityIdSpawned.RemoveAllMarked();
		if (this.numberToSpawnThisWave == 0)
		{
			this.numberToSpawnThisWave = _world.GetGameRandom().RandomRange(EntitySpawner.ModifySpawnCountByGameDifficulty(entitySpawnerClass.totalPerWaveMin), EntitySpawner.ModifySpawnCountByGameDifficulty(entitySpawnerClass.totalPerWaveMax + 1));
			if (_checkSpawnCount != null)
			{
				this.numberToSpawnThisWave = _checkSpawnCount(this, this.numberToSpawnThisWave);
			}
			Log.Out("Spawning this wave: " + this.numberToSpawnThisWave.ToString());
		}
		if (this.totalSpawnedThisWave >= this.numberToSpawnThisWave)
		{
			if ((float)this.entityIdSpawned.Count <= Utils.FastMax((float)this.numberToSpawnThisWave * 0.2f, 1f))
			{
				this.timeDelayToNextWave = entitySpawnerClass.delayToNextWave;
				if (entitySpawnerClass.daysToRespawnIfPlayerLeft > 0)
				{
					this.worldTimeNextWave = _world.worldTime + (ulong)((long)entitySpawnerClass.daysToRespawnIfPlayerLeft * 24000L);
				}
				Log.Out(string.Concat(new string[]
				{
					"Start a new wave '",
					this.entitySpawnerClassName,
					"'. timeout=",
					this.timeDelayToNextWave.ToCultureInvariantString(),
					"s. worldtime=",
					this.worldTimeNextWave.ToString()
				}));
				this.totalSpawnedThisWave = 0;
				this.numberToSpawnThisWave = 0;
				this.currentWave++;
			}
			return;
		}
		if (this.entityIdSpawned.Count >= entitySpawnerClass.totalAlive)
		{
			return;
		}
		int num2 = 1;
		if (entitySpawnerClass.delayBetweenSpawns == 0f)
		{
			num2 = Utils.FastMin(this.numberToSpawnThisWave, entitySpawnerClass.totalAlive - this.entityIdSpawned.Count);
		}
		for (int j = 0; j < num2; j++)
		{
			Vector3 vector;
			if (_getSpawnPosition(this, entityPlayer, out entityPlayer, out vector))
			{
				int randomFromGroup = EntityGroups.GetRandomFromGroup(entitySpawnerClass.entityGroupName, ref this.lastClassId, null);
				if (_bSpawnEnemyEntities || !EntityClass.list[randomFromGroup].bIsEnemyEntity)
				{
					Entity entity2 = EntityFactory.CreateEntity(randomFromGroup, vector, new Vector3(0f, _world.GetGameRandom().RandomFloat * 360f, 0f));
					entity2.SetSpawnerSource(entitySpawnerClassForDay.bDynamicSpawner ? EnumSpawnerSource.Dynamic : EnumSpawnerSource.StaticSpawner);
					_world.SpawnEntityInWorld(entity2);
					this.entityIdSpawned.Add(entity2.entityId);
					if (_spawned != null)
					{
						_spawned.Add(entity2);
					}
					if (this.totalSpawnedThisWave == 0 && entitySpawnerClass.startSound != null && entitySpawnerClass.startSound.Length > 0)
					{
						_world.GetGameManager().PlaySoundAtPositionServer(this.position.ToVector3(), entitySpawnerClass.startSound, AudioRolloffMode.Custom, 300, 1f);
					}
					this.totalSpawnedThisWave++;
					EntityAlive entityAlive = entity2 as EntityAlive;
					if (entityAlive)
					{
						if (entitySpawnerClass.bAttackPlayerImmediately && entityPlayer != null)
						{
							entityAlive.SetRevengeTarget(entityPlayer);
						}
						if (entitySpawnerClass.bTerritorial)
						{
							entityAlive.setHomeArea(new Vector3i(vector), entitySpawnerClass.territorialRange);
						}
					}
					string[] array = new string[10];
					array[0] = "Spawned ";
					int num3 = 1;
					Entity entity3 = entity2;
					array[num3] = ((entity3 != null) ? entity3.ToString() : null);
					array[2] = " at ";
					array[3] = vector.ToCultureInvariantString();
					array[4] = " Day=";
					array[5] = _day.ToString();
					array[6] = " TotalInWave=";
					array[7] = this.totalSpawnedThisWave.ToString();
					array[8] = " CurrentWave=";
					array[9] = (this.currentWave + 1).ToString();
					Log.Out(string.Concat(array));
					_world.DebugAddSpawnedEntity(entity2);
					this.timeDelayBetweenSpawns = entitySpawnerClass.delayBetweenSpawns;
				}
			}
		}
	}

	// Token: 0x0400414E RID: 16718
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFileVersion = 3;

	// Token: 0x0400414F RID: 16719
	public Vector3i position;

	// Token: 0x04004150 RID: 16720
	public Vector3i size;

	// Token: 0x04004151 RID: 16721
	public int triggerDiameter;

	// Token: 0x04004152 RID: 16722
	public string entitySpawnerClassName;

	// Token: 0x04004153 RID: 16723
	public bool bCaveSpawn;

	// Token: 0x04004154 RID: 16724
	[PublicizedFrom(EAccessModifier.Protected)]
	public int totalSpawnedThisWave;

	// Token: 0x04004155 RID: 16725
	[PublicizedFrom(EAccessModifier.Protected)]
	public float timeDelayToNextWave;

	// Token: 0x04004156 RID: 16726
	[PublicizedFrom(EAccessModifier.Protected)]
	public float timeDelayBetweenSpawns;

	// Token: 0x04004157 RID: 16727
	[PublicizedFrom(EAccessModifier.Protected)]
	public ulong worldTimeNextWave;

	// Token: 0x04004158 RID: 16728
	[PublicizedFrom(EAccessModifier.Protected)]
	public PList<int> entityIdSpawned;

	// Token: 0x04004159 RID: 16729
	[PublicizedFrom(EAccessModifier.Protected)]
	public int currentWave;

	// Token: 0x0400415A RID: 16730
	[PublicizedFrom(EAccessModifier.Protected)]
	public int lastDaySpawnCalled;

	// Token: 0x0400415B RID: 16731
	public int numberToSpawnThisWave;

	// Token: 0x0400415C RID: 16732
	[PublicizedFrom(EAccessModifier.Protected)]
	public float lastTimeSpawnCalled;

	// Token: 0x0400415D RID: 16733
	[PublicizedFrom(EAccessModifier.Private)]
	public int lastClassId;

	// Token: 0x02000B00 RID: 2816
	// (Invoke) Token: 0x0600539D RID: 21405
	public delegate bool ES_CheckSpawnPrecondition(EntitySpawner _es, out EntityPlayer _outPlayerToAttack);

	// Token: 0x02000B01 RID: 2817
	// (Invoke) Token: 0x060053A1 RID: 21409
	public delegate bool ES_GetSpawnPosition(EntitySpawner _es, EntityPlayer _inPlayerToAttack, out EntityPlayer _outPlayerToAttack, out Vector3 _pos);

	// Token: 0x02000B02 RID: 2818
	// (Invoke) Token: 0x060053A5 RID: 21413
	public delegate int ES_ModifySpawnCount(EntitySpawner _es, int spawnCount);
}
