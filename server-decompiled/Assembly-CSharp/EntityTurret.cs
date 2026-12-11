using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020004E8 RID: 1256
[Preserve]
public class EntityTurret : EntityAlive
{
	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x060028AD RID: 10413 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsValidAimAssistSnapTarget
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x060028AE RID: 10414 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsValidAimAssistSlowdownTarget
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x060028AF RID: 10415 RVA: 0x000EC512 File Offset: 0x000EA712
	public override string LocalizedEntityName
	{
		get
		{
			return Localization.Get(this.EntityName, false, null);
		}
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000FCDD3 File Offset: 0x000FAFD3
	// (set) Token: 0x060028B1 RID: 10417 RVA: 0x000FCDE0 File Offset: 0x000FAFE0
	public int AmmoCount
	{
		get
		{
			return this.OriginalItemValue.Meta;
		}
		set
		{
			this.OriginalItemValue.Meta = value;
		}
	}

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000FCDEE File Offset: 0x000FAFEE
	public bool IsTurning
	{
		get
		{
			return this.IsOn && (this.YawController.IsTurning || this.PitchController.IsTurning);
		}
	}

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x060028B3 RID: 10419 RVA: 0x000FCE14 File Offset: 0x000FB014
	// (set) Token: 0x060028B4 RID: 10420 RVA: 0x000FCE39 File Offset: 0x000FB039
	public override int Health
	{
		get
		{
			return (int)Mathf.Max((float)this.OriginalItemValue.MaxUseTimes - this.OriginalItemValue.UseTimes, 1f);
		}
		set
		{
			this.OriginalItemValue.UseTimes = (float)(this.OriginalItemValue.MaxUseTimes - value);
		}
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x000FCE54 File Offset: 0x000FB054
	public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)
	{
		base.Init(_entityClass, _assets, _eModelAssets);
		EntityClass entityClass = EntityClass.list[this.entityClass];
		base.transform.tag = "E_Vehicle";
		Transform transform = base.transform;
		this.thisRigidBody = transform.GetComponent<Rigidbody>();
		if (this.thisRigidBody)
		{
			this.thisRigidBody.centerOfMass = new Vector3(0f, 0.1f, 0f);
			this.thisRigidBody.sleepThreshold = this.thisRigidBody.mass * 0.01f * 0.01f * 0.5f;
			transform.gameObject.AddComponent<CollisionCallForward>().Entity = this;
			transform.gameObject.layer = 21;
			Utils.SetTagsRecursively(transform, "E_Vehicle");
		}
		this.alertEnabled = false;
	}

	// Token: 0x060028B6 RID: 10422 RVA: 0x000FCF22 File Offset: 0x000FB122
	public override void Kill(DamageResponse _dmResponse)
	{
		_dmResponse.Fatal = false;
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetDead()
	{
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x000FCF22 File Offset: 0x000FB122
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void ClientKill(DamageResponse _dmResponse)
	{
		_dmResponse.Fatal = false;
	}

	// Token: 0x060028B9 RID: 10425 RVA: 0x000FCF2C File Offset: 0x000FB12C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override DamageResponse damageEntityLocal(DamageSource _damageSource, int _strength, bool _criticalHit, float impulseScale)
	{
		DamageResponse damageResponse = base.damageEntityLocal(_damageSource, _strength, _criticalHit, impulseScale);
		damageResponse.Fatal = false;
		return damageResponse;
	}

	// Token: 0x060028BA RID: 10426 RVA: 0x000FCF50 File Offset: 0x000FB150
	public override void OnEntityUnload()
	{
		base.OnEntityUnload();
		this.IsOn = false;
		if (GameManager.Instance != null && GameManager.Instance.World != null && this.belongsPlayerId != -1)
		{
			EntityAlive entityAlive = (EntityAlive)GameManager.Instance.World.GetEntity(this.belongsPlayerId);
			if (entityAlive != null)
			{
				entityAlive.RemoveOwnedEntity(this.entityId);
			}
		}
		this.FireController.Update();
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void AddCharacterController()
	{
	}

	// Token: 0x060028BC RID: 10428 RVA: 0x000FCFC8 File Offset: 0x000FB1C8
	public override void PostInit()
	{
		Transform transform = base.transform;
		transform.rotation = this.qrotation;
		this.StaticPosition = this.position;
		this.fallPos = this.position;
		this.YawController = transform.GetComponentInChildren<AutoTurretYawLerp>();
		this.PitchController = transform.GetComponentInChildren<AutoTurretPitchLerp>();
		this.FireController = transform.GetComponentInChildren<MiniTurretFireController>();
		this.Laser = transform.FindInChilds("turret_laser", false);
		this.Cone = transform.FindInChilds("turret_cone", false);
		PersistentPlayerData playerData = GameManager.Instance.GetPersistentPlayerList().GetPlayerData(this.OwnerID);
		if (playerData != null)
		{
			this.belongsPlayerId = playerData.EntityId;
		}
		this.HandleNavObject();
		this.InitTurret();
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x000FD079 File Offset: 0x000FB279
	public void InitTurret()
	{
		this.FireController.Init(base.EntityClass.Properties, this);
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x000FD094 File Offset: 0x000FB294
	public override void OnAddedToWorld()
	{
		base.OnAddedToWorld();
		if (this.OriginalItemValue.HasMods())
		{
			for (int i = 0; i < this.OriginalItemValue.ModificationCount; i++)
			{
				ItemValue modification = this.OriginalItemValue.GetModification(i);
				if (((modification != null) ? modification.ItemClass : null) != null && modification.ItemClass.Name == "modMeleeClubBurningShaft")
				{
					Transform transform = base.transform.FindInChilds("mod_junk_sledge_flamePrefab", false);
					if (transform)
					{
						transform.gameObject.SetActive(true);
					}
				}
			}
		}
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x000FD124 File Offset: 0x000FB324
	public override void OnUpdateEntity()
	{
		base.OnUpdateEntity();
		if (this.belongsPlayerId == -1)
		{
			PersistentPlayerList persistentPlayerList = GameManager.Instance.GetPersistentPlayerList();
			if (persistentPlayerList != null)
			{
				PersistentPlayerData playerData = persistentPlayerList.GetPlayerData(this.OwnerID);
				if (playerData != null)
				{
					this.belongsPlayerId = playerData.EntityId;
				}
			}
		}
		if (!this.Owner)
		{
			this.Owner = (EntityAlive)GameManager.Instance.World.GetEntity(this.belongsPlayerId);
			if (this.Owner != null)
			{
				this.Owner.AddOwnedEntity(this);
			}
		}
		if (this.uloam == null && this.OriginalItemValue.ItemClass != null)
		{
			this.uloam = base.gameObject.AddMissingComponent<UpdateLightOnAllMaterials>();
			this.uloam.AddRendererNameToIgnore("turret_laser");
			this.uloam.SetTintColorForItem(Vector3.one);
			if (this.OriginalItemValue.ItemClass.Properties.Values.ContainsKey(Block.PropTintColor))
			{
				this.uloam.SetTintColorForItem(Block.StringToVector3(this.OriginalItemValue.GetPropertyOverride(Block.PropTintColor, this.OriginalItemValue.ItemClass.Properties.Values[Block.PropTintColor])));
			}
			else
			{
				this.uloam.SetTintColorForItem(Block.StringToVector3(this.OriginalItemValue.GetPropertyOverride(Block.PropTintColor, "255,255,255")));
			}
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			this.IsOn = this.OriginalItemValue.PercentUsesLeft > 0f;
			if ((int)EffectManager.GetValue(PassiveEffects.MagazineSize, this.OriginalItemValue, 0f, null, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false) > 0)
			{
				this.IsOn &= this.OriginalItemValue.Meta > 0;
			}
			if (GameManager.Instance != null && GameManager.Instance.World != null && this.belongsPlayerId != -1)
			{
				this.IsOn &= this.Owner != null;
				if (this.Owner != null)
				{
					if (EffectManager.GetValue(PassiveEffects.DisableItem, this.OriginalItemValue, 0f, this.Owner, null, this.OriginalItemValue.ItemClass.ItemTags, true, true, true, true, true, 1, true, false) > 0f)
					{
						this.IsOn = false;
					}
					else
					{
						this.maxOwnerDistance = (int)EffectManager.GetValue(PassiveEffects.JunkTurretActiveRange, this.OriginalItemValue, 10f, this.Owner, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false);
						if (this.IsOn)
						{
							this.DistanceToOwner = base.GetDistanceSq(this.Owner);
							this.IsOn &= this.DistanceToOwner < (float)(this.maxOwnerDistance * this.maxOwnerDistance);
						}
						if (this.IsOn)
						{
							int num = (int)EffectManager.GetValue(PassiveEffects.JunkTurretActiveCount, this.OriginalItemValue, 1f, this.Owner, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false);
							int num2 = 0;
							for (int i = 0; i < this.Owner.ownedEntities.Count; i++)
							{
								EntityTurret entityTurret = GameManager.Instance.World.GetEntity(this.Owner.ownedEntities[i].Id) as EntityTurret;
								if (!(entityTurret == null) && entityTurret.entityId != this.entityId)
								{
									if (entityTurret.IsOn)
									{
										num2++;
									}
									this.IsOn &= num2 <= num || this.DistanceToOwner < entityTurret.DistanceToOwner || this.ForceOn;
									if (!this.IsOn)
									{
										break;
									}
								}
							}
						}
					}
				}
			}
			else if (this.IsOn)
			{
				this.IsOn &= this.belongsPlayerId == -1 && this.OwnerID == null;
			}
			this.ForceOn = false;
			if (this.TargetEntityId != this.lastTargetEntityId || this.IsOn != this.lastIsOn || this.OriginalItemValue.Equals(this.lastOriginalItemValue))
			{
				this.lastOriginalItemValue = this.OriginalItemValue.Clone();
				this.lastTargetEntityId = this.TargetEntityId;
				this.lastIsOn = this.IsOn;
				NetPackageTurretSync netPackageTurretSync = NetPackageManager.GetPackage<NetPackageTurretSync>().Setup(this.entityId, this.TargetEntityId, this.IsOn, this.OriginalItemValue);
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(netPackageTurretSync, true, -1, -1, -1, null, 192, false);
			}
		}
		if (this.Laser != null && this.IsOn != this.Laser.gameObject.activeSelf)
		{
			this.Laser.gameObject.SetActive(this.IsOn);
		}
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x000027FC File Offset: 0x000009FC
	public override void MoveEntityHeaded(Vector3 _direction, bool _isDirAbsolute)
	{
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x000FD5F0 File Offset: 0x000FB7F0
	public void InitDynamicSpawn()
	{
		for (int i = 1; i < ItemClass.list.Length - 1; i++)
		{
			if (ItemClass.list[i] != null)
			{
				string name = ItemClass.list[i].Name;
				if (name == "gunBotT1JunkSledge" || name == "gunBotT2JunkTurret")
				{
					this.OwnerID = PlatformManager.InternalLocalUserIdentifier;
					this.OriginalItemValue = new ItemValue(ItemClass.list[i].Id, false);
					this.AmmoCount = ItemClass.GetForId(ItemClass.list[i].Id).GetInitialMetadata(this.OriginalItemValue);
					this.ForceOn = true;
					PersistentPlayerData playerData = GameManager.Instance.GetPersistentPlayerList().GetPlayerData(this.OwnerID);
					if (playerData != null)
					{
						(GameManager.Instance.World.GetEntity(playerData.EntityId) as EntityAlive).AddOwnedEntity(this);
					}
				}
			}
		}
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x000FD6D4 File Offset: 0x000FB8D4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateTransform()
	{
		Vector3 vector = base.transform.position + Origin.position;
		this.position = vector;
		this.StaticPosition = vector;
		Chunk chunk = GameManager.Instance.World.GetChunkFromWorldPos((int)vector.x, (int)vector.y, (int)vector.z) as Chunk;
		if (chunk != null && chunk.IsCollisionMeshGenerated)
		{
			if (this.posCheckTimer <= 0f)
			{
				this.posCheckTimer = 0.5f;
				int modelLayer = base.GetModelLayer();
				this.SetModelLayer(2, false, null);
				float y = this.fallPos.y;
				this.fallPos = vector;
				Ray ray = new Ray(vector + Vector3.up * 0.375f, Vector3.down);
				if (Voxel.Raycast(GameManager.Instance.World, ray, 255f, 1082195969, 128, 0.25f))
				{
					this.groundUpDirection = Voxel.phyxRaycastHit.normal;
					this.fallPos.y = Voxel.voxelRayHitInfo.fmcHit.pos.y;
					if (Vector3.Dot(Vector3.up, this.groundUpDirection) < 0.7f)
					{
						this.fallPos.y = this.fallPos.y - 0.1f;
					}
					if (this.fallPos.y < y)
					{
						this.fallDelay = 5;
					}
				}
				this.SetModelLayer(modelLayer, false, null);
			}
			float deltaTime = Time.deltaTime;
			this.posCheckTimer -= deltaTime;
			this.isFalling = false;
			if (vector != this.fallPos)
			{
				this.posCheckTimer = 0f;
				int num = this.fallDelay - 1;
				this.fallDelay = num;
				if (num < 0)
				{
					this.isFalling = true;
					base.transform.position = Vector3.MoveTowards(base.transform.position, this.fallPos - Origin.position, 5f * deltaTime);
					return;
				}
			}
		}
		else
		{
			this.posCheckTimer = 0.5f;
		}
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x000FD8D2 File Offset: 0x000FBAD2
	public override void OnCollectServer(int _playerId)
	{
		this.OriginalItemValue = ItemValue.None;
		this.PickedUpWaitingToDelete = true;
		this.bPlayerStatsChanged = true;
		base.transform.gameObject.SetActive(false);
		this.world.RemoveEntity(this.entityId, EnumRemoveEntityReason.Killed);
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x000FD914 File Offset: 0x000FBB14
	public override void OnCollectLocal(int _playerId)
	{
		EntityPlayerLocal entityPlayerLocal = this.world.GetEntity(_playerId) as EntityPlayerLocal;
		LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(entityPlayerLocal);
		ItemStack itemStack = new ItemStack(this.OriginalItemValue, 1);
		if (!uiforPlayer.xui.PlayerInventory.AddItem(itemStack))
		{
			GameManager.Instance.ItemDropServer(itemStack, entityPlayerLocal.GetPosition(), Vector3.zero, _playerId, 60f, false);
		}
	}

	// Token: 0x060028C5 RID: 10437 RVA: 0x000FD975 File Offset: 0x000FBB75
	public bool CanInteract(int _interactingEntityId)
	{
		return !this.isFalling && !this.PickedUpWaitingToDelete && this.OriginalItemValue.type != 0 && (this.belongsPlayerId == _interactingEntityId || this.Health <= 1);
	}

	// Token: 0x060028C6 RID: 10438 RVA: 0x000FD9B0 File Offset: 0x000FBBB0
	public override string GetActivationText()
	{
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
		return string.Format(Localization.Get("turretPickUp", false, null), text, this.LocalizedEntityName);
	}

	// Token: 0x060028C7 RID: 10439 RVA: 0x000FDA30 File Offset: 0x000FBC30
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitLocalActivationCommands(Action<EntityActivationCommand> _addCallback)
	{
		_addCallback(new EntityActivationCommand("take", "hand", null, null));
	}

	// Token: 0x060028C8 RID: 10440 RVA: 0x000FDA49 File Offset: 0x000FBC49
	public override bool AllowActivationCommand(ReadOnlySpan<char> _commandName, EntityPlayerLocal _playerFocusing)
	{
		if (base.CommandIs(_commandName, "take"))
		{
			return this.CanInteract(_playerFocusing.entityId);
		}
		return base.AllowActivationCommand(_commandName, _playerFocusing);
	}

	// Token: 0x060028C9 RID: 10441 RVA: 0x000FDA70 File Offset: 0x000FBC70
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEntityActivated(EntityActivationCommand _command, EntityPlayerLocal _playerFocusing)
	{
		if (base.CommandIs(_command.commandId, "take"))
		{
			ItemStack itemStack = new ItemStack(this.OriginalItemValue, 1);
			if (_playerFocusing.inventory.CanTakeItem(itemStack) || _playerFocusing.bag.CanTakeItem(itemStack))
			{
				base.Collect(_playerFocusing.entityId);
				return;
			}
			GameManager.ShowTooltip(_playerFocusing, Localization.Get("xuiInventoryFullForPickup", false, null), string.Empty, "ui_denied", null, false, false, 0f);
		}
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsDead()
	{
		return false;
	}

	// Token: 0x060028CB RID: 10443 RVA: 0x000FDAEF File Offset: 0x000FBCEF
	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.Write(_bw, _eStreamMode);
		_bw.Write(1);
		this.OwnerID.ToStream(_bw, false);
		this.OriginalItemValue.Write(_bw);
		StreamUtils.Write(_bw, this.StaticPosition);
	}

	// Token: 0x060028CC RID: 10444 RVA: 0x000FDB28 File Offset: 0x000FBD28
	public override void Read(byte _version, PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.Read(_version, _br, _eStreamMode);
		int num = _br.ReadInt32();
		this.OwnerID = PlatformUserIdentifierAbs.FromStream(_br, false, false);
		this.OriginalItemValue = ItemValue.None;
		this.OriginalItemValue.Read(_br);
		if (num > 0)
		{
			this.StaticPosition = StreamUtils.ReadVector3(_br);
		}
	}

	// Token: 0x04001E94 RID: 7828
	public const int SaveVersion = 1;

	// Token: 0x04001E95 RID: 7829
	public const string JunkTurretSledgeItem = "gunBotT1JunkSledge";

	// Token: 0x04001E96 RID: 7830
	public const string JunkTurretRangedItem = "gunBotT2JunkTurret";

	// Token: 0x04001E97 RID: 7831
	public AutoTurretYawLerp YawController;

	// Token: 0x04001E98 RID: 7832
	public AutoTurretPitchLerp PitchController;

	// Token: 0x04001E99 RID: 7833
	public MiniTurretFireController FireController;

	// Token: 0x04001E9A RID: 7834
	public Transform Laser;

	// Token: 0x04001E9B RID: 7835
	public Transform Cone;

	// Token: 0x04001E9C RID: 7836
	public Material ConeMaterial;

	// Token: 0x04001E9D RID: 7837
	public Color ConeColor;

	// Token: 0x04001E9E RID: 7838
	public float CenteredYaw;

	// Token: 0x04001E9F RID: 7839
	public float CenteredPitch;

	// Token: 0x04001EA0 RID: 7840
	public bool TargetOwner;

	// Token: 0x04001EA1 RID: 7841
	public bool TargetAllies;

	// Token: 0x04001EA2 RID: 7842
	public bool TargetStrangers = true;

	// Token: 0x04001EA3 RID: 7843
	public bool TargetEnemies = true;

	// Token: 0x04001EA4 RID: 7844
	public int maxOwnerDistance = 10;

	// Token: 0x04001EA5 RID: 7845
	public ItemValue OriginalItemValue = ItemValue.None;

	// Token: 0x04001EA6 RID: 7846
	public bool PickedUpWaitingToDelete;

	// Token: 0x04001EA7 RID: 7847
	public PlatformUserIdentifierAbs OwnerID;

	// Token: 0x04001EA8 RID: 7848
	public bool IsOn;

	// Token: 0x04001EA9 RID: 7849
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Rigidbody thisRigidBody;

	// Token: 0x04001EAA RID: 7850
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public UpdateLightOnAllMaterials uloam;

	// Token: 0x04001EAB RID: 7851
	public EntityAlive Owner;

	// Token: 0x04001EAC RID: 7852
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int lastTargetEntityId = -2;

	// Token: 0x04001EAD RID: 7853
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool lastIsOn;

	// Token: 0x04001EAE RID: 7854
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public ItemValue lastOriginalItemValue = ItemValue.None;

	// Token: 0x04001EAF RID: 7855
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const float cPOSITION_UPDATE_CHECK_TIME = 0.5f;

	// Token: 0x04001EB0 RID: 7856
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float posCheckTimer = 0.5f;

	// Token: 0x04001EB1 RID: 7857
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int fallDelay;

	// Token: 0x04001EB2 RID: 7858
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 fallPos;

	// Token: 0x04001EB3 RID: 7859
	public int TargetEntityId = -1;

	// Token: 0x04001EB4 RID: 7860
	public bool ForceOn;

	// Token: 0x04001EB5 RID: 7861
	public float DistanceToOwner = float.MaxValue;

	// Token: 0x04001EB6 RID: 7862
	public Vector3 groundPosition;

	// Token: 0x04001EB7 RID: 7863
	public Vector3 groundUpDirection;

	// Token: 0x04001EB8 RID: 7864
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool isFalling;

	// Token: 0x04001EB9 RID: 7865
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 StaticPosition;

	// Token: 0x04001EBA RID: 7866
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const float cLerpTimeScale = 8f;

	// Token: 0x04001EBB RID: 7867
	public int tmpBelongsPlayerID;
}
