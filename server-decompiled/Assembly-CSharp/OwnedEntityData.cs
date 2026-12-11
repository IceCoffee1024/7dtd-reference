using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000475 RID: 1141
[Preserve]
public class OwnedEntityData
{
	// Token: 0x06002231 RID: 8753 RVA: 0x000CEA5B File Offset: 0x000CCC5B
	public OwnedEntityData()
	{
	}

	// Token: 0x06002232 RID: 8754 RVA: 0x000CEA71 File Offset: 0x000CCC71
	public OwnedEntityData(Entity _entity)
	{
		this.Id = _entity.entityId;
		this.ClassId = _entity.entityClass;
	}

	// Token: 0x06002233 RID: 8755 RVA: 0x000CEA9F File Offset: 0x000CCC9F
	public OwnedEntityData(int _entityId, int _classId)
	{
		this.Id = _entityId;
		this.ClassId = _classId;
	}

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06002234 RID: 8756 RVA: 0x000CEAC3 File Offset: 0x000CCCC3
	public bool hasLastKnownPosition
	{
		get
		{
			return (this.saveFlags & 1) > 0;
		}
	}

	// Token: 0x06002235 RID: 8757 RVA: 0x000CEAD0 File Offset: 0x000CCCD0
	public void SetLastKnownPosition(Vector3 pos)
	{
		this.LastKnownPosition = pos;
		this.saveFlags |= 1;
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000CEAE8 File Offset: 0x000CCCE8
	public void ClearLastKnownPostition()
	{
		this.LastKnownPosition = Vector3.zero;
		this.saveFlags = (ushort)((int)this.saveFlags & -2);
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x000CEB08 File Offset: 0x000CCD08
	public void Read(PooledBinaryReader _br)
	{
		this.Id = _br.ReadInt32();
		this.ClassId = _br.ReadInt32();
		this.saveFlags = _br.ReadUInt16();
		if ((this.saveFlags & 1) > 0)
		{
			this.LastKnownPosition.x = (float)_br.ReadInt32();
			this.LastKnownPosition.y = (float)_br.ReadInt32();
			this.LastKnownPosition.z = (float)_br.ReadInt32();
		}
	}

	// Token: 0x06002238 RID: 8760 RVA: 0x000CEB7C File Offset: 0x000CCD7C
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(this.Id);
		_bw.Write(this.ClassId);
		_bw.Write(this.saveFlags);
		if ((this.saveFlags & 1) > 0)
		{
			_bw.Write((int)this.LastKnownPosition.x);
			_bw.Write((int)this.LastKnownPosition.y);
			_bw.Write((int)this.LastKnownPosition.z);
		}
	}

	// Token: 0x06002239 RID: 8761 RVA: 0x000CEBEE File Offset: 0x000CCDEE
	public override string ToString()
	{
		return string.Format("entityId: {0} classId: {1}", this.Id, this.ClassId);
	}

	// Token: 0x04001805 RID: 6149
	public int Id = -1;

	// Token: 0x04001806 RID: 6150
	public int ClassId = -1;

	// Token: 0x04001807 RID: 6151
	public Vector3 LastKnownPosition;

	// Token: 0x04001808 RID: 6152
	[PublicizedFrom(EAccessModifier.Private)]
	public ushort saveFlags;

	// Token: 0x04001809 RID: 6153
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cHasLastKnownPosition = 1;
}
