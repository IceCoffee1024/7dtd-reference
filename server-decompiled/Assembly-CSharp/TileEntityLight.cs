using System;
using UnityEngine;

// Token: 0x02000C8B RID: 3211
public class TileEntityLight : TileEntity
{
	// Token: 0x0600616D RID: 24941 RVA: 0x0026C194 File Offset: 0x0026A394
	public TileEntityLight(Chunk _chunk)
		: base(_chunk)
	{
	}

	// Token: 0x0600616E RID: 24942 RVA: 0x0026C1F1 File Offset: 0x0026A3F1
	public override TileEntityType GetTileEntityType()
	{
		return TileEntityType.Light;
	}

	// Token: 0x0600616F RID: 24943 RVA: 0x0026C1F8 File Offset: 0x0026A3F8
	public override TileEntity Clone()
	{
		return new TileEntityLight(this.chunk)
		{
			localChunkPos = base.localChunkPos,
			LightType = this.LightType,
			LightIntensity = this.LightIntensity,
			LightRange = this.LightRange,
			LightColor = this.LightColor,
			LightAngle = this.LightAngle,
			LightShadows = this.LightShadows,
			LightState = this.LightState,
			Rate = this.Rate,
			Delay = this.Delay
		};
	}

	// Token: 0x06006170 RID: 24944 RVA: 0x0026C288 File Offset: 0x0026A488
	public override void CopyFrom(TileEntity _other)
	{
		TileEntityLight tileEntityLight = (TileEntityLight)_other;
		base.localChunkPos = tileEntityLight.localChunkPos;
		this.LightType = tileEntityLight.LightType;
		this.LightIntensity = tileEntityLight.LightIntensity;
		this.LightRange = tileEntityLight.LightRange;
		this.LightColor = tileEntityLight.LightColor;
		this.LightAngle = tileEntityLight.LightAngle;
		this.LightShadows = tileEntityLight.LightShadows;
		this.LightState = tileEntityLight.LightState;
		this.Rate = tileEntityLight.Rate;
		this.Delay = tileEntityLight.Delay;
	}

	// Token: 0x06006171 RID: 24945 RVA: 0x0026C314 File Offset: 0x0026A514
	public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.read(_br, _eStreamMode);
		int num;
		if (_eStreamMode != StreamModeRead.Persistency)
		{
			num = 18;
		}
		else if (base.UseLocalVersioning())
		{
			num = (int)_br.ReadUInt16();
		}
		else
		{
			num = base.GetLegacyForkVersion();
		}
		this.LightIntensity = _br.ReadSingle();
		this.LightRange = _br.ReadSingle();
		this.LightColor = StreamUtils.ReadColor32(_br);
		if (num > 4)
		{
			this.LightType = (LightType)_br.ReadByte();
			this.LightAngle = _br.ReadSingle();
			this.LightShadows = (LightShadows)_br.ReadByte();
		}
		if (num > 5)
		{
			this.LightState = (LightStateType)_br.ReadByte();
		}
		if (num > 6)
		{
			this.Rate = _br.ReadSingle();
		}
		if (num > 7)
		{
			this.Delay = _br.ReadSingle();
		}
	}

	// Token: 0x06006172 RID: 24946 RVA: 0x0026C3C8 File Offset: 0x0026A5C8
	public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		_bw.Write(this.LightIntensity);
		_bw.Write(this.LightRange);
		StreamUtils.WriteColor32(_bw, this.LightColor);
		_bw.Write((byte)this.LightType);
		_bw.Write(this.LightAngle);
		_bw.Write((byte)this.LightShadows);
		_bw.Write((byte)this.LightState);
		_bw.Write(this.Rate);
		_bw.Write(this.Delay);
	}

	// Token: 0x04004C81 RID: 19585
	[PublicizedFrom(EAccessModifier.Private)]
	public new const int Version = 18;

	// Token: 0x04004C82 RID: 19586
	public LightType LightType = LightType.Point;

	// Token: 0x04004C83 RID: 19587
	public LightShadows LightShadows;

	// Token: 0x04004C84 RID: 19588
	public float LightIntensity = 1f;

	// Token: 0x04004C85 RID: 19589
	public float LightRange = 10f;

	// Token: 0x04004C86 RID: 19590
	public float LightAngle = 45f;

	// Token: 0x04004C87 RID: 19591
	public Color LightColor = Color.white;

	// Token: 0x04004C88 RID: 19592
	public LightStateType LightState;

	// Token: 0x04004C89 RID: 19593
	public float Rate = 1f;

	// Token: 0x04004C8A RID: 19594
	public float Delay = 1f;
}
