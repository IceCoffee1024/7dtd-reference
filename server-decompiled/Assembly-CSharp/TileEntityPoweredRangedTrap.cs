using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Token: 0x02000C90 RID: 3216
public class TileEntityPoweredRangedTrap : TileEntityPoweredBlock
{
	// Token: 0x17000A0D RID: 2573
	// (get) Token: 0x060061C2 RID: 25026 RVA: 0x0026D744 File Offset: 0x0026B944
	public ItemClass[] AmmoItems
	{
		get
		{
			if (this.ammoItems == null)
			{
				Block block = this.chunk.GetBlock(base.localChunkPos).Block;
				List<ItemClass> list = new List<ItemClass>();
				BlockLauncher blockLauncher = block as BlockLauncher;
				if (blockLauncher != null)
				{
					XUiC_RequiredItemStack.ParseItemClassesFromString(list, blockLauncher.AmmoItemName);
				}
				else
				{
					BlockRanged blockRanged = block as BlockRanged;
					if (blockRanged != null)
					{
						XUiC_RequiredItemStack.ParseItemClassesFromString(list, blockRanged.AmmoItemName);
					}
				}
				this.ammoItems = list.ToArray();
			}
			return this.ammoItems;
		}
	}

	// Token: 0x060061C3 RID: 25027 RVA: 0x0026D7BC File Offset: 0x0026B9BC
	public TileEntityPoweredRangedTrap(Chunk _chunk)
		: base(_chunk)
	{
	}

	// Token: 0x17000A0E RID: 2574
	// (get) Token: 0x060061C4 RID: 25028 RVA: 0x0026D7DE File Offset: 0x0026B9DE
	// (set) Token: 0x060061C5 RID: 25029 RVA: 0x0026D7F5 File Offset: 0x0026B9F5
	public int OwnerEntityID
	{
		get
		{
			if (this.ownerEntityID == -1)
			{
				this.SetOwnerEntityID();
			}
			return this.ownerEntityID;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.ownerEntityID = value;
		}
	}

	// Token: 0x060061C6 RID: 25030 RVA: 0x0026D7FE File Offset: 0x0026B9FE
	public bool IsOwner(PlatformUserIdentifierAbs _userIdentifier)
	{
		return _userIdentifier != null && _userIdentifier.Equals(this.ownerID);
	}

	// Token: 0x060061C7 RID: 25031 RVA: 0x0026D811 File Offset: 0x0026BA11
	public PlatformUserIdentifierAbs GetOwner()
	{
		return this.ownerID;
	}

	// Token: 0x060061C8 RID: 25032 RVA: 0x0026D819 File Offset: 0x0026BA19
	public void SetOwner(PlatformUserIdentifierAbs _userIdentifier)
	{
		this.ownerID = _userIdentifier;
		this.SetOwnerEntityID();
		this.setModified();
	}

	// Token: 0x060061C9 RID: 25033 RVA: 0x0026D82E File Offset: 0x0026BA2E
	[PublicizedFrom(EAccessModifier.Internal)]
	public void SetSendSlots()
	{
		this.ClientData.SendSlots = true;
	}

	// Token: 0x060061CA RID: 25034 RVA: 0x000027FC File Offset: 0x000009FC
	public override void OnSetLocalChunkPosition()
	{
	}

	// Token: 0x060061CB RID: 25035 RVA: 0x0026D83C File Offset: 0x0026BA3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetOwnerEntityID()
	{
		if (GameManager.Instance == null)
		{
			return;
		}
		PersistentPlayerList persistentPlayerList = GameManager.Instance.GetPersistentPlayerList();
		PersistentPlayerData persistentPlayerData = ((persistentPlayerList != null) ? persistentPlayerList.GetPlayerData(this.ownerID) : null);
		if (persistentPlayerData != null)
		{
			this.ownerEntityID = persistentPlayerData.EntityId;
			return;
		}
		this.ownerEntityID = -1;
	}

	// Token: 0x060061CC RID: 25036 RVA: 0x0026D88C File Offset: 0x0026BA8C
	public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.read(_br, _eStreamMode);
		if (_eStreamMode == StreamModeRead.Persistency)
		{
			if (base.UseLocalVersioning())
			{
				_br.ReadUInt16();
			}
			else
			{
				base.GetLegacyForkVersion();
			}
		}
		this.ownerID = PlatformUserIdentifierAbs.FromStream(_br, false, false);
		this.SetOwnerEntityID();
		if (_eStreamMode != StreamModeRead.Persistency)
		{
			if (_eStreamMode == StreamModeRead.FromClient)
			{
				this.bUserAccessing = _br.ReadBoolean();
				if (this.PowerItem == null)
				{
					this.PowerItem = base.CreatePowerItemForTileEntity((ushort)this.chunk.GetBlock(base.localChunkPos).type);
				}
				(this.PowerItem as PowerRangedTrap).IsLocked = _br.ReadBoolean();
				if (_br.ReadBoolean())
				{
					this.ClientData.ItemSlots = GameUtils.ReadItemStack(_br);
					(this.PowerItem as PowerRangedTrap).SetSlots(this.ClientData.ItemSlots);
				}
				this.TargetType = _br.ReadInt32();
				return;
			}
			bool flag = _br.ReadBoolean();
			bool flag2 = !this.bUserAccessing || (this.bUserAccessing && this.ClientData.IsLocked);
			if (flag)
			{
				this.ClientData.IsLocked = _br.ReadBoolean();
				ItemStack[] array = GameUtils.ReadItemStack(_br);
				if (flag2)
				{
					this.ClientData.ItemSlots = array;
				}
			}
			int num = _br.ReadInt32();
			if (!this.bUserAccessing)
			{
				this.TargetType = num;
			}
		}
	}

	// Token: 0x060061CD RID: 25037 RVA: 0x0026D9D8 File Offset: 0x0026BBD8
	public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		this.ownerID.ToStream(_bw, false);
		if (_eStreamMode != StreamModeWrite.Persistency)
		{
			if (_eStreamMode == StreamModeWrite.ToServer)
			{
				_bw.Write(this.bUserAccessing);
				_bw.Write(this.IsLocked);
				_bw.Write(this.ClientData.SendSlots);
				if (this.ClientData.SendSlots)
				{
					GameUtils.WriteItemStack(_bw, this.ClientData.ItemSlots);
					this.ClientData.SendSlots = false;
				}
				_bw.Write(this.TargetType);
				return;
			}
			PowerRangedTrap powerRangedTrap = this.PowerItem as PowerRangedTrap;
			_bw.Write(powerRangedTrap != null);
			if (powerRangedTrap != null)
			{
				_bw.Write(powerRangedTrap.IsLocked);
				GameUtils.WriteItemStack(_bw, powerRangedTrap.Stacks);
			}
			_bw.Write(this.TargetType);
		}
	}

	// Token: 0x17000A0F RID: 2575
	// (get) Token: 0x060061CE RID: 25038 RVA: 0x0026DAAC File Offset: 0x0026BCAC
	// (set) Token: 0x060061CF RID: 25039 RVA: 0x0026DAD6 File Offset: 0x0026BCD6
	public bool IsLocked
	{
		get
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				return (this.PowerItem as PowerRangedTrap).IsLocked;
			}
			return this.ClientData.IsLocked;
		}
		set
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				(this.PowerItem as PowerRangedTrap).IsLocked = value;
				return;
			}
			this.ClientData.IsLocked = value;
			base.SetModified();
		}
	}

	// Token: 0x17000A10 RID: 2576
	// (get) Token: 0x060061D0 RID: 25040 RVA: 0x0026DB08 File Offset: 0x0026BD08
	// (set) Token: 0x060061D1 RID: 25041 RVA: 0x0026DB32 File Offset: 0x0026BD32
	public ItemStack[] ItemSlots
	{
		get
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				return (this.PowerItem as PowerRangedTrap).Stacks;
			}
			return this.ClientData.ItemSlots;
		}
		set
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				(this.PowerItem as PowerRangedTrap).SetSlots(value);
				return;
			}
			this.ClientData.ItemSlots = value;
			base.SetModified();
		}
	}

	// Token: 0x17000A11 RID: 2577
	// (get) Token: 0x060061D2 RID: 25042 RVA: 0x0026DB64 File Offset: 0x0026BD64
	// (set) Token: 0x060061D3 RID: 25043 RVA: 0x0026DB8E File Offset: 0x0026BD8E
	public int TargetType
	{
		get
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				return (int)(this.PowerItem as PowerRangedTrap).TargetType;
			}
			return this.ClientData.TargetType;
		}
		set
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				(this.PowerItem as PowerRangedTrap).TargetType = (PowerRangedTrap.TargetTypes)value;
				return;
			}
			this.ClientData.TargetType = value;
		}
	}

	// Token: 0x17000A12 RID: 2578
	// (get) Token: 0x060061D4 RID: 25044 RVA: 0x0026DBBA File Offset: 0x0026BDBA
	public bool TargetSelf
	{
		get
		{
			return (this.TargetType & 1) == 1;
		}
	}

	// Token: 0x17000A13 RID: 2579
	// (get) Token: 0x060061D5 RID: 25045 RVA: 0x0026DBC7 File Offset: 0x0026BDC7
	public bool TargetAllies
	{
		get
		{
			return (this.TargetType & 2) == 2;
		}
	}

	// Token: 0x17000A14 RID: 2580
	// (get) Token: 0x060061D6 RID: 25046 RVA: 0x0026DBD4 File Offset: 0x0026BDD4
	public bool TargetStrangers
	{
		get
		{
			return (this.TargetType & 4) == 4;
		}
	}

	// Token: 0x17000A15 RID: 2581
	// (get) Token: 0x060061D7 RID: 25047 RVA: 0x0026DBE1 File Offset: 0x0026BDE1
	public bool TargetZombies
	{
		get
		{
			return (this.TargetType & 8) == 8;
		}
	}

	// Token: 0x060061D8 RID: 25048 RVA: 0x0026DBF0 File Offset: 0x0026BDF0
	public bool TryStackItem(ItemStack itemStack)
	{
		if (this.IsLocked)
		{
			return false;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return (this.PowerItem as PowerRangedTrap).TryStackItem(itemStack);
		}
		for (int i = 0; i < this.ClientData.ItemSlots.Length; i++)
		{
			int count = itemStack.count;
			if (this.ClientData.ItemSlots[i].IsEmpty())
			{
				this.ClientData.ItemSlots[i] = itemStack.Clone();
				this.ClientData.SendSlots = true;
				base.SetModified();
				itemStack.count = 0;
				return true;
			}
			if (this.ClientData.ItemSlots[i].itemValue.type == itemStack.itemValue.type && this.ClientData.ItemSlots[i].CanStackPartly(ref count))
			{
				this.ClientData.ItemSlots[i].count += count;
				itemStack.count -= count;
				this.ClientData.SendSlots = true;
				base.SetModified();
				if (itemStack.count == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060061D9 RID: 25049 RVA: 0x0026DD0C File Offset: 0x0026BF0C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetValuesFromBlock(ushort blockID)
	{
		base.SetValuesFromBlock(blockID);
		if (Block.list[(int)blockID].Properties.Values.ContainsKey("BurstFireRate"))
		{
			this.DelayTime = StringParsers.ParseFloat(Block.list[(int)blockID].Properties.Values["BurstFireRate"], 0, -1, NumberStyles.Any);
		}
		else
		{
			this.DelayTime = 0.5f;
		}
		if (Block.list[(int)blockID].Properties.Values.ContainsKey("ShowTargeting"))
		{
			this.ShowTargeting = StringParsers.ParseBool(Block.list[(int)blockID].Properties.Values["ShowTargeting"], 0, -1, true);
			return;
		}
		this.ShowTargeting = true;
	}

	// Token: 0x060061DA RID: 25050 RVA: 0x0026DDC5 File Offset: 0x0026BFC5
	public override TileEntityType GetTileEntityType()
	{
		return TileEntityType.PowerRangeTrap;
	}

	// Token: 0x060061DB RID: 25051 RVA: 0x0026DDCC File Offset: 0x0026BFCC
	[PublicizedFrom(EAccessModifier.Internal)]
	public bool DecrementAmmo(out ItemClass _ammoItem)
	{
		for (int i = 0; i < this.ItemSlots.Length; i++)
		{
			if (this.ItemSlots[i].count > 0)
			{
				_ammoItem = this.ItemSlots[i].itemValue.ItemClass;
				ItemStack itemStack = this.ItemSlots[i];
				int count = itemStack.count;
				itemStack.count = count - 1;
				if (this.ItemSlots[i].count == 0)
				{
					this.ItemSlots[i] = ItemStack.Empty;
				}
				base.SetModified();
				return true;
			}
		}
		_ammoItem = null;
		return false;
	}

	// Token: 0x060061DC RID: 25052 RVA: 0x0026DE50 File Offset: 0x0026C050
	public ItemClass CurrentAmmoItem()
	{
		foreach (ItemStack itemStack in this.ItemSlots)
		{
			if (itemStack.count > 0)
			{
				return itemStack.itemValue.ItemClass;
			}
		}
		return null;
	}

	// Token: 0x060061DD RID: 25053 RVA: 0x0026DE8C File Offset: 0x0026C08C
	public bool AddItem(ItemStack _itemStack)
	{
		if (!_itemStack.CanMoveTo(XUiC_ItemStack.StackLocationTypes.Workstation, -1))
		{
			return false;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return (this.PowerItem as PowerRangedTrap).AddItem(_itemStack);
		}
		for (int i = 0; i < this.ItemSlots.Length; i++)
		{
			if (this.ItemSlots[i].IsEmpty())
			{
				this.ItemSlots[i] = _itemStack;
				return true;
			}
		}
		return false;
	}

	// Token: 0x060061DE RID: 25054 RVA: 0x0026DEF4 File Offset: 0x0026C0F4
	public override void ClientUpdate()
	{
		if (Time.time > this.updateTime)
		{
			this.updateTime = Time.time + this.DelayTime;
			World world = GameManager.Instance.World;
			BlockValue block = this.chunk.GetBlock(base.localChunkPos);
			Block block2 = block.Block;
			BlockLauncher blockLauncher = block2 as BlockLauncher;
			if (blockLauncher != null)
			{
				blockLauncher.InstantiateProjectile(world, base.ToWorldPos());
				return;
			}
			if (block2 is BlockRanged)
			{
				block2.ActivateBlock(world, base.ToWorldPos(), block, base.IsPowered, base.IsPowered);
			}
		}
	}

	// Token: 0x060061DF RID: 25055 RVA: 0x0026DF84 File Offset: 0x0026C184
	public override void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)
	{
		base.ReplacedBy(_bvOld, _bvNew, _teNew);
		TileEntityPoweredRangedTrap tileEntityPoweredRangedTrap;
		if (_teNew.TryGetSelfOrFeature<TileEntityPoweredRangedTrap>(out tileEntityPoweredRangedTrap))
		{
			return;
		}
		List<ItemStack> list = new List<ItemStack>();
		list.AddRange(this.ItemSlots);
		Vector3 vector = base.ToWorldCenterPos();
		vector.y += 0.9f;
		GameManager.Instance.DropContentInLootContainerServer(-1, "DroppedLootContainer", vector, list.ToArray(), true, null);
	}

	// Token: 0x060061E0 RID: 25056 RVA: 0x0026DFF0 File Offset: 0x0026C1F0
	public override bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)
	{
		LocalPlayerUI uiforPrimaryPlayer = LocalPlayerUI.GetUIForPrimaryPlayer();
		if (!_success)
		{
			GameManager.ShowTooltip(uiforPrimaryPlayer.entityPlayer, Localization.Get("ttNoInteractItem", false, null), string.Empty, "ui_denied", null, false, false, 0f);
			return false;
		}
		((XUiC_PowerRangedTrapWindowGroup)((XUiWindowGroup)uiforPrimaryPlayer.windowManager.GetWindow("powerrangedtrap")).Controller).TileEntity = this;
		uiforPrimaryPlayer.windowManager.Open("powerrangedtrap", true);
		return true;
	}

	// Token: 0x04004CA3 RID: 19619
	[PublicizedFrom(EAccessModifier.Private)]
	public new const int Version = 18;

	// Token: 0x04004CA4 RID: 19620
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass[] ammoItems;

	// Token: 0x04004CA5 RID: 19621
	public readonly TileEntityPoweredRangedTrap.ClientAmmoData ClientData = new TileEntityPoweredRangedTrap.ClientAmmoData();

	// Token: 0x04004CA6 RID: 19622
	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformUserIdentifierAbs ownerID;

	// Token: 0x04004CA7 RID: 19623
	[PublicizedFrom(EAccessModifier.Private)]
	public int ownerEntityID = -1;

	// Token: 0x04004CA8 RID: 19624
	public bool ShowTargeting = true;

	// Token: 0x02000C91 RID: 3217
	public class ClientAmmoData
	{
		// Token: 0x060061E1 RID: 25057 RVA: 0x0026E068 File Offset: 0x0026C268
		public ClientAmmoData()
		{
			for (int i = 0; i < this.ItemSlots.Length; i++)
			{
				this.ItemSlots[i] = ItemStack.Empty;
			}
		}

		// Token: 0x04004CA9 RID: 19625
		public bool IsLocked;

		// Token: 0x04004CAA RID: 19626
		public bool SendSlots;

		// Token: 0x04004CAB RID: 19627
		public ItemStack[] ItemSlots = new ItemStack[3];

		// Token: 0x04004CAC RID: 19628
		public int TargetType = 12;
	}
}
