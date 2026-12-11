using System;

// Token: 0x02000C96 RID: 3222
public class TileEntitySleeper : TileEntity
{
	// Token: 0x06006218 RID: 25112 RVA: 0x0026F12B File Offset: 0x0026D32B
	public TileEntitySleeper(Chunk _chunk)
		: base(_chunk)
	{
		this.priorityMultiplier = 1f;
		this.sightAngle = -1;
		this.sightRange = -1;
		this.hearingPercent = 1f;
	}

	// Token: 0x06006219 RID: 25113 RVA: 0x0026F158 File Offset: 0x0026D358
	public override TileEntity Clone()
	{
		return new TileEntitySleeper(this.chunk)
		{
			localChunkPos = base.localChunkPos,
			priorityMultiplier = this.priorityMultiplier,
			sightAngle = this.sightAngle,
			sightRange = this.sightRange,
			hearingPercent = this.hearingPercent
		};
	}

	// Token: 0x0600621A RID: 25114 RVA: 0x0026F1AC File Offset: 0x0026D3AC
	public override void CopyFrom(TileEntity _other)
	{
		TileEntitySleeper tileEntitySleeper = (TileEntitySleeper)_other;
		this.priorityMultiplier = tileEntitySleeper.priorityMultiplier;
		this.sightAngle = tileEntitySleeper.sightAngle;
		this.sightRange = tileEntitySleeper.sightRange;
		this.hearingPercent = tileEntitySleeper.hearingPercent;
	}

	// Token: 0x0600621B RID: 25115 RVA: 0x000F6BB1 File Offset: 0x000F4DB1
	public override TileEntityType GetTileEntityType()
	{
		return TileEntityType.Sleeper;
	}

	// Token: 0x0600621C RID: 25116 RVA: 0x0026F1F0 File Offset: 0x0026D3F0
	public void SetPriorityMultiplier(float _priorityMultiplier)
	{
		this.priorityMultiplier = _priorityMultiplier;
		this.setModified();
	}

	// Token: 0x0600621D RID: 25117 RVA: 0x0026F1FF File Offset: 0x0026D3FF
	public float GetPriorityMultiplier()
	{
		return this.priorityMultiplier;
	}

	// Token: 0x0600621E RID: 25118 RVA: 0x0026F207 File Offset: 0x0026D407
	public void SetSightAngle(int _sightAngle)
	{
		this.sightAngle = _sightAngle;
		this.setModified();
	}

	// Token: 0x0600621F RID: 25119 RVA: 0x0026F216 File Offset: 0x0026D416
	public int GetSightAngle()
	{
		return this.sightAngle;
	}

	// Token: 0x06006220 RID: 25120 RVA: 0x0026F21E File Offset: 0x0026D41E
	public void SetSightRange(int _sightRange)
	{
		this.sightRange = _sightRange;
		this.setModified();
	}

	// Token: 0x06006221 RID: 25121 RVA: 0x0026F22D File Offset: 0x0026D42D
	public int GetSightRange()
	{
		return this.sightRange;
	}

	// Token: 0x06006222 RID: 25122 RVA: 0x0026F235 File Offset: 0x0026D435
	public void SetHearingPercent(float _hearingPercent)
	{
		this.hearingPercent = _hearingPercent;
		this.setModified();
	}

	// Token: 0x06006223 RID: 25123 RVA: 0x0026F244 File Offset: 0x0026D444
	public float GetHearingPercent()
	{
		return this.hearingPercent;
	}

	// Token: 0x06006224 RID: 25124 RVA: 0x0026F24C File Offset: 0x0026D44C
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
		this.priorityMultiplier = _br.ReadSingle();
		this.sightRange = (int)_br.ReadInt16();
		this.hearingPercent = _br.ReadSingle();
		this.sightAngle = (int)_br.ReadInt16();
	}

	// Token: 0x06006225 RID: 25125 RVA: 0x0026F2AC File Offset: 0x0026D4AC
	public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		_bw.Write(this.priorityMultiplier);
		_bw.Write((short)this.sightRange);
		_bw.Write(this.hearingPercent);
		_bw.Write((short)this.sightAngle);
	}

	// Token: 0x04004CC5 RID: 19653
	[PublicizedFrom(EAccessModifier.Private)]
	public new const int Version = 18;

	// Token: 0x04004CC6 RID: 19654
	[PublicizedFrom(EAccessModifier.Private)]
	public float priorityMultiplier;

	// Token: 0x04004CC7 RID: 19655
	[PublicizedFrom(EAccessModifier.Private)]
	public int sightAngle;

	// Token: 0x04004CC8 RID: 19656
	[PublicizedFrom(EAccessModifier.Private)]
	public int sightRange;

	// Token: 0x04004CC9 RID: 19657
	[PublicizedFrom(EAccessModifier.Private)]
	public float hearingPercent;
}
