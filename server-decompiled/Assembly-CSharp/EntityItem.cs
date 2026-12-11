using System;
using System.Collections.Generic;
using System.Globalization;
using AssetManagement;
using Audio;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020004C0 RID: 1216
[Preserve]
public class EntityItem : Entity
{
	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x0600265B RID: 9819 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override Entity.EnumPositionUpdateMovementType positionUpdateMovementType
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return Entity.EnumPositionUpdateMovementType.Instant;
		}
	}

	// Token: 0x0600265C RID: 9820 RVA: 0x000EAA3B File Offset: 0x000E8C3B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitLocalActivationCommands(Action<EntityActivationCommand> _addCallback)
	{
		_addCallback(new EntityActivationCommand("take", "hand", null, null));
		_addCallback(new EntityActivationCommand("search", "search", null, null));
	}

	// Token: 0x0600265D RID: 9821 RVA: 0x000EAA6C File Offset: 0x000E8C6C
	public override bool AllowActivationCommand(ReadOnlySpan<char> _commandName, EntityPlayerLocal _playerFocusing)
	{
		if (base.CommandIs(_commandName, "take"))
		{
			return this.CanCollect() && this.onGround;
		}
		if (base.CommandIs(_commandName, "search"))
		{
			return this.bag != null;
		}
		return base.AllowActivationCommand(_commandName, _playerFocusing);
	}

	// Token: 0x0600265E RID: 9822 RVA: 0x000EAAB8 File Offset: 0x000E8CB8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEntityActivated(EntityActivationCommand _command, EntityPlayerLocal _playerFocusing)
	{
		if (!base.CommandIs(_command.commandId, "take"))
		{
			if (base.CommandIs(_command.commandId, "search"))
			{
				LockManager.Instance.LockRequestLocal(this, 0);
			}
			return;
		}
		if (_playerFocusing.inventory.CanTakeItem(this.itemStack) || _playerFocusing.bag.CanTakeItem(this.itemStack))
		{
			base.Collect(_playerFocusing.entityId);
			return;
		}
		GameManager.ShowTooltip(_playerFocusing, Localization.Get("xuiInventoryFullForPickup", false, null), string.Empty, "ui_denied", null, false, false, 0f);
	}

	// Token: 0x0600265F RID: 9823 RVA: 0x000EAB5C File Offset: 0x000E8D5C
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
		if (this.CanCollect() && this.onGround)
		{
			string localizedItemName = ItemClass.GetForId(this.itemStack.itemValue.type).GetLocalizedItemName();
			if (this.itemStack.count > 1)
			{
				return string.Format(Localization.Get("itemTooltipFocusedSeveral", false, null), text, localizedItemName, this.itemStack.count);
			}
			return string.Format(Localization.Get("itemTooltipFocusedOne", false, null), text, localizedItemName);
		}
		else
		{
			if (this.bag == null)
			{
				return string.Empty;
			}
			string text2 = Localization.Get(this.LocalizedEntityName, false, null);
			if (!this.bag.Touched)
			{
				return string.Format(Localization.Get("lootTooltipNew", false, null), text, text2);
			}
			if (this.bag.IsEmpty())
			{
				return string.Format(Localization.Get("lootTooltipEmpty", false, null), text, text2);
			}
			return string.Format(Localization.Get("lootTooltipTouched", false, null), text, text2);
		}
	}

	// Token: 0x06002660 RID: 9824 RVA: 0x000EACAC File Offset: 0x000E8EAC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		this.usePhysicsMaster = true;
		this.isPhysicsMaster = SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer;
		base.Awake();
		this.yOffset = 0.15f;
		EntityItem.ItemInstanceCount++;
		Collider component = base.GetComponent<Collider>();
		if (component)
		{
			component.enabled = false;
		}
	}

	// Token: 0x06002661 RID: 9825 RVA: 0x000EAD04 File Offset: 0x000E8F04
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~EntityItem()
	{
		EntityItem.ItemInstanceCount--;
	}

	// Token: 0x06002662 RID: 9826 RVA: 0x000EAD38 File Offset: 0x000E8F38
	public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)
	{
		base.Init(_entityClass, _assets, _eModelAssets);
		this.itemRB = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06002663 RID: 9827 RVA: 0x000EAD50 File Offset: 0x000E8F50
	public override void PostInit()
	{
		base.PostInit();
		base.PhysicsSetRB(this.itemRB);
		base.transform.eulerAngles = this.rotation;
		if (this.itemClass != null)
		{
			this.stickPercent = this.itemClass.Properties.GetFloat("StickPercent");
			if (this.itemStack != null)
			{
				this.itemWorldData = this.itemClass.CreateWorldData(GameManager.Instance, this, this.itemStack.itemValue, this.belongsPlayerId);
			}
		}
	}

	// Token: 0x06002664 RID: 9828 RVA: 0x000EADD4 File Offset: 0x000E8FD4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleNavObject()
	{
		if (!this.bWasThrown)
		{
			return;
		}
		if (this.itemClass != null && this.OwnerId != -1 && this.world.GetEntity(this.OwnerId) as EntityPlayerLocal != null && this.itemClass.NavObject != "")
		{
			this.NavObject = NavObjectManager.Instance.RegisterNavObject(this.itemClass.NavObject, base.transform, "", false);
		}
	}

	// Token: 0x06002665 RID: 9829 RVA: 0x000EAE58 File Offset: 0x000E9058
	public void SetItemStack(ItemStack _itemStack)
	{
		if (this.itemStack == null)
		{
			this.itemStack = ItemStack.Empty;
		}
		this.lastCachedItemStack = this.itemStack.Clone();
		this.itemStack = _itemStack;
		this.itemClass = ItemClass.GetForId(this.itemStack.itemValue.type);
		this.distractionRadiusSq = EffectManager.GetValue(PassiveEffects.DistractionRadius, this.itemStack.itemValue, 0f, null, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false);
		this.distractionRadiusSq *= this.distractionRadiusSq;
		this.distractionLifetime = Mathf.FloorToInt(EffectManager.GetValue(PassiveEffects.DistractionLifetime, this.itemStack.itemValue, 0f, null, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false));
		this.distractionEatTicks = Mathf.FloorToInt(EffectManager.GetValue(PassiveEffects.DistractionEatTicks, this.itemStack.itemValue, 0f, null, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false));
		this.distractionStrength = EffectManager.GetValue(PassiveEffects.DistractionStrength, this.itemStack.itemValue, 0f, null, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false);
	}

	// Token: 0x06002666 RID: 9830 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public new void FixedUpdate()
	{
	}

	// Token: 0x06002667 RID: 9831 RVA: 0x000EAF88 File Offset: 0x000E9188
	public override void OnUpdateEntity()
	{
		base.OnUpdateEntity();
		if (!this.bMeshCreated)
		{
			this.createMesh();
		}
		if (this.itemWorldData != null)
		{
			this.itemClass.OnDroppedUpdate(this.itemWorldData);
		}
		if (Utils.FastAbs(this.position.y - this.prevPos.y) < 0.1f)
		{
			this.onGroundCounter++;
			if (this.onGroundCounter > 10)
			{
				this.onGround = true;
			}
		}
		if (this.isPhysicsMaster && !SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && (this.ticksExisted & 1) != 0)
		{
			base.PhysicsMasterSendToServer(base.transform);
		}
		this.checkGravitySetting(this.isPhysicsMaster);
		if (this.isEntityRemote)
		{
			return;
		}
		if (!this.modelAsset.Instance)
		{
			this.modelAsset.Destroy();
			this.modelAsset = default(InstanceHandle<GameObject>);
			this.lifetime = 0f;
		}
		this.lifetime -= 0.05f;
		if (this.lifetime <= 0f)
		{
			this.SetDead();
		}
		if (this.itemClass != null && this.itemClass.IsEatDistraction && this.distractionLifetime > 0 && this.distractionEatTicks <= 0)
		{
			this.SetDead();
		}
		if (base.transform.position.y + Origin.position.y < 0f)
		{
			this.SetDead();
		}
		if (!this.IsDead())
		{
			this.tickDistraction();
		}
	}

	// Token: 0x06002668 RID: 9832 RVA: 0x000EB0FF File Offset: 0x000E92FF
	[PublicizedFrom(EAccessModifier.Private)]
	public void playThrowSound(string _name)
	{
		Manager.Play(this, "throw" + _name, 1f, false);
		Manager.Play(this, "throwdefault", 1f, false);
	}

	// Token: 0x06002669 RID: 9833 RVA: 0x000EB12B File Offset: 0x000E932B
	public override int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float impulseScale = 1f)
	{
		if (_strength >= 99999)
		{
			this.lifetime = 0f;
		}
		return base.DamageEntity(_damageSource, _strength, _criticalHit, impulseScale);
	}

	// Token: 0x0600266A RID: 9834 RVA: 0x000EB14C File Offset: 0x000E934C
	public override void OnDamagedByExplosion()
	{
		if (this.itemWorldData != null)
		{
			ItemClass forId = ItemClass.GetForId(this.itemStack.itemValue.type);
			if (forId != null)
			{
				forId.OnDamagedByExplosion(this.itemWorldData);
			}
		}
	}

	// Token: 0x0600266B RID: 9835 RVA: 0x000EB188 File Offset: 0x000E9388
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void createMesh()
	{
		if (this.itemStack.itemValue.type == 0 || this.itemClass == null)
		{
			Log.Error(string.Format("Could not create item with id {0}", this.itemStack.itemValue.type));
			this.SetDead();
			return;
		}
		if (this.modelAsset.Instance != null && this.lastCachedItemStack.itemValue.type != 0)
		{
			this.modelAsset.Destroy();
			this.modelAsset = default(InstanceHandle<GameObject>);
		}
		float num = 0f;
		Vector3 zero = Vector3.zero;
		if (this.itemClass.IsBlock())
		{
			BlockValue blockValue = this.itemStack.itemValue.ToBlockValue(false);
			if (this.modelAsset.Instance == null)
			{
				this.modelAsset = new InstanceHandle<GameObject>(ItemClassBlock.CreateMesh(null, null, blockValue, null, Vector3.zero, base.transform, BlockShape.MeshPurpose.Drop, default(TextureFullArray)).gameObject);
			}
			Block block = blockValue.Block;
			if (block.Properties.Values.ContainsKey("DropScale"))
			{
				num = StringParsers.ParseFloat(block.Properties.Values["DropScale"], 0, -1, NumberStyles.Any);
			}
		}
		else
		{
			if (this.modelAsset.Instance == null)
			{
				this.modelAsset = this.itemClass.CloneModel(this.itemStack.itemValue, base.transform, BlockShape.MeshPurpose.Drop);
			}
			if (this.itemClass.Properties.Values.ContainsKey("DropScale"))
			{
				num = StringParsers.ParseFloat(this.itemClass.Properties.Values["DropScale"], 0, -1, NumberStyles.Any);
			}
		}
		if (num != 0f)
		{
			this.modelAsset.Instance.transform.localScale = new Vector3(num, num, num);
		}
		this.modelAsset.Instance.transform.localEulerAngles = this.itemClass.GetDroppedCorrectionRotation();
		this.modelAsset.Instance.transform.localPosition = zero;
		bool flag = true;
		Collider[] componentsInChildren = this.modelAsset.Instance.GetComponentsInChildren<Collider>();
		int num2 = 0;
		while (componentsInChildren != null && num2 < componentsInChildren.Length)
		{
			Collider collider = componentsInChildren[num2];
			Rigidbody component = collider.gameObject.GetComponent<Rigidbody>();
			if ((component && component.isKinematic) || (collider is MeshCollider && !((MeshCollider)collider).convex))
			{
				collider.enabled = false;
			}
			else
			{
				collider.gameObject.layer = 13;
				collider.enabled = true;
				flag = false;
				collider.gameObject.AddMissingComponent<RootTransformRefEntity>();
			}
			num2++;
		}
		base.transform.GetComponent<Collider>().enabled = flag;
		this.modelAsset.Instance.SetActive(true);
		if (this.itemWorldData != null)
		{
			this.itemClass.OnMeshCreated(this.itemWorldData);
		}
		this.bMeshCreated = true;
		this.meshRenderers = this.modelAsset.Instance.GetComponentsInChildren<Renderer>(true);
		this.VisiblityCheck(0f, false);
	}

	// Token: 0x0600266C RID: 9836 RVA: 0x000EB49E File Offset: 0x000E969E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CleanupAssets()
	{
		base.CleanupAssets();
		this.modelAsset.Destroy();
		this.modelAsset = default(InstanceHandle<GameObject>);
	}

	// Token: 0x0600266D RID: 9837 RVA: 0x000EB4C0 File Offset: 0x000E96C0
	[PublicizedFrom(EAccessModifier.Private)]
	public void checkGravitySetting(bool hasGravity)
	{
		bool flag = hasGravity && !this.stickT;
		if (this.useGravity != flag)
		{
			this.useGravity = flag;
			Rigidbody rigidbody = this.itemRB;
			if (flag)
			{
				rigidbody.useGravity = true;
				rigidbody.isKinematic = false;
				rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
				return;
			}
			rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			rigidbody.useGravity = false;
			rigidbody.isKinematic = true;
		}
	}

	// Token: 0x0600266E RID: 9838 RVA: 0x000EB528 File Offset: 0x000E9728
	public override void AddVelocity(Vector3 _vel)
	{
		this.bWasThrown = true;
		base.SetAirBorne(true);
		if (!this.bMeshCreated)
		{
			this.createMesh();
		}
		this.checkGravitySetting(this.isPhysicsMaster);
		if (this.isPhysicsMaster)
		{
			this.itemRB.angularVelocity = this.rand.RandomOnUnitSphere * (1f + _vel.magnitude * this.rand.RandomFloat * 8f);
			this.itemRB.AddForce(_vel * 6f, ForceMode.Impulse);
		}
	}

	// Token: 0x0600266F RID: 9839 RVA: 0x000EB5B8 File Offset: 0x000E97B8
	public override void VisiblityCheck(float _distanceSqr, bool _masterIsZooming)
	{
		if (this.modelAsset.Instance && this.meshRenderers != null)
		{
			bool flag = _distanceSqr < (float)(_masterIsZooming ? 8100 : 3600);
			if (this.ticksExisted < 3 && _distanceSqr < 0.64000005f)
			{
				flag = false;
			}
			for (int i = 0; i < this.meshRenderers.Length; i++)
			{
				this.meshRenderers[i].enabled = flag;
			}
		}
	}

	// Token: 0x06002670 RID: 9840 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool CanCollideWith(Entity _other)
	{
		return true;
	}

	// Token: 0x06002671 RID: 9841 RVA: 0x000EB627 File Offset: 0x000E9827
	public virtual bool CanCollect()
	{
		return this.itemClass != null && this.itemClass.CanCollect(this.itemStack.itemValue);
	}

	// Token: 0x06002672 RID: 9842 RVA: 0x000EB649 File Offset: 0x000E9849
	public override void OnCollectServer(int _playerId)
	{
		this.world.RemoveEntity(this.entityId, EnumRemoveEntityReason.Killed);
	}

	// Token: 0x06002673 RID: 9843 RVA: 0x000EB660 File Offset: 0x000E9860
	public override void OnCollectLocal(int _playerId)
	{
		EntityPlayerLocal entityPlayerLocal = this.world.GetEntity(_playerId) as EntityPlayerLocal;
		LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(entityPlayerLocal);
		bool flag = entityPlayerLocal.inventory.IsHoldingItemActionRunning();
		int num = (flag ? uiforPlayer.xui.PlayerInventory.CountAvailableSpaceForItem(this.itemStack.itemValue, false) : (-1));
		if ((!flag || num - this.itemStack.itemValue.ItemClass.MaxCount > this.itemStack.count) && uiforPlayer.xui.PlayerInventory.AddItem(this.itemStack))
		{
			return;
		}
		GameManager.Instance.ItemDropServer(this.itemStack, base.GetPosition(), Vector3.zero, _playerId, 60f, false);
	}

	// Token: 0x06002674 RID: 9844 RVA: 0x000EB713 File Offset: 0x000E9913
	public override Transform GetModelTransform()
	{
		return this.modelAsset.Instance.transform;
	}

	// Token: 0x06002675 RID: 9845 RVA: 0x000EB725 File Offset: 0x000E9925
	public override void PhysicsMasterBecome()
	{
		this.checkGravitySetting(true);
		base.PhysicsMasterBecome();
	}

	// Token: 0x06002676 RID: 9846 RVA: 0x000EB734 File Offset: 0x000E9934
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateTransform()
	{
		if (!this.isPhysicsMaster)
		{
			float deltaTime = Time.deltaTime;
			base.transform.position = Vector3.Lerp(base.transform.position, this.position - Origin.position, deltaTime * 7f);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, this.qrotation, deltaTime * 3f);
			return;
		}
		Vector3 position = base.transform.position;
		if (!float.IsNaN(position.x) && !float.IsNaN(position.y) && !float.IsNaN(position.z) && !float.IsInfinity(position.x) && !float.IsInfinity(position.y) && !float.IsInfinity(position.z))
		{
			this.SetPosition(position + Origin.position, true);
		}
		Quaternion rotation = base.transform.rotation;
		Vector3 eulerAngles = rotation.eulerAngles;
		if (!float.IsNaN(eulerAngles.x) && !float.IsNaN(eulerAngles.y) && !float.IsNaN(eulerAngles.z) && !float.IsInfinity(eulerAngles.x) && !float.IsInfinity(eulerAngles.y) && !float.IsInfinity(eulerAngles.z))
		{
			this.SetRotation(eulerAngles);
			this.qrotation = rotation;
		}
	}

	// Token: 0x06002677 RID: 9847 RVA: 0x000EB888 File Offset: 0x000E9A88
	[PublicizedFrom(EAccessModifier.Private)]
	public void LateUpdate()
	{
		if (this.stickT)
		{
			Vector3 vector = this.stickT.TransformPoint(this.stickRelativePos);
			base.transform.position = vector;
			base.transform.rotation = this.stickT.rotation * this.stickRot;
		}
	}

	// Token: 0x06002678 RID: 9848 RVA: 0x000EB8E4 File Offset: 0x000E9AE4
	[PublicizedFrom(EAccessModifier.Private)]
	public void tickDistraction()
	{
		if (this.itemClass == null || this.distractionLifetime <= 0)
		{
			return;
		}
		if ((this.isCollided || !this.itemClass.IsRequireContactDistraction) && this.distractionRadiusSq > 0f)
		{
			int num = this.nextDistractionTick + 1;
			this.nextDistractionTick = num;
			if (num > 20)
			{
				this.nextDistractionTick = 0;
				Vector3 position = this.position;
				Bounds bounds = new Bounds(position, new Vector3(this.distractionRadiusSq, this.distractionRadiusSq, this.distractionRadiusSq));
				this.world.GetEntitiesInBounds(typeof(EntityAlive), bounds, EntityItem.distractionTargets);
				for (int i = 0; i < EntityItem.distractionTargets.Count; i++)
				{
					EntityAlive entityAlive = (EntityAlive)EntityItem.distractionTargets[i];
					if (!entityAlive.IsSleeping && entityAlive.distraction == null)
					{
						EntityClass entityClass = EntityClass.list[entityAlive.entityClass];
						if (this.itemClass.DistractionTags.IsEmpty || this.itemClass.DistractionTags.Test_AnySet(entityClass.Tags))
						{
							float distanceSq = base.GetDistanceSq(entityAlive);
							if (distanceSq <= this.distractionRadiusSq && (entityAlive.pendingDistraction == null || distanceSq < entityAlive.pendingDistractionDistanceSq))
							{
								float num2 = entityAlive.distractionResistance - this.distractionStrength;
								if (num2 <= 0f || num2 < this.rand.RandomFloat * 100f)
								{
									entityAlive.pendingDistraction = this;
									entityAlive.pendingDistractionDistanceSq = distanceSq;
								}
							}
						}
					}
				}
				EntityItem.distractionTargets.Clear();
				if (this.distractionLifetime > 0)
				{
					this.distractionLifetime--;
				}
			}
		}
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x000EBAA4 File Offset: 0x000E9CA4
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnCollisionEnter(Collision collision)
	{
		if (!this.CanCollide(collision))
		{
			return;
		}
		this.CheckStick(collision);
		if (!this.isCollided)
		{
			this.isCollided = true;
			if (this.isPhysicsMaster && !SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				base.PhysicsMasterSendToServer(base.transform);
			}
		}
		if (this.contactPoints == null)
		{
			this.contactPoints = new List<ContactPoint>(2);
		}
		for (int i = collision.GetContacts(this.contactPoints) - 1; i >= 0; i--)
		{
			ContactPoint contactPoint = this.contactPoints[i];
			if (Utils.FastAbs(Vector3.Dot(collision.relativeVelocity, contactPoint.normal)) >= 1f)
			{
				Entity hitRootEntity = GameUtils.GetHitRootEntity(contactPoint.otherCollider.transform.tag, contactPoint.otherCollider.transform);
				if (hitRootEntity != null)
				{
					string value = EntityClass.list[hitRootEntity.entityClass].Properties.GetValue("SurfaceCategory");
					if (!string.IsNullOrEmpty(value) && this.itemClass != null && this.itemClass.MadeOfMaterial != null)
					{
						this.playThrowSound(this.itemClass.MadeOfMaterial.id + "hit" + value);
						return;
					}
					break;
				}
				else
				{
					Vector3i vector3i = World.worldToBlockPos(contactPoint.point - 0.25f * contactPoint.normal + Origin.position);
					BlockValue blockValue = this.world.GetBlock(vector3i);
					if (blockValue.isair)
					{
						WorldRayHitInfo worldRayHitInfo = new WorldRayHitInfo();
						GameUtils.FindMasterBlockForEntityModelBlock(this.world, -contactPoint.normal, contactPoint.otherCollider.transform.tag, contactPoint.point + Origin.position, contactPoint.otherCollider.transform, worldRayHitInfo);
						vector3i = worldRayHitInfo.hit.blockPos;
						blockValue = this.world.GetBlock(vector3i);
						if (blockValue.isair)
						{
							goto IL_02FB;
						}
					}
					float num = Utils.FastAbs(contactPoint.normal.x);
					float num2 = Utils.FastAbs(contactPoint.normal.y);
					float num3 = Utils.FastAbs(contactPoint.normal.z);
					BlockFace blockFace = BlockFace.Top;
					if (num >= num2 && num >= num3)
					{
						if (contactPoint.normal.x < 0f)
						{
							blockFace = BlockFace.East;
						}
						else if (contactPoint.normal.x > 0f)
						{
							blockFace = BlockFace.West;
						}
					}
					else if (num3 >= num && num3 >= num2)
					{
						if (contactPoint.normal.z < 0f)
						{
							blockFace = BlockFace.North;
						}
						else if (contactPoint.normal.z > 0f)
						{
							blockFace = BlockFace.South;
						}
					}
					else if (contactPoint.normal.y < 0f)
					{
						blockFace = BlockFace.Bottom;
					}
					string surfaceCategory = blockValue.Block.GetMaterialForSide(blockValue, blockFace).SurfaceCategory;
					if (this.itemClass != null && this.itemClass.MadeOfMaterial != null)
					{
						this.playThrowSound(this.itemClass.MadeOfMaterial.id + "hit" + surfaceCategory);
						return;
					}
					break;
				}
			}
			IL_02FB:;
		}
	}

	// Token: 0x0600267A RID: 9850 RVA: 0x000EBDB8 File Offset: 0x000E9FB8
	[PublicizedFrom(EAccessModifier.Private)]
	public bool CanCollide(Collision collision)
	{
		if (GameManager.Instance.World == null)
		{
			return false;
		}
		if (!this.bWasThrown && this.itemClass is ItemClassTimeBomb)
		{
			return false;
		}
		Transform transform = collision.transform;
		if (!transform)
		{
			return false;
		}
		string tag = transform.tag;
		if (tag != null && tag.StartsWith("E_"))
		{
			Transform hitRootTransform = GameUtils.GetHitRootTransform(tag, transform);
			if (hitRootTransform != null)
			{
				Entity component = hitRootTransform.GetComponent<Entity>();
				if (component != null && component.entityId == this.belongsPlayerId)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600267B RID: 9851 RVA: 0x000EBE44 File Offset: 0x000EA044
	[PublicizedFrom(EAccessModifier.Private)]
	public void CheckStick(Collision collision)
	{
		if (this.stickPercent <= 0f)
		{
			return;
		}
		float num = 1f - this.stickPercent;
		this.itemRB.velocity *= num;
		this.itemRB.angularVelocity *= num;
		if (this.stickPercent >= 1f && !this.stickT)
		{
			this.stickT = collision.transform;
			this.stickRelativePos = this.stickT.InverseTransformPoint(base.transform.position);
			this.stickRot = Quaternion.Inverse(this.stickT.rotation) * base.transform.rotation;
			Collider[] componentsInChildren = this.itemRB.GetComponentsInChildren<Collider>();
			for (int i = componentsInChildren.Length - 1; i >= 0; i--)
			{
				componentsInChildren[i].gameObject.layer = 0;
			}
			this.checkGravitySetting(this.isPhysicsMaster);
			this.PlayOneShot(this.itemClass.SoundStick, false, false, false, null, 1f);
		}
	}

	// Token: 0x0600267C RID: 9852 RVA: 0x000EBF58 File Offset: 0x000EA158
	public override string ToString()
	{
		if (this.itemStack.itemValue.HasQuality)
		{
			return string.Format("[type={0}, name={1}, cnt={2}, quality={3}]", new object[]
			{
				base.GetType().Name,
				this.itemClass.Name,
				this.itemStack.count,
				this.itemStack.itemValue.Quality
			});
		}
		return string.Format("[type={0}, name={1}, cnt={2}]", base.GetType().Name, (this.itemClass != null) ? this.itemClass.Name : string.Empty, this.itemStack.count);
	}

	// Token: 0x0600267D RID: 9853 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsQRotationUsed()
	{
		return true;
	}

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x0600267E RID: 9854 RVA: 0x000EC00E File Offset: 0x000EA20E
	public bool IsDistractionActive
	{
		get
		{
			return this.distractionLifetime > 0;
		}
	}

	// Token: 0x04001C8C RID: 7308
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Rigidbody itemRB;

	// Token: 0x04001C8D RID: 7309
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool useGravity;

	// Token: 0x04001C8E RID: 7310
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Renderer[] meshRenderers;

	// Token: 0x04001C8F RID: 7311
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public InstanceHandle<GameObject> modelAsset;

	// Token: 0x04001C90 RID: 7312
	public ItemStack itemStack = ItemStack.Empty;

	// Token: 0x04001C91 RID: 7313
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public ItemStack lastCachedItemStack = ItemStack.Empty;

	// Token: 0x04001C92 RID: 7314
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool bMeshCreated;

	// Token: 0x04001C93 RID: 7315
	public ItemClass itemClass;

	// Token: 0x04001C94 RID: 7316
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float stickPercent;

	// Token: 0x04001C95 RID: 7317
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform stickT;

	// Token: 0x04001C96 RID: 7318
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 stickRelativePos;

	// Token: 0x04001C97 RID: 7319
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Quaternion stickRot;

	// Token: 0x04001C98 RID: 7320
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public ItemWorldData itemWorldData;

	// Token: 0x04001C99 RID: 7321
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool bWasThrown;

	// Token: 0x04001C9A RID: 7322
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int onGroundCounter;

	// Token: 0x04001C9B RID: 7323
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int distractionLifetime;

	// Token: 0x04001C9C RID: 7324
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float distractionStrength;

	// Token: 0x04001C9D RID: 7325
	public int distractionEatTicks;

	// Token: 0x04001C9E RID: 7326
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int nextDistractionTick;

	// Token: 0x04001C9F RID: 7327
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float distractionRadiusSq;

	// Token: 0x04001CA0 RID: 7328
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static List<Entity> distractionTargets = new List<Entity>();

	// Token: 0x04001CA1 RID: 7329
	public int OwnerId = -1;

	// Token: 0x04001CA2 RID: 7330
	public static int ItemInstanceCount;

	// Token: 0x04001CA3 RID: 7331
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<ContactPoint> contactPoints;
}
