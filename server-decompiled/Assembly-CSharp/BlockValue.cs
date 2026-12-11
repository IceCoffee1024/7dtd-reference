using System;
using System.Runtime.CompilerServices;

// Token: 0x02000166 RID: 358
[Serializable]
public struct BlockValue : IEquatable<BlockValue>
{
	// Token: 0x060009CD RID: 2509 RVA: 0x0004306F File Offset: 0x0004126F
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public BlockValue(uint _rawData)
	{
		this.rawData = _rawData;
		this.damage = 0;
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0004307F File Offset: 0x0004127F
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public BlockValue(uint _rawData, int _damage)
	{
		this.rawData = _rawData;
		this.damage = _damage;
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x0004308F File Offset: 0x0004128F
	public BlockValue set(int _type, byte _meta, byte _damage, byte _rotation)
	{
		this.type = _type;
		this.meta = _meta;
		this.damage = (int)_damage;
		this.rotation = _rotation;
		return this;
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x060009D0 RID: 2512 RVA: 0x000430B4 File Offset: 0x000412B4
	public Block Block
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return Block.list[this.type];
		}
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x000430C2 File Offset: 0x000412C2
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint GetTypeMasked(uint _v)
	{
		return _v & 65535U;
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x060009D2 RID: 2514 RVA: 0x000430CB File Offset: 0x000412CB
	public bool isair
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.type == 0;
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x060009D3 RID: 2515 RVA: 0x000430D6 File Offset: 0x000412D6
	public bool isTerrain
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.type - 1 < 239;
		}
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x060009D4 RID: 2516 RVA: 0x000430E7 File Offset: 0x000412E7
	public bool isWater
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.type == 240 || this.type == 241 || this.type == 242;
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00043112 File Offset: 0x00041312
	public bool validCover
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return !this.isair && !this.isWater && this.Block.MaxDamage != 1;
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00043137 File Offset: 0x00041337
	// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00043145 File Offset: 0x00041345
	public int type
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (int)(this.rawData & 65535U);
		}
		set
		{
			this.rawData = (this.rawData & 4294901760U) | (uint)(value & 65535);
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00043161 File Offset: 0x00041361
	// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00043170 File Offset: 0x00041370
	public byte rotation
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (byte)((this.rawData >> 16) & 31U);
		}
		set
		{
			this.rawData = (this.rawData & 4292935679U) | (uint)((uint)(value & 31) << 16);
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x060009DA RID: 2522 RVA: 0x0004318C File Offset: 0x0004138C
	public bool isRotated45Degrees
	{
		get
		{
			return this.rotation >= 24 && this.rotation <= 27;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x060009DB RID: 2523 RVA: 0x000431A7 File Offset: 0x000413A7
	// (set) Token: 0x060009DC RID: 2524 RVA: 0x000431B6 File Offset: 0x000413B6
	public byte meta
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (byte)((this.rawData >> 22) & 15U);
		}
		set
		{
			this.rawData = (this.rawData & 4232052735U) | (uint)((uint)(value & 15) << 22);
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x060009DD RID: 2525 RVA: 0x000431D2 File Offset: 0x000413D2
	// (set) Token: 0x060009DE RID: 2526 RVA: 0x000431E1 File Offset: 0x000413E1
	public byte meta2
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (byte)((this.rawData >> 26) & 15U);
		}
		set
		{
			this.rawData = (this.rawData & 3288334335U) | (uint)((uint)(value & 15) << 26);
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x060009DF RID: 2527 RVA: 0x000431FD File Offset: 0x000413FD
	// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0004320F File Offset: 0x0004140F
	public byte meta2and1
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (byte)((this.rawData >> 22) & 255U);
		}
		set
		{
			this.rawData = (this.rawData & 3225419775U) | (uint)((uint)value << 22);
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00043228 File Offset: 0x00041428
	public byte meta3
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return (byte)((this.rawData >> 21) & 1U);
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060009E2 RID: 2530 RVA: 0x00043236 File Offset: 0x00041436
	// (set) Token: 0x060009E3 RID: 2531 RVA: 0x00043245 File Offset: 0x00041445
	public byte rotationAndMeta3
	{
		[PublicizedFrom(EAccessModifier.Private)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (byte)((this.rawData >> 16) & 63U);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.rawData = (this.rawData & 4290838527U) | (uint)((uint)(value & 63) << 16);
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00043261 File Offset: 0x00041461
	// (set) Token: 0x060009E5 RID: 2533 RVA: 0x00043272 File Offset: 0x00041472
	public bool hasdecal
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.rawData & 2147483648U) > 0U;
		}
		set
		{
			this.rawData = (this.rawData & 2147483647U) | (value ? 2147483648U : 0U);
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00043292 File Offset: 0x00041492
	public BlockFaceFlag rotatedWaterFlowMask
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return BlockFaceFlags.RotateFlags(this.Block.WaterFlowMask, this.rotation);
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060009E7 RID: 2535 RVA: 0x000431A7 File Offset: 0x000413A7
	// (set) Token: 0x060009E8 RID: 2536 RVA: 0x000431B6 File Offset: 0x000413B6
	public BlockFace decalface
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (BlockFace)((this.rawData >> 22) & 15U);
		}
		set
		{
			this.rawData = (this.rawData & 4232052735U) | (uint)((uint)(value & (BlockFace)15) << 22);
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x060009E9 RID: 2537 RVA: 0x000431D2 File Offset: 0x000413D2
	// (set) Token: 0x060009EA RID: 2538 RVA: 0x000431E1 File Offset: 0x000413E1
	public byte decaltex
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (byte)((this.rawData >> 26) & 15U);
		}
		set
		{
			this.rawData = (this.rawData & 3288334335U) | (uint)((uint)(value & 15) << 26);
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x060009EB RID: 2539 RVA: 0x000432AA File Offset: 0x000414AA
	// (set) Token: 0x060009EC RID: 2540 RVA: 0x000432BB File Offset: 0x000414BB
	public bool ischild
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.rawData & 1073741824U) > 0U;
		}
		set
		{
			this.rawData = (this.rawData & 3221225471U) | (value ? 1073741824U : 0U);
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060009ED RID: 2541 RVA: 0x000432DB File Offset: 0x000414DB
	// (set) Token: 0x060009EE RID: 2542 RVA: 0x000432E5 File Offset: 0x000414E5
	public int parentx
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (int)(this.meta - 8);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			this.meta = (byte)(value + 8);
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060009EF RID: 2543 RVA: 0x000432F1 File Offset: 0x000414F1
	// (set) Token: 0x060009F0 RID: 2544 RVA: 0x000432FC File Offset: 0x000414FC
	public int parenty
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (int)(this.rotationAndMeta3 - 32);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			this.rotationAndMeta3 = (byte)(value + 32);
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00043309 File Offset: 0x00041509
	// (set) Token: 0x060009F2 RID: 2546 RVA: 0x00043313 File Offset: 0x00041513
	public int parentz
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (int)(this.meta2 - 8);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			this.meta2 = (byte)(value + 8);
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0004331F File Offset: 0x0004151F
	// (set) Token: 0x060009F4 RID: 2548 RVA: 0x00043338 File Offset: 0x00041538
	public Vector3i parent
	{
		get
		{
			return new Vector3i(this.parentx, this.parenty, this.parentz);
		}
		set
		{
			this.parentx = value.x;
			this.parenty = value.y;
			this.parentz = value.z;
		}
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x00043360 File Offset: 0x00041560
	public static BlockValue Read(PooledBinaryReader br)
	{
		return new BlockValue
		{
			rawData = br.ReadUInt32(),
			damage = (int)br.ReadUInt16()
		};
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x00043390 File Offset: 0x00041590
	public readonly void Write(PooledBinaryWriter bw)
	{
		bw.Write(this.rawData);
		bw.Write((ushort)this.damage);
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x000433AB File Offset: 0x000415AB
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetForceToOtherBlock(BlockValue _other)
	{
		return Utils.FastMin(this.Block.blockMaterial.StabilityGlue, _other.Block.blockMaterial.StabilityGlue);
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x000433D3 File Offset: 0x000415D3
	public int ToItemType()
	{
		return this.type;
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x000433DB File Offset: 0x000415DB
	public ItemValue ToItemValue()
	{
		return new ItemValue
		{
			type = this.type
		};
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x000433D3 File Offset: 0x000415D3
	public override int GetHashCode()
	{
		return this.type;
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x000433F0 File Offset: 0x000415F0
	public override bool Equals(object _other)
	{
		return _other is BlockValue && ((BlockValue)_other).type == this.type;
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x0004341D File Offset: 0x0004161D
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(BlockValue _other)
	{
		return _other.type == this.type;
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00043430 File Offset: 0x00041630
	public bool EqualsExceptRotation(BlockValue _other)
	{
		uint num = this.rawData & 4292935679U;
		uint num2 = _other.rawData & 4292935679U;
		return num == num2;
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x0004345C File Offset: 0x0004165C
	public override string ToString()
	{
		if (!this.ischild)
		{
			string text = "id={0} r={1} d={2} m={3} m2={4} m3={5} name={6}";
			object[] array = new object[7];
			array[0] = this.type;
			array[1] = this.rotation;
			array[2] = this.damage;
			array[3] = this.meta;
			array[4] = this.meta2;
			array[5] = this.meta3;
			int num = 6;
			Block block = this.Block;
			array[num] = ((block != null) ? block.GetBlockName() : null) ?? "-null-";
			return string.Format(text, array);
		}
		string text2 = "id={0} px={1} py={2} pz={3} name={4}";
		object[] array2 = new object[5];
		array2[0] = this.type;
		array2[1] = this.parentx;
		array2[2] = this.parenty;
		array2[3] = this.parentz;
		int num2 = 4;
		Block block2 = this.Block;
		array2[num2] = ((block2 != null) ? block2.GetBlockName() : null) ?? "-null-";
		return string.Format(text2, array2);
	}

	// Token: 0x040009EC RID: 2540
	public const uint TypeMask = 65535U;

	// Token: 0x040009ED RID: 2541
	public const uint RotationMax = 31U;

	// Token: 0x040009EE RID: 2542
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint RotationMask = 2031616U;

	// Token: 0x040009EF RID: 2543
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int RotationShift = 16;

	// Token: 0x040009F0 RID: 2544
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint Metadata3Max = 1U;

	// Token: 0x040009F1 RID: 2545
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint Metadata3Mask = 2097152U;

	// Token: 0x040009F2 RID: 2546
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int Metadata3Shift = 21;

	// Token: 0x040009F3 RID: 2547
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint RotationMeta3Max = 63U;

	// Token: 0x040009F4 RID: 2548
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint RotationMeta3Mask = 4128768U;

	// Token: 0x040009F5 RID: 2549
	public const uint MetadataMax = 15U;

	// Token: 0x040009F6 RID: 2550
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint Metadata1Mask = 62914560U;

	// Token: 0x040009F7 RID: 2551
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int Metadata1Shift = 22;

	// Token: 0x040009F8 RID: 2552
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint Metadata2Mask = 1006632960U;

	// Token: 0x040009F9 RID: 2553
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int Metadata2Shift = 26;

	// Token: 0x040009FA RID: 2554
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint Metadata12Max = 255U;

	// Token: 0x040009FB RID: 2555
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint ChildMask = 1073741824U;

	// Token: 0x040009FC RID: 2556
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int ChildShift = 30;

	// Token: 0x040009FD RID: 2557
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const uint HasDecalMask = 2147483648U;

	// Token: 0x040009FE RID: 2558
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int HasDecalShift = 31;

	// Token: 0x040009FF RID: 2559
	public static BlockValue Air;

	// Token: 0x04000A00 RID: 2560
	public uint rawData;

	// Token: 0x04000A01 RID: 2561
	public int damage;
}
