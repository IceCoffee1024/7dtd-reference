using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCS
{
	// Token: 0x020018FE RID: 6398
	[CreateAssetMenu(fileName = "SkinToneTable", menuName = "SDCS/Skin Tone Table")]
	public sealed class SkinToneTable : ScriptableObject
	{
		// Token: 0x0600C4BB RID: 50363 RVA: 0x004855CF File Offset: 0x004837CF
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnEnable()
		{
			this.tonesByVariant = null;
		}

		// Token: 0x0600C4BC RID: 50364 RVA: 0x004855CF File Offset: 0x004837CF
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnValidate()
		{
			this.tonesByVariant = null;
		}

		// Token: 0x0600C4BD RID: 50365 RVA: 0x004855D8 File Offset: 0x004837D8
		public bool TryGetTone(Archetype archetype, out Color tone)
		{
			if (this.tonesByVariant == null)
			{
				this.BuildLookup();
			}
			return this.tonesByVariant.TryGetValue(SkinToneTable.GetKey(archetype.IsMale, archetype.Race, archetype.Variant), out tone);
		}

		// Token: 0x0600C4BE RID: 50366 RVA: 0x0048560C File Offset: 0x0048380C
		public bool IsTintable(Material material)
		{
			string name = material.shader.name;
			foreach (Shader shader in this.tintableShaders)
			{
				if (shader != null && string.Equals(shader.name, name, StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C4BF RID: 50367 RVA: 0x00485684 File Offset: 0x00483884
		[PublicizedFrom(EAccessModifier.Private)]
		public void BuildLookup()
		{
			this.tonesByVariant = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
			this.AddToLookup(this.male, true);
			this.AddToLookup(this.female, false);
		}

		// Token: 0x0600C4C0 RID: 50368 RVA: 0x004856B0 File Offset: 0x004838B0
		[PublicizedFrom(EAccessModifier.Private)]
		public void AddToLookup(List<SkinToneTable.RaceSkinTones> races, bool isMale)
		{
			foreach (SkinToneTable.RaceSkinTones raceSkinTones in races)
			{
				for (int i = 0; i < raceSkinTones.Variants.Count; i++)
				{
					this.tonesByVariant[SkinToneTable.GetKey(isMale, raceSkinTones.Race, i + 1)] = raceSkinTones.Variants[i];
				}
			}
		}

		// Token: 0x0600C4C1 RID: 50369 RVA: 0x00485734 File Offset: 0x00483934
		[PublicizedFrom(EAccessModifier.Private)]
		public static string GetKey(bool isMale, string race, int variant)
		{
			return string.Format("{0}/{1}/{2}", isMale ? "Male" : "Female", race, variant);
		}

		// Token: 0x040094C9 RID: 38089
		public static readonly int TintPropertyId = Shader.PropertyToID("_Tint");

		// Token: 0x040094CA RID: 38090
		[SerializeField]
		[PublicizedFrom(EAccessModifier.Private)]
		public List<Shader> tintableShaders = new List<Shader>();

		// Token: 0x040094CB RID: 38091
		[SerializeField]
		[PublicizedFrom(EAccessModifier.Private)]
		public List<SkinToneTable.RaceSkinTones> male = new List<SkinToneTable.RaceSkinTones>();

		// Token: 0x040094CC RID: 38092
		[SerializeField]
		[PublicizedFrom(EAccessModifier.Private)]
		public List<SkinToneTable.RaceSkinTones> female = new List<SkinToneTable.RaceSkinTones>();

		// Token: 0x040094CD RID: 38093
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public Dictionary<string, Color> tonesByVariant;

		// Token: 0x020018FF RID: 6399
		[Serializable]
		public sealed class RaceSkinTones
		{
			// Token: 0x040094CE RID: 38094
			public string Race;

			// Token: 0x040094CF RID: 38095
			[Tooltip("Element 0 is variant 01, element 1 is variant 02, ...")]
			[ColorUsage(false, false)]
			public List<Color> Variants = new List<Color>();
		}
	}
}
