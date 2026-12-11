using System;
using System.Collections.Generic;
using UnityEngine;

namespace Twitch
{
	// Token: 0x020018D1 RID: 6353
	public class TwitchVote
	{
		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x0600C3BA RID: 50106 RVA: 0x0048176C File Offset: 0x0047F96C
		public string VoteDescription
		{
			get
			{
				switch (this.DisplayType)
				{
				case TwitchVote.VoteDisplayTypes.Single:
				case TwitchVote.VoteDisplayTypes.Special:
					return this.Title;
				case TwitchVote.VoteDisplayTypes.GoodBad:
					return this.Title + " / " + this.VoteLine1;
				case TwitchVote.VoteDisplayTypes.HordeBuffed:
					return this.Title + " (" + this.VoteLine1 + ")";
				default:
					return "";
				}
			}
		}

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x0600C3BB RID: 50107 RVA: 0x004817D8 File Offset: 0x0047F9D8
		public string VoteHeight
		{
			get
			{
				TwitchVote.VoteDisplayTypes displayType = this.DisplayType;
				if (displayType == TwitchVote.VoteDisplayTypes.Single || displayType == TwitchVote.VoteDisplayTypes.Special)
				{
					return "-50";
				}
				return "-90";
			}
		}

		// Token: 0x0600C3BC RID: 50108 RVA: 0x004817FE File Offset: 0x0047F9FE
		public bool IsInPreset(TwitchVotePreset preset)
		{
			return (this.PresetNames == null && !preset.IsEmpty) || (this.PresetNames != null && this.PresetNames.Contains(preset.Name));
		}

		// Token: 0x0600C3BD RID: 50109 RVA: 0x00481830 File Offset: 0x0047FA30
		public bool CanUse(int hour, int gamestage, EntityPlayer player)
		{
			if ((this.StartGameStage != -1 && this.StartGameStage > gamestage) || (this.EndGameStage != -1 && this.EndGameStage < gamestage) || hour < this.AllowedStartHour || hour > this.AllowedEndHour || (this.MaxTimesPerDay != -1 && this.MaxTimesPerDay <= this.CurrentDayCount))
			{
				return false;
			}
			if (this.tempCooldown > 0f && TwitchManager.Current.CurrentUnityTime - this.tempCooldownSet < this.tempCooldown)
			{
				return false;
			}
			this.tempCooldown = 0f;
			this.tempCooldownSet = 0f;
			if (this.TwitchRequirements == null)
			{
				return true;
			}
			for (int i = 0; i < this.TwitchRequirements.Count; i++)
			{
				if (!this.TwitchRequirements[i].CanPerform(player))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600C3BE RID: 50110 RVA: 0x00481910 File Offset: 0x0047FB10
		public virtual void ParseProperties(DynamicProperties properties)
		{
			this.Properties = properties;
			string text = "";
			string text2 = "";
			properties.ParseLocalizedString(TwitchVote.PropTitleVarKey, ref text);
			properties.ParseLocalizedString(TwitchVote.PropDisplayVarKey, ref text2);
			if (text == "" && text2 != "")
			{
				text = text2;
			}
			else if (text != "" && text2 == "")
			{
				text2 = text;
			}
			properties.ParseLocalizedString(TwitchVote.PropTitleKey, ref this.Title);
			if (this.Title == "")
			{
				properties.ParseString(TwitchVote.PropTitle, ref this.Title);
			}
			string text3 = "";
			properties.ParseLocalizedString(TwitchVote.PropTitleFormatKey, ref text3);
			if (text3 != "")
			{
				this.Title = string.Format(text3, text);
			}
			properties.ParseLocalizedString(TwitchVote.PropDescriptionKey, ref this.Description);
			if (this.Description == "")
			{
				properties.ParseString(TwitchVote.PropDescription, ref this.Description);
			}
			text3 = "";
			properties.ParseLocalizedString(TwitchVote.PropDescriptionFormatKey, ref text3);
			if (text3 != "")
			{
				this.Description = string.Format(text3, text);
			}
			if (properties.Values.ContainsKey(TwitchVote.PropDisplayKey))
			{
				this.Display = Localization.Get(properties.Values[TwitchVote.PropDisplayKey], false, null);
			}
			else
			{
				properties.ParseString(TwitchVote.PropDisplay, ref this.Display);
			}
			text3 = "";
			properties.ParseLocalizedString(TwitchVote.PropDisplayFormatKey, ref text3);
			if (text3 != "")
			{
				this.Display = string.Format(text3, text2);
			}
			properties.ParseString(TwitchVote.PropEventName, ref this.GameEvent);
			properties.ParseString(TwitchVote.PropGroup, ref this.Group);
			properties.ParseInt(TwitchVote.PropStartGameStage, ref this.StartGameStage);
			properties.ParseInt(TwitchVote.PropEndGameStage, ref this.EndGameStage);
			properties.ParseInt(TwitchVote.PropAllowedStartHour, ref this.AllowedStartHour);
			properties.ParseInt(TwitchVote.PropAllowedEndHour, ref this.AllowedEndHour);
			properties.ParseString(TwitchVote.PropVoteLine1, ref this.VoteLine1);
			properties.ParseString(TwitchVote.PropVoteLine2, ref this.VoteLine2);
			properties.ParseEnum<TwitchVote.VoteDisplayTypes>(TwitchVote.PropDisplayType, ref this.DisplayType);
			properties.ParseInt(TwitchVote.PropMaxTimesPerDay, ref this.MaxTimesPerDay);
			string text4 = "";
			properties.ParseString(TwitchVote.PropVoteType, ref text4);
			if (text4 != "")
			{
				this.VoteTypes = text4.Split(',', StringSplitOptions.None);
				this.MainVoteType = TwitchManager.Current.VotingManager.GetVoteType(this.VoteTypes[0]);
			}
			properties.ParseBool(TwitchVote.PropEnabled, ref this.Enabled);
			this.OriginalEnabled = this.Enabled;
			properties.ParseString(TwitchVote.PropTitleColor, ref this.TitleColor);
			if (this.Display == "")
			{
				this.Display = this.Title;
			}
			this.Properties.ParseLocalizedString(TwitchVote.PropVoteLine1Key, ref this.VoteLine1);
			this.Properties.ParseLocalizedString(TwitchVote.PropVoteLine2Key, ref this.VoteLine2);
			this.VoteTip = this.Description;
			this.Properties.ParseString(TwitchVote.PropVoteTip, ref this.VoteTip);
			this.Properties.ParseLocalizedString(TwitchVote.PropVoteTipKey, ref this.VoteTip);
			if (properties.Values.ContainsKey(TwitchVote.PropPresets))
			{
				this.PresetNames = new List<string>();
				this.PresetNames.AddRange(properties.Values[TwitchVote.PropPresets].Split(',', StringSplitOptions.None));
			}
			if (!GameEventManager.GameEventSequences.ContainsKey(this.GameEvent))
			{
				Debug.LogError(string.Format("TwitchVote: Game Event Sequence '{0}' does not exist!", this.GameEvent));
			}
		}

		// Token: 0x0600C3BF RID: 50111 RVA: 0x00481CC2 File Offset: 0x0047FEC2
		public void AddCooldownAddition(TwitchActionCooldownAddition newCooldown)
		{
			if (this.CooldownAdditions == null)
			{
				this.CooldownAdditions = new List<TwitchActionCooldownAddition>();
			}
			this.CooldownAdditions.Add(newCooldown);
		}

		// Token: 0x0600C3C0 RID: 50112 RVA: 0x00481CE3 File Offset: 0x0047FEE3
		public void AddRequirement(BaseTwitchRequirement requirement)
		{
			if (this.TwitchRequirements == null)
			{
				this.TwitchRequirements = new List<BaseTwitchRequirement>();
			}
			this.TwitchRequirements.Add(requirement);
		}

		// Token: 0x0600C3C1 RID: 50113 RVA: 0x00481D04 File Offset: 0x0047FF04
		public void HandleVoteComplete()
		{
			if (this.CooldownAdditions != null)
			{
				float actionCooldownModifier = TwitchManager.Current.ActionCooldownModifier;
				for (int i = 0; i < this.CooldownAdditions.Count; i++)
				{
					TwitchActionCooldownAddition twitchActionCooldownAddition = this.CooldownAdditions[i];
					if (twitchActionCooldownAddition.IsAction && TwitchActionManager.TwitchActions.ContainsKey(twitchActionCooldownAddition.ActionName))
					{
						TwitchAction twitchAction = TwitchActionManager.TwitchActions[twitchActionCooldownAddition.ActionName];
						twitchAction.tempCooldown = twitchActionCooldownAddition.CooldownTime * actionCooldownModifier;
						twitchAction.tempCooldownSet = Time.time;
					}
					else if (!twitchActionCooldownAddition.IsAction && TwitchActionManager.TwitchVotes.ContainsKey(twitchActionCooldownAddition.ActionName))
					{
						TwitchVote twitchVote = TwitchActionManager.TwitchVotes[twitchActionCooldownAddition.ActionName];
						twitchVote.tempCooldown = twitchActionCooldownAddition.CooldownTime * actionCooldownModifier;
						twitchVote.tempCooldownSet = Time.time;
					}
				}
			}
		}

		// Token: 0x04009390 RID: 37776
		public static string PropTitleVarKey = "title_var_key";

		// Token: 0x04009391 RID: 37777
		public static string PropDisplayVarKey = "display_var_key";

		// Token: 0x04009392 RID: 37778
		public static string PropTitle = "title";

		// Token: 0x04009393 RID: 37779
		public static string PropTitleKey = "title_key";

		// Token: 0x04009394 RID: 37780
		public static string PropDescription = "description";

		// Token: 0x04009395 RID: 37781
		public static string PropDescriptionKey = "description_key";

		// Token: 0x04009396 RID: 37782
		public static string PropDisplay = "display";

		// Token: 0x04009397 RID: 37783
		public static string PropDisplayKey = "display_key";

		// Token: 0x04009398 RID: 37784
		public static string PropEventName = "event_name";

		// Token: 0x04009399 RID: 37785
		public static string PropVoteType = "vote_type";

		// Token: 0x0400939A RID: 37786
		public static string PropGroup = "group";

		// Token: 0x0400939B RID: 37787
		public static string PropTitleFormatKey = "title_format_key";

		// Token: 0x0400939C RID: 37788
		public static string PropDescriptionFormatKey = "description_format_key";

		// Token: 0x0400939D RID: 37789
		public static string PropDisplayFormatKey = "display_format_key";

		// Token: 0x0400939E RID: 37790
		public static string PropStartGameStage = "start_gamestage";

		// Token: 0x0400939F RID: 37791
		public static string PropEndGameStage = "end_gamestage";

		// Token: 0x040093A0 RID: 37792
		public static string PropAllowedStartHour = "allowed_start_hour";

		// Token: 0x040093A1 RID: 37793
		public static string PropAllowedEndHour = "allowed_end_hour";

		// Token: 0x040093A2 RID: 37794
		public static string PropDisplayType = "display_type";

		// Token: 0x040093A3 RID: 37795
		public static string PropTitleColor = "title_color";

		// Token: 0x040093A4 RID: 37796
		public static string PropVoteLine1 = "line1_desc";

		// Token: 0x040093A5 RID: 37797
		public static string PropVoteLine1Key = "line1_desc_key";

		// Token: 0x040093A6 RID: 37798
		public static string PropVoteLine2 = "line2_desc";

		// Token: 0x040093A7 RID: 37799
		public static string PropVoteLine2Key = "line2_desc_key";

		// Token: 0x040093A8 RID: 37800
		public static string PropEnabled = "enabled";

		// Token: 0x040093A9 RID: 37801
		public static string PropMaxTimesPerDay = "max_times_per_day";

		// Token: 0x040093AA RID: 37802
		public static string PropVoteTip = "vote_tip";

		// Token: 0x040093AB RID: 37803
		public static string PropVoteTipKey = "vote_tip_key";

		// Token: 0x040093AC RID: 37804
		public static string PropPresets = "presets";

		// Token: 0x040093AD RID: 37805
		public static HashSet<string> ExtendsExcludes = new HashSet<string>
		{
			TwitchVote.PropStartGameStage,
			TwitchVote.PropEndGameStage
		};

		// Token: 0x040093AE RID: 37806
		public string VoteName;

		// Token: 0x040093AF RID: 37807
		public string Title;

		// Token: 0x040093B0 RID: 37808
		public string Description;

		// Token: 0x040093B1 RID: 37809
		public string Display = "";

		// Token: 0x040093B2 RID: 37810
		public string GameEvent;

		// Token: 0x040093B3 RID: 37811
		public string[] VoteTypes;

		// Token: 0x040093B4 RID: 37812
		public TwitchVoteType MainVoteType;

		// Token: 0x040093B5 RID: 37813
		public string Group = "";

		// Token: 0x040093B6 RID: 37814
		public bool Enabled = true;

		// Token: 0x040093B7 RID: 37815
		public bool OriginalEnabled;

		// Token: 0x040093B8 RID: 37816
		public string TitleColor = "";

		// Token: 0x040093B9 RID: 37817
		public int StartGameStage = -1;

		// Token: 0x040093BA RID: 37818
		public int EndGameStage = -1;

		// Token: 0x040093BB RID: 37819
		public int AllowedStartHour;

		// Token: 0x040093BC RID: 37820
		public int AllowedEndHour = 24;

		// Token: 0x040093BD RID: 37821
		public string VoteLine1 = "";

		// Token: 0x040093BE RID: 37822
		public string VoteLine2 = "";

		// Token: 0x040093BF RID: 37823
		public int MaxTimesPerDay = -1;

		// Token: 0x040093C0 RID: 37824
		public int CurrentDayCount;

		// Token: 0x040093C1 RID: 37825
		public float tempCooldownSet;

		// Token: 0x040093C2 RID: 37826
		public float tempCooldown;

		// Token: 0x040093C3 RID: 37827
		public string VoteTip = "";

		// Token: 0x040093C4 RID: 37828
		public DynamicProperties Properties;

		// Token: 0x040093C5 RID: 37829
		public List<TwitchActionCooldownAddition> CooldownAdditions;

		// Token: 0x040093C6 RID: 37830
		public List<BaseTwitchRequirement> TwitchRequirements;

		// Token: 0x040093C7 RID: 37831
		public TwitchVote.VoteDisplayTypes DisplayType = TwitchVote.VoteDisplayTypes.GoodBad;

		// Token: 0x040093C8 RID: 37832
		public List<string> PresetNames;

		// Token: 0x020018D2 RID: 6354
		public enum VoteDisplayTypes
		{
			// Token: 0x040093CA RID: 37834
			Single,
			// Token: 0x040093CB RID: 37835
			GoodBad,
			// Token: 0x040093CC RID: 37836
			Special,
			// Token: 0x040093CD RID: 37837
			HordeBuffed
		}
	}
}
