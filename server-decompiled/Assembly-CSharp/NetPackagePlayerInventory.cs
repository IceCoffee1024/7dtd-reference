using System;
using System.IO;
using UnityEngine.Scripting;

// Token: 0x02000833 RID: 2099
[Preserve]
public class NetPackagePlayerInventory : NetPackage
{
	// Token: 0x06003D55 RID: 15701 RVA: 0x00187050 File Offset: 0x00185250
	public NetPackagePlayerInventory Setup(EntityPlayerLocal _player, bool _changedToolbelt, bool _changedBag, bool _changedEquipment, bool _changedDragAndDropItem)
	{
		if (_changedToolbelt)
		{
			this.inventoryData = StreamUtils.ToBlob(delegate(PooledBinaryWriter pbw)
			{
				_player.inventory.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		if (_changedBag)
		{
			this.bagData = StreamUtils.ToBlob(delegate(PooledBinaryWriter pbw)
			{
				_player.bag.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		if (_changedEquipment)
		{
			this.equipmentData = StreamUtils.ToBlob(delegate(PooledBinaryWriter pbw)
			{
				_player.equipment.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		if (_changedDragAndDropItem)
		{
			this.dragAndDropItem = _player.DragAndDropItem.Clone();
		}
		return this;
	}

	// Token: 0x1700068A RID: 1674
	// (get) Token: 0x06003D56 RID: 15702 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003D57 RID: 15703 RVA: 0x001870D4 File Offset: 0x001852D4
	public override void read(PooledBinaryReader _reader)
	{
		if (_reader.ReadBoolean())
		{
			this.inventoryData = StreamUtils.ReadBlob(_reader);
		}
		if (_reader.ReadBoolean())
		{
			this.bagData = StreamUtils.ReadBlob(_reader);
		}
		if (_reader.ReadBoolean())
		{
			this.equipmentData = StreamUtils.ReadBlob(_reader);
		}
		if (_reader.ReadBoolean())
		{
			ItemStack[] array = GameUtils.ReadItemStack(_reader);
			if (array != null && array.Length != 0)
			{
				this.dragAndDropItem = array[0];
			}
		}
	}

	// Token: 0x06003D58 RID: 15704 RVA: 0x0018713C File Offset: 0x0018533C
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.inventoryData != null);
		if (this.inventoryData != null)
		{
			StreamUtils.WriteBlob(_writer, this.inventoryData);
		}
		_writer.Write(this.bagData != null);
		if (this.bagData != null)
		{
			StreamUtils.WriteBlob(_writer, this.bagData);
		}
		_writer.Write(this.equipmentData != null);
		if (this.equipmentData != null)
		{
			StreamUtils.WriteBlob(_writer, this.equipmentData);
		}
		_writer.Write(this.dragAndDropItem != null);
		if (this.dragAndDropItem != null)
		{
			GameUtils.WriteItemStack(_writer, new ItemStack[] { this.dragAndDropItem });
		}
	}

	// Token: 0x06003D59 RID: 15705 RVA: 0x001871E8 File Offset: 0x001853E8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		PlayerDataFile latestPlayerData = base.Sender.latestPlayerData;
		if (this.inventoryData != null)
		{
			latestPlayerData.inventoryData = this.inventoryData;
		}
		if (this.bagData != null)
		{
			latestPlayerData.bagData = this.bagData;
		}
		if (this.equipmentData != null)
		{
			latestPlayerData.equipmentData = this.equipmentData;
		}
		if (this.dragAndDropItem != null)
		{
			latestPlayerData.dragAndDropItem = this.dragAndDropItem;
		}
		latestPlayerData.bModifiedSinceLastSave = true;
	}

	// Token: 0x040031D9 RID: 12761
	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream inventoryData;

	// Token: 0x040031DA RID: 12762
	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream bagData;

	// Token: 0x040031DB RID: 12763
	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream equipmentData;

	// Token: 0x040031DC RID: 12764
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack dragAndDropItem;
}
