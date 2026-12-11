using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007D7 RID: 2007
[Preserve]
public class NetPackageDropItemsContainer : NetPackage
{
	// Token: 0x06003B85 RID: 15237 RVA: 0x001800D1 File Offset: 0x0017E2D1
	public NetPackageDropItemsContainer Setup(int _droppedByID, string _containerEntity, Vector3 _worldPos, ItemStack[] _items)
	{
		this.droppedByID = _droppedByID;
		this.worldPos = _worldPos;
		this.items = _items;
		this.containerEntity = _containerEntity;
		return this;
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x001800F1 File Offset: 0x0017E2F1
	public override void read(PooledBinaryReader _br)
	{
		this.droppedByID = _br.ReadInt32();
		this.containerEntity = _br.ReadString();
		this.worldPos = StreamUtils.ReadVector3(_br);
		this.items = GameUtils.ReadItemStack(_br);
	}

	// Token: 0x06003B87 RID: 15239 RVA: 0x00180124 File Offset: 0x0017E324
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.droppedByID);
		_bw.Write(this.containerEntity);
		StreamUtils.Write(_bw, this.worldPos);
		_bw.Write((ushort)this.items.Length);
		for (int i = 0; i < this.items.Length; i++)
		{
			this.items[i].Write(_bw);
		}
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x0018018C File Offset: 0x0017E38C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_world.GetGameManager().DropContentInLootContainerServer(this.droppedByID, this.containerEntity, this.worldPos, this.items, false, null);
	}

	// Token: 0x1700064E RID: 1614
	// (get) Token: 0x06003B89 RID: 15241 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x0400306F RID: 12399
	[PublicizedFrom(EAccessModifier.Private)]
	public int droppedByID;

	// Token: 0x04003070 RID: 12400
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 worldPos;

	// Token: 0x04003071 RID: 12401
	[PublicizedFrom(EAccessModifier.Private)]
	public string containerEntity = "";

	// Token: 0x04003072 RID: 12402
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] items;
}
