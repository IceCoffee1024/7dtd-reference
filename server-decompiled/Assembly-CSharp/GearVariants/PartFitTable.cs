using System;
using System.Collections.Generic;
using System.Linq;

namespace GearVariants
{
	// Token: 0x02001757 RID: 5975
	[Serializable]
	public class PartFitTable
	{
		// Token: 0x0600BA02 RID: 47618 RVA: 0x00449F04 File Offset: 0x00448104
		[PublicizedFrom(EAccessModifier.Private)]
		public void EnsureIndex()
		{
			if (this._byWornKey != null && this._builtStamp == this._stamp)
			{
				return;
			}
			this._byWornKey = new Dictionary<string, GearFitEntry>(StringComparer.Ordinal);
			foreach (GearFitEntry gearFitEntry in this.entries.Where<GearFitEntry>((GearFitEntry e) => e != null && !string.IsNullOrEmpty(e.wornKey)))
			{
				this._byWornKey[gearFitEntry.wornKey] = gearFitEntry;
			}
			this._builtStamp = this._stamp;
		}

		// Token: 0x0600BA03 RID: 47619 RVA: 0x00449FB4 File Offset: 0x004481B4
		public void InvalidateIndex()
		{
			this._stamp++;
			this._byWornKey = null;
		}

		// Token: 0x0600BA04 RID: 47620 RVA: 0x00449FCB File Offset: 0x004481CB
		public GearFitEntry Find(string wornKey)
		{
			if (string.IsNullOrEmpty(wornKey))
			{
				return null;
			}
			this.EnsureIndex();
			return this._byWornKey.GetValueOrDefault(wornKey);
		}

		// Token: 0x0600BA05 RID: 47621 RVA: 0x00449FEC File Offset: 0x004481EC
		public string GetVariantOrEmpty(string wornKey, string bodyKey)
		{
			if (string.IsNullOrEmpty(bodyKey))
			{
				return "";
			}
			GearFitEntry gearFitEntry = this.Find(wornKey);
			if (gearFitEntry == null)
			{
				return "";
			}
			IEnumerable<BodyFit> fits = gearFitEntry.fits;
			Func<BodyFit, bool> <>9__0;
			Func<BodyFit, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (BodyFit fit) => string.Equals(fit.bodyKey, bodyKey, StringComparison.Ordinal));
			}
			using (IEnumerator<BodyFit> enumerator = fits.Where<BodyFit>(func).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current.variant ?? "";
				}
			}
			return "";
		}

		// Token: 0x04008AF4 RID: 35572
		public List<GearFitEntry> entries = new List<GearFitEntry>();

		// Token: 0x04008AF5 RID: 35573
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public Dictionary<string, GearFitEntry> _byWornKey;

		// Token: 0x04008AF6 RID: 35574
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public int _builtStamp = -1;

		// Token: 0x04008AF7 RID: 35575
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public int _stamp;
	}
}
