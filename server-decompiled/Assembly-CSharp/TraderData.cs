using System;
using System.Collections.Generic;

// Token: 0x020008BA RID: 2234
public class TraderData
{
	// Token: 0x06004033 RID: 16435 RVA: 0x00193B14 File Offset: 0x00191D14
	public TraderData Clone()
	{
		TraderData traderData = new TraderData();
		traderData.CopyFrom(this);
		return traderData;
	}

	// Token: 0x06004034 RID: 16436 RVA: 0x00193B24 File Offset: 0x00191D24
	public void CopyFrom(TraderData other)
	{
		if (other == null)
		{
			return;
		}
		this.lastInventoryUpdate = other.lastInventoryUpdate;
		this.TraderID = other.TraderID;
		this.AvailableMoney = other.AvailableMoney;
		this.PrimaryInventory.Clear();
		for (int i = 0; i < other.PrimaryInventory.Count; i++)
		{
			this.PrimaryInventoryAdd(other.PrimaryInventory[i].Clone());
		}
		this.TierItemGroups.Clear();
		for (int j = 0; j < other.TierItemGroups.Count; j++)
		{
			this.TierItemGroups.Add(ItemStack.Clone(other.TierItemGroups[j]));
		}
	}

	// Token: 0x06004035 RID: 16437 RVA: 0x00193BCE File Offset: 0x00191DCE
	public void SetModified(ITrader _trader)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return;
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageTraderData>().Setup(_trader), false);
	}

	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x06004036 RID: 16438 RVA: 0x00193BF3 File Offset: 0x00191DF3
	public TraderInfo TraderInfo
	{
		get
		{
			if (this.TraderID != -1)
			{
				return TraderInfo.traderInfoList[this.TraderID];
			}
			return null;
		}
	}

	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x06004037 RID: 16439 RVA: 0x00193C0C File Offset: 0x00191E0C
	public float FullTime
	{
		get
		{
			return (float)((this.TraderInfo != null) ? this.TraderInfo.ResetIntervalInTicks : 0);
		}
	}

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x06004038 RID: 16440 RVA: 0x00193C25 File Offset: 0x00191E25
	public float CurrentTime
	{
		get
		{
			if (this.lastInventoryUpdate == 0UL)
			{
				return 0f;
			}
			return (this.FullTime - (float)((int)(GameManager.Instance.World.GetWorldTime() - this.lastInventoryUpdate))) / 10f;
		}
	}

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x06004039 RID: 16441 RVA: 0x00193C5A File Offset: 0x00191E5A
	public ulong NextResetTime
	{
		get
		{
			if (this.TraderInfo == null)
			{
				return 0UL;
			}
			return this.lastInventoryUpdate + (ulong)((long)this.TraderInfo.ResetIntervalInTicks);
		}
	}

	// Token: 0x0600403A RID: 16442 RVA: 0x00193C7C File Offset: 0x00191E7C
	public void PrimaryInventoryAdd(TraderData.Entry _entry)
	{
		if (_entry.Item.count <= 0 || _entry.Item.itemValue.type == 0)
		{
			Log.Warning("TraderData PrimaryInventoryAdd count {0}, type {1}", new object[]
			{
				_entry.Item.count,
				_entry.Item.itemValue.type
			});
			return;
		}
		this.PrimaryInventory.Add(_entry);
	}

	// Token: 0x0600403B RID: 16443 RVA: 0x00193CF4 File Offset: 0x00191EF4
	public void AddToPrimaryInventory(ItemStack stack, bool addedByPlayer)
	{
		for (int i = 0; i < this.PrimaryInventory.Count; i++)
		{
			if (stack.itemValue.type == this.PrimaryInventory[i].Item.itemValue.type && this.PrimaryInventory[i].AddedByPlayer == addedByPlayer)
			{
				ItemClass forId = ItemClass.GetForId(stack.itemValue.type);
				if (forId.CanStack())
				{
					int num = Math.Min(stack.count, forId.MaxCount - this.PrimaryInventory[i].Item.count);
					stack.count -= num;
					this.PrimaryInventory[i].Item.count += num;
					if (stack.count == 0)
					{
						return;
					}
				}
			}
		}
		if (stack.count > 0)
		{
			this.PrimaryInventoryAdd(new TraderData.Entry(stack.Clone(), 0, addedByPlayer));
		}
	}

	// Token: 0x0600403C RID: 16444 RVA: 0x00193DF0 File Offset: 0x00191FF0
	public int GetPrimaryItemCount(ItemValue itemValue)
	{
		int num = 0;
		for (int i = 0; i < this.PrimaryInventory.Count; i++)
		{
			if (itemValue.type == this.PrimaryInventory[i].Item.itemValue.type)
			{
				num += this.PrimaryInventory[i].Item.count;
			}
		}
		return num;
	}

	// Token: 0x0600403D RID: 16445 RVA: 0x00193E54 File Offset: 0x00192054
	public void Read(PooledBinaryReader _br)
	{
		this.TraderID = _br.ReadInt32();
		this.lastInventoryUpdate = _br.ReadUInt64();
		byte b = _br.ReadByte();
		this.ReadInventoryData(b, _br);
	}

	// Token: 0x0600403E RID: 16446 RVA: 0x00193E88 File Offset: 0x00192088
	public void ReadInventoryData(byte _readVersion, PooledBinaryReader _br)
	{
		this.PrimaryInventory.Clear();
		this.TierItemGroups.Clear();
		if (_readVersion < 2)
		{
			ItemStack[] array = GameUtils.ReadItemStack(_br);
			int num = (int)_br.ReadByte();
			for (int i = 0; i < num; i++)
			{
				this.TierItemGroups.Add(GameUtils.ReadItemStack(_br));
			}
			this.AvailableMoney = _br.ReadInt32();
			int num2 = _br.ReadInt32();
			sbyte[] array2 = new sbyte[num2];
			for (int j = 0; j < num2; j++)
			{
				array2[j] = _br.ReadSByte();
			}
			for (int k = 0; k < array.Length; k++)
			{
				sbyte b = ((k < array2.Length) ? array2[k] : 0);
				this.PrimaryInventoryAdd(new TraderData.Entry(array[k], b, false));
			}
			return;
		}
		int num3 = _br.ReadInt32();
		for (int l = 0; l < num3; l++)
		{
			TraderData.Entry entry = new TraderData.Entry();
			entry.Read(_br);
			this.PrimaryInventoryAdd(entry);
		}
		int num4 = (int)_br.ReadByte();
		for (int m = 0; m < num4; m++)
		{
			this.TierItemGroups.Add(GameUtils.ReadItemStack(_br));
		}
		this.AvailableMoney = _br.ReadInt32();
	}

	// Token: 0x0600403F RID: 16447 RVA: 0x00193FB3 File Offset: 0x001921B3
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(this.TraderID);
		_bw.Write(this.lastInventoryUpdate);
		_bw.Write(TraderData.FileVersion);
		this.WriteInventoryData(_bw);
	}

	// Token: 0x06004040 RID: 16448 RVA: 0x00193FE0 File Offset: 0x001921E0
	public void WriteInventoryData(PooledBinaryWriter _bw)
	{
		_bw.Write(this.PrimaryInventory.Count);
		for (int i = 0; i < this.PrimaryInventory.Count; i++)
		{
			this.PrimaryInventory[i].Write(_bw);
		}
		_bw.Write((byte)this.TierItemGroups.Count);
		for (int j = 0; j < this.TierItemGroups.Count; j++)
		{
			GameUtils.WriteItemStack(_bw, this.TierItemGroups[j]);
		}
		_bw.Write(this.AvailableMoney);
	}

	// Token: 0x04003418 RID: 13336
	public List<TraderData.Entry> PrimaryInventory = new List<TraderData.Entry>();

	// Token: 0x04003419 RID: 13337
	public List<ItemStack[]> TierItemGroups = new List<ItemStack[]>();

	// Token: 0x0400341A RID: 13338
	public ulong lastInventoryUpdate;

	// Token: 0x0400341B RID: 13339
	public int TraderID = -1;

	// Token: 0x0400341C RID: 13340
	public int AvailableMoney;

	// Token: 0x0400341D RID: 13341
	public static byte FileVersion = 2;

	// Token: 0x020008BB RID: 2235
	public class Entry
	{
		// Token: 0x06004043 RID: 16451 RVA: 0x0000640C File Offset: 0x0000460C
		public Entry()
		{
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x00194099 File Offset: 0x00192299
		public Entry(ItemStack _item, sbyte _markup = 0, bool _addedByPlayer = false)
		{
			this.Item = _item;
			this.Markup = _markup;
			this.AddedByPlayer = _addedByPlayer;
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x001940B6 File Offset: 0x001922B6
		public TraderData.Entry Clone()
		{
			return new TraderData.Entry(this.Item.Clone(), this.Markup, this.AddedByPlayer);
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x001940D4 File Offset: 0x001922D4
		public void IncreaseMarkup()
		{
			if (this.Markup < 100)
			{
				this.Markup += 1;
			}
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x001940EF File Offset: 0x001922EF
		public void DecreaseMarkup()
		{
			if (this.Markup > -4)
			{
				this.Markup -= 1;
			}
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x0019410A File Offset: 0x0019230A
		public void Read(PooledBinaryReader _br)
		{
			this.Item = new ItemStack().Read(_br);
			this.Markup = _br.ReadSByte();
			this.AddedByPlayer = _br.ReadBoolean();
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x00194135 File Offset: 0x00192335
		public void Write(PooledBinaryWriter _bw)
		{
			this.Item.Write(_bw);
			_bw.Write(this.Markup);
			_bw.Write(this.AddedByPlayer);
		}

		// Token: 0x0400341E RID: 13342
		public ItemStack Item;

		// Token: 0x0400341F RID: 13343
		public sbyte Markup;

		// Token: 0x04003420 RID: 13344
		public bool AddedByPlayer;
	}
}
