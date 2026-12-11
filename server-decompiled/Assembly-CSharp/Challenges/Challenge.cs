using System;
using System.Collections.Generic;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x0200195A RID: 6490
	[Preserve]
	public class Challenge
	{
		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x0600C783 RID: 51075 RVA: 0x00492F2A File Offset: 0x0049112A
		// (set) Token: 0x0600C784 RID: 51076 RVA: 0x00492F32 File Offset: 0x00491132
		public byte CurrentFileVersion { get; set; }

		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x0600C785 RID: 51077 RVA: 0x00492F3B File Offset: 0x0049113B
		public bool IsActive
		{
			get
			{
				return this.ChallengeState == Challenge.ChallengeStates.Active;
			}
		}

		// Token: 0x14000116 RID: 278
		// (add) Token: 0x0600C786 RID: 51078 RVA: 0x00492F48 File Offset: 0x00491148
		// (remove) Token: 0x0600C787 RID: 51079 RVA: 0x00492F80 File Offset: 0x00491180
		public event ChallengeStateChanged OnChallengeStateChanged;

		// Token: 0x17001943 RID: 6467
		// (get) Token: 0x0600C788 RID: 51080 RVA: 0x00492FB5 File Offset: 0x004911B5
		// (set) Token: 0x0600C789 RID: 51081 RVA: 0x00492FBD File Offset: 0x004911BD
		public bool NeedsPreRequisites
		{
			get
			{
				return this.needsPrerequisites;
			}
			set
			{
				this.needsPrerequisites = value;
				if (this.OnChallengeStateChanged != null)
				{
					this.OnChallengeStateChanged(this);
				}
			}
		}

		// Token: 0x0600C78A RID: 51082 RVA: 0x00492FDA File Offset: 0x004911DA
		public void SetRequirementGroup(BaseRequirementObjectiveGroup requirementObjectiveGroup)
		{
			requirementObjectiveGroup.Owner = this;
			this.RequirementObjectiveGroup = requirementObjectiveGroup;
		}

		// Token: 0x17001944 RID: 6468
		// (get) Token: 0x0600C78B RID: 51083 RVA: 0x00492FEA File Offset: 0x004911EA
		public bool ReadyToComplete
		{
			get
			{
				return this.ChallengeState == Challenge.ChallengeStates.Completed || (this.ChallengeClass.RedeemAlways && this.ChallengeState == Challenge.ChallengeStates.Active);
			}
		}

		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x0600C78C RID: 51084 RVA: 0x00493010 File Offset: 0x00491210
		public float FillAmount
		{
			get
			{
				float num = 0f;
				for (int i = 0; i < this.ObjectiveList.Count; i++)
				{
					num += this.ObjectiveList[i].FillAmount;
				}
				return num / (float)this.ObjectiveList.Count;
			}
		}

		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x0600C78D RID: 51085 RVA: 0x0049305B File Offset: 0x0049125B
		public int ActiveObjectives
		{
			get
			{
				if (!this.NeedsPreRequisites)
				{
					return this.ObjectiveList.Count;
				}
				return this.RequirementObjectiveGroup.Count;
			}
		}

		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x0600C78E RID: 51086 RVA: 0x0049307C File Offset: 0x0049127C
		public bool NeedsUIUpdate
		{
			get
			{
				return this.ChallengeState == Challenge.ChallengeStates.Active && this.ChallengeClass.NeedsConstantUIUpdate;
			}
		}

		// Token: 0x0600C78F RID: 51087 RVA: 0x00493094 File Offset: 0x00491294
		public virtual void Read(PooledBinaryReader _br)
		{
			this.CurrentFileVersion = _br.ReadByte();
			string text = _br.ReadString();
			this.ChallengeState = (Challenge.ChallengeStates)_br.ReadByte();
			if (this.CurrentFileVersion >= 2)
			{
				this.AutoCompleted = _br.ReadBoolean();
			}
			byte b = _br.ReadByte();
			int num = _br.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				ChallengeObjectiveType challengeObjectiveType = (ChallengeObjectiveType)_br.ReadByte();
				this.ObjectiveList.Add(BaseChallengeObjective.ReadObjective(b, challengeObjectiveType, _br));
			}
			if (ChallengeClass.s_Challenges.ContainsKey(text))
			{
				this.ChallengeClass = ChallengeClass.s_Challenges[text];
				this.ChallengeGroup = this.ChallengeClass.ChallengeGroup;
			}
		}

		// Token: 0x0600C790 RID: 51088 RVA: 0x0049313C File Offset: 0x0049133C
		public ChallengeObjectiveChallengeComplete GetChallengeCompleteObjective()
		{
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				ChallengeObjectiveChallengeComplete challengeObjectiveChallengeComplete = this.ObjectiveList[i] as ChallengeObjectiveChallengeComplete;
				if (challengeObjectiveChallengeComplete != null)
				{
					return challengeObjectiveChallengeComplete;
				}
			}
			return null;
		}

		// Token: 0x0600C791 RID: 51089 RVA: 0x00493177 File Offset: 0x00491377
		[PublicizedFrom(EAccessModifier.Internal)]
		public Recipe GetRecipeFromRequirements()
		{
			if (this.RequirementObjectiveGroup != null)
			{
				return this.RequirementObjectiveGroup.GetItemRecipe();
			}
			return null;
		}

		// Token: 0x0600C792 RID: 51090 RVA: 0x00493190 File Offset: 0x00491390
		public virtual void Write(PooledBinaryWriter _bw)
		{
			_bw.Write(Challenge.FileVersion);
			_bw.Write(this.ChallengeClass.Name);
			_bw.Write((byte)this.ChallengeState);
			_bw.Write(this.AutoCompleted);
			_bw.Write(BaseChallengeObjective.FileVersion);
			_bw.Write(this.ObjectiveList.Count);
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				this.ObjectiveList[i].WriteObjective(_bw);
			}
		}

		// Token: 0x0600C793 RID: 51091 RVA: 0x00493215 File Offset: 0x00491415
		public bool ResetToChallengeClass()
		{
			return this.ChallengeClass != null && this.ChallengeClass.ResetObjectives(this);
		}

		// Token: 0x0600C794 RID: 51092 RVA: 0x0049322D File Offset: 0x0049142D
		public List<BaseChallengeObjective> GetObjectiveList()
		{
			if (!this.NeedsPreRequisites)
			{
				return this.ObjectiveList;
			}
			return this.RequirementObjectiveGroup.CurrentObjectiveList;
		}

		// Token: 0x0600C795 RID: 51093 RVA: 0x0049324C File Offset: 0x0049144C
		public List<Recipe> CraftedRecipes()
		{
			List<Recipe> list = null;
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				if (!this.ObjectiveList[i].Complete)
				{
					Recipe[] recipeItems = this.ObjectiveList[i].GetRecipeItems();
					if (recipeItems != null)
					{
						if (list == null)
						{
							list = new List<Recipe>();
						}
						list.AddRange(recipeItems);
					}
				}
			}
			return list;
		}

		// Token: 0x0600C796 RID: 51094 RVA: 0x004932AC File Offset: 0x004914AC
		public void StartChallenge()
		{
			if (!this.ChallengeClass.HandleResourceRequirement())
			{
				for (int i = 0; i < this.ObjectiveList.Count; i++)
				{
					this.ObjectiveList[i].HandleAutoComplete();
				}
				this.HandleComplete(false, true);
				if (this.ChallengeState == Challenge.ChallengeStates.Completed)
				{
					this.AutoCompleted = true;
					this.ChallengeState = Challenge.ChallengeStates.Redeemed;
				}
			}
			if (this.IsActive)
			{
				for (int j = 0; j < this.ObjectiveList.Count; j++)
				{
					this.ObjectiveList[j].HandleAddHooks();
				}
			}
		}

		// Token: 0x0600C797 RID: 51095 RVA: 0x0049333C File Offset: 0x0049153C
		public void EndChallenge(bool isCompleted)
		{
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				this.ObjectiveList[i].HandleRemoveHooks();
			}
			if (this.RequirementObjectiveGroup != null)
			{
				this.RequirementObjectiveGroup.HandleRemoveHooks();
			}
			if (isCompleted)
			{
				LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(this.Owner.Player);
				if (uiforPlayer.xui.QuestTracker.TrackedChallenge == this)
				{
					uiforPlayer.xui.QuestTracker.TrackedChallenge = this.Owner.GetNextChallenge(this);
				}
			}
		}

		// Token: 0x0600C798 RID: 51096 RVA: 0x004933C8 File Offset: 0x004915C8
		public void HandleComplete(bool showTooltip = true, bool forceComplete = false)
		{
			bool flag = false;
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				if (!this.ObjectiveList[i].Complete)
				{
					flag = true;
					break;
				}
			}
			if (flag || this.ChallengeState != Challenge.ChallengeStates.Active)
			{
				if (this.IsTracked)
				{
					this.CheckPrerequisites();
				}
				return;
			}
			this.ChallengeState = Challenge.ChallengeStates.Completed;
			this.EndChallenge(true);
			QuestEventManager.Current.ChallengeCompleted(this.ChallengeClass, false);
			if (this.ChallengeClass.ChallengeGroup.IsVisible(this.Owner.Player) && showTooltip)
			{
				GameManager.ShowTooltip(this.Owner.Player, string.Format(Localization.Get("challengeMessageComplete", false, null), this.ChallengeClass.Title), "", "ui_challenge_complete", null, false, false, 0f);
			}
			ChallengeCompletedEventData challengeCompletedEventData = new ChallengeCompletedEventData
			{
				ServerId = Helper.GetServerId(),
				SaveId = Helper.GetSaveId(),
				ChallengeCompletedTimeStamp = DateTime.UtcNow.ToString("O"),
				ElapsedTime = (uint)(this.Owner.Player.totalTimePlayed * 60f),
				PersonalGameStage = this.Owner.Player.gameStage,
				PlayerLevel = this.Owner.Player.Progression.Level,
				ChallengeName = this.ChallengeClass.Name,
				ChallengeGroup = this.ChallengeGroup.Name,
				ChallengeCategory = this.ChallengeGroup.Category,
				IsForcedCompletion = forceComplete,
				PlayerLocation = this.Owner.Player.GetBlockPosition().ToString()
			};
			ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(challengeCompletedEventData);
		}

		// Token: 0x0600C799 RID: 51097 RVA: 0x0049358C File Offset: 0x0049178C
		public void Redeem()
		{
			GameEventManager.Current.HandleAction(this.ChallengeClass.RewardEvent, null, this.Owner.Player, false, "", "", false, true, "", null);
			this.Owner.HandleChallengeRedeemed(this);
			this.Owner.HandleChallengeGroupComplete(this.ChallengeGroup);
			ChallengeClaimedEventData challengeClaimedEventData = new ChallengeClaimedEventData
			{
				ServerId = Helper.GetServerId(),
				SaveId = Helper.GetSaveId(),
				ChallengeClaimedTimeStamp = DateTime.UtcNow.ToString("O"),
				ElapsedTime = (uint)(this.Owner.Player.totalTimePlayed * 60f),
				PersonalGameStage = this.Owner.Player.gameStage,
				PlayerLevel = this.Owner.Player.Progression.Level,
				ChallengeName = this.ChallengeClass.Name,
				ChallengeGroup = this.ChallengeGroup.Name,
				IsChallengeGroupComplete = this.ChallengeGroup.IsComplete,
				ChallengeCategory = this.ChallengeGroup.Category,
				RewardEvent = this.ChallengeClass.RewardEvent,
				PlayerLocation = this.Owner.Player.GetBlockPosition().ToString()
			};
			ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(challengeClaimedEventData);
		}

		// Token: 0x0600C79A RID: 51098 RVA: 0x004936F8 File Offset: 0x004918F8
		public void HandleTrackingStarted()
		{
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				if (!this.ObjectiveList[i].Complete)
				{
					this.ObjectiveList[i].HandleTrackingStarted();
				}
			}
		}

		// Token: 0x0600C79B RID: 51099 RVA: 0x00493740 File Offset: 0x00491940
		public void HandleTrackingEnded()
		{
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				this.ObjectiveList[i].HandleTrackingEnded();
			}
		}

		// Token: 0x0600C79C RID: 51100 RVA: 0x00493774 File Offset: 0x00491974
		public ChallengeTrackingHandler GetTrackingHelper()
		{
			if (this.TrackingHandler == null)
			{
				this.TrackingHandler = new ChallengeTrackingHandler
				{
					Owner = this,
					LocalPlayer = this.Owner.Player
				};
			}
			return this.TrackingHandler;
		}

		// Token: 0x0600C79D RID: 51101 RVA: 0x004937A7 File Offset: 0x004919A7
		public void AddTrackingEntry(TrackingEntry entry)
		{
			if (this.TrackingHandler == null)
			{
				this.TrackingHandler = new ChallengeTrackingHandler
				{
					Owner = this,
					LocalPlayer = this.Owner.Player
				};
			}
			this.TrackingHandler.AddTrackingEntry(entry);
		}

		// Token: 0x0600C79E RID: 51102 RVA: 0x004937E0 File Offset: 0x004919E0
		public void RemoveTrackingEntry(TrackingEntry entry)
		{
			if (this.TrackingHandler == null)
			{
				return;
			}
			this.TrackingHandler.RemoveTrackingEntry(entry);
		}

		// Token: 0x0600C79F RID: 51103 RVA: 0x004937F8 File Offset: 0x004919F8
		public Challenge Clone()
		{
			Challenge challenge = new Challenge();
			challenge.ChallengeClass = this.ChallengeClass;
			challenge.ChallengeState = this.ChallengeState;
			challenge.IsTracked = this.IsTracked;
			challenge.AutoCompleted = this.AutoCompleted;
			if (this.RequirementObjectiveGroup != null)
			{
				BaseRequirementObjectiveGroup requirementObjectiveGroup = this.RequirementObjectiveGroup;
				BaseRequirementObjectiveGroup baseRequirementObjectiveGroup = requirementObjectiveGroup.Clone();
				baseRequirementObjectiveGroup.Owner = this;
				baseRequirementObjectiveGroup.ClonePhases(requirementObjectiveGroup);
				challenge.RequirementObjectiveGroup = baseRequirementObjectiveGroup;
			}
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				BaseChallengeObjective baseChallengeObjective = this.ObjectiveList[i].Clone();
				baseChallengeObjective.CopyValues(this.ObjectiveList[i], this.ChallengeClass.ObjectiveList[i]);
				baseChallengeObjective.Owner = challenge;
				challenge.ObjectiveList.Add(baseChallengeObjective);
			}
			return challenge;
		}

		// Token: 0x0600C7A0 RID: 51104 RVA: 0x004938C9 File Offset: 0x00491AC9
		public void RemovePrerequisiteHooks()
		{
			if (this.RequirementObjectiveGroup != null)
			{
				this.RequirementObjectiveGroup.HandleRemoveHooks();
			}
		}

		// Token: 0x0600C7A1 RID: 51105 RVA: 0x004938E0 File Offset: 0x00491AE0
		public void CheckPrerequisites()
		{
			bool flag = false;
			if (this.RequirementObjectiveGroup != null && this.RequirementObjectiveGroup.HasPrerequisiteCondition())
			{
				if (this.RequirementObjectiveGroup.HandleCheckStatus())
				{
					flag = true;
					this.UIDirty = true;
				}
				this.RequirementObjectiveGroup.UpdateStatus();
			}
			if (this.NeedsPreRequisites != flag)
			{
				this.NeedsPreRequisites = flag;
				LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(this.Owner.Player);
				if (uiforPlayer.xui.QuestTracker.TrackedChallenge == this)
				{
					uiforPlayer.xui.QuestTracker.HandleTrackedChallengeChanged();
				}
			}
		}

		// Token: 0x0600C7A2 RID: 51106 RVA: 0x00493969 File Offset: 0x00491B69
		public void AddPrerequisiteHooks()
		{
			if (this.RequirementObjectiveGroup != null)
			{
				this.RequirementObjectiveGroup.HandleAddHooks();
			}
			this.CheckPrerequisites();
		}

		// Token: 0x0600C7A3 RID: 51107 RVA: 0x00493984 File Offset: 0x00491B84
		public BaseChallengeObjective GetNavObjective()
		{
			for (int i = 0; i < this.ObjectiveList.Count; i++)
			{
				BaseChallengeObjective baseChallengeObjective = this.ObjectiveList[i];
				if (baseChallengeObjective.NavType != ChallengeClass.UINavTypes.None)
				{
					return baseChallengeObjective;
				}
			}
			return null;
		}

		// Token: 0x0600C7A4 RID: 51108 RVA: 0x004939C0 File Offset: 0x00491BC0
		public void CompleteChallenge(bool forceRedeem = false, bool giveReward = true, bool forceComplete = false)
		{
			if (!this.IsActive && (!forceRedeem || this.ChallengeState != Challenge.ChallengeStates.Completed))
			{
				return;
			}
			foreach (BaseChallengeObjective baseChallengeObjective in this.ObjectiveList)
			{
				baseChallengeObjective.CompleteObjective(false);
			}
			this.HandleComplete(false, forceComplete);
			if (!forceRedeem)
			{
				return;
			}
			this.ChallengeState = Challenge.ChallengeStates.Redeemed;
			if (giveReward)
			{
				this.Redeem();
				QuestEventManager.Current.ChallengeCompleted(this.ChallengeClass, true);
			}
		}

		// Token: 0x040096BA RID: 38586
		public static byte FileVersion = 2;

		// Token: 0x040096BC RID: 38588
		public Challenge.ChallengeStates ChallengeState;

		// Token: 0x040096BD RID: 38589
		public bool IsTracked;

		// Token: 0x040096BE RID: 38590
		public bool UIDirty;

		// Token: 0x040096BF RID: 38591
		public bool AutoCompleted;

		// Token: 0x040096C0 RID: 38592
		public ChallengeClass ChallengeClass;

		// Token: 0x040096C1 RID: 38593
		public ChallengeGroup ChallengeGroup;

		// Token: 0x040096C2 RID: 38594
		public BaseRequirementObjectiveGroup RequirementObjectiveGroup;

		// Token: 0x040096C3 RID: 38595
		public List<BaseChallengeObjective> ObjectiveList = new List<BaseChallengeObjective>();

		// Token: 0x040096C5 RID: 38597
		public ChallengeTrackingHandler TrackingHandler;

		// Token: 0x040096C6 RID: 38598
		[PublicizedFrom(EAccessModifier.Private)]
		public bool needsPrerequisites;

		// Token: 0x040096C7 RID: 38599
		public ChallengeJournal Owner;

		// Token: 0x0200195B RID: 6491
		public enum ChallengeStates : byte
		{
			// Token: 0x040096C9 RID: 38601
			Active,
			// Token: 0x040096CA RID: 38602
			Completed,
			// Token: 0x040096CB RID: 38603
			Redeemed
		}
	}
}
