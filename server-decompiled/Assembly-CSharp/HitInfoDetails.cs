using System;
using UnityEngine;

// Token: 0x02001338 RID: 4920
public struct HitInfoDetails
{
	// Token: 0x1700128C RID: 4748
	// (get) Token: 0x06009B3C RID: 39740 RVA: 0x003AE6F0 File Offset: 0x003AC8F0
	public BlockValue blockValue
	{
		get
		{
			return this.voxelData.BlockValue;
		}
	}

	// Token: 0x1700128D RID: 4749
	// (get) Token: 0x06009B3D RID: 39741 RVA: 0x003AE6FD File Offset: 0x003AC8FD
	public WaterValue waterValue
	{
		get
		{
			return this.voxelData.WaterValue;
		}
	}

	// Token: 0x1700128E RID: 4750
	// (get) Token: 0x06009B3E RID: 39742 RVA: 0x003AE70A File Offset: 0x003AC90A
	public PropRef propRef
	{
		get
		{
			return this.propData.PropRef;
		}
	}

	// Token: 0x1700128F RID: 4751
	// (get) Token: 0x06009B3F RID: 39743 RVA: 0x003AE717 File Offset: 0x003AC917
	public PropValue propValue
	{
		get
		{
			return this.propData.PropValue;
		}
	}

	// Token: 0x17001290 RID: 4752
	// (get) Token: 0x06009B40 RID: 39744 RVA: 0x003AE724 File Offset: 0x003AC924
	public BlockValueRef blockValueRef
	{
		get
		{
			if (!this.propValue.IsAir)
			{
				return new BlockValueRef(this.propData.PropRef);
			}
			if (!this.blockValue.isair)
			{
				return new BlockValueRef(this.blockPos);
			}
			return BlockValueRef.None;
		}
	}

	// Token: 0x06009B41 RID: 39745 RVA: 0x003AE773 File Offset: 0x003AC973
	public void Clear()
	{
		this.pos = Vector3.zero;
		this.blockPos = Vector3i.zero;
		this.blockFace = BlockFace.Top;
		this.voxelData.Clear();
		this.propData.Clear();
		this.distanceSq = 0f;
	}

	// Token: 0x06009B42 RID: 39746 RVA: 0x003AE7B4 File Offset: 0x003AC9B4
	public void CopyFrom(HitInfoDetails _other)
	{
		this.pos = _other.pos;
		this.blockPos = _other.blockPos;
		this.blockFace = _other.blockFace;
		this.voxelData = _other.voxelData;
		this.propData = _other.propData;
		this.distanceSq = _other.distanceSq;
	}

	// Token: 0x06009B43 RID: 39747 RVA: 0x003AE80C File Offset: 0x003ACA0C
	public HitInfoDetails Clone()
	{
		HitInfoDetails hitInfoDetails = default(HitInfoDetails);
		hitInfoDetails.CopyFrom(this);
		return hitInfoDetails;
	}

	// Token: 0x040074FC RID: 29948
	public Vector3 pos;

	// Token: 0x040074FD RID: 29949
	public Vector3i blockPos;

	// Token: 0x040074FE RID: 29950
	public HitInfoDetails.VoxelData voxelData;

	// Token: 0x040074FF RID: 29951
	public HitInfoDetails.PropData propData;

	// Token: 0x04007500 RID: 29952
	public BlockFace blockFace;

	// Token: 0x04007501 RID: 29953
	public float distanceSq;

	// Token: 0x02001339 RID: 4921
	public struct VoxelData : IEquatable<HitInfoDetails.VoxelData>
	{
		// Token: 0x06009B44 RID: 39748 RVA: 0x003AE82F File Offset: 0x003ACA2F
		public void Set(BlockValue _bv, WaterValue _wv)
		{
			this.BlockValue = _bv;
			this.WaterValue = _wv;
		}

		// Token: 0x06009B45 RID: 39749 RVA: 0x003AE840 File Offset: 0x003ACA40
		public static HitInfoDetails.VoxelData GetFrom(ChunkCluster _cc, Vector3i _blockPos)
		{
			return new HitInfoDetails.VoxelData
			{
				BlockValue = _cc.GetBlock(_blockPos),
				WaterValue = _cc.GetWater(_blockPos)
			};
		}

		// Token: 0x06009B46 RID: 39750 RVA: 0x003AE874 File Offset: 0x003ACA74
		public static HitInfoDetails.VoxelData GetFrom(World _world, Vector3i _blockPos)
		{
			return new HitInfoDetails.VoxelData
			{
				BlockValue = _world.GetBlock(_blockPos),
				WaterValue = _world.GetWater(_blockPos)
			};
		}

		// Token: 0x06009B47 RID: 39751 RVA: 0x003AE8A8 File Offset: 0x003ACAA8
		public static HitInfoDetails.VoxelData GetFrom(IChunk _chunk, int _x, int _y, int _z)
		{
			return new HitInfoDetails.VoxelData
			{
				BlockValue = _chunk.GetBlock(_x, _y, _z),
				WaterValue = _chunk.GetWater(_x, _y, _z)
			};
		}

		// Token: 0x06009B48 RID: 39752 RVA: 0x003AE8DE File Offset: 0x003ACADE
		public bool IsOnlyAir()
		{
			return this.BlockValue.isair && !this.WaterValue.HasMass();
		}

		// Token: 0x06009B49 RID: 39753 RVA: 0x003AE8FD File Offset: 0x003ACAFD
		public bool IsOnlyWater()
		{
			return this.BlockValue.isair && this.WaterValue.HasMass();
		}

		// Token: 0x06009B4A RID: 39754 RVA: 0x003AE919 File Offset: 0x003ACB19
		public bool Equals(HitInfoDetails.VoxelData _other)
		{
			return this.BlockValue.Equals(_other.BlockValue) && this.WaterValue.HasMass() == _other.WaterValue.HasMass();
		}

		// Token: 0x06009B4B RID: 39755 RVA: 0x003AE949 File Offset: 0x003ACB49
		public void Clear()
		{
			this.BlockValue = BlockValue.Air;
			this.WaterValue = WaterValue.Empty;
		}

		// Token: 0x04007502 RID: 29954
		public BlockValue BlockValue;

		// Token: 0x04007503 RID: 29955
		public WaterValue WaterValue;
	}

	// Token: 0x0200133A RID: 4922
	public struct PropData : IEquatable<HitInfoDetails.PropData>
	{
		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06009B4C RID: 39756 RVA: 0x003AE961 File Offset: 0x003ACB61
		// (set) Token: 0x06009B4D RID: 39757 RVA: 0x003AE969 File Offset: 0x003ACB69
		public PropRef PropRef
		{
			readonly get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06009B4E RID: 39758 RVA: 0x003AE972 File Offset: 0x003ACB72
		// (set) Token: 0x06009B4F RID: 39759 RVA: 0x003AE97A File Offset: 0x003ACB7A
		public PropValue PropValue
		{
			readonly get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x06009B50 RID: 39760 RVA: 0x003AE984 File Offset: 0x003ACB84
		public static HitInfoDetails.PropData GetFrom(ChunkCluster cc, Transform transform)
		{
			PropReference propReference;
			if (!transform || !transform.TryGetComponent<PropReference>(out propReference))
			{
				return HitInfoDetails.PropData.Empty;
			}
			PropRef propRef = propReference.PropRef;
			PropValue prop = cc.GetProp(propRef);
			if (prop.IsAir)
			{
				return HitInfoDetails.PropData.Empty;
			}
			return new HitInfoDetails.PropData
			{
				PropRef = propRef,
				PropValue = prop
			};
		}

		// Token: 0x06009B51 RID: 39761 RVA: 0x003AE9E0 File Offset: 0x003ACBE0
		public override string ToString()
		{
			return string.Format("PropRef=[{0}], PropValue=[{1}]", this.PropRef, this.PropValue);
		}

		// Token: 0x06009B52 RID: 39762 RVA: 0x003AEA02 File Offset: 0x003ACC02
		public void Clear()
		{
			this.PropRef = PropRef.Default;
			this.PropValue = HitInfoDetails.PropData.Empty.PropValue;
		}

		// Token: 0x06009B53 RID: 39763 RVA: 0x003AEA20 File Offset: 0x003ACC20
		public bool Equals(HitInfoDetails.PropData other)
		{
			return this.PropRef.Equals(other.PropRef) && this.PropValue.Equals(other.PropValue);
		}

		// Token: 0x06009B54 RID: 39764 RVA: 0x003AEA5C File Offset: 0x003ACC5C
		public override bool Equals(object obj)
		{
			if (obj is HitInfoDetails.PropData)
			{
				HitInfoDetails.PropData propData = (HitInfoDetails.PropData)obj;
				return this.Equals(propData);
			}
			return false;
		}

		// Token: 0x06009B55 RID: 39765 RVA: 0x003AEA81 File Offset: 0x003ACC81
		public override int GetHashCode()
		{
			return HashCode.Combine<PropRef, PropValue>(this.PropRef, this.PropValue);
		}

		// Token: 0x06009B56 RID: 39766 RVA: 0x003AEA94 File Offset: 0x003ACC94
		public static bool operator ==(HitInfoDetails.PropData left, HitInfoDetails.PropData right)
		{
			return left.Equals(right);
		}

		// Token: 0x06009B57 RID: 39767 RVA: 0x003AEA9E File Offset: 0x003ACC9E
		public static bool operator !=(HitInfoDetails.PropData left, HitInfoDetails.PropData right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04007504 RID: 29956
		public static readonly HitInfoDetails.PropData Empty = new HitInfoDetails.PropData
		{
			PropRef = PropRef.Default,
			PropValue = PropValue.AIR
		};
	}
}
