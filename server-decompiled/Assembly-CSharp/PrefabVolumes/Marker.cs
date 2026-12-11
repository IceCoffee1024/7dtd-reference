using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PrefabVolumes
{
	// Token: 0x02001931 RID: 6449
	public class Marker : PrefabVolumeAbs<Marker>
	{
		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x0600C677 RID: 50807 RVA: 0x0048EE2A File Offset: 0x0048D02A
		public bool PartDirty
		{
			get
			{
				return this.partDirty;
			}
		}

		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x0600C678 RID: 50808 RVA: 0x0048EE32 File Offset: 0x0048D032
		// (set) Token: 0x0600C679 RID: 50809 RVA: 0x0048EE3A File Offset: 0x0048D03A
		public string GroupName
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.groupName;
			}
			set
			{
				if (this.groupName != value)
				{
					this.color = default(Color);
					this.groupId = -1;
					this.groupName = value;
				}
			}
		}

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x0600C67A RID: 50810 RVA: 0x0048EE64 File Offset: 0x0048D064
		public Color GroupColor
		{
			get
			{
				if (this.color == default(Color))
				{
					GameRandom tempGameRandom = GameRandomManager.Instance.GetTempGameRandom(this.GroupId);
					this.color = new Color32((byte)tempGameRandom.RandomRange(0, 256), (byte)tempGameRandom.RandomRange(0, 256), (byte)tempGameRandom.RandomRange(0, 256), (this.MarkerType == Marker.MarkerTypes.PartSpawn) ? 32 : 128);
				}
				return this.color;
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x0600C67B RID: 50811 RVA: 0x0048EEE8 File Offset: 0x0048D0E8
		public int GroupId
		{
			get
			{
				if (this.groupId == -1)
				{
					this.groupId = this.GroupName.GetHashCode();
				}
				return this.groupId;
			}
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x0600C67C RID: 50812 RVA: 0x0048E58D File Offset: 0x0048C78D
		// (set) Token: 0x0600C67D RID: 50813 RVA: 0x0048E595 File Offset: 0x0048C795
		public override Vector3i startPos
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

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x0600C67E RID: 50814 RVA: 0x0048E59E File Offset: 0x0048C79E
		// (set) Token: 0x0600C67F RID: 50815 RVA: 0x0048EF0A File Offset: 0x0048D10A
		public override Vector3i size
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.sizeInternal;
			}
			set
			{
				if (this.sizeInternal != value)
				{
					this.sizeInternal = value;
					this.partDirty = true;
				}
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x0600C680 RID: 50816 RVA: 0x00080CE6 File Offset: 0x0007EEE6
		public override PrefabVolumeAbs.EVolumeType VolumeType
		{
			get
			{
				return PrefabVolumeAbs.EVolumeType.Marker;
			}
		}

		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x0600C681 RID: 50817 RVA: 0x0048EF28 File Offset: 0x0048D128
		public override int SerializedSize
		{
			get
			{
				int num = 26;
				string text = this.GroupName;
				int num2 = num + (1 + ((text != null) ? new int?(text.Length) : null)).GetValueOrDefault() + 100;
				string text2 = this.PartToSpawn;
				return num2 + (1 + ((text2 != null) ? new int?(text2.Length) : null)).GetValueOrDefault() + 1 + 4;
			}
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x0600C682 RID: 50818 RVA: 0x0048EFD4 File Offset: 0x0048D1D4
		// (set) Token: 0x0600C683 RID: 50819 RVA: 0x0048EFDC File Offset: 0x0048D1DC
		public Marker.MarkerTypes MarkerType
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.markerType;
			}
			set
			{
				if (this.markerType != value)
				{
					this.markerType = value;
					this.partDirty = true;
				}
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x0600C684 RID: 50820 RVA: 0x0048EFF5 File Offset: 0x0048D1F5
		// (set) Token: 0x0600C685 RID: 50821 RVA: 0x0048EFFD File Offset: 0x0048D1FD
		public FastTags<TagGroup.Poi> Tags
		{
			get
			{
				return this.tags;
			}
			set
			{
				this.tags = value;
			}
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x0600C686 RID: 50822 RVA: 0x0048F006 File Offset: 0x0048D206
		// (set) Token: 0x0600C687 RID: 50823 RVA: 0x0048F00E File Offset: 0x0048D20E
		public string PartToSpawn
		{
			get
			{
				return this.partToSpawn;
			}
			set
			{
				if (this.partToSpawn != value)
				{
					this.partToSpawn = value;
					this.partDirty = true;
				}
			}
		}

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x0600C688 RID: 50824 RVA: 0x0048F02C File Offset: 0x0048D22C
		// (set) Token: 0x0600C689 RID: 50825 RVA: 0x0048F034 File Offset: 0x0048D234
		public byte Rotations
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.rotations;
			}
			set
			{
				if (this.rotations != value)
				{
					this.rotations = value;
					this.partDirty = true;
				}
			}
		}

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x0600C68A RID: 50826 RVA: 0x0048F04D File Offset: 0x0048D24D
		// (set) Token: 0x0600C68B RID: 50827 RVA: 0x0048F055 File Offset: 0x0048D255
		public float PartChanceToSpawn
		{
			get
			{
				return this.partChanceToSpawn;
			}
			set
			{
				if (!Mathf.Approximately((float)this.rotations, value))
				{
					this.partChanceToSpawn = value;
					this.partDirty = true;
				}
			}
		}

		// Token: 0x0600C68C RID: 50828 RVA: 0x0048F074 File Offset: 0x0048D274
		public override void Reset()
		{
			base.Reset();
			this.markerType = Marker.MarkerTypes.None;
			this.tags = FastTags<TagGroup.Poi>.none;
			this.groupId = -1;
			this.groupName = "new";
			this.color = default(Color);
			this.partToSpawn = null;
			this.rotations = 0;
			this.partChanceToSpawn = 0f;
			this.partDirty = false;
		}

		// Token: 0x0600C68D RID: 50829 RVA: 0x0048F0D8 File Offset: 0x0048D2D8
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CopyValues(PrefabVolumeAbs<Marker> _target, bool _nonBasicOnly = false)
		{
			if (!_nonBasicOnly)
			{
				base.CopyValues(_target, false);
			}
			Marker marker = (Marker)_target;
			marker.MarkerType = this.MarkerType;
			marker.GroupName = this.GroupName;
			marker.Tags = this.Tags;
			marker.PartToSpawn = this.PartToSpawn;
			marker.Rotations = this.Rotations;
			marker.PartChanceToSpawn = this.PartChanceToSpawn;
		}

		// Token: 0x0600C68E RID: 50830 RVA: 0x0048F140 File Offset: 0x0048D340
		public override void Read(PooledBinaryReader _br)
		{
			base.Read(_br);
			this.MarkerType = (Marker.MarkerTypes)_br.ReadByte();
			this.GroupName = StreamUtils.ReadString(_br);
			this.Tags = FastTags<TagGroup.Poi>.Parse(_br.ReadString());
			this.PartToSpawn = StreamUtils.ReadString(_br);
			this.Rotations = _br.ReadByte();
			this.PartChanceToSpawn = _br.ReadSingle();
		}

		// Token: 0x0600C68F RID: 50831 RVA: 0x0048F1A4 File Offset: 0x0048D3A4
		public override void Write(PooledBinaryWriter _bw)
		{
			base.Write(_bw);
			_bw.Write((byte)this.MarkerType);
			StreamUtils.Write(_bw, this.GroupName);
			_bw.Write(this.Tags.ToString());
			StreamUtils.Write(_bw, this.PartToSpawn);
			_bw.Write(this.Rotations);
			_bw.Write(this.PartChanceToSpawn);
		}

		// Token: 0x0400961B RID: 38427
		[PublicizedFrom(EAccessModifier.Private)]
		public Marker.MarkerTypes markerType;

		// Token: 0x0400961C RID: 38428
		[PublicizedFrom(EAccessModifier.Private)]
		public FastTags<TagGroup.Poi> tags;

		// Token: 0x0400961D RID: 38429
		[PublicizedFrom(EAccessModifier.Private)]
		public int groupId = -1;

		// Token: 0x0400961E RID: 38430
		[PublicizedFrom(EAccessModifier.Private)]
		public string groupName;

		// Token: 0x0400961F RID: 38431
		[PublicizedFrom(EAccessModifier.Private)]
		public Color color;

		// Token: 0x04009620 RID: 38432
		[PublicizedFrom(EAccessModifier.Private)]
		public string partToSpawn;

		// Token: 0x04009621 RID: 38433
		[PublicizedFrom(EAccessModifier.Private)]
		public byte rotations;

		// Token: 0x04009622 RID: 38434
		[PublicizedFrom(EAccessModifier.Private)]
		public float partChanceToSpawn = 1f;

		// Token: 0x04009623 RID: 38435
		[PublicizedFrom(EAccessModifier.Private)]
		public bool partDirty = true;

		// Token: 0x04009624 RID: 38436
		public static readonly List<Vector3i> MarkerSizes = new List<Vector3i>
		{
			Vector3i.one,
			new Vector3i(25, 0, 25),
			new Vector3i(42, 0, 42),
			new Vector3i(60, 0, 60),
			new Vector3i(100, 0, 100)
		};

		// Token: 0x02001932 RID: 6450
		public enum MarkerTypes : byte
		{
			// Token: 0x04009626 RID: 38438
			None,
			// Token: 0x04009627 RID: 38439
			POISpawn,
			// Token: 0x04009628 RID: 38440
			RoadExit,
			// Token: 0x04009629 RID: 38441
			PartSpawn
		}

		// Token: 0x02001933 RID: 6451
		public enum MarkerSize : byte
		{
			// Token: 0x0400962B RID: 38443
			One,
			// Token: 0x0400962C RID: 38444
			ExtraSmall,
			// Token: 0x0400962D RID: 38445
			Small,
			// Token: 0x0400962E RID: 38446
			Medium,
			// Token: 0x0400962F RID: 38447
			Large,
			// Token: 0x04009630 RID: 38448
			Custom
		}
	}
}
