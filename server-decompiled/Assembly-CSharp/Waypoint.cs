using System;

// Token: 0x02001335 RID: 4917
public class Waypoint
{
	// Token: 0x1700128A RID: 4746
	// (get) Token: 0x06009B1A RID: 39706 RVA: 0x003AD6D1 File Offset: 0x003AB8D1
	// (set) Token: 0x06009B1B RID: 39707 RVA: 0x003AD6DC File Offset: 0x003AB8DC
	public int InviterEntityId
	{
		get
		{
			return this.inviterEntityId;
		}
		set
		{
			this.inviterEntityId = value;
			PlatformUserIdentifierAbs primaryId = GameManager.Instance.persistentPlayers.GetPlayerDataFromEntityID(value).PrimaryId;
			this.name.Update(this.name.Text, primaryId);
		}
	}

	// Token: 0x1700128B RID: 4747
	// (get) Token: 0x06009B1C RID: 39708 RVA: 0x003AD71D File Offset: 0x003AB91D
	// (set) Token: 0x06009B1D RID: 39709 RVA: 0x003AD725 File Offset: 0x003AB925
	public bool HiddenOnMap
	{
		get
		{
			return this.hiddenOnMap;
		}
		set
		{
			this.hiddenOnMap = value;
			this.navObject.hiddenOnMap = this.hiddenOnMap;
		}
	}

	// Token: 0x06009B1E RID: 39710 RVA: 0x003AD73F File Offset: 0x003AB93F
	public Waypoint()
	{
		this.name = new AuthoredText();
	}

	// Token: 0x06009B1F RID: 39711 RVA: 0x003AD760 File Offset: 0x003AB960
	public Waypoint Clone()
	{
		Waypoint waypoint = new Waypoint();
		waypoint.pos = this.pos;
		waypoint.icon = this.icon;
		AuthoredText authoredText = this.name;
		waypoint.name = ((authoredText != null) ? authoredText.Clone() : null);
		waypoint.bTracked = this.bTracked;
		waypoint.ownerId = this.ownerId;
		waypoint.lastKnownPositionEntityId = this.lastKnownPositionEntityId;
		waypoint.lastKnownPositionEntityType = this.lastKnownPositionEntityType;
		waypoint.navObject = this.navObject;
		waypoint.hiddenOnCompass = this.hiddenOnCompass;
		waypoint.bIsAutoWaypoint = this.bIsAutoWaypoint;
		waypoint.bUsingLocalizationId = this.bUsingLocalizationId;
		waypoint.IsSaved = this.IsSaved;
		waypoint.inviterEntityId = this.inviterEntityId;
		waypoint.hiddenOnMap = this.hiddenOnMap;
		return waypoint;
	}

	// Token: 0x06009B20 RID: 39712 RVA: 0x003AD828 File Offset: 0x003ABA28
	public void Read(PooledBinaryReader _br, int version = 7)
	{
		this.pos = StreamUtils.ReadVector3i(_br);
		this.icon = _br.ReadString();
		this.name = AuthoredText.FromStream(_br);
		this.bTracked = _br.ReadBoolean();
		if (version > 2)
		{
			this.hiddenOnCompass = _br.ReadBoolean();
		}
		if (version > 1)
		{
			this.ownerId = PlatformUserIdentifierAbs.FromStream(_br, false, false);
			this.lastKnownPositionEntityId = _br.ReadInt32();
		}
		if (version > 3)
		{
			this.bIsAutoWaypoint = _br.ReadBoolean();
			this.bUsingLocalizationId = _br.ReadBoolean();
		}
		if (version > 4)
		{
			this.inviterEntityId = _br.ReadInt32();
		}
		if (version > 5)
		{
			this.hiddenOnMap = _br.ReadBoolean();
		}
		if (version > 6)
		{
			this.lastKnownPositionEntityType = (eLastKnownPositionEntityType)_br.ReadInt32();
			return;
		}
		if (this.lastKnownPositionEntityId > -1)
		{
			this.lastKnownPositionEntityType = eLastKnownPositionEntityType.Vehicle;
		}
	}

	// Token: 0x06009B21 RID: 39713 RVA: 0x003AD8F0 File Offset: 0x003ABAF0
	public void Write(PooledBinaryWriter _bw)
	{
		StreamUtils.Write(_bw, this.pos);
		if (this.icon == null)
		{
			_bw.Write("");
		}
		else
		{
			_bw.Write(this.icon);
		}
		AuthoredText.ToStream(this.name, _bw);
		_bw.Write(this.bTracked);
		_bw.Write(this.hiddenOnCompass);
		this.ownerId.ToStream(_bw, false);
		_bw.Write(this.lastKnownPositionEntityId);
		_bw.Write(this.bIsAutoWaypoint);
		_bw.Write(this.bUsingLocalizationId);
		_bw.Write(this.inviterEntityId);
		_bw.Write(this.hiddenOnMap);
		_bw.Write((int)this.lastKnownPositionEntityType);
	}

	// Token: 0x06009B22 RID: 39714 RVA: 0x003AD9A4 File Offset: 0x003ABBA4
	public override bool Equals(object obj)
	{
		Waypoint waypoint = obj as Waypoint;
		return waypoint != null && (waypoint.pos.Equals(this.pos) && waypoint.icon == this.icon && waypoint.name.Text == this.name.Text && object.Equals(waypoint.ownerId, this.ownerId)) && waypoint.lastKnownPositionEntityId == this.lastKnownPositionEntityId;
	}

	// Token: 0x06009B23 RID: 39715 RVA: 0x003ADA24 File Offset: 0x003ABC24
	public override int GetHashCode()
	{
		int num = (((17 * 31 + this.pos.GetHashCode()) * 31 + this.icon.GetHashCode()) * 31 + this.name.Text.GetHashCode()) * 31;
		PlatformUserIdentifierAbs platformUserIdentifierAbs = this.ownerId;
		return (num + ((platformUserIdentifierAbs != null) ? platformUserIdentifierAbs.GetHashCode() : 0)) * 31 + this.lastKnownPositionEntityId.GetHashCode();
	}

	// Token: 0x06009B24 RID: 39716 RVA: 0x003ADA90 File Offset: 0x003ABC90
	public bool CanBeViewedBy(PlatformUserIdentifierAbs _userIdentifier)
	{
		return this.lastKnownPositionEntityId == -1 || (_userIdentifier != null && _userIdentifier.Equals(this.ownerId));
	}

	// Token: 0x06009B25 RID: 39717 RVA: 0x003ADAB0 File Offset: 0x003ABCB0
	public override string ToString()
	{
		string[] array = new string[6];
		array[0] = "Waypoint name:";
		int num = 1;
		AuthoredText authoredText = this.name;
		array[num] = ((authoredText != null) ? authoredText.ToString() : null);
		array[2] = " icon:";
		array[3] = this.icon;
		array[4] = " Entity ID:";
		array[5] = this.lastKnownPositionEntityId.ToString();
		return string.Concat(array);
	}

	// Token: 0x040074E8 RID: 29928
	public Vector3i pos;

	// Token: 0x040074E9 RID: 29929
	public string icon;

	// Token: 0x040074EA RID: 29930
	public AuthoredText name;

	// Token: 0x040074EB RID: 29931
	public bool bTracked;

	// Token: 0x040074EC RID: 29932
	public PlatformUserIdentifierAbs ownerId;

	// Token: 0x040074ED RID: 29933
	public int lastKnownPositionEntityId = -1;

	// Token: 0x040074EE RID: 29934
	public eLastKnownPositionEntityType lastKnownPositionEntityType;

	// Token: 0x040074EF RID: 29935
	public long MapObjectKey;

	// Token: 0x040074F0 RID: 29936
	public bool hiddenOnCompass;

	// Token: 0x040074F1 RID: 29937
	public NavObject navObject;

	// Token: 0x040074F2 RID: 29938
	public bool bIsAutoWaypoint;

	// Token: 0x040074F3 RID: 29939
	public bool bUsingLocalizationId;

	// Token: 0x040074F4 RID: 29940
	public bool IsSaved = true;

	// Token: 0x040074F5 RID: 29941
	[PublicizedFrom(EAccessModifier.Private)]
	public int inviterEntityId;

	// Token: 0x040074F6 RID: 29942
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hiddenOnMap;
}
