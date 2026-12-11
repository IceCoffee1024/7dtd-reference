using System;
using UnityEngine.Scripting;

// Token: 0x020007E0 RID: 2016
[Preserve]
public class NetPackageEntityAddExpClient : NetPackage
{
	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BA9 RID: 15273 RVA: 0x00180832 File Offset: 0x0017EA32
	public NetPackageEntityAddExpClient Setup(int _entityId, int _xp, Progression.XPTypes _xpType, ItemValue _usedItem)
	{
		this.entityId = _entityId;
		this.xp = _xp;
		this.xpType = (int)_xpType;
		this.includeItem = _usedItem != null;
		this.usedItem = _usedItem;
		return this;
	}

	// Token: 0x06003BAA RID: 15274 RVA: 0x00180860 File Offset: 0x0017EA60
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
		this.xp = _reader.ReadInt32();
		this.xpType = (int)_reader.ReadInt16();
		this.includeItem = _reader.ReadBoolean();
		if (this.includeItem)
		{
			this.usedItem = ItemValue.ReadOrNull(_reader);
		}
	}

	// Token: 0x06003BAB RID: 15275 RVA: 0x001808B4 File Offset: 0x0017EAB4
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		_writer.Write(this.xp);
		_writer.Write((short)this.xpType);
		_writer.Write(this.usedItem != null);
		if (this.usedItem != null)
		{
			this.usedItem.Write(_writer);
		}
	}

	// Token: 0x06003BAC RID: 15276 RVA: 0x00180910 File Offset: 0x0017EB10
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = (EntityAlive)_world.GetEntity(this.entityId);
		if (entityAlive != null)
		{
			string text = "_xpOther";
			if (this.xpType == 0)
			{
				text = "_xpFromKill";
			}
			entityAlive.Progression.AddLevelExp(this.xp, text, (Progression.XPTypes)this.xpType, true, true, this.entityId, this.usedItem);
		}
	}

	// Token: 0x04003093 RID: 12435
	[PublicizedFrom(EAccessModifier.Protected)]
	public int entityId;

	// Token: 0x04003094 RID: 12436
	[PublicizedFrom(EAccessModifier.Protected)]
	public int xp;

	// Token: 0x04003095 RID: 12437
	[PublicizedFrom(EAccessModifier.Protected)]
	public int xpType;

	// Token: 0x04003096 RID: 12438
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool includeItem;

	// Token: 0x04003097 RID: 12439
	[PublicizedFrom(EAccessModifier.Protected)]
	public ItemValue usedItem;
}
