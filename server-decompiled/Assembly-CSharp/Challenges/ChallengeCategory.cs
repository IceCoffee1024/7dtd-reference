using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Challenges
{
	// Token: 0x0200195C RID: 6492
	public class ChallengeCategory
	{
		// Token: 0x0600C7A7 RID: 51111 RVA: 0x00493A6F File Offset: 0x00491C6F
		public ChallengeCategory(string name)
		{
			this.Name = name;
		}

		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x0600C7A8 RID: 51112 RVA: 0x00493A94 File Offset: 0x00491C94
		public bool IsActive
		{
			get
			{
				if (this.showType == ChallengeCategory.ShowTypes.BiomeProgression)
				{
					return World.BiomeProgressionEnabled;
				}
				return ChallengeJournal.AllowChallenges;
			}
		}

		// Token: 0x0600C7A9 RID: 51113 RVA: 0x00493AAC File Offset: 0x00491CAC
		public bool CanShow(EntityPlayer player)
		{
			if (this.showType == ChallengeCategory.ShowTypes.Twitch)
			{
				return player.TwitchEnabled;
			}
			if (this.showType == ChallengeCategory.ShowTypes.CVar)
			{
				return player.Buffs.GetCustomVar(this.showValue) > 0f;
			}
			if (this.showType == ChallengeCategory.ShowTypes.BiomeProgression)
			{
				return World.BiomeProgressionEnabled;
			}
			return ChallengeJournal.AllowChallenges;
		}

		// Token: 0x0600C7AA RID: 51114 RVA: 0x00493B00 File Offset: 0x00491D00
		public void ParseElement(XElement e)
		{
			if (e.HasAttribute("title_key"))
			{
				this.Title = Localization.Get(e.GetAttribute("title_key"), false, null);
			}
			else if (e.HasAttribute("title"))
			{
				this.Title = e.GetAttribute("title");
			}
			else
			{
				this.Title = this.Name;
			}
			if (e.HasAttribute("icon"))
			{
				this.Icon = e.GetAttribute("icon");
			}
			if (e.HasAttribute("show_type"))
			{
				this.showType = (ChallengeCategory.ShowTypes)Enum.Parse(typeof(ChallengeCategory.ShowTypes), e.GetAttribute("show_type"), true);
			}
			if (e.HasAttribute("show_value"))
			{
				this.showValue = e.GetAttribute("show_value");
			}
			if (e.HasAttribute("display_key"))
			{
				this.DisplayKey = e.GetAttribute("display_key");
			}
		}

		// Token: 0x040096CC RID: 38604
		public static Dictionary<string, ChallengeCategory> s_ChallengeCategories = new CaseInsensitiveStringDictionary<ChallengeCategory>();

		// Token: 0x040096CD RID: 38605
		public string Name;

		// Token: 0x040096CE RID: 38606
		public string Icon;

		// Token: 0x040096CF RID: 38607
		public string Title;

		// Token: 0x040096D0 RID: 38608
		public string DisplayKey = "";

		// Token: 0x040096D1 RID: 38609
		[PublicizedFrom(EAccessModifier.Private)]
		public ChallengeCategory.ShowTypes showType;

		// Token: 0x040096D2 RID: 38610
		[PublicizedFrom(EAccessModifier.Private)]
		public string showValue = "";

		// Token: 0x0200195D RID: 6493
		public enum ShowTypes
		{
			// Token: 0x040096D4 RID: 38612
			Normal,
			// Token: 0x040096D5 RID: 38613
			CVar,
			// Token: 0x040096D6 RID: 38614
			Twitch,
			// Token: 0x040096D7 RID: 38615
			BiomeProgression
		}
	}
}
