using System;
using System.Collections.Generic;
using AssetManagement;
using UnityEngine;

// Token: 0x0200057F RID: 1407
public sealed class ItemInventoryData
{
	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x06002DBD RID: 11709 RVA: 0x000A35DB File Offset: 0x000A17DB
	public World world
	{
		get
		{
			return GameManager.Instance.World;
		}
	}

	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x06002DBE RID: 11710 RVA: 0x00123AEE File Offset: 0x00121CEE
	public EntityAlive holdingEntity
	{
		get
		{
			return this.entity;
		}
	}

	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x06002DBF RID: 11711 RVA: 0x00123AF6 File Offset: 0x00121CF6
	public int slotIdx
	{
		get
		{
			return this.toolbeltSlotIdx;
		}
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x00123AFE File Offset: 0x00121CFE
	public ItemStack itemStack
	{
		get
		{
			return this.stack;
		}
	}

	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x06002DC1 RID: 11713 RVA: 0x00123B06 File Offset: 0x00121D06
	public ItemValue itemValue
	{
		get
		{
			return this.stack.itemValue;
		}
	}

	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x06002DC2 RID: 11714 RVA: 0x00123B13 File Offset: 0x00121D13
	public ItemClass item
	{
		get
		{
			return this.stack.itemValue.ItemClass;
		}
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x00123B25 File Offset: 0x00121D25
	public ItemValue PhysicalItemValue
	{
		get
		{
			return this.physicalItemValue;
		}
	}

	// Token: 0x170004EB RID: 1259
	// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x00123B2D File Offset: 0x00121D2D
	public Transform model
	{
		get
		{
			if (!(this.heldModel.Instance != null))
			{
				return null;
			}
			return this.heldModel.Instance.transform;
		}
	}

	// Token: 0x170004EC RID: 1260
	// (get) Token: 0x06002DC5 RID: 11717 RVA: 0x00123B54 File Offset: 0x00121D54
	public ItemValue BuiltItemValue
	{
		get
		{
			if (!this.NeedsRebuild)
			{
				return this.stack.itemValue;
			}
			return this.physicalItemValue;
		}
	}

	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x06002DC6 RID: 11718 RVA: 0x00123B70 File Offset: 0x00121D70
	public bool HasItem
	{
		get
		{
			return !this.stack.IsEmpty();
		}
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x00123B80 File Offset: 0x00121D80
	// (set) Token: 0x06002DC8 RID: 11720 RVA: 0x00123B88 File Offset: 0x00121D88
	public bool IsEquipped
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x00123B91 File Offset: 0x00121D91
	public bool IsBlock
	{
		get
		{
			return this.item != null && this.item.IsBlock();
		}
	}

	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x06002DCA RID: 11722 RVA: 0x00123BA8 File Offset: 0x00121DA8
	// (set) Token: 0x06002DCB RID: 11723 RVA: 0x00123BF1 File Offset: 0x00121DF1
	public BlockPlacement.EnumPlacement Placement
	{
		get
		{
			BlockPlacement.EnumPlacement enumPlacement = this.placement;
			bool flag = enumPlacement == BlockPlacement.EnumPlacement.Voxel || enumPlacement != BlockPlacement.EnumPlacement.Free || this.item.IsProp();
			bool flag2 = flag;
			if (!LaunchPrefs.EnableProps.Value || !flag2)
			{
				return BlockPlacement.EnumPlacement.Voxel;
			}
			return this.placement;
		}
		set
		{
			this.placement = value;
		}
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x00123BFA File Offset: 0x00121DFA
	public static ItemInventoryData Create(EntityAlive _entity, ItemStack _stack, int _toolbeltSlotIdx)
	{
		return new ItemInventoryData(_entity, _stack, _toolbeltSlotIdx);
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x00123C04 File Offset: 0x00121E04
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData(EntityAlive _entity, ItemStack _stack, int _toolbeltSlotIdx)
	{
		this.entity = _entity;
		this.stack = _stack ?? ItemStack.Empty;
		this.toolbeltSlotIdx = _toolbeltSlotIdx;
		this.actionData = new List<ItemActionData> { null, null };
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x00123C68 File Offset: 0x00121E68
	public void SetStack(ItemStack _stack)
	{
		this.stack = _stack ?? ItemStack.Empty;
	}

	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x06002DCF RID: 11727 RVA: 0x00123C7A File Offset: 0x00121E7A
	public bool NeedsRebuild
	{
		get
		{
			return (this.physicalItemValue != null || this.item != null) && (this.item == null || !this.itemValue.EqualsExceptUseTimesAndMeta(this.physicalItemValue));
		}
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x00123CAC File Offset: 0x00121EAC
	public bool Rebuild()
	{
		if (this.IsEquipped || !this.NeedsRebuild)
		{
			this.EnsureActionData();
			return false;
		}
		this.Teardown();
		this.Build();
		return true;
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x00123CD4 File Offset: 0x00121ED4
	public void EnsureActionData()
	{
		ItemClass item = this.item;
		if (item == null)
		{
			return;
		}
		int num = 0;
		while (num < 3 && num < item.Actions.Length)
		{
			if (item.Actions[num] != null)
			{
				while (this.actionData.Count <= num)
				{
					this.actionData.Add(null);
				}
				List<ItemActionData> list = this.actionData;
				int num2 = num;
				if (list[num2] == null)
				{
					list[num2] = item.Actions[num].CreateModifierData(this, num);
				}
			}
			num++;
		}
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x00123D54 File Offset: 0x00121F54
	[PublicizedFrom(EAccessModifier.Private)]
	public void Build()
	{
		this.lastBuildTime = 0f;
		this.rotation = 128;
		this.localRot = 0;
		this.damage = 0;
		this.propTransform = PropTransform.identity;
		this.placement = BlockPlacement.EnumPlacement.Voxel;
		this.mode = BlockPlacement.EnumRotationMode.Simple;
		ItemClass item = this.item;
		if (item == null)
		{
			return;
		}
		this.physicalItemValue = this.itemValue.Clone();
		if (item.IsBlock())
		{
			Block block = Block.list[item.Id];
			if (block.HandleFace != BlockFace.None)
			{
				this.mode = BlockPlacement.EnumRotationMode.ToFace;
			}
			if (block.BlockPlacementHelper != BlockPlacement.None)
			{
				this.mode = BlockPlacement.EnumRotationMode.Auto;
			}
		}
		this.actionData[0] = ((item.Actions[0] != null) ? item.Actions[0].CreateModifierData(this, 0) : null);
		this.actionData[1] = ((item.Actions[1] != null) ? item.Actions[1].CreateModifierData(this, 1) : null);
		if (item.Actions[2] != null)
		{
			this.actionData.Add(item.Actions[2].CreateModifierData(this, 2));
		}
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00123E6C File Offset: 0x0012206C
	public void Teardown()
	{
		if (this.physicalItemValue != null)
		{
			ItemClass itemClass = this.physicalItemValue.ItemClass;
			if (itemClass != null)
			{
				itemClass.CleanupHoldingActions(this);
			}
		}
		this.actionData.Clear();
		this.actionData.Add(null);
		this.actionData.Add(null);
		this.physicalItemValue = null;
		this.DestroyModel();
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x00123EC8 File Offset: 0x001220C8
	public void OnEquipped()
	{
		this.IsEquipped = true;
		this.BuildModel();
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00123ED7 File Offset: 0x001220D7
	public void OnUnequipped()
	{
		this.IsEquipped = false;
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x00123EE0 File Offset: 0x001220E0
	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildModel()
	{
		if (this.heldModel.Instance != null || this.item == null || !this.item.CanHold())
		{
			return;
		}
		this.heldModel = this.item.CloneModel(this.itemValue, this.entity.InactiveItemTransform, BlockShape.MeshPurpose.Hold);
		if (this.heldModel.Instance != null)
		{
			this.heldModel.Instance.SetActive(false);
		}
		ItemActionData itemActionData = this.actionData[0];
		if (itemActionData != null)
		{
			itemActionData.InitModelTransforms(this);
		}
		ItemActionData itemActionData2 = this.actionData[1];
		if (itemActionData2 != null)
		{
			itemActionData2.InitModelTransforms(this);
		}
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x00123F8C File Offset: 0x0012218C
	[PublicizedFrom(EAccessModifier.Private)]
	public void DestroyModel()
	{
		if (this.heldModel.Instance)
		{
			this.heldModel.Instance.transform.SetParent(null, false);
			this.heldModel.Instance.gameObject.SetActive(false);
			this.heldModel.Destroy();
		}
		this.heldModel = default(InstanceHandle<GameObject>);
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x00123FF0 File Offset: 0x001221F0
	public void SeatModel()
	{
		Transform model = this.model;
		this.entity.SetHoldingItemTransform(model);
		if (model != null)
		{
			model.position = Vector3.zero;
			model.localPosition = (this.entity.emodel.IsFPV ? Vector3.zero : AnimationGunjointOffsetData.AnimationGunjointOffset[this.item.HoldType.Value].position);
			model.eulerAngles = Vector3.zero;
			model.localEulerAngles = (this.entity.emodel.IsFPV ? Vector3.zero : AnimationGunjointOffsetData.AnimationGunjointOffset[this.item.HoldType.Value].rotation);
			model.localEulerAngles = model.localRotation.eulerAngles;
			if (!this.item.GetCorrectionScale().Equals(Vector3.zero))
			{
				model.localScale = this.item.GetCorrectionScale();
			}
			model.gameObject.SetActive(!this.item.HoldingItemHidden);
		}
		this.entity.ShowHoldingItem(true);
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x00124114 File Offset: 0x00122314
	public void UnseatModel()
	{
		if (this.heldModel.Instance != null)
		{
			this.heldModel.Instance.transform.SetParent(this.entity.InactiveItemTransform, false);
			this.heldModel.Instance.SetActive(false);
		}
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x00124166 File Offset: 0x00122366
	public InstanceHandle<GameObject> CloneModel()
	{
		return this.heldModel.Clone();
	}

	// Token: 0x040023BE RID: 9150
	public const int NoSlot = -1;

	// Token: 0x040023BF RID: 9151
	public const byte NoRotation = 128;

	// Token: 0x040023C0 RID: 9152
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly EntityAlive entity;

	// Token: 0x040023C1 RID: 9153
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int toolbeltSlotIdx;

	// Token: 0x040023C2 RID: 9154
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack stack;

	// Token: 0x040023C3 RID: 9155
	[PublicizedFrom(EAccessModifier.Private)]
	public InstanceHandle<GameObject> heldModel;

	// Token: 0x040023C4 RID: 9156
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue physicalItemValue;

	// Token: 0x040023C5 RID: 9157
	public List<ItemActionData> actionData;

	// Token: 0x040023C6 RID: 9158
	public int holdingEntitySoundID = -2;

	// Token: 0x040023C7 RID: 9159
	public float lastBuildTime;

	// Token: 0x040023C8 RID: 9160
	public byte rotation;

	// Token: 0x040023C9 RID: 9161
	public BlockPlacement.EnumRotationMode mode = BlockPlacement.EnumRotationMode.Simple;

	// Token: 0x040023CA RID: 9162
	public int localRot;

	// Token: 0x040023CB RID: 9163
	public int damage;

	// Token: 0x040023CC RID: 9164
	public PropTransform propTransform = PropTransform.identity;

	// Token: 0x040023CD RID: 9165
	[PublicizedFrom(EAccessModifier.Private)]
	public BlockPlacement.EnumPlacement placement;

	// Token: 0x02000580 RID: 1408
	public enum SoundPlayType
	{
		// Token: 0x040023D0 RID: 9168
		None = -2,
		// Token: 0x040023D1 RID: 9169
		IdleReady,
		// Token: 0x040023D2 RID: 9170
		Idle
	}
}
