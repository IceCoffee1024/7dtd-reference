using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000805 RID: 2053
[Preserve]
public class NetPackageGameEventResponse : NetPackage
{
	// Token: 0x06003C67 RID: 15463 RVA: 0x001835E4 File Offset: 0x001817E4
	public NetPackageGameEventResponse Setup(string _event, int _targetEntityID, string _extraData, string _tag, NetPackageGameEventResponse.ResponseTypes _responseType, int _entitySpawnedID = -1, int _index = -1, bool _isDespawn = false, string _actionKey = "")
	{
		this.eventName = _event;
		this.targetEntityID = _targetEntityID;
		this.extraData = _extraData;
		this.tag = _tag;
		this.responseType = _responseType;
		this.entitySpawnedID = _entitySpawnedID;
		this.index = _index;
		this.isDespawn = _isDespawn;
		this.actionKey = _actionKey;
		return this;
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x00183638 File Offset: 0x00181838
	public NetPackageGameEventResponse Setup(NetPackageGameEventResponse.ResponseTypes _responseType, int _entitySpawnedID = -1, int _index = -1, string _tag = "", bool _isDespawn = false)
	{
		this.eventName = "";
		this.targetEntityID = -1;
		this.extraData = "";
		this.tag = _tag;
		this.responseType = _responseType;
		this.entitySpawnedID = _entitySpawnedID;
		this.index = _index;
		this.isDespawn = _isDespawn;
		return this;
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x00183688 File Offset: 0x00181888
	public NetPackageGameEventResponse Setup(NetPackageGameEventResponse.ResponseTypes _responseType, string _event, int _blockGroupID, List<Vector3i> _blockList, string _tag = "", bool _isDespawn = false)
	{
		this.eventName = _event;
		this.targetEntityID = -1;
		this.extraData = "";
		this.tag = _tag;
		this.index = _blockGroupID;
		this.responseType = _responseType;
		this.blockList = _blockList;
		this.isDespawn = _isDespawn;
		return this;
	}

	// Token: 0x06003C6A RID: 15466 RVA: 0x001836D5 File Offset: 0x001818D5
	public NetPackageGameEventResponse Setup(NetPackageGameEventResponse.ResponseTypes _responseType, Vector3i _blockPos)
	{
		this.eventName = "";
		this.targetEntityID = -1;
		this.extraData = "";
		this.tag = "";
		this.responseType = _responseType;
		this.blockPos = _blockPos;
		return this;
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x00183710 File Offset: 0x00181910
	public override void read(PooledBinaryReader _br)
	{
		this.eventName = _br.ReadString();
		this.targetEntityID = _br.ReadInt32();
		this.extraData = _br.ReadString();
		this.tag = _br.ReadString();
		this.responseType = (NetPackageGameEventResponse.ResponseTypes)_br.ReadByte();
		this.entitySpawnedID = _br.ReadInt32();
		if (this.responseType == NetPackageGameEventResponse.ResponseTypes.ClientSequenceAction)
		{
			this.actionKey = _br.ReadString();
			return;
		}
		if (this.responseType == NetPackageGameEventResponse.ResponseTypes.BlocksAdded)
		{
			this.index = _br.ReadInt32();
			int num = _br.ReadInt32();
			this.blockList = new List<Vector3i>();
			for (int i = 0; i < num; i++)
			{
				this.blockList.Add(StreamUtils.ReadVector3i(_br));
			}
			return;
		}
		if (this.responseType == NetPackageGameEventResponse.ResponseTypes.BlocksRemoved)
		{
			this.index = _br.ReadInt32();
			this.isDespawn = _br.ReadBoolean();
			return;
		}
		if (this.responseType == NetPackageGameEventResponse.ResponseTypes.BlocksRemoved || this.responseType == NetPackageGameEventResponse.ResponseTypes.BlockDamaged)
		{
			this.blockPos = StreamUtils.ReadVector3i(_br);
		}
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x00183804 File Offset: 0x00181A04
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.eventName);
		_bw.Write(this.targetEntityID);
		_bw.Write(this.extraData);
		_bw.Write(this.tag);
		_bw.Write((byte)this.responseType);
		_bw.Write(this.entitySpawnedID);
		if (this.responseType == NetPackageGameEventResponse.ResponseTypes.ClientSequenceAction)
		{
			_bw.Write(this.actionKey);
			return;
		}
		if (this.responseType == NetPackageGameEventResponse.ResponseTypes.BlocksAdded)
		{
			_bw.Write(this.index);
			if (this.blockList == null)
			{
				_bw.Write(0);
				return;
			}
			_bw.Write(this.blockList.Count);
			for (int i = 0; i < this.blockList.Count; i++)
			{
				StreamUtils.Write(_bw, this.blockList[i]);
			}
			return;
		}
		else
		{
			if (this.responseType == NetPackageGameEventResponse.ResponseTypes.BlocksRemoved)
			{
				_bw.Write(this.index);
				_bw.Write(this.isDespawn);
				return;
			}
			if (this.responseType == NetPackageGameEventResponse.ResponseTypes.BlocksRemoved || this.responseType == NetPackageGameEventResponse.ResponseTypes.BlockDamaged)
			{
				StreamUtils.Write(_bw, this.blockPos);
			}
			return;
		}
	}

	// Token: 0x06003C6D RID: 15469 RVA: 0x0018391C File Offset: 0x00181B1C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		switch (this.responseType)
		{
		case NetPackageGameEventResponse.ResponseTypes.Denied:
			GameEventManager.Current.HandleGameEventDenied(this.eventName, this.targetEntityID, this.extraData, this.tag);
			return;
		case NetPackageGameEventResponse.ResponseTypes.Approved:
			GameEventManager.Current.HandleGameEventApproved(this.eventName, this.targetEntityID, this.extraData, this.tag);
			return;
		case NetPackageGameEventResponse.ResponseTypes.TwitchPartyActionApproved:
			GameEventManager.Current.HandleTwitchPartyGameEventApproved(this.eventName, this.targetEntityID, this.extraData, this.tag);
			return;
		case NetPackageGameEventResponse.ResponseTypes.TwitchRefundNeeded:
			GameEventManager.Current.HandleTwitchRefundNeeded(this.eventName, this.targetEntityID, this.extraData, this.tag);
			return;
		case NetPackageGameEventResponse.ResponseTypes.TwitchSetOwner:
			GameEventManager.Current.HandleGameEntitySpawned(this.eventName, this.entitySpawnedID, this.tag);
			GameEventManager.Current.HandleTwitchSetOwner(this.targetEntityID, this.entitySpawnedID, this.extraData);
			return;
		case NetPackageGameEventResponse.ResponseTypes.EntitySpawned:
			GameEventManager.Current.HandleGameEntitySpawned(this.eventName, this.entitySpawnedID, this.tag);
			return;
		case NetPackageGameEventResponse.ResponseTypes.EntityDespawned:
			GameEventManager.Current.HandleGameEntityDespawned(this.entitySpawnedID);
			return;
		case NetPackageGameEventResponse.ResponseTypes.EntityKilled:
			GameEventManager.Current.HandleGameEntityKilled(this.entitySpawnedID);
			return;
		case NetPackageGameEventResponse.ResponseTypes.BlocksAdded:
			GameEventManager.Current.HandleGameBlocksAdded(this.eventName, this.index, this.blockList, this.tag);
			return;
		case NetPackageGameEventResponse.ResponseTypes.BlocksRemoved:
			GameEventManager.Current.HandleGameBlocksRemoved(this.index, this.isDespawn);
			return;
		case NetPackageGameEventResponse.ResponseTypes.BlockRemoved:
			GameEventManager.Current.HandleGameBlockRemoved(this.blockPos);
			return;
		case NetPackageGameEventResponse.ResponseTypes.BlockDamaged:
			GameEventManager.Current.SendBlockDamageUpdate(this.blockPos);
			return;
		case NetPackageGameEventResponse.ResponseTypes.ClientSequenceAction:
			GameEventManager.Current.HandleGameEventSequenceItemForClient(this.eventName, this.actionKey);
			return;
		case NetPackageGameEventResponse.ResponseTypes.Completed:
			GameEventManager.Current.HandleGameEventCompleted(this.eventName, this.targetEntityID, this.extraData, this.tag);
			return;
		default:
			return;
		}
	}

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x06003C6E RID: 15470 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.Both;
		}
	}

	// Token: 0x04003116 RID: 12566
	[PublicizedFrom(EAccessModifier.Private)]
	public string eventName;

	// Token: 0x04003117 RID: 12567
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageGameEventResponse.ResponseTypes responseType;

	// Token: 0x04003118 RID: 12568
	[PublicizedFrom(EAccessModifier.Private)]
	public int entitySpawnedID = -1;

	// Token: 0x04003119 RID: 12569
	[PublicizedFrom(EAccessModifier.Private)]
	public int targetEntityID = -1;

	// Token: 0x0400311A RID: 12570
	[PublicizedFrom(EAccessModifier.Private)]
	public string extraData;

	// Token: 0x0400311B RID: 12571
	[PublicizedFrom(EAccessModifier.Private)]
	public string tag = "";

	// Token: 0x0400311C RID: 12572
	[PublicizedFrom(EAccessModifier.Private)]
	public int index = -1;

	// Token: 0x0400311D RID: 12573
	[PublicizedFrom(EAccessModifier.Private)]
	public string actionKey = "";

	// Token: 0x0400311E RID: 12574
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDespawn;

	// Token: 0x0400311F RID: 12575
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Vector3i> blockList;

	// Token: 0x04003120 RID: 12576
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i blockPos;

	// Token: 0x02000806 RID: 2054
	public enum ResponseTypes
	{
		// Token: 0x04003122 RID: 12578
		Denied,
		// Token: 0x04003123 RID: 12579
		Approved,
		// Token: 0x04003124 RID: 12580
		TwitchPartyActionApproved,
		// Token: 0x04003125 RID: 12581
		TwitchRefundNeeded,
		// Token: 0x04003126 RID: 12582
		TwitchSetOwner,
		// Token: 0x04003127 RID: 12583
		EntitySpawned,
		// Token: 0x04003128 RID: 12584
		EntityDespawned,
		// Token: 0x04003129 RID: 12585
		EntityKilled,
		// Token: 0x0400312A RID: 12586
		BlocksAdded,
		// Token: 0x0400312B RID: 12587
		BlocksRemoved,
		// Token: 0x0400312C RID: 12588
		BlockRemoved,
		// Token: 0x0400312D RID: 12589
		BlockDamaged,
		// Token: 0x0400312E RID: 12590
		ClientSequenceAction,
		// Token: 0x0400312F RID: 12591
		Completed
	}
}
