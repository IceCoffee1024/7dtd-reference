using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GearVariants
{
	// Token: 0x02001749 RID: 5961
	[NullableContext(1)]
	[Nullable(0)]
	public class GearFitMatrixSO : ScriptableObject
	{
		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x0600B9D1 RID: 47569 RVA: 0x00449347 File Offset: 0x00447547
		public static GearFitMatrixSO Instance
		{
			get
			{
				if (GearFitMatrixSO._instance != null)
				{
					return GearFitMatrixSO._instance;
				}
				if (!Application.isPlaying)
				{
					LoadManager.InitSync();
				}
				GearFitMatrixSO._instance = DataLoader.LoadAsset<GearFitMatrixSO>("@:Entities/Player/Common/GearFitMatrix.asset", false);
				return GearFitMatrixSO._instance;
			}
		}

		// Token: 0x0600B9D2 RID: 47570 RVA: 0x0044937D File Offset: 0x0044757D
		[PublicizedFrom(EAccessModifier.Private)]
		public GenderFitTables GetGenderTables(GearFitMatrixSO.Gender gender)
		{
			if (gender != GearFitMatrixSO.Gender.Male)
			{
				return this.female;
			}
			return this.male;
		}

		// Token: 0x0600B9D3 RID: 47571 RVA: 0x00449390 File Offset: 0x00447590
		[PublicizedFrom(EAccessModifier.Private)]
		public static GearFitMatrixSO.Gender? ParseGender(string genderName)
		{
			string text = genderName.Trim().ToLowerInvariant();
			GearFitMatrixSO.Gender? gender;
			if (!(text == "male"))
			{
				if (!(text == "female"))
				{
					gender = null;
				}
				else
				{
					gender = new GearFitMatrixSO.Gender?(GearFitMatrixSO.Gender.Female);
				}
			}
			else
			{
				gender = new GearFitMatrixSO.Gender?(GearFitMatrixSO.Gender.Male);
			}
			return gender;
		}

		// Token: 0x0600B9D4 RID: 47572 RVA: 0x004493E4 File Offset: 0x004475E4
		[PublicizedFrom(EAccessModifier.Private)]
		public static GearFitMatrixSO.GearPart? ParsePart(string partName)
		{
			string text = ((partName != null) ? partName.Trim().ToLowerInvariant() : null);
			GearFitMatrixSO.GearPart? gearPart;
			if (!(text == "head"))
			{
				if (!(text == "hands"))
				{
					if (!(text == "feet"))
					{
						gearPart = null;
					}
					else
					{
						gearPart = new GearFitMatrixSO.GearPart?(GearFitMatrixSO.GearPart.Feet);
					}
				}
				else
				{
					gearPart = new GearFitMatrixSO.GearPart?(GearFitMatrixSO.GearPart.Hands);
				}
			}
			else
			{
				gearPart = new GearFitMatrixSO.GearPart?(GearFitMatrixSO.GearPart.Head);
			}
			return gearPart;
		}

		// Token: 0x0600B9D5 RID: 47573 RVA: 0x00449454 File Offset: 0x00447654
		public string GetVariantOrEmpty(string gender, string part, string sourceGearPath, string targetBodyPath)
		{
			if (string.IsNullOrEmpty(sourceGearPath) || string.IsNullOrEmpty(targetBodyPath))
			{
				return string.Empty;
			}
			GearFitMatrixSO.GearPart? gearPart = GearFitMatrixSO.ParsePart(part);
			if (gearPart != null)
			{
				GearFitMatrixSO.GearPart valueOrDefault = gearPart.GetValueOrDefault();
				GearFitMatrixSO.Gender? gender2 = GearFitMatrixSO.ParseGender(gender);
				if (gender2 != null)
				{
					GearFitMatrixSO.Gender valueOrDefault2 = gender2.GetValueOrDefault();
					GenderFitTables genderTables = this.GetGenderTables(valueOrDefault2);
					if (!genderTables.IsKnownGear(sourceGearPath) || !genderTables.IsKnownGear(targetBodyPath))
					{
						return string.Empty;
					}
					return genderTables.GetTable(valueOrDefault).GetVariantOrEmpty(sourceGearPath, targetBodyPath);
				}
			}
			return string.Empty;
		}

		// Token: 0x0600B9D6 RID: 47574 RVA: 0x004494E4 File Offset: 0x004476E4
		public IReadOnlyList<BodyFit> GetFits(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string wornKey)
		{
			GearFitEntry gearFitEntry = this.GetGenderTables(gender).GetTable(part).Find(wornKey);
			IReadOnlyList<BodyFit> readOnlyList = ((gearFitEntry != null) ? gearFitEntry.fits : null);
			return readOnlyList ?? Array.Empty<BodyFit>();
		}

		// Token: 0x0600B9D7 RID: 47575 RVA: 0x0044951B File Offset: 0x0044771B
		public int FitCount(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string wornKey)
		{
			GearFitEntry gearFitEntry = this.GetGenderTables(gender).GetTable(part).Find(wornKey);
			if (gearFitEntry == null)
			{
				return 0;
			}
			return gearFitEntry.fits.Count;
		}

		// Token: 0x0600B9D8 RID: 47576 RVA: 0x00449540 File Offset: 0x00447740
		public void SetFit(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string wornKey, string wornGuid, string bodyKey, string bodyGuid, string variant)
		{
			if (string.IsNullOrEmpty(wornKey) || string.IsNullOrEmpty(bodyKey))
			{
				return;
			}
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			GearFitEntry gearFitEntry = table.Find(wornKey);
			if (gearFitEntry == null)
			{
				if (string.IsNullOrEmpty(variant))
				{
					return;
				}
				gearFitEntry = GearFitMatrixSO.AddEntry(table, wornKey, wornGuid);
			}
			GearFitMatrixSO.SetFitInline(gearFitEntry, bodyKey, bodyGuid, variant);
			GearFitMatrixSO.PruneIfEmpty(table, gearFitEntry);
			table.InvalidateIndex();
		}

		// Token: 0x0600B9D9 RID: 47577 RVA: 0x004495A8 File Offset: 0x004477A8
		public int SetFitMany(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string wornKey, string wornGuid, [TupleElementNames(new string[] { "bodyKey", "bodyGuid" })] [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<ValueTuple<string, string>> bodies, string variant)
		{
			if (string.IsNullOrEmpty(wornKey) || bodies == null)
			{
				return 0;
			}
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			GearFitEntry gearFitEntry = table.Find(wornKey);
			int num = 0;
			foreach (ValueTuple<string, string> valueTuple in bodies)
			{
				if (!string.IsNullOrEmpty(valueTuple.Item1) && !string.Equals((gearFitEntry == null) ? "" : GearFitMatrixSO.VariantIn(gearFitEntry, valueTuple.Item1), variant, StringComparison.Ordinal))
				{
					if (gearFitEntry == null)
					{
						gearFitEntry = GearFitMatrixSO.AddEntry(table, wornKey, wornGuid);
					}
					GearFitMatrixSO.SetFitInline(gearFitEntry, valueTuple.Item1, valueTuple.Item2, variant);
					num++;
				}
			}
			if (gearFitEntry != null)
			{
				GearFitMatrixSO.PruneIfEmpty(table, gearFitEntry);
			}
			table.InvalidateIndex();
			return num;
		}

		// Token: 0x0600B9DA RID: 47578 RVA: 0x00449678 File Offset: 0x00447878
		public GearFitMatrixSO.CopyResult CopyFits(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string targetKey, string targetGuid, string sourceKey, GearFitMatrixSO.CopyMode mode, ISet<string> targetValidVariants)
		{
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			GearFitEntry gearFitEntry = table.Find(sourceKey);
			if (gearFitEntry == null || string.Equals(sourceKey, targetKey, StringComparison.Ordinal))
			{
				return GearFitMatrixSO.CopyResult.Nothing;
			}
			GearFitEntry gearFitEntry2 = table.Find(targetKey) ?? GearFitMatrixSO.AddEntry(table, targetKey, targetGuid);
			if (mode == GearFitMatrixSO.CopyMode.Replace)
			{
				gearFitEntry2.fits.Clear();
			}
			int num = 0;
			int num2 = 0;
			foreach (BodyFit bodyFit in gearFitEntry.fits)
			{
				if (targetValidVariants != null && targetValidVariants.Contains(bodyFit.variant))
				{
					GearFitMatrixSO.SetFitInline(gearFitEntry2, bodyFit.bodyKey, bodyFit.bodyGuid, bodyFit.variant);
					num++;
				}
				else
				{
					num2++;
				}
			}
			GearFitMatrixSO.PruneIfEmpty(table, gearFitEntry2);
			table.InvalidateIndex();
			return new GearFitMatrixSO.CopyResult(num, num2, !GearFitMatrixSO.HasNonBaseVariant(targetValidVariants));
		}

		// Token: 0x0600B9DB RID: 47579 RVA: 0x00449774 File Offset: 0x00447974
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool HasNonBaseVariant([Nullable(new byte[] { 2, 1 })] ISet<string> variants)
		{
			if (variants != null)
			{
				return variants.Any<string>((string v) => !string.IsNullOrEmpty(v));
			}
			return false;
		}

		// Token: 0x0600B9DC RID: 47580 RVA: 0x004497A0 File Offset: 0x004479A0
		public int ClampToValidOptions(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, Func<string, HashSet<string>> validForWornKey)
		{
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			int num = 0;
			foreach (GearFitEntry gearFitEntry in table.entries)
			{
				HashSet<string> ok = ((validForWornKey != null) ? validForWornKey(gearFitEntry.wornKey) : null);
				if (ok != null)
				{
					num += gearFitEntry.fits.RemoveAll((BodyFit bodyFit) => !ok.Contains(bodyFit.variant));
				}
			}
			table.entries.RemoveAll(new Predicate<GearFitEntry>(GearFitMatrixSO.IsEmpty));
			table.InvalidateIndex();
			return num;
		}

		// Token: 0x0600B9DD RID: 47581 RVA: 0x00449860 File Offset: 0x00447A60
		public int PruneOrphans(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, HashSet<string> validKeys)
		{
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			int num = 0;
			Predicate<BodyFit> <>9__1;
			foreach (GearFitEntry gearFitEntry3 in table.entries)
			{
				int num2 = num;
				List<BodyFit> fits = gearFitEntry3.fits;
				Predicate<BodyFit> predicate;
				if ((predicate = <>9__1) == null)
				{
					predicate = (<>9__1 = (BodyFit f) => !validKeys.Contains(f.bodyKey));
				}
				num = num2 + fits.RemoveAll(predicate);
			}
			foreach (GearFitEntry gearFitEntry2 in table.entries)
			{
				if (!validKeys.Contains(gearFitEntry2.wornKey))
				{
					num += gearFitEntry2.fits.Count;
				}
			}
			table.entries.RemoveAll((GearFitEntry gearFitEntry) => !validKeys.Contains(gearFitEntry.wornKey) || GearFitMatrixSO.IsEmpty(gearFitEntry));
			table.InvalidateIndex();
			return num;
		}

		// Token: 0x0600B9DE RID: 47582 RVA: 0x00449978 File Offset: 0x00447B78
		public int PruneKey(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return 0;
			}
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			int num = 0;
			Predicate<BodyFit> <>9__0;
			foreach (GearFitEntry gearFitEntry in table.entries)
			{
				if (string.Equals(gearFitEntry.wornKey, key, StringComparison.Ordinal))
				{
					num += gearFitEntry.fits.Count;
					gearFitEntry.fits.Clear();
				}
				else
				{
					int num2 = num;
					List<BodyFit> fits = gearFitEntry.fits;
					Predicate<BodyFit> predicate;
					if ((predicate = <>9__0) == null)
					{
						predicate = (<>9__0 = (BodyFit f) => string.Equals(f.bodyKey, key, StringComparison.Ordinal));
					}
					num = num2 + fits.RemoveAll(predicate);
				}
			}
			table.entries.RemoveAll(new Predicate<GearFitEntry>(GearFitMatrixSO.IsEmpty));
			table.InvalidateIndex();
			return num;
		}

		// Token: 0x0600B9DF RID: 47583 RVA: 0x00449A74 File Offset: 0x00447C74
		public int ClearFits(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string wornKey)
		{
			if (string.IsNullOrEmpty(wornKey))
			{
				return 0;
			}
			PartFitTable table = this.GetGenderTables(gender).GetTable(part);
			GearFitEntry gearFitEntry = table.Find(wornKey);
			if (gearFitEntry == null)
			{
				return 0;
			}
			int count = gearFitEntry.fits.Count;
			gearFitEntry.fits.Clear();
			table.entries.Remove(gearFitEntry);
			table.InvalidateIndex();
			return count;
		}

		// Token: 0x0600B9E0 RID: 47584 RVA: 0x00449ACF File Offset: 0x00447CCF
		public void EnsureRegistry()
		{
			GenderFitTables genderFitTables = this.male;
			if (genderFitTables != null)
			{
				genderFitTables.EnsureRegistry();
			}
			GenderFitTables genderFitTables2 = this.female;
			if (genderFitTables2 == null)
			{
				return;
			}
			genderFitTables2.EnsureRegistry();
		}

		// Token: 0x0600B9E1 RID: 47585 RVA: 0x00449AF2 File Offset: 0x00447CF2
		public void InvalidateIndexes()
		{
			GenderFitTables genderFitTables = this.male;
			if (genderFitTables != null)
			{
				genderFitTables.InvalidateIndexes();
			}
			GenderFitTables genderFitTables2 = this.female;
			if (genderFitTables2 == null)
			{
				return;
			}
			genderFitTables2.InvalidateIndexes();
		}

		// Token: 0x0600B9E2 RID: 47586 RVA: 0x00449B18 File Offset: 0x00447D18
		[PublicizedFrom(EAccessModifier.Private)]
		public static GearFitEntry AddEntry(PartFitTable partFitTable, string key, string guid)
		{
			GearFitEntry gearFitEntry = new GearFitEntry
			{
				wornKey = key,
				wornGuid = (guid ?? "")
			};
			partFitTable.entries.Add(gearFitEntry);
			partFitTable.InvalidateIndex();
			return gearFitEntry;
		}

		// Token: 0x0600B9E3 RID: 47587 RVA: 0x00449B58 File Offset: 0x00447D58
		[PublicizedFrom(EAccessModifier.Private)]
		public static void SetFitInline(GearFitEntry gearFitEntry, string bodyKey, string bodyGuid, string variant)
		{
			BodyFit bodyFit = gearFitEntry.fits.Find((BodyFit x) => string.Equals(x.bodyKey, bodyKey, StringComparison.Ordinal));
			if (string.IsNullOrEmpty(variant))
			{
				if (bodyFit != null)
				{
					gearFitEntry.fits.Remove(bodyFit);
					return;
				}
			}
			else
			{
				if (bodyFit == null)
				{
					gearFitEntry.fits.Add(new BodyFit
					{
						bodyKey = bodyKey,
						bodyGuid = (bodyGuid ?? ""),
						variant = variant
					});
					return;
				}
				bodyFit.variant = variant;
				if (string.IsNullOrEmpty(bodyFit.bodyGuid) && !string.IsNullOrEmpty(bodyGuid))
				{
					bodyFit.bodyGuid = bodyGuid;
				}
			}
		}

		// Token: 0x0600B9E4 RID: 47588 RVA: 0x00449BFD File Offset: 0x00447DFD
		public string GetVariant(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part, string wornKey, string bodyKey)
		{
			return this.GetGenderTables(gender).GetTable(part).GetVariantOrEmpty(wornKey, bodyKey);
		}

		// Token: 0x0600B9E5 RID: 47589 RVA: 0x00449C14 File Offset: 0x00447E14
		[return: TupleElementNames(new string[] { "wornKey", "bodyKey", "variant" })]
		[return: Nullable(new byte[] { 1, 0, 1, 1, 1 })]
		public IEnumerable<ValueTuple<string, string, string>> EnumerateFits(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part)
		{
			return from gearFitEntry in this.GetGenderTables(gender).GetTable(part).entries
				from f in gearFitEntry.fits
				select new ValueTuple<string, string, string>(gearFitEntry.wornKey, f.bodyKey, f.variant);
		}

		// Token: 0x0600B9E6 RID: 47590 RVA: 0x00449C76 File Offset: 0x00447E76
		public int TotalFitCount(GearFitMatrixSO.Gender gender, GearFitMatrixSO.GearPart part)
		{
			return this.GetGenderTables(gender).GetTable(part).entries.Sum<GearFitEntry>((GearFitEntry e) => e.fits.Count);
		}

		// Token: 0x0600B9E7 RID: 47591 RVA: 0x00449CAE File Offset: 0x00447EAE
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool IsEmpty(GearFitEntry gearFitEntry)
		{
			return gearFitEntry.fits.Count == 0;
		}

		// Token: 0x0600B9E8 RID: 47592 RVA: 0x00449CBE File Offset: 0x00447EBE
		[PublicizedFrom(EAccessModifier.Private)]
		public static void PruneIfEmpty(PartFitTable partFitTable, GearFitEntry gearFitEntry)
		{
			if (GearFitMatrixSO.IsEmpty(gearFitEntry))
			{
				partFitTable.entries.Remove(gearFitEntry);
			}
		}

		// Token: 0x0600B9E9 RID: 47593 RVA: 0x00449CD8 File Offset: 0x00447ED8
		[PublicizedFrom(EAccessModifier.Private)]
		public static string VariantIn(GearFitEntry gearFitEntry, string bodyKey)
		{
			BodyFit bodyFit = gearFitEntry.fits.Find((BodyFit x) => string.Equals(x.bodyKey, bodyKey, StringComparison.Ordinal));
			return ((bodyFit != null) ? bodyFit.variant : null) ?? "";
		}

		// Token: 0x04008ACC RID: 35532
		[Header("Gender: Male")]
		public GenderFitTables male = new GenderFitTables();

		// Token: 0x04008ACD RID: 35533
		[Header("Gender: Female")]
		public GenderFitTables female = new GenderFitTables();

		// Token: 0x04008ACE RID: 35534
		public const string AssetAddress = "@:Entities/Player/Common/GearFitMatrix.asset";

		// Token: 0x04008ACF RID: 35535
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public static GearFitMatrixSO _instance;

		// Token: 0x0200174A RID: 5962
		[NullableContext(0)]
		public enum GearPart
		{
			// Token: 0x04008AD1 RID: 35537
			Head,
			// Token: 0x04008AD2 RID: 35538
			Hands,
			// Token: 0x04008AD3 RID: 35539
			Feet
		}

		// Token: 0x0200174B RID: 5963
		[NullableContext(0)]
		public enum Gender
		{
			// Token: 0x04008AD5 RID: 35541
			Male,
			// Token: 0x04008AD6 RID: 35542
			Female
		}

		// Token: 0x0200174C RID: 5964
		[NullableContext(0)]
		public enum CopyMode
		{
			// Token: 0x04008AD8 RID: 35544
			Replace,
			// Token: 0x04008AD9 RID: 35545
			Merge
		}

		// Token: 0x0200174D RID: 5965
		[NullableContext(0)]
		public readonly struct CopyResult
		{
			// Token: 0x0600B9EB RID: 47595 RVA: 0x00449D3C File Offset: 0x00447F3C
			public CopyResult(int copied, int skipped, bool baseMeshOnly)
			{
				this.Copied = copied;
				this.Skipped = skipped;
				this.BaseMeshOnly = baseMeshOnly;
			}

			// Token: 0x04008ADA RID: 35546
			public readonly int Copied;

			// Token: 0x04008ADB RID: 35547
			public readonly int Skipped;

			// Token: 0x04008ADC RID: 35548
			public readonly bool BaseMeshOnly;

			// Token: 0x04008ADD RID: 35549
			public static readonly GearFitMatrixSO.CopyResult Nothing = new GearFitMatrixSO.CopyResult(0, 0, false);
		}
	}
}
