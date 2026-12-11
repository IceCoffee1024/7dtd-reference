using System;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x0200197E RID: 6526
	[Preserve]
	public class ChallengeObjectiveTime : BaseChallengeObjective
	{
		// Token: 0x17001987 RID: 6535
		// (get) Token: 0x0600C8FF RID: 51455 RVA: 0x00499063 File Offset: 0x00497263
		// (set) Token: 0x0600C900 RID: 51456 RVA: 0x0049906B File Offset: 0x0049726B
		public float CurrentTime
		{
			get
			{
				return this.currentTime;
			}
			set
			{
				this.currentTime = value;
				base.HandleValueChanged();
			}
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x0600C901 RID: 51457 RVA: 0x0004AC75 File Offset: 0x00048E75
		public override ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.Time;
			}
		}

		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x0600C902 RID: 51458 RVA: 0x0049907C File Offset: 0x0049727C
		public override string DescriptionText
		{
			get
			{
				if (this.Biome == "")
				{
					return Localization.Get("challengeObjectiveTime", false, null) + ":";
				}
				return string.Format(Localization.Get("challengeObjectiveTimeInBiome", false, null), Localization.Get("biome_" + this.Biome, false, null));
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x0600C903 RID: 51459 RVA: 0x004990DC File Offset: 0x004972DC
		public override string StatusText
		{
			get
			{
				if (this.currentTime == 0f)
				{
					return string.Format("{0}{1}", this.currentTime, Localization.Get("timeAbbreviationSeconds", false, null)) + " / " + XUiM_PlayerBuffs.GetTimeString(this.maxTime);
				}
				return XUiM_PlayerBuffs.GetTimeString(this.currentTime) + "/ " + XUiM_PlayerBuffs.GetTimeString(this.maxTime);
			}
		}

		// Token: 0x1700198B RID: 6539
		// (get) Token: 0x0600C904 RID: 51460 RVA: 0x0049914D File Offset: 0x0049734D
		public override float FillAmount
		{
			get
			{
				return this.currentTime / this.maxTime;
			}
		}

		// Token: 0x1700198C RID: 6540
		// (get) Token: 0x0600C905 RID: 51461 RVA: 0x0049915C File Offset: 0x0049735C
		public override bool NeedsConstantUIUpdate
		{
			get
			{
				return !base.Complete;
			}
		}

		// Token: 0x0600C906 RID: 51462 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Init()
		{
		}

		// Token: 0x0600C907 RID: 51463 RVA: 0x00499167 File Offset: 0x00497367
		public override void HandleAddHooks()
		{
			QuestEventManager.Current.AddObjectiveToBeUpdated(this);
		}

		// Token: 0x0600C908 RID: 51464 RVA: 0x00499174 File Offset: 0x00497374
		public override void HandleRemoveHooks()
		{
			QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
		}

		// Token: 0x0600C909 RID: 51465 RVA: 0x00499184 File Offset: 0x00497384
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void Update(float deltaTime)
		{
			this.nextCheck -= deltaTime;
			if (this.nextCheck <= 0f)
			{
				this.isInvalid = this.CheckBaseRequirements();
				this.nextCheck = 2f;
			}
			if (this.player == null)
			{
				this.player = this.Owner.Owner.Player;
			}
			if (this.isInvalid || this.player == null || this.player.IsDead())
			{
				return;
			}
			this.CurrentTime += deltaTime;
			if (this.currentTime >= this.maxTime)
			{
				base.Current = this.MaxCount;
				this.CheckObjectiveComplete(true);
			}
		}

		// Token: 0x0600C90A RID: 51466 RVA: 0x0049923B File Offset: 0x0049743B
		public override void ParseElement(XElement e)
		{
			base.ParseElement(e);
			if (e.HasAttribute("max_time"))
			{
				this.maxTime = StringParsers.ParseFloat(e.GetAttribute("max_time"), 0, -1, NumberStyles.Any);
			}
		}

		// Token: 0x0600C90B RID: 51467 RVA: 0x00499278 File Offset: 0x00497478
		public override void Read(byte _currentVersion, PooledBinaryReader _br)
		{
			base.Read(_currentVersion, _br);
			this.currentTime = _br.ReadSingle();
		}

		// Token: 0x0600C90C RID: 51468 RVA: 0x0049928E File Offset: 0x0049748E
		public override void Write(PooledBinaryWriter _bw)
		{
			base.Write(_bw);
			_bw.Write(this.currentTime);
		}

		// Token: 0x0600C90D RID: 51469 RVA: 0x004992A4 File Offset: 0x004974A4
		public override void CopyValues(BaseChallengeObjective obj, BaseChallengeObjective objFromClass)
		{
			base.CopyValues(obj, objFromClass);
			ChallengeObjectiveTime challengeObjectiveTime = obj as ChallengeObjectiveTime;
			if (challengeObjectiveTime != null)
			{
				this.currentTime = challengeObjectiveTime.currentTime;
			}
		}

		// Token: 0x0600C90E RID: 51470 RVA: 0x004992D0 File Offset: 0x004974D0
		public override BaseChallengeObjective Clone()
		{
			return new ChallengeObjectiveTime
			{
				Biome = this.Biome,
				maxTime = this.maxTime,
				currentTime = this.currentTime,
				nextCheck = this.nextCheck,
				isInvalid = this.isInvalid
			};
		}

		// Token: 0x04009788 RID: 38792
		[PublicizedFrom(EAccessModifier.Protected)]
		public float currentTime;

		// Token: 0x04009789 RID: 38793
		[PublicizedFrom(EAccessModifier.Protected)]
		public float maxTime;

		// Token: 0x0400978A RID: 38794
		[PublicizedFrom(EAccessModifier.Protected)]
		public float nextCheck;

		// Token: 0x0400978B RID: 38795
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool isInvalid = true;

		// Token: 0x0400978C RID: 38796
		[PublicizedFrom(EAccessModifier.Private)]
		public EntityPlayerLocal player;
	}
}
