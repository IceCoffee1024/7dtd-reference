using System;

// Token: 0x02000B1A RID: 2842
public sealed class BlockChangeInfo
{
	// Token: 0x0600541E RID: 21534 RVA: 0x00205D55 File Offset: 0x00203F55
	public BlockChangeInfo()
	{
		this.blockValueRef = BlockValueRef.None;
		this.blockValue = BlockValue.Air;
		this.density = MarchingCubes.DensityAir;
		this.changedByEntityId = -1;
	}

	// Token: 0x0600541F RID: 21535 RVA: 0x00205D8C File Offset: 0x00203F8C
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue)
	{
		this.blockValueRef = _bvRef;
		this.blockValue = _blockValue;
		this.bChangeBlockValue = true;
		this.bUpdateLight = false;
	}

	// Token: 0x06005420 RID: 21536 RVA: 0x00205DB7 File Offset: 0x00203FB7
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, bool _updateLight, bool _bOnlyDamage = false)
		: this(_bvRef, _blockValue, _updateLight)
	{
		this.bChangeDamage = _bOnlyDamage;
	}

	// Token: 0x06005421 RID: 21537 RVA: 0x00205DCA File Offset: 0x00203FCA
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, int _changedEntityId)
		: this(_bvRef, _blockValue)
	{
		this.changedByEntityId = _changedEntityId;
	}

	// Token: 0x06005422 RID: 21538 RVA: 0x00205DDB File Offset: 0x00203FDB
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, bool _updateLight)
		: this(_bvRef, _blockValue)
	{
		this.bUpdateLight = _updateLight;
	}

	// Token: 0x06005423 RID: 21539 RVA: 0x00205DEC File Offset: 0x00203FEC
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, bool _updateLight, int _changingEntityId)
		: this(_bvRef, _blockValue, _updateLight)
	{
		this.changedByEntityId = _changingEntityId;
	}

	// Token: 0x06005424 RID: 21540 RVA: 0x00205DFF File Offset: 0x00203FFF
	public BlockChangeInfo(BlockValueRef _bvRef, sbyte _density, bool _bForceDensityChange = false)
	{
		this.blockValueRef = _bvRef;
		this.density = _density;
		this.bChangeDensity = true;
		this.bForceDensity = _bForceDensityChange;
		this.changedByEntityId = -1;
	}

	// Token: 0x06005425 RID: 21541 RVA: 0x00205E31 File Offset: 0x00204031
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, sbyte _density)
	{
		this.blockValueRef = _bvRef;
		this.blockValue = _blockValue;
		this.bChangeBlockValue = true;
		this.density = _density;
		this.bChangeDensity = true;
		this.bUpdateLight = true;
		this.changedByEntityId = -1;
	}

	// Token: 0x06005426 RID: 21542 RVA: 0x00205E71 File Offset: 0x00204071
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, sbyte _density, int _changedByEntityId)
		: this(_bvRef, _blockValue, _density)
	{
		this.changedByEntityId = _changedByEntityId;
	}

	// Token: 0x06005427 RID: 21543 RVA: 0x00205E84 File Offset: 0x00204084
	public BlockChangeInfo(BlockValueRef _bvRef, BlockValue _blockValue, sbyte _density, TextureFullArray _tex)
		: this(_bvRef, _blockValue, _density)
	{
		this.bChangeTexture = true;
		this.textureFull = _tex;
		this.changedByEntityId = -1;
	}

	// Token: 0x06005428 RID: 21544 RVA: 0x00205EA8 File Offset: 0x002040A8
	public void Read(PooledBinaryReader _br)
	{
		this.blockValueRef = BlockValueRef.Read(_br);
		this.changedByEntityId = _br.ReadInt32();
		BlockChangeInfo.Flags flags = (BlockChangeInfo.Flags)_br.ReadByte();
		this.bChangeBlockValue = (flags & BlockChangeInfo.Flags.ChangeBlockValue) > (BlockChangeInfo.Flags)0;
		this.bChangeDensity = (flags & BlockChangeInfo.Flags.ChangeDensity) > (BlockChangeInfo.Flags)0;
		this.bForceDensity = (flags & BlockChangeInfo.Flags.ForceDensity) > (BlockChangeInfo.Flags)0;
		this.bUpdateLight = (flags & BlockChangeInfo.Flags.UpdateLight) > (BlockChangeInfo.Flags)0;
		this.bChangeDamage = (flags & BlockChangeInfo.Flags.ChangeDamage) > (BlockChangeInfo.Flags)0;
		this.bChangeTexture = (flags & BlockChangeInfo.Flags.ChangeTexture) > (BlockChangeInfo.Flags)0;
		if (this.bChangeBlockValue)
		{
			this.blockValue = BlockValue.Read(_br);
		}
		if (this.bChangeDensity)
		{
			this.density = _br.ReadSByte();
		}
		if (this.bChangeTexture)
		{
			this.textureFull.Read(_br, 1);
		}
	}

	// Token: 0x06005429 RID: 21545 RVA: 0x00205F5C File Offset: 0x0020415C
	public void Write(PooledBinaryWriter _bw)
	{
		this.blockValueRef.Write(_bw);
		_bw.Write(this.changedByEntityId);
		BlockChangeInfo.Flags flags = (BlockChangeInfo.Flags)0;
		flags |= (this.bChangeBlockValue ? BlockChangeInfo.Flags.ChangeBlockValue : ((BlockChangeInfo.Flags)0));
		flags |= (this.bChangeDensity ? BlockChangeInfo.Flags.ChangeDensity : ((BlockChangeInfo.Flags)0));
		flags |= (this.bForceDensity ? BlockChangeInfo.Flags.ForceDensity : ((BlockChangeInfo.Flags)0));
		flags |= (this.bUpdateLight ? BlockChangeInfo.Flags.UpdateLight : ((BlockChangeInfo.Flags)0));
		flags |= (this.bChangeDamage ? BlockChangeInfo.Flags.ChangeDamage : ((BlockChangeInfo.Flags)0));
		flags |= (this.bChangeTexture ? BlockChangeInfo.Flags.ChangeTexture : ((BlockChangeInfo.Flags)0));
		_bw.Write((byte)flags);
		if (this.bChangeBlockValue)
		{
			this.blockValue.Write(_bw);
		}
		if (this.bChangeDensity)
		{
			_bw.Write(this.density);
		}
		if (this.bChangeTexture)
		{
			this.textureFull.Write(_bw);
		}
	}

	// Token: 0x040041F2 RID: 16882
	public static BlockChangeInfo Empty = new BlockChangeInfo
	{
		blockValueRef = BlockValueRef.None
	};

	// Token: 0x040041F3 RID: 16883
	public BlockValueRef blockValueRef;

	// Token: 0x040041F4 RID: 16884
	public bool bChangeBlockValue;

	// Token: 0x040041F5 RID: 16885
	public bool bChangeDamage;

	// Token: 0x040041F6 RID: 16886
	public BlockValue blockValue;

	// Token: 0x040041F7 RID: 16887
	public bool bChangeDensity;

	// Token: 0x040041F8 RID: 16888
	public bool bForceDensity;

	// Token: 0x040041F9 RID: 16889
	public sbyte density;

	// Token: 0x040041FA RID: 16890
	public bool bUpdateLight;

	// Token: 0x040041FB RID: 16891
	public bool bChangeTexture;

	// Token: 0x040041FC RID: 16892
	public TextureFullArray textureFull;

	// Token: 0x040041FD RID: 16893
	public int changedByEntityId = -1;

	// Token: 0x02000B1B RID: 2843
	[Flags]
	[PublicizedFrom(EAccessModifier.Private)]
	public enum Flags : byte
	{
		// Token: 0x040041FF RID: 16895
		ChangeBlockValue = 1,
		// Token: 0x04004200 RID: 16896
		ChangeDamage = 2,
		// Token: 0x04004201 RID: 16897
		ChangeDensity = 4,
		// Token: 0x04004202 RID: 16898
		ForceDensity = 8,
		// Token: 0x04004203 RID: 16899
		UpdateLight = 16,
		// Token: 0x04004204 RID: 16900
		ChangeTexture = 32
	}
}
