using System;
using System.Collections.Generic;
using System.Text;

namespace SandboxOptions
{
	// Token: 0x0200190B RID: 6411
	public class SandboxOptionPreset
	{
		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x0600C55B RID: 50523 RVA: 0x0048B291 File Offset: 0x00489491
		public string DisplayName
		{
			get
			{
				if (string.IsNullOrEmpty(this.LocalizedName))
				{
					return this.Name;
				}
				return Localization.Get(this.LocalizedName, false, null);
			}
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x0600C55C RID: 50524 RVA: 0x0048B2B4 File Offset: 0x004894B4
		public string DisplayDescription
		{
			get
			{
				if (string.IsNullOrEmpty(this.DescriptionKey))
				{
					return this.Description;
				}
				return Localization.Get(this.DescriptionKey, false, null);
			}
		}

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x0600C55D RID: 50525 RVA: 0x0048B2D7 File Offset: 0x004894D7
		public string SandboxCode
		{
			get
			{
				return this.saveOptionsToCode();
			}
		}

		// Token: 0x0600C55E RID: 50526 RVA: 0x0048B2DF File Offset: 0x004894DF
		public bool ForceShowOption(SandboxOptions option)
		{
			return this.AlwaysShow != null && this.AlwaysShow.Contains(option);
		}

		// Token: 0x0600C55F RID: 50527 RVA: 0x0048B2F8 File Offset: 0x004894F8
		[PublicizedFrom(EAccessModifier.Private)]
		public string saveOptionsToCode()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SandboxOptionManager.currentVersion);
			foreach (SandboxOptions sandboxOptions in this.PresetValues.Keys)
			{
				stringBuilder.Append(string.Format("{0}{1}", SandboxOptionManager.IndexToAlpha2((int)sandboxOptions), SandboxOptionManager.IndexToAlpha(this.PresetValues[sandboxOptions])));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040095B6 RID: 38326
		public string Name;

		// Token: 0x040095B7 RID: 38327
		public string LocalizedName;

		// Token: 0x040095B8 RID: 38328
		public string Description = "";

		// Token: 0x040095B9 RID: 38329
		public string DescriptionKey = "";

		// Token: 0x040095BA RID: 38330
		public string Icon = "";

		// Token: 0x040095BB RID: 38331
		public string Group = "";

		// Token: 0x040095BC RID: 38332
		public List<SandboxOptions> AlwaysShow;

		// Token: 0x040095BD RID: 38333
		public bool IsDefault;

		// Token: 0x040095BE RID: 38334
		public bool IsUserPreset;

		// Token: 0x040095BF RID: 38335
		public bool IsModded;

		// Token: 0x040095C0 RID: 38336
		public bool IsCustomPreset;

		// Token: 0x040095C1 RID: 38337
		public short DifficultyRating;

		// Token: 0x040095C2 RID: 38338
		public readonly Dictionary<SandboxOptions, int> PresetValues = new Dictionary<SandboxOptions, int>();
	}
}
