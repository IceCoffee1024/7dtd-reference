using System;

// Token: 0x02000C8F RID: 3215
public class TileEntityPoweredMeleeTrap : TileEntityPoweredBlock
{
	// Token: 0x060061B7 RID: 25015 RVA: 0x0026D643 File Offset: 0x0026B843
	public TileEntityPoweredMeleeTrap(Chunk _chunk)
		: base(_chunk)
	{
	}

	// Token: 0x17000A0C RID: 2572
	// (get) Token: 0x060061B8 RID: 25016 RVA: 0x0026D653 File Offset: 0x0026B853
	// (set) Token: 0x060061B9 RID: 25017 RVA: 0x0026D66A File Offset: 0x0026B86A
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

	// Token: 0x060061BA RID: 25018 RVA: 0x0026D673 File Offset: 0x0026B873
	public override TileEntityType GetTileEntityType()
	{
		return TileEntityType.PowerMeleeTrap;
	}

	// Token: 0x060061BB RID: 25019 RVA: 0x0026D677 File Offset: 0x0026B877
	public bool IsOwner(PlatformUserIdentifierAbs _userIdentifier)
	{
		return _userIdentifier != null && _userIdentifier.Equals(this.ownerID);
	}

	// Token: 0x060061BC RID: 25020 RVA: 0x0026D68A File Offset: 0x0026B88A
	public PlatformUserIdentifierAbs GetOwner()
	{
		return this.ownerID;
	}

	// Token: 0x060061BD RID: 25021 RVA: 0x0026D692 File Offset: 0x0026B892
	public void SetOwner(PlatformUserIdentifierAbs _userIdentifier)
	{
		this.ownerID = _userIdentifier;
		this.SetOwnerEntityID();
		this.setModified();
	}

	// Token: 0x060061BE RID: 25022 RVA: 0x000027FC File Offset: 0x000009FC
	public override void OnSetLocalChunkPosition()
	{
	}

	// Token: 0x060061BF RID: 25023 RVA: 0x0026D6A8 File Offset: 0x0026B8A8
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetOwnerEntityID()
	{
		this.ownerEntityID = -1;
		PersistentPlayerList persistentPlayerList = GameManager.Instance.GetPersistentPlayerList();
		PersistentPlayerData persistentPlayerData = ((persistentPlayerList != null) ? persistentPlayerList.GetPlayerData(this.ownerID) : null);
		if (persistentPlayerData != null)
		{
			this.ownerEntityID = persistentPlayerData.EntityId;
		}
	}

	// Token: 0x060061C0 RID: 25024 RVA: 0x0026D6E8 File Offset: 0x0026B8E8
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
	}

	// Token: 0x060061C1 RID: 25025 RVA: 0x0026D721 File Offset: 0x0026B921
	public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		this.ownerID.ToStream(_bw, false);
	}

	// Token: 0x04004CA0 RID: 19616
	[PublicizedFrom(EAccessModifier.Private)]
	public new const int Version = 18;

	// Token: 0x04004CA1 RID: 19617
	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformUserIdentifierAbs ownerID;

	// Token: 0x04004CA2 RID: 19618
	[PublicizedFrom(EAccessModifier.Private)]
	public int ownerEntityID = -1;
}
