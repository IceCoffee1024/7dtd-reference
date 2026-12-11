using System;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x02001966 RID: 6502
	[Preserve]
	public class BaseChallengeObjective
	{
		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x0600C7D7 RID: 51159 RVA: 0x00494D2A File Offset: 0x00492F2A
		// (set) Token: 0x0600C7D8 RID: 51160 RVA: 0x00494D32 File Offset: 0x00492F32
		public byte CurrentFileVersion { get; set; }

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x0600C7D9 RID: 51161 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.Invalid;
			}
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x0600C7DA RID: 51162 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual ChallengeClass.UINavTypes NavType
		{
			get
			{
				return ChallengeClass.UINavTypes.None;
			}
		}

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x0600C7DB RID: 51163 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool NeedsConstantUIUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x0600C7DC RID: 51164 RVA: 0x00494D3B File Offset: 0x00492F3B
		// (set) Token: 0x0600C7DD RID: 51165 RVA: 0x00494D43 File Offset: 0x00492F43
		public bool Complete
		{
			get
			{
				return this.complete;
			}
			set
			{
				if (this.complete != value)
				{
					this.complete = value;
					this.HandleValueChanged();
				}
			}
		}

		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x0600C7DE RID: 51166 RVA: 0x00494D5B File Offset: 0x00492F5B
		// (set) Token: 0x0600C7DF RID: 51167 RVA: 0x00494D63 File Offset: 0x00492F63
		public int Current
		{
			get
			{
				return this.current;
			}
			set
			{
				if (this.current != value)
				{
					this.current = value;
					this.HandleValueChanged();
				}
			}
		}

		// Token: 0x0600C7E0 RID: 51168 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void BaseInit()
		{
		}

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x0600C7E1 RID: 51169 RVA: 0x00494D7B File Offset: 0x00492F7B
		public EntityPlayerLocal Player
		{
			get
			{
				return this.Owner.Owner.Player;
			}
		}

		// Token: 0x0600C7E2 RID: 51170 RVA: 0x00494D8D File Offset: 0x00492F8D
		public void ResetComplete()
		{
			this.Complete = false;
			this.current = 0;
		}

		// Token: 0x14000117 RID: 279
		// (add) Token: 0x0600C7E3 RID: 51171 RVA: 0x00494DA0 File Offset: 0x00492FA0
		// (remove) Token: 0x0600C7E4 RID: 51172 RVA: 0x00494DD8 File Offset: 0x00492FD8
		public event ObjectiveValueChanged ValueChanged;

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x0600C7E5 RID: 51173 RVA: 0x00494E0D File Offset: 0x0049300D
		public string ObjectiveText
		{
			get
			{
				return string.Format("{0} {1}", this.DescriptionText, this.StatusText);
			}
		}

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x0600C7E6 RID: 51174 RVA: 0x00032197 File Offset: 0x00030397
		public virtual string DescriptionText
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x0600C7E7 RID: 51175 RVA: 0x00494E25 File Offset: 0x00493025
		public virtual string StatusText
		{
			get
			{
				if (this.Owner != null && this.Owner.AutoCompleted)
				{
					return "--";
				}
				return string.Format("{0}/{1}", this.current, this.MaxCount);
			}
		}

		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x0600C7E8 RID: 51176 RVA: 0x00494E62 File Offset: 0x00493062
		public virtual float FillAmount
		{
			get
			{
				return (float)this.current / (float)this.MaxCount;
			}
		}

		// Token: 0x0600C7E9 RID: 51177 RVA: 0x00494E73 File Offset: 0x00493073
		[PublicizedFrom(EAccessModifier.Protected)]
		public void HandleValueChanged()
		{
			if (this.ValueChanged != null)
			{
				this.ValueChanged();
			}
		}

		// Token: 0x0600C7EA RID: 51178 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Init()
		{
		}

		// Token: 0x0600C7EB RID: 51179 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void HandleOnCreated()
		{
		}

		// Token: 0x0600C7EC RID: 51180 RVA: 0x00494E88 File Offset: 0x00493088
		public virtual bool HandleCheckStatus()
		{
			this.Complete = this.CheckObjectiveComplete(false);
			return this.Complete;
		}

		// Token: 0x0600C7ED RID: 51181 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void UpdateStatus()
		{
		}

		// Token: 0x0600C7EE RID: 51182 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void HandleAddHooks()
		{
		}

		// Token: 0x0600C7EF RID: 51183 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void HandleRemoveHooks()
		{
		}

		// Token: 0x0600C7F0 RID: 51184 RVA: 0x00494E9D File Offset: 0x0049309D
		public virtual void HandleTrackingStarted()
		{
			this.IsTracking = true;
		}

		// Token: 0x0600C7F1 RID: 51185 RVA: 0x00494EA8 File Offset: 0x004930A8
		public virtual void CopyValues(BaseChallengeObjective obj, BaseChallengeObjective objFromClass)
		{
			this.current = obj.current;
			this.MaxCount = objFromClass.MaxCount;
			this.ShowRequirements = objFromClass.ShowRequirements;
			this.Biome = objFromClass.Biome;
			this.complete = this.Current >= this.MaxCount;
		}

		// Token: 0x0600C7F2 RID: 51186 RVA: 0x00494EFC File Offset: 0x004930FC
		public virtual void HandleTrackingEnded()
		{
			this.IsTracking = false;
		}

		// Token: 0x0600C7F3 RID: 51187 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void HandleUpdatingCurrent()
		{
		}

		// Token: 0x0600C7F4 RID: 51188 RVA: 0x00494F05 File Offset: 0x00493105
		public void HandleAutoComplete()
		{
			this.current = this.MaxCount;
			this.Complete = true;
		}

		// Token: 0x0600C7F5 RID: 51189 RVA: 0x00494F1C File Offset: 0x0049311C
		public static BaseChallengeObjective ReadObjective(byte _currentVersion, ChallengeObjectiveType _type, PooledBinaryReader _br)
		{
			BaseChallengeObjective baseChallengeObjective = null;
			switch (_type)
			{
			case ChallengeObjectiveType.BlockPlace:
				baseChallengeObjective = new ChallengeObjectiveBlockPlace();
				break;
			case ChallengeObjectiveType.BlockUpgrade:
				baseChallengeObjective = new ChallengeObjectiveBlockUpgrade();
				break;
			case ChallengeObjectiveType.Bloodmoon:
				baseChallengeObjective = new ChallengeObjectiveBloodmoon();
				break;
			case ChallengeObjectiveType.Craft:
				baseChallengeObjective = new ChallengeObjectiveCraft();
				break;
			case ChallengeObjectiveType.CureDebuff:
				baseChallengeObjective = new ChallengeObjectiveCureDebuff();
				break;
			case ChallengeObjectiveType.EnterBiome:
				baseChallengeObjective = new ChallengeObjectiveEnterBiome();
				break;
			case ChallengeObjectiveType.Gather:
				baseChallengeObjective = new ChallengeObjectiveGather();
				break;
			case ChallengeObjectiveType.GatherIngredient:
				baseChallengeObjective = new ChallengeObjectiveGatherIngredient();
				break;
			case ChallengeObjectiveType.Harvest:
				baseChallengeObjective = new ChallengeObjectiveHarvest();
				break;
			case ChallengeObjectiveType.Hold:
				baseChallengeObjective = new ChallengeObjectiveHold();
				break;
			case ChallengeObjectiveType.Kill:
				baseChallengeObjective = new ChallengeObjectiveKill();
				break;
			case ChallengeObjectiveType.QuestComplete:
				baseChallengeObjective = new ChallengeObjectiveQuestComplete();
				break;
			case ChallengeObjectiveType.Scrap:
				baseChallengeObjective = new ChallengeObjectiveScrap();
				break;
			case ChallengeObjectiveType.Survive:
				baseChallengeObjective = new ChallengeObjectiveSurvive();
				break;
			case ChallengeObjectiveType.Trader:
				baseChallengeObjective = new ChallengeObjectiveTrader();
				break;
			case ChallengeObjectiveType.Wear:
				baseChallengeObjective = new ChallengeObjectiveWear();
				break;
			case ChallengeObjectiveType.Use:
				baseChallengeObjective = new ChallengeObjectiveUseItem();
				break;
			case ChallengeObjectiveType.ChallengeComplete:
				baseChallengeObjective = new ChallengeObjectiveChallengeComplete();
				break;
			case ChallengeObjectiveType.MeetTrader:
				baseChallengeObjective = new ChallengeObjectiveMeetTrader();
				break;
			case ChallengeObjectiveType.KillByTag:
				baseChallengeObjective = new ChallengeObjectiveKillByTag();
				break;
			case ChallengeObjectiveType.ChallengeStatAwarded:
				baseChallengeObjective = new ChallengeObjectiveChallengeStatAwarded();
				break;
			case ChallengeObjectiveType.SpendSkillPoint:
				baseChallengeObjective = new ChallengeObjectiveSpendSkillPoint();
				break;
			case ChallengeObjectiveType.Twitch:
				baseChallengeObjective = new ChallengeObjectiveTwitch();
				break;
			case ChallengeObjectiveType.Time:
				baseChallengeObjective = new ChallengeObjectiveTime();
				break;
			case ChallengeObjectiveType.GatherByTag:
				baseChallengeObjective = new ChallengeObjectiveGatherByTag();
				break;
			case ChallengeObjectiveType.LootContainer:
				baseChallengeObjective = new ChallengeObjectiveLootContainer();
				break;
			}
			if (baseChallengeObjective != null)
			{
				baseChallengeObjective.Read(_currentVersion, _br);
			}
			return baseChallengeObjective;
		}

		// Token: 0x0600C7F6 RID: 51190 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual Recipe GetRecipeItem()
		{
			return null;
		}

		// Token: 0x0600C7F7 RID: 51191 RVA: 0x0049509C File Offset: 0x0049329C
		public virtual Recipe[] GetRecipeItems()
		{
			if (this.Owner.NeedsPreRequisites)
			{
				Recipe recipeFromRequirements = this.Owner.GetRecipeFromRequirements();
				if (recipeFromRequirements != null)
				{
					return new Recipe[] { recipeFromRequirements };
				}
			}
			return null;
		}

		// Token: 0x0600C7F8 RID: 51192 RVA: 0x004950D1 File Offset: 0x004932D1
		public virtual void Read(byte _currentVersion, PooledBinaryReader _br)
		{
			this.current = _br.ReadInt32();
		}

		// Token: 0x0600C7F9 RID: 51193 RVA: 0x004950DF File Offset: 0x004932DF
		public void WriteObjective(PooledBinaryWriter _bw)
		{
			_bw.Write((byte)this.ObjectiveType);
			this.Write(_bw);
		}

		// Token: 0x0600C7FA RID: 51194 RVA: 0x004950F4 File Offset: 0x004932F4
		public virtual void Write(PooledBinaryWriter _bw)
		{
			_bw.Write(this.current);
		}

		// Token: 0x0600C7FB RID: 51195 RVA: 0x00495104 File Offset: 0x00493304
		public virtual bool CheckObjectiveComplete(bool handleComplete = true)
		{
			this.HandleUpdatingCurrent();
			if (this.Current >= this.MaxCount)
			{
				this.Current = this.MaxCount;
				this.Complete = true;
				if (handleComplete)
				{
					this.Owner.HandleComplete(true, false);
				}
				return true;
			}
			if (handleComplete)
			{
				this.Owner.HandleComplete(true, false);
			}
			this.Complete = false;
			return false;
		}

		// Token: 0x0600C7FC RID: 51196 RVA: 0x00495164 File Offset: 0x00493364
		public virtual bool CheckBaseRequirements()
		{
			return this.Owner.ChallengeGroup.IsActive && (this.Biome != "" && (this.Owner.Owner.Player.biomeStandingOn == null || this.Owner.Owner.Player.biomeStandingOn.m_sBiomeName != this.Biome));
		}

		// Token: 0x0600C7FD RID: 51197 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual BaseChallengeObjective Clone()
		{
			return null;
		}

		// Token: 0x0600C7FE RID: 51198 RVA: 0x004951D8 File Offset: 0x004933D8
		public virtual void ParseElement(XElement e)
		{
			if (e.HasAttribute("count"))
			{
				this.MaxCount = StringParsers.ParseSInt32(e.GetAttribute("count"), 0, -1, NumberStyles.Integer);
			}
			if (e.HasAttribute("show_requirements"))
			{
				this.ShowRequirements = StringParsers.ParseBool(e.GetAttribute("show_requirements"), 0, -1, true);
			}
			if (e.HasAttribute("biome"))
			{
				this.Biome = e.GetAttribute("biome");
			}
		}

		// Token: 0x0600C7FF RID: 51199 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void Update(float deltaTime)
		{
		}

		// Token: 0x0600C800 RID: 51200 RVA: 0x0049526D File Offset: 0x0049346D
		public void HandleUpdate(float deltaTime)
		{
			if (this.Owner.IsActive)
			{
				this.Update(deltaTime);
			}
		}

		// Token: 0x0600C801 RID: 51201 RVA: 0x00495283 File Offset: 0x00493483
		public virtual void CompleteObjective(bool handleComplete = true)
		{
			this.Current = this.MaxCount;
			this.CheckObjectiveComplete(handleComplete);
		}

		// Token: 0x0400972B RID: 38699
		public static byte FileVersion = 1;

		// Token: 0x0400972D RID: 38701
		public int MaxCount = 1;

		// Token: 0x0400972E RID: 38702
		public bool IsRequirement;

		// Token: 0x0400972F RID: 38703
		public Challenge Owner;

		// Token: 0x04009730 RID: 38704
		public ChallengeClass OwnerClass;

		// Token: 0x04009731 RID: 38705
		public string Biome = "";

		// Token: 0x04009732 RID: 38706
		public bool ShowRequirements = true;

		// Token: 0x04009733 RID: 38707
		[PublicizedFrom(EAccessModifier.Private)]
		public bool complete;

		// Token: 0x04009734 RID: 38708
		public bool IsTracking;

		// Token: 0x04009735 RID: 38709
		[PublicizedFrom(EAccessModifier.Protected)]
		public int current;
	}
}
