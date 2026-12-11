using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using UniLinq;

namespace Challenges
{
	// Token: 0x02001961 RID: 6497
	public class ChallengeGroup
	{
		// Token: 0x0600C7C2 RID: 51138 RVA: 0x0049452F File Offset: 0x0049272F
		public ChallengeGroup(string name)
		{
			this.Name = name;
		}

		// Token: 0x0600C7C3 RID: 51139 RVA: 0x00494564 File Offset: 0x00492764
		public static ChallengeGroup NewClass(string id)
		{
			if (ChallengeGroup.s_ChallengeGroups.ContainsKey(id))
			{
				return null;
			}
			ChallengeGroup challengeGroup = new ChallengeGroup(id.ToLower());
			ChallengeGroup.s_ChallengeGroups[id] = challengeGroup;
			return challengeGroup;
		}

		// Token: 0x0600C7C4 RID: 51140 RVA: 0x00494599 File Offset: 0x00492799
		public static ChallengeGroup GetGroup(string id)
		{
			if (!ChallengeGroup.s_ChallengeGroups.ContainsKey(id))
			{
				return null;
			}
			return ChallengeGroup.s_ChallengeGroups[id];
		}

		// Token: 0x0600C7C5 RID: 51141 RVA: 0x004945B5 File Offset: 0x004927B5
		public void AddChallengeCount(string tag, int count)
		{
			if (this.ChallengeCounts == null)
			{
				this.ChallengeCounts = new List<ChallengeGroup.ChallengeCount>();
			}
			this.ChallengeCounts.Add(new ChallengeGroup.ChallengeCount
			{
				Tags = FastTags<TagGroup.Global>.Parse(tag),
				Count = count
			});
		}

		// Token: 0x0600C7C6 RID: 51142 RVA: 0x004945ED File Offset: 0x004927ED
		public void AddChallenge(ChallengeClass challenge)
		{
			this.ChallengeClasses.Add(challenge);
		}

		// Token: 0x0600C7C7 RID: 51143 RVA: 0x004945FC File Offset: 0x004927FC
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
			if (e.HasAttribute("category"))
			{
				this.Category = e.GetAttribute("category");
			}
			if (e.HasAttribute("reward_event"))
			{
				this.RewardEvent = e.GetAttribute("reward_event");
			}
			if (e.HasAttribute("reward_text_key"))
			{
				this.RewardText = Localization.Get(e.GetAttribute("reward_text_key"), false, null);
			}
			else if (e.HasAttribute("reward_text"))
			{
				this.RewardText = e.GetAttribute("reward_text");
			}
			if (e.HasAttribute("objective_text_key"))
			{
				this.ObjectiveText = Localization.Get(e.GetAttribute("objective_text_key"), false, null);
			}
			else if (e.HasAttribute("objective_text"))
			{
				this.ObjectiveText = e.GetAttribute("objective_text");
			}
			if (e.HasAttribute("active_challenge_count"))
			{
				this.ActiveChallengeCount = StringParsers.ParseSInt32(e.GetAttribute("active_challenge_count"), 0, -1, NumberStyles.Integer);
			}
			if (e.HasAttribute("day_reset"))
			{
				this.DayReset = StringParsers.ParseSInt32(e.GetAttribute("day_reset"), 0, -1, NumberStyles.Integer);
			}
			if (e.HasAttribute("is_random"))
			{
				this.IsRandom = StringParsers.ParseBool(e.GetAttribute("is_random"), 0, -1, true);
			}
			if (e.HasAttribute("link_challenges"))
			{
				this.LinkChallenges = StringParsers.ParseBool(e.GetAttribute("link_challenges"), 0, -1, true);
			}
			if (e.HasAttribute("hidden_by"))
			{
				this.HiddenBy = e.GetAttribute("hidden_by");
			}
			if (e.HasAttribute("is_intro"))
			{
				this.IsIntro = StringParsers.ParseBool(e.GetAttribute("is_intro"), 0, -1, true);
			}
		}

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x0600C7C8 RID: 51144 RVA: 0x0049488A File Offset: 0x00492A8A
		public bool IsActive
		{
			get
			{
				return (!this.IsIntro || ChallengeJournal.IntroChallengesEnabled) && ChallengeCategory.s_ChallengeCategories[this.Category].IsActive;
			}
		}

		// Token: 0x0600C7C9 RID: 51145 RVA: 0x004948B4 File Offset: 0x00492AB4
		public bool IsVisible(EntityPlayer player)
		{
			if (!ChallengeJournal.IntroChallengesEnabled && this.IsIntro)
			{
				return false;
			}
			if (this.HiddenBy == "")
			{
				return true;
			}
			if (!ChallengeCategory.s_ChallengeCategories[this.Category].CanShow(player))
			{
				return false;
			}
			if (ChallengeGroup.s_ChallengeGroups.ContainsKey(this.HiddenBy))
			{
				ChallengeGroup challengeGroup = ChallengeGroup.s_ChallengeGroups[this.HiddenBy];
				if (challengeGroup.IsActive)
				{
					return challengeGroup.IsComplete;
				}
			}
			return true;
		}

		// Token: 0x0600C7CA RID: 51146 RVA: 0x00494933 File Offset: 0x00492B33
		public bool HasEventsOrPassives()
		{
			return this.Effects != null;
		}

		// Token: 0x0600C7CB RID: 51147 RVA: 0x0049493E File Offset: 0x00492B3E
		public void ModifyValue(EntityAlive _ea, PassiveEffects _effect, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags = default(FastTags<TagGroup.Global>))
		{
			if (this.Effects == null || !this.IsComplete)
			{
				return;
			}
			this.Effects.ModifyValue(_ea, _effect, ref _base_value, ref _perc_value, 0f, _tags, 1);
		}

		// Token: 0x0600C7CC RID: 51148 RVA: 0x0049496C File Offset: 0x00492B6C
		public List<ChallengeClass> GetChallengeClassesForCreate()
		{
			List<ChallengeClass> list = new List<ChallengeClass>();
			for (int i = 0; i < this.ChallengeClasses.Count; i++)
			{
				list.Add(this.ChallengeClasses[i]);
			}
			GameRandom gameRandom = GameManager.Instance.World.GetGameRandom();
			for (int j = 0; j < list.Count * 2; j++)
			{
				int num = gameRandom.RandomRange(list.Count);
				int num2 = gameRandom.RandomRange(list.Count);
				ChallengeClass challengeClass = list[num];
				list[num] = list[num2];
				list[num2] = challengeClass;
			}
			if (this.ChallengeCounts != null)
			{
				for (int k = 0; k < this.ChallengeCounts.Count; k++)
				{
					ChallengeGroup.ChallengeCount challengeCount = this.ChallengeCounts[k];
					int num3 = challengeCount.Count;
					for (int l = list.Count - 1; l >= 0; l--)
					{
						if (list[l].Tags.Test_AnySet(challengeCount.Tags))
						{
							if (num3 == 0)
							{
								list.RemoveAt(l);
							}
							else
							{
								num3--;
							}
						}
					}
				}
				list = list.OrderBy<ChallengeClass, string>((ChallengeClass c) => c.TagName).ToList<ChallengeClass>();
			}
			return list;
		}

		// Token: 0x040096F6 RID: 38646
		public static Dictionary<string, ChallengeGroup> s_ChallengeGroups = new CaseInsensitiveStringDictionary<ChallengeGroup>();

		// Token: 0x040096F7 RID: 38647
		public string Name;

		// Token: 0x040096F8 RID: 38648
		public string Title;

		// Token: 0x040096F9 RID: 38649
		public bool IsComplete;

		// Token: 0x040096FA RID: 38650
		public string RewardEvent;

		// Token: 0x040096FB RID: 38651
		public string RewardText;

		// Token: 0x040096FC RID: 38652
		public string ObjectiveText;

		// Token: 0x040096FD RID: 38653
		public bool IsRandom;

		// Token: 0x040096FE RID: 38654
		public bool IsIntro;

		// Token: 0x040096FF RID: 38655
		public int ActiveChallengeCount = 10;

		// Token: 0x04009700 RID: 38656
		public int DayReset = -1;

		// Token: 0x04009701 RID: 38657
		public bool LinkChallenges;

		// Token: 0x04009702 RID: 38658
		public string Category;

		// Token: 0x04009703 RID: 38659
		public string HiddenBy = "";

		// Token: 0x04009704 RID: 38660
		public bool UIDirty;

		// Token: 0x04009705 RID: 38661
		public List<ChallengeGroup.ChallengeCount> ChallengeCounts;

		// Token: 0x04009706 RID: 38662
		public List<ChallengeClass> ChallengeClasses = new List<ChallengeClass>();

		// Token: 0x04009707 RID: 38663
		public MinEffectController Effects;

		// Token: 0x02001962 RID: 6498
		public class ChallengeCount
		{
			// Token: 0x04009708 RID: 38664
			public FastTags<TagGroup.Global> Tags;

			// Token: 0x04009709 RID: 38665
			public int Count;
		}
	}
}
