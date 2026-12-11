using System;
using System.Collections.Generic;
using Audio;
using SandboxOptions;
using Services.Analytics.Events;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020005B4 RID: 1460
[Preserve]
public class ItemActionEat : ItemAction
{
	// Token: 0x06002FE4 RID: 12260 RVA: 0x00131403 File Offset: 0x0012F603
	public override ItemActionData CreateModifierData(ItemInventoryData _invData, int _indexInEntityOfAction)
	{
		return new ItemActionEat.MyInventoryData(_invData, _indexInEntityOfAction);
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x0013140C File Offset: 0x0012F60C
	public override void ReadFrom(DynamicProperties _props)
	{
		base.ReadFrom(_props);
		this.Consume = true;
		_props.ParseBool("Consume", ref this.Consume);
		if (_props.Values.ContainsKey("Create_item"))
		{
			this.CreateItem = _props.Values["Create_item"];
			if (_props.Values.ContainsKey("Create_item_count"))
			{
				this.CreateItemCount = int.Parse(_props.Values["Create_item_count"]);
			}
			else
			{
				this.CreateItemCount = 1;
			}
			if (_props.Values.ContainsKey("Use_jar_refund"))
			{
				this.UseJarRefund = StringParsers.ParseBool(_props.Values["Use_jar_refund"], 0, -1, true);
			}
		}
		else
		{
			this.CreateItem = null;
			this.CreateItemCount = 0;
			this.UseJarRefund = false;
		}
		string @string = _props.GetString("BlocksAllowed");
		if (@string.Length > 0)
		{
			string[] array = @string.Split(',', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				Block blockByName = Block.GetBlockByName(text, true);
				if (blockByName == null)
				{
					Log.Error("ItemActionEat BlocksAllowed invalid " + text);
				}
				else
				{
					if (this.ConditionBlockTypes == null)
					{
						this.ConditionBlockTypes = new HashSet<int>();
					}
					this.ConditionBlockTypes.Add(blockByName.blockID);
				}
			}
			if (this.ConditionBlockTypes != null && this.ConditionBlockTypes.Count == 0)
			{
				this.ConditionBlockTypes = null;
			}
		}
		_props.ParseString("PromptDescription", ref this.PromptDescription);
		_props.ParseString("PromptTitle", ref this.PromptTitle);
		_props.ParseFloat("SmellUse", ref this.smellUse);
		if (this.PromptDescription != null)
		{
			this.UsePrompt = true;
		}
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x001315B9 File Offset: 0x0012F7B9
	public override string CanInteract(ItemActionData _actionData)
	{
		if (!_actionData.invData.holdingEntity.isHeadUnderwater && this.IsValidConditions(_actionData))
		{
			return "lblContextActionDrink";
		}
		return null;
	}

	// Token: 0x06002FE7 RID: 12263 RVA: 0x001315E0 File Offset: 0x0012F7E0
	public bool NeedPrompt(ItemActionData _actionData)
	{
		ItemActionEat.MyInventoryData myInventoryData = (ItemActionEat.MyInventoryData)_actionData;
		return this.UsePrompt && !myInventoryData.bPromptChecked;
	}

	// Token: 0x06002FE8 RID: 12264 RVA: 0x00131608 File Offset: 0x0012F808
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsValidConditions(ItemActionData _actionData)
	{
		EntityAlive holdingEntity = _actionData.invData.holdingEntity;
		if (this.ConditionBlockTypes != null)
		{
			Ray lookRay = holdingEntity.GetLookRay();
			int modelLayer = holdingEntity.GetModelLayer();
			holdingEntity.SetModelLayer(2, false, null);
			Voxel.Raycast(_actionData.invData.world, lookRay, 2.5f, 131, (holdingEntity is EntityPlayer) ? 0.2f : 0.4f);
			holdingEntity.SetModelLayer(modelLayer, false, null);
			WorldRayHitInfo voxelRayHitInfo = Voxel.voxelRayHitInfo;
			if (!GameUtils.IsBlockOrTerrain(voxelRayHitInfo.tag))
			{
				return false;
			}
			BlockValue blockValue = voxelRayHitInfo.hit.blockValue;
			bool flag = false;
			using (HashSet<int>.Enumerator enumerator = this.ConditionBlockTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == 240)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag ? (!voxelRayHitInfo.hit.waterValue.HasMass()) : (!this.ConditionBlockTypes.Contains(blockValue.type)))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x00131724 File Offset: 0x0012F924
	public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)
	{
		if (!_bReleased)
		{
			return;
		}
		if (Time.time - _actionData.lastUseTime < this.Delay)
		{
			return;
		}
		if (this.IsActionRunning(_actionData))
		{
			return;
		}
		if (!this.IsValidConditions(_actionData))
		{
			return;
		}
		EntityAlive holdingEntity = _actionData.invData.holdingEntity;
		if (EffectManager.GetValue(PassiveEffects.DisableItem, holdingEntity.inventory.holdingItemItemValue, 0f, holdingEntity, null, _actionData.invData.item.ItemTags, true, true, true, true, true, 1, true, false) > 0f)
		{
			_actionData.lastUseTime = Time.time + 1f;
			Manager.PlayInsidePlayerHead("twitch_no_attack", -1, 0f, false, false);
			return;
		}
		_actionData.lastUseTime = Time.time;
		if (this.UseAnimation)
		{
			if (holdingEntity.emodel != null && holdingEntity.emodel.avatarController != null)
			{
				holdingEntity.emodel.avatarController.SetMeleeAttackSpeed(1f);
			}
			holdingEntity.RightArmAnimationUse = true;
			if (this.soundStart != null)
			{
				holdingEntity.PlayOneShot(this.soundStart, false, false, false, null, 1f);
			}
			((ItemActionEat.MyInventoryData)_actionData).bEatingStarted = true;
			((ItemActionEat.MyInventoryData)_actionData).bEatingFinished = false;
			return;
		}
		this.ExecuteInstantAction(holdingEntity, _actionData.invData.itemStack, true, null);
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x00131864 File Offset: 0x0012FA64
	public override bool ExecuteInstantAction(EntityAlive ent, ItemStack stack, bool isHeldItem, XUiC_ItemStack stackController)
	{
		ent.MinEventContext.ItemValue = stack.itemValue;
		ent.MinEventContext.ItemValue.FireEvent(MinEventTypes.onSelfPrimaryActionStart, ent.MinEventContext);
		ent.FireEvent(MinEventTypes.onSelfPrimaryActionStart, false);
		if (this.soundStart != null)
		{
			ent.PlayOneShot(this.soundStart, this.Sound_in_head, false, false, null, 1f);
		}
		EntityPlayer entityPlayer = ent as EntityPlayer;
		QuestEventManager.Current.UsedItem(stack.itemValue);
		if (this.Consume)
		{
			if (stack.itemValue.MaxUseTimes > 0 && stack.itemValue.UseTimes + 1f < (float)stack.itemValue.MaxUseTimes)
			{
				stack.itemValue.UseTimes += EffectManager.GetValue(PassiveEffects.DegradationPerUse, stack.itemValue, 1f, ent, null, stack.itemValue.ItemClass.ItemTags, true, true, true, true, true, 1, true, false) * ItemAction.ItemDegradationModifier;
				return true;
			}
			if (isHeldItem)
			{
				ent.inventory.ToolBeltChangeType = new ToolBeltUsageEventData.ChangeTypes?(ToolBeltUsageEventData.ChangeTypes.RemovedConsumedStack);
				ent.inventory.DecHoldingItem(1);
				ent.inventory.ToolBeltChangeType = null;
			}
			else
			{
				int num = stack.count;
				stack.count = num - 1;
			}
			if (stackController != null)
			{
				ItemStack itemStack = stackController.ItemStack;
				int num = itemStack.count;
				itemStack.count = num - 1;
				if (stackController.ItemStack.count == 0)
				{
					stackController.ItemStack = ItemStack.Empty;
				}
				stackController.ForceRefreshItemStack();
			}
		}
		if (stackController != null)
		{
			ent.MinEventContext.ItemValue = stack.itemValue;
			ent.MinEventContext.ItemValue.FireEvent(MinEventTypes.onSelfPrimaryActionEnd, ent.MinEventContext);
			ent.FireEvent(MinEventTypes.onSelfPrimaryActionEnd, false);
		}
		if (this.CreateItem != null && this.CreateItemCount > 0 && (!this.UseJarRefund || SandboxOptionManager.GetFloat(global::SandboxOptions.SandboxOptions.JarRefund) > entityPlayer.rand.RandomRange(1f)))
		{
			ItemStack itemStack2 = new ItemStack(ItemClass.GetItem(this.CreateItem, false), this.CreateItemCount);
			if (!LocalPlayerUI.GetUIForPlayer(entityPlayer as EntityPlayerLocal).xui.PlayerInventory.AddItem(itemStack2))
			{
				ent.world.gameManager.ItemDropServer(itemStack2, ent.GetPosition(), Vector3.zero, -1, 60f, false);
			}
		}
		return true;
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x00131A9C File Offset: 0x0012FC9C
	public float PercentDone(ItemActionData _actionData)
	{
		float num = 0f;
		ItemActionEat.MyInventoryData myInventoryData = (ItemActionEat.MyInventoryData)_actionData;
		if (myInventoryData.bEatingStarted)
		{
			num = (Time.time - myInventoryData.lastUseTime) / AnimationDelayData.AnimationDelay[myInventoryData.invData.item.HoldType.Value].RayCast;
		}
		return num;
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x00131AF4 File Offset: 0x0012FCF4
	public override bool IsActionRunning(ItemActionData _actionData)
	{
		ItemActionEat.MyInventoryData myInventoryData = (ItemActionEat.MyInventoryData)_actionData;
		return (myInventoryData.bEatingStarted && (!myInventoryData.bEatingFinished || Time.time - myInventoryData.lastUseTime < 2f * AnimationDelayData.AnimationDelay[myInventoryData.invData.item.HoldType.Value].RayCast)) || (!this.UseAnimation && Time.time - myInventoryData.lastUseTime < this.Delay);
	}

	// Token: 0x06002FED RID: 12269 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsEndDelayed()
	{
		return true;
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x00131B74 File Offset: 0x0012FD74
	[PublicizedFrom(EAccessModifier.Private)]
	public void consume(ItemActionData _actionData)
	{
		ItemActionEat.MyInventoryData myInventoryData = _actionData as ItemActionEat.MyInventoryData;
		if (myInventoryData == null || !myInventoryData.bEatingStarted)
		{
			return;
		}
		myInventoryData.bEatingStarted = false;
		EntityAlive holdingEntity = _actionData.invData.holdingEntity;
		MinEventTypes minEventTypes = MinEvent.End[_actionData.indexInEntityOfAction];
		holdingEntity.MinEventContext.ItemValue = _actionData.invData.itemStack.itemValue;
		QuestEventManager.Current.UsedItem(holdingEntity.MinEventContext.ItemValue);
		holdingEntity.FireEvent(minEventTypes, true);
		if (this.Consume)
		{
			if (_actionData.invData.itemValue.MaxUseTimes > 0 && _actionData.invData.itemValue.UseTimes + 1f < (float)_actionData.invData.itemValue.MaxUseTimes)
			{
				_actionData.invData.itemValue.UseTimes += EffectManager.GetValue(PassiveEffects.DegradationPerUse, myInventoryData.invData.itemValue, 1f, holdingEntity, null, myInventoryData.invData.itemValue.ItemClass.ItemTags, true, true, true, true, true, 1, true, false) * ItemAction.ItemDegradationModifier;
				return;
			}
			holdingEntity.inventory.ToolBeltChangeType = new ToolBeltUsageEventData.ChangeTypes?(ToolBeltUsageEventData.ChangeTypes.RemovedConsumedStack);
			holdingEntity.inventory.DecHoldingItem(1);
			holdingEntity.inventory.ToolBeltChangeType = null;
		}
		EntityPlayerLocal entityPlayerLocal = holdingEntity as EntityPlayerLocal;
		if (entityPlayerLocal && this.smellUse > 0f)
		{
			entityPlayerLocal.Stealth.SetSmellEat(this.smellUse);
		}
		if (this.CreateItem != null && this.CreateItemCount > 0 && (!this.UseJarRefund || SandboxOptionManager.GetFloat(global::SandboxOptions.SandboxOptions.JarRefund) > holdingEntity.rand.RandomRange(1f)))
		{
			ItemStack itemStack = new ItemStack(ItemClass.GetItem(this.CreateItem, false), this.CreateItemCount);
			if (!LocalPlayerUI.GetUIForPlayer(holdingEntity as EntityPlayerLocal).xui.PlayerInventory.AddItem(itemStack))
			{
				holdingEntity.world.gameManager.ItemDropServer(itemStack, holdingEntity.GetPosition(), Vector3.zero, -1, 60f, false);
			}
		}
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x00131D74 File Offset: 0x0012FF74
	public override void OnHoldingUpdate(ItemActionData _actionData)
	{
		ItemActionEat.MyInventoryData myInventoryData = (ItemActionEat.MyInventoryData)_actionData;
		if ((double)this.PercentDone(_actionData) >= 1.0)
		{
			this.consume(myInventoryData);
		}
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x00131DA2 File Offset: 0x0012FFA2
	public override void StopHolding(ItemActionData _data)
	{
		base.StopHolding(_data);
		((ItemActionEat.MyInventoryData)_data).bEatingStarted = false;
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x00131DB7 File Offset: 0x0012FFB7
	public void Completed(ItemActionData _actionData)
	{
		this.consume(_actionData);
	}

	// Token: 0x040024F1 RID: 9457
	public new string CreateItem;

	// Token: 0x040024F2 RID: 9458
	public int CreateItemCount;

	// Token: 0x040024F3 RID: 9459
	public new bool Consume;

	// Token: 0x040024F4 RID: 9460
	public HashSet<int> ConditionBlockTypes;

	// Token: 0x040024F5 RID: 9461
	public bool UsePrompt;

	// Token: 0x040024F6 RID: 9462
	public bool UseJarRefund;

	// Token: 0x040024F7 RID: 9463
	public string PromptDescription;

	// Token: 0x040024F8 RID: 9464
	public string PromptTitle;

	// Token: 0x040024F9 RID: 9465
	[PublicizedFrom(EAccessModifier.Private)]
	public float smellUse;

	// Token: 0x020005B5 RID: 1461
	[PublicizedFrom(EAccessModifier.Private)]
	public class MyInventoryData : ItemActionAttackData
	{
		// Token: 0x06002FF3 RID: 12275 RVA: 0x0012C2B0 File Offset: 0x0012A4B0
		public MyInventoryData(ItemInventoryData _invData, int _indexInEntityOfAction)
			: base(_invData, _indexInEntityOfAction)
		{
		}

		// Token: 0x040024FA RID: 9466
		public bool bEatingStarted;

		// Token: 0x040024FB RID: 9467
		public bool bPromptChecked;

		// Token: 0x040024FC RID: 9468
		public bool bEatingFinished;
	}
}
