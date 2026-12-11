using System;
using UnityEngine;

// Token: 0x02000BD6 RID: 3030
public struct SpawnPosition : IEquatable<SpawnPosition>
{
	// Token: 0x06005B0F RID: 23311 RVA: 0x002339D8 File Offset: 0x00231BD8
	public SpawnPosition(bool _bInvalid)
	{
		this.position = Vector3.zero;
		this.heading = 0f;
		this.bInvalid = true;
	}

	// Token: 0x06005B10 RID: 23312 RVA: 0x002339F7 File Offset: 0x00231BF7
	public SpawnPosition(Vector3i _blockPos, float _heading)
	{
		this.position = _blockPos.ToVector3() + new Vector3(0.5f, 0f, 0.5f);
		this.heading = _heading;
		this.bInvalid = false;
	}

	// Token: 0x06005B11 RID: 23313 RVA: 0x00233A2D File Offset: 0x00231C2D
	public SpawnPosition(Vector3 _position, float _heading)
	{
		this.position = _position;
		this.heading = _heading;
		this.bInvalid = false;
	}

	// Token: 0x06005B12 RID: 23314 RVA: 0x00233A44 File Offset: 0x00231C44
	public Vector3i ToBlockPos()
	{
		return new Vector3i(Utils.Fastfloor(this.position.x), Utils.Fastfloor(this.position.y), Utils.Fastfloor(this.position.z));
	}

	// Token: 0x06005B13 RID: 23315 RVA: 0x00233A7B File Offset: 0x00231C7B
	public void Read(IBinaryReaderOrWriter _readerOrWriter, uint _version)
	{
		if (_version > 1U && _version < 3U)
		{
			_readerOrWriter.ReadWrite(0);
		}
		this.position = _readerOrWriter.ReadWrite(Vector3.zero);
		this.heading = _readerOrWriter.ReadWrite(0f);
	}

	// Token: 0x06005B14 RID: 23316 RVA: 0x00233AAF File Offset: 0x00231CAF
	public void Read(PooledBinaryReader _br, uint _version)
	{
		if (_version > 1U)
		{
			_br.ReadUInt16();
		}
		this.position = new Vector3(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
		this.heading = _br.ReadSingle();
	}

	// Token: 0x06005B15 RID: 23317 RVA: 0x00233AE8 File Offset: 0x00231CE8
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(0);
		_bw.Write(this.position.x);
		_bw.Write(this.position.y);
		_bw.Write(this.position.z);
		_bw.Write(this.heading);
	}

	// Token: 0x06005B16 RID: 23318 RVA: 0x00233B3B File Offset: 0x00231D3B
	public bool IsUndef()
	{
		return this.Equals(SpawnPosition.Undef);
	}

	// Token: 0x06005B17 RID: 23319 RVA: 0x00233B48 File Offset: 0x00231D48
	public bool Equals(SpawnPosition _other)
	{
		return this.position.Equals(_other.position) && this.heading == _other.heading && this.bInvalid == _other.bInvalid;
	}

	// Token: 0x06005B18 RID: 23320 RVA: 0x00233B7B File Offset: 0x00231D7B
	public override bool Equals(object obj)
	{
		return obj != null && obj is SpawnPosition && this.Equals((SpawnPosition)obj);
	}

	// Token: 0x06005B19 RID: 23321 RVA: 0x00233B98 File Offset: 0x00231D98
	public override int GetHashCode()
	{
		return (((this.position.GetHashCode() * 397) ^ this.heading.GetHashCode()) * 397) ^ this.bInvalid.GetHashCode();
	}

	// Token: 0x06005B1A RID: 23322 RVA: 0x00233BCF File Offset: 0x00231DCF
	public override string ToString()
	{
		return string.Format("SpawnPoint {0}/{1}", this.position.ToCultureInvariantString(), this.heading.ToCultureInvariantString("0.0"));
	}

	// Token: 0x040046E7 RID: 18151
	public static SpawnPosition Undef = new SpawnPosition(true);

	// Token: 0x040046E8 RID: 18152
	public Vector3 position;

	// Token: 0x040046E9 RID: 18153
	public float heading;

	// Token: 0x040046EA RID: 18154
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bInvalid;
}
