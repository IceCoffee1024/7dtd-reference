using System;
using System.Collections.Generic;

namespace GearVariants
{
	// Token: 0x0200175A RID: 5978
	[Serializable]
	public class GenderFitTables
	{
		// Token: 0x0600BA0C RID: 47628 RVA: 0x0044A0F0 File Offset: 0x004482F0
		public PartFitTable GetTable(GearFitMatrixSO.GearPart part)
		{
			PartFitTable partFitTable;
			switch (part)
			{
			case GearFitMatrixSO.GearPart.Head:
				partFitTable = this.head;
				break;
			case GearFitMatrixSO.GearPart.Hands:
				partFitTable = this.hands;
				break;
			case GearFitMatrixSO.GearPart.Feet:
				partFitTable = this.feet;
				break;
			default:
				partFitTable = this.hands;
				break;
			}
			return partFitTable;
		}

		// Token: 0x0600BA0D RID: 47629 RVA: 0x0044A134 File Offset: 0x00448334
		public bool IsKnownGear(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			if (this._known == null)
			{
				this._known = new HashSet<string>(this.gearPaths, StringComparer.Ordinal);
			}
			return this._known.Contains(path);
		}

		// Token: 0x0600BA0E RID: 47630 RVA: 0x0044A16A File Offset: 0x0044836A
		public void InvalidateIndexes()
		{
			this._known = null;
			this.head.InvalidateIndex();
			this.hands.InvalidateIndex();
			this.feet.InvalidateIndex();
		}

		// Token: 0x0600BA0F RID: 47631 RVA: 0x0044A194 File Offset: 0x00448394
		public void EnsureRegistry()
		{
			while (this.gearGuids.Count < this.gearPaths.Count)
			{
				this.gearGuids.Add(string.Empty);
			}
			if (this.gearGuids.Count > this.gearPaths.Count)
			{
				this.gearGuids.RemoveRange(this.gearPaths.Count, this.gearGuids.Count - this.gearPaths.Count);
			}
		}

		// Token: 0x04008AFC RID: 35580
		public List<string> gearPaths = new List<string>();

		// Token: 0x04008AFD RID: 35581
		public List<string> gearGuids = new List<string>();

		// Token: 0x04008AFE RID: 35582
		public PartFitTable head = new PartFitTable();

		// Token: 0x04008AFF RID: 35583
		public PartFitTable hands = new PartFitTable();

		// Token: 0x04008B00 RID: 35584
		public PartFitTable feet = new PartFitTable();

		// Token: 0x04008B01 RID: 35585
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public HashSet<string> _known;
	}
}
