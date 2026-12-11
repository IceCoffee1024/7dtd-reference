using System;
using System.Runtime.CompilerServices;

namespace PrefabVolumes
{
	// Token: 0x02001929 RID: 6441
	public abstract class PrefabVolumeAbs
	{
		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x0600C63B RID: 50747 RVA: 0x0048E585 File Offset: 0x0048C785
		public bool Used
		{
			get
			{
				return this.used;
			}
		}

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x0600C63C RID: 50748 RVA: 0x0048E58D File Offset: 0x0048C78D
		// (set) Token: 0x0600C63D RID: 50749 RVA: 0x0048E595 File Offset: 0x0048C795
		public virtual Vector3i startPos
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.startPosInternal;
			}
			set
			{
				this.startPosInternal = value;
			}
		}

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x0600C63E RID: 50750 RVA: 0x0048E59E File Offset: 0x0048C79E
		// (set) Token: 0x0600C63F RID: 50751 RVA: 0x0048E5A6 File Offset: 0x0048C7A6
		public virtual Vector3i size
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.sizeInternal;
			}
			set
			{
				this.sizeInternal = value;
			}
		}

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x0600C640 RID: 50752
		public abstract PrefabVolumeAbs.EVolumeType VolumeType { get; }

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x0600C641 RID: 50753
		public abstract int SerializedSize { get; }

		// Token: 0x0600C642 RID: 50754 RVA: 0x0048E5AF File Offset: 0x0048C7AF
		public void Use(Vector3i _startPos, Vector3i _size)
		{
			this.used = true;
			this.startPos = _startPos;
			this.size = _size;
		}

		// Token: 0x0600C643 RID: 50755 RVA: 0x0048E5C8 File Offset: 0x0048C7C8
		public virtual void Reset()
		{
			this.used = false;
			this.startPos = default(Vector3i);
			this.size = default(Vector3i);
		}

		// Token: 0x0600C644 RID: 50756 RVA: 0x0048E5FA File Offset: 0x0048C7FA
		public void MarkUnused()
		{
			this.used = false;
		}

		// Token: 0x0600C645 RID: 50757 RVA: 0x0048E603 File Offset: 0x0048C803
		public virtual void Read(PooledBinaryReader _br)
		{
			this.used = _br.ReadBoolean();
			this.startPos = StreamUtils.ReadVector3i(_br);
			this.size = StreamUtils.ReadVector3i(_br);
		}

		// Token: 0x0600C646 RID: 50758 RVA: 0x0048E629 File Offset: 0x0048C829
		public virtual void Write(PooledBinaryWriter _bw)
		{
			_bw.Write(this.Used);
			StreamUtils.Write(_bw, this.startPos);
			StreamUtils.Write(_bw, this.size);
		}

		// Token: 0x0600C647 RID: 50759 RVA: 0x0048E650 File Offset: 0x0048C850
		public virtual void RotateY(bool _bLeft, Vector3i _prefabSize)
		{
			Vector3i size = this.size;
			Vector3i startPos = this.startPos;
			Vector3i vector3i = startPos + size;
			if (_bLeft)
			{
				startPos = new Vector3i(_prefabSize.z - startPos.z, startPos.y, startPos.x);
				vector3i = new Vector3i(_prefabSize.z - vector3i.z, vector3i.y, vector3i.x);
			}
			else
			{
				startPos = new Vector3i(startPos.z, startPos.y, _prefabSize.x - startPos.x);
				vector3i = new Vector3i(vector3i.z, vector3i.y, _prefabSize.x - vector3i.x);
			}
			if (startPos.x > vector3i.x)
			{
				MathUtils.Swap(ref startPos.x, ref vector3i.x);
			}
			if (startPos.z > vector3i.z)
			{
				MathUtils.Swap(ref startPos.z, ref vector3i.z);
			}
			this.startPos = startPos;
			MathUtils.Swap(ref size.x, ref size.z);
			this.size = size;
		}

		// Token: 0x0600C648 RID: 50760 RVA: 0x0048E75B File Offset: 0x0048C95B
		public void Move(Vector3i _moveVector)
		{
			this.startPos += _moveVector;
		}

		// Token: 0x0600C649 RID: 50761 RVA: 0x0048E770 File Offset: 0x0048C970
		public void Resize(int _dTop, int _dBottom, int _dNorth, int _dSouth, int _dEast, int _dWest, bool _allowXBelow1 = false, bool _allowYBelow1 = false, bool _allowZBelow1 = false)
		{
			Vector3i vector3i = this.size;
			vector3i += new Vector3i(_dEast + _dWest, _dTop + _dBottom, _dNorth + _dSouth);
			this.startPos += new Vector3i(-_dWest, -_dBottom, -_dSouth);
			if (!_allowXBelow1 && vector3i.x < 2)
			{
				vector3i = new Vector3i(1, vector3i.y, vector3i.z);
			}
			if (!_allowYBelow1 && vector3i.y < 2)
			{
				vector3i = new Vector3i(vector3i.x, 1, vector3i.z);
			}
			if (!_allowZBelow1 && vector3i.z < 2)
			{
				vector3i = new Vector3i(vector3i.x, vector3i.y, 1);
			}
			this.size = vector3i;
		}

		// Token: 0x0600C64A RID: 50762
		public abstract PrefabVolumeAbs Clone();

		// Token: 0x0600C64B RID: 50763
		public abstract void CopyValues(PrefabVolumeAbs _target, bool _nonBasicOnly = false);

		// Token: 0x0600C64C RID: 50764 RVA: 0x0048E824 File Offset: 0x0048CA24
		public static PrefabVolumeAbs CreateByType(PrefabVolumeAbs.EVolumeType _volumeType)
		{
			PrefabVolumeAbs prefabVolumeAbs;
			switch (_volumeType)
			{
			case PrefabVolumeAbs.EVolumeType.Sleeper:
				prefabVolumeAbs = new PrefabSleeperVolume();
				break;
			case PrefabVolumeAbs.EVolumeType.Teleport:
				prefabVolumeAbs = new PrefabTeleportVolume();
				break;
			case PrefabVolumeAbs.EVolumeType.Info:
				prefabVolumeAbs = new PrefabInfoVolume();
				break;
			case PrefabVolumeAbs.EVolumeType.Wall:
				prefabVolumeAbs = new PrefabWallVolume();
				break;
			case PrefabVolumeAbs.EVolumeType.Trigger:
				prefabVolumeAbs = new PrefabTriggerVolume();
				break;
			case PrefabVolumeAbs.EVolumeType.Marker:
				prefabVolumeAbs = new Marker();
				break;
			default:
				throw new ArgumentOutOfRangeException("_volumeType", string.Format("Invalid volumeType {0}", _volumeType));
			}
			return prefabVolumeAbs;
		}

		// Token: 0x0600C64D RID: 50765 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public PrefabVolumeAbs()
		{
		}

		// Token: 0x04009607 RID: 38407
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool used;

		// Token: 0x04009608 RID: 38408
		[PublicizedFrom(EAccessModifier.Protected)]
		public Vector3i startPosInternal;

		// Token: 0x04009609 RID: 38409
		[PublicizedFrom(EAccessModifier.Protected)]
		public Vector3i sizeInternal;

		// Token: 0x0200192A RID: 6442
		public enum EVolumeType : byte
		{
			// Token: 0x0400960B RID: 38411
			Sleeper,
			// Token: 0x0400960C RID: 38412
			Teleport,
			// Token: 0x0400960D RID: 38413
			Info,
			// Token: 0x0400960E RID: 38414
			Wall,
			// Token: 0x0400960F RID: 38415
			Trigger,
			// Token: 0x04009610 RID: 38416
			Marker
		}
	}
}
