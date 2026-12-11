using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200048C RID: 1164
[Preserve]
public class EntityBackpack : EntityContainerAbs
{
	// Token: 0x0600240E RID: 9230 RVA: 0x000DA436 File Offset: 0x000D8636
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		this.pmEntityType = new ProfilerMarker("EntityBackpack");
		base.Awake();
	}

	// Token: 0x0600240F RID: 9231 RVA: 0x000DA44E File Offset: 0x000D864E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		this.LogBackpack("Start", Array.Empty<object>());
		base.Start();
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x000DA468 File Offset: 0x000D8668
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Update()
	{
		base.Update();
		Vector3 position = this.position;
		if (this.world.AdjustBoundsForPlayers(ref position, 0.06f))
		{
			this.itemRB.velocity *= 0.5f;
			position.y = this.itemRB.position.y + Origin.position.y;
			this.itemRB.position = position - Origin.position;
			this.SetPosition(position, true);
		}
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x000DA4F4 File Offset: 0x000D86F4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updatePosition()
	{
		base.updatePosition();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && !this.bRemoved && !this.isEntityRemote && base.transform.position.y + Origin.position.y < 1f)
		{
			Vector3 vector = new Vector3(this.position.x, (float)(this.world.GetHeight(Utils.Fastfloor(this.position.x), Utils.Fastfloor(this.position.z)) + 5) + this.rand.RandomFloat * 20f, this.position.z);
			Log.Warning("EntityBackpack below world {0}, moving to {1}", new object[]
			{
				this.position.ToCultureInvariantString(),
				vector.ToCultureInvariantString()
			});
			this.SetPosition(vector, true);
			base.transform.position = vector - Origin.position;
			int num = this.safetyCounter + 1;
			this.safetyCounter = num;
			if (num > 500)
			{
				base.removeBackpack("retries");
			}
		}
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x000DA618 File Offset: 0x000D8818
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateMarkers()
	{
		base.updateMarkers();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && !this.bRemoved && !this.isEntityRemote && this.RefPlayerId != -1)
		{
			using (IEnumerator<PersistentPlayerData> enumerator = GameManager.Instance.persistentPlayers.Players.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.TryUpdateBackpackPosition(this.entityId, new Vector3i(this.position)))
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x000DA6B0 File Offset: 0x000D88B0
	public override string GetActivationText()
	{
		if (this.bag == null)
		{
			return string.Empty;
		}
		GameManager instance = GameManager.Instance;
		EntityPlayerLocal entityPlayerLocal;
		if (instance == null)
		{
			entityPlayerLocal = null;
		}
		else
		{
			World world = instance.World;
			entityPlayerLocal = ((world != null) ? world.GetPrimaryPlayer() : null);
		}
		EntityPlayerLocal entityPlayerLocal2 = entityPlayerLocal;
		if (entityPlayerLocal2 == null)
		{
			return string.Empty;
		}
		PlayerActionsLocal playerInput = entityPlayerLocal2.playerInput;
		string text = playerInput.Activate.GetBindingXuiMarkupString(XUiUtils.EmptyBindingStyle.EmptyString, XUiUtils.DisplayStyle.Plain, null) + playerInput.PermanentActions.Activate.GetBindingXuiMarkupString(XUiUtils.EmptyBindingStyle.EmptyString, XUiUtils.DisplayStyle.Plain, null);
		return string.Format(Localization.Get("lootTooltipTouched", false, null), text, this.LocalizedEntityName);
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x000DA740 File Offset: 0x000D8940
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void onBackpackRemoved(string reason)
	{
		base.onBackpackRemoved(reason);
		this.LogBackpack("RemoveBackpack empty {0}, reason {1}", new object[]
		{
			this.bag == null || this.bag.IsEmpty(),
			reason
		});
		Vector3i zero = Vector3i.zero;
		if (!this.isEntityRemote && this.RefPlayerId != -1)
		{
			foreach (PersistentPlayerData persistentPlayerData in GameManager.Instance.persistentPlayers.Players.Values)
			{
				if (persistentPlayerData.TryRemoveDroppedBackpack(this.entityId))
				{
					Vector3i mostRecentBackpackPosition = persistentPlayerData.MostRecentBackpackPosition;
					break;
				}
			}
		}
		EntityPlayer entityPlayer = this.world.GetEntity(this.RefPlayerId) as EntityPlayer;
		if (entityPlayer != null)
		{
			if (!entityPlayer.isEntityRemote && SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				entityPlayer.SetDroppedBackpackPositions(GameManager.Instance.persistentLocalPlayer.GetDroppedBackpackPositions());
				return;
			}
			if (!this.world.IsRemote())
			{
				PersistentPlayerData persistentPlayerData2 = GameManager.Instance.persistentPlayers.EntityToPlayerMap[entityPlayer.entityId];
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackagePlayerSetBackpackPosition>().Setup(entityPlayer.entityId, persistentPlayerData2.GetDroppedBackpackPositions()), false, entityPlayer.entityId, -1, -1, null, 192, false);
			}
		}
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x000DA8AC File Offset: 0x000D8AAC
	public override void OnEntityUnload()
	{
		this.LogBackpack("OnEntityUnload markedForUnload {0}, IsDead {1}, IsDespawned {2}", new object[]
		{
			this.markedForUnload,
			this.IsDead(),
			this.IsDespawned
		});
		base.OnEntityUnload();
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x000DA8FA File Offset: 0x000D8AFA
	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		this.LogBackpack("Write", Array.Empty<object>());
		base.Write(_bw, _eStreamMode);
		_bw.Write(this.RefPlayerId);
		this.bag.Write(_bw, _eStreamMode);
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x000DA92D File Offset: 0x000D8B2D
	public override void Read(byte _version, PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.Read(_version, _br, _eStreamMode);
		this.RefPlayerId = _br.ReadInt32();
		if (_version >= 35)
		{
			this.bag.ReadInto(_br, _eStreamMode);
		}
		this.LogBackpack("Read", Array.Empty<object>());
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x000BDB81 File Offset: 0x000BBD81
	public override string GetLootList()
	{
		return this.lootList;
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x000DA968 File Offset: 0x000D8B68
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleNavObject()
	{
		if (this.RefPlayerId != -1)
		{
			EntityPlayerLocal entityPlayerLocal = this.world.GetEntity(this.RefPlayerId) as EntityPlayerLocal;
			if (entityPlayerLocal != null && this.RefPlayerId == entityPlayerLocal.entityId)
			{
				if (GamePrefs.GetInt(EnumGamePrefs.DeathPenalty) == 3 && entityPlayerLocal.GetDroppedBackpackPositions().Count == 0)
				{
					this.RefPlayerId = -1;
					return;
				}
				if (EntityClass.list[this.entityClass].NavObject != "")
				{
					this.NavObject = NavObjectManager.Instance.RegisterNavObject(EntityClass.list[this.entityClass].NavObject, base.transform, "", false);
				}
			}
		}
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x000DAA20 File Offset: 0x000D8C20
	[Conditional("DEBUG_ENTITYBACKPACK")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void LogBackpack(string format, params object[] args)
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && !this.world.IsLocalPlayer(this.RefPlayerId))
		{
			return;
		}
		string text = "?";
		if (this.bag != null)
		{
			text = string.Empty;
			int num = 0;
			for (int i = 0; i < this.bag.SlotCount; i++)
			{
				ItemStack itemStack = this.bag.ItemGrid[i];
				if (!itemStack.IsEmpty())
				{
					num++;
					if (num == 1)
					{
						text = itemStack.itemValue.ItemClass.Name;
					}
					if (num == 2)
					{
						text = text + ", " + itemStack.itemValue.ItemClass.Name;
					}
				}
			}
			text = string.Format("{0} {1} at ({2})", num, text, this.position);
		}
		int num2 = 0;
		if (ThreadManager.IsMainThread())
		{
			num2 = Time.frameCount;
		}
		format = string.Format("{0} EntityBackpack id {1}, plyrId {2}, {3} ({4}), chunk {5} ({6}), items {7} : {8}", new object[]
		{
			num2,
			this.entityId,
			this.RefPlayerId,
			this.position.ToCultureInvariantString(),
			World.toChunkXZ(this.position),
			this.addedToChunk,
			this.chunkPosAddedEntityTo,
			text,
			format
		});
		Log.Out(format, args);
	}

	// Token: 0x0400199C RID: 6556
	public int RefPlayerId = -1;

	// Token: 0x0400199D RID: 6557
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int safetyCounter;
}
