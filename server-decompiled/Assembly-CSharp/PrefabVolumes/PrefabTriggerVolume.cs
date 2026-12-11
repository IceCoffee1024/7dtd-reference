using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace PrefabVolumes
{
	// Token: 0x02001930 RID: 6448
	[Preserve]
	public class PrefabTriggerVolume : PrefabVolumeAbs<PrefabTriggerVolume>
	{
		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x0600C66A RID: 50794 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public override PrefabVolumeAbs.EVolumeType VolumeType
		{
			get
			{
				return PrefabVolumeAbs.EVolumeType.Trigger;
			}
		}

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x0600C66B RID: 50795 RVA: 0x0048ECAE File Offset: 0x0048CEAE
		public override int SerializedSize
		{
			get
			{
				return 26 + this.TriggersIndices.Count;
			}
		}

		// Token: 0x0600C66C RID: 50796 RVA: 0x0048ECBE File Offset: 0x0048CEBE
		public override void Reset()
		{
			base.Reset();
			this.TriggersIndices.Clear();
		}

		// Token: 0x0600C66D RID: 50797 RVA: 0x0048ECD4 File Offset: 0x0048CED4
		public override void Read(PooledBinaryReader _br)
		{
			base.Read(_br);
			this.TriggersIndices.Clear();
			int num = (int)_br.ReadByte();
			for (int i = 0; i < num; i++)
			{
				this.TriggersIndices.Add(_br.ReadByte());
			}
		}

		// Token: 0x0600C66E RID: 50798 RVA: 0x0048ED18 File Offset: 0x0048CF18
		public override void Write(PooledBinaryWriter _bw)
		{
			base.Write(_bw);
			_bw.Write((byte)this.TriggersIndices.Count);
			for (int i = 0; i < this.TriggersIndices.Count; i++)
			{
				_bw.Write(this.TriggersIndices[i]);
			}
		}

		// Token: 0x0600C66F RID: 50799 RVA: 0x0048ED66 File Offset: 0x0048CF66
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CopyValues(PrefabVolumeAbs<PrefabTriggerVolume> _target, bool _nonBasicOnly = false)
		{
			if (!_nonBasicOnly)
			{
				base.CopyValues(_target, false);
			}
			((PrefabTriggerVolume)_target).TriggersIndices.AddRange(this.TriggersIndices);
		}

		// Token: 0x0600C670 RID: 50800 RVA: 0x0048ED89 File Offset: 0x0048CF89
		public void SetTriggersFlag(byte _index)
		{
			if (!this.TriggersIndices.Contains(_index))
			{
				this.TriggersIndices.Add(_index);
			}
		}

		// Token: 0x0600C671 RID: 50801 RVA: 0x0048EDA5 File Offset: 0x0048CFA5
		public void RemoveTriggersFlag(byte _index)
		{
			this.TriggersIndices.Remove(_index);
		}

		// Token: 0x0600C672 RID: 50802 RVA: 0x0048EDB4 File Offset: 0x0048CFB4
		public void RemoveAllTriggersFlags()
		{
			this.TriggersIndices.Clear();
		}

		// Token: 0x0600C673 RID: 50803 RVA: 0x0048EDC1 File Offset: 0x0048CFC1
		public bool HasTriggers(byte _index)
		{
			return this.TriggersIndices.Contains(_index);
		}

		// Token: 0x0600C674 RID: 50804 RVA: 0x0048EDD0 File Offset: 0x0048CFD0
		public void ToggleTriggersFlag(byte layer)
		{
			int num = this.TriggersIndices.IndexOf(layer);
			if (num >= 0)
			{
				this.TriggersIndices.RemoveAt(num);
				return;
			}
			this.TriggersIndices.Add(layer);
		}

		// Token: 0x0600C675 RID: 50805 RVA: 0x0048EE07 File Offset: 0x0048D007
		public bool HasAnyTriggers()
		{
			return this.TriggersIndices.Count > 0;
		}

		// Token: 0x0400961A RID: 38426
		public readonly List<byte> TriggersIndices = new List<byte>();
	}
}
