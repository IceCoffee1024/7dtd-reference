using System;
using System.Collections.Generic;

namespace PrefabVolumes
{
	// Token: 0x0200192C RID: 6444
	public class PrefabSleeperVolume : PrefabVolumeAbs<PrefabSleeperVolume>
	{
		// Token: 0x0600C653 RID: 50771 RVA: 0x0048E95C File Offset: 0x0048CB5C
		public override void Reset()
		{
			base.Reset();
			this.groupName = "GroupGenericZombie";
			this.isPriority = false;
			this.isQuestExclude = false;
			this.spawnCountMin = 5;
			this.spawnCountMax = 6;
			this.groupId = 0;
			this.flags = 0;
			this.minScript = null;
		}

		// Token: 0x0600C654 RID: 50772 RVA: 0x0048E9AC File Offset: 0x0048CBAC
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CopyValues(PrefabVolumeAbs<PrefabSleeperVolume> _target, bool _nonBasicOnly = false)
		{
			if (!_nonBasicOnly)
			{
				base.CopyValues(_target, false);
			}
			PrefabSleeperVolume prefabSleeperVolume = (PrefabSleeperVolume)_target;
			prefabSleeperVolume.groupId = this.groupId;
			prefabSleeperVolume.groupName = this.groupName;
			prefabSleeperVolume.isPriority = this.isPriority;
			prefabSleeperVolume.isQuestExclude = this.isQuestExclude;
			prefabSleeperVolume.spawnCountMin = this.spawnCountMin;
			prefabSleeperVolume.spawnCountMax = this.spawnCountMax;
			prefabSleeperVolume.triggeredByIndices.AddRange(this.triggeredByIndices);
			prefabSleeperVolume.flags = this.flags;
			prefabSleeperVolume.minScript = this.minScript;
		}

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x0600C655 RID: 50773 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override PrefabVolumeAbs.EVolumeType VolumeType
		{
			get
			{
				return PrefabVolumeAbs.EVolumeType.Sleeper;
			}
		}

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x0600C656 RID: 50774 RVA: 0x0048EA3C File Offset: 0x0048CC3C
		public override int SerializedSize
		{
			get
			{
				int num = 25;
				string text = this.groupName;
				int num2 = num + (1 + ((text != null) ? new int?(text.Length) : null)).GetValueOrDefault() + 1 + 1 + 2 + 2 + 2 + 4;
				string text2 = this.minScript;
				return num2 + (1 + ((text2 != null) ? new int?(text2.Length) : null)).GetValueOrDefault();
			}
		}

		// Token: 0x0600C657 RID: 50775 RVA: 0x0048EAF0 File Offset: 0x0048CCF0
		public override void Read(PooledBinaryReader _br)
		{
			base.Read(_br);
			this.groupName = _br.ReadString();
			this.isPriority = _br.ReadBoolean();
			this.isQuestExclude = _br.ReadBoolean();
			this.spawnCountMin = _br.ReadInt16();
			this.spawnCountMax = _br.ReadInt16();
			this.groupId = _br.ReadInt16();
			this.flags = _br.ReadInt32();
			this.minScript = _br.ReadString();
		}

		// Token: 0x0600C658 RID: 50776 RVA: 0x0048EB64 File Offset: 0x0048CD64
		public override void Write(PooledBinaryWriter _bw)
		{
			base.Write(_bw);
			_bw.Write(this.groupName);
			_bw.Write(this.isPriority);
			_bw.Write(this.isQuestExclude);
			_bw.Write(this.spawnCountMin);
			_bw.Write(this.spawnCountMax);
			_bw.Write(this.groupId);
			_bw.Write(this.flags);
			_bw.Write(this.minScript ?? "");
		}

		// Token: 0x0600C659 RID: 50777 RVA: 0x0048EBE1 File Offset: 0x0048CDE1
		public void SetTrigger(SleeperVolume.ETriggerType _type)
		{
			this.flags = (this.flags & -8) | (int)_type;
		}

		// Token: 0x0600C65A RID: 50778 RVA: 0x0048EBF4 File Offset: 0x0048CDF4
		public void SetTriggeredByFlag(byte _index)
		{
			if (!this.triggeredByIndices.Contains(_index))
			{
				this.triggeredByIndices.Add(_index);
			}
		}

		// Token: 0x0600C65B RID: 50779 RVA: 0x0048EC10 File Offset: 0x0048CE10
		public void ClearTriggeredBy()
		{
			this.triggeredByIndices.Clear();
		}

		// Token: 0x0600C65C RID: 50780 RVA: 0x0048EC1D File Offset: 0x0048CE1D
		public void RemoveTriggeredByFlag(byte _index)
		{
			this.triggeredByIndices.Remove(_index);
		}

		// Token: 0x0600C65D RID: 50781 RVA: 0x0048EC2C File Offset: 0x0048CE2C
		public bool HasTriggeredBy(byte _index)
		{
			return this.triggeredByIndices.Contains(_index);
		}

		// Token: 0x0600C65E RID: 50782 RVA: 0x0048EC3C File Offset: 0x0048CE3C
		public void ToggleTriggeredByFlag(byte layer)
		{
			int num = this.triggeredByIndices.IndexOf(layer);
			if (num >= 0)
			{
				this.triggeredByIndices.RemoveAt(num);
				return;
			}
			this.triggeredByIndices.Add(layer);
		}

		// Token: 0x0600C65F RID: 50783 RVA: 0x0048EC73 File Offset: 0x0048CE73
		public bool HasAnyTriggeredBy()
		{
			return this.triggeredByIndices.Count > 0;
		}

		// Token: 0x04009611 RID: 38417
		public string groupName;

		// Token: 0x04009612 RID: 38418
		public bool isPriority;

		// Token: 0x04009613 RID: 38419
		public bool isQuestExclude;

		// Token: 0x04009614 RID: 38420
		public short spawnCountMin;

		// Token: 0x04009615 RID: 38421
		public short spawnCountMax;

		// Token: 0x04009616 RID: 38422
		public short groupId;

		// Token: 0x04009617 RID: 38423
		public int flags;

		// Token: 0x04009618 RID: 38424
		public string minScript;

		// Token: 0x04009619 RID: 38425
		public readonly List<byte> triggeredByIndices = new List<byte>();
	}
}
