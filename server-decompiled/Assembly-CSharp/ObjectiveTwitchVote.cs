using System;
using System.Collections.Generic;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020009C8 RID: 2504
[Preserve]
public class ObjectiveTwitchVote : BaseObjective
{
	// Token: 0x170007F3 RID: 2035
	// (get) Token: 0x0600497B RID: 18811 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool useUpdateLoop
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return true;
		}
	}

	// Token: 0x170007F4 RID: 2036
	// (get) Token: 0x0600497C RID: 18812 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool ShowInQuestLog
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600497D RID: 18813 RVA: 0x001C5B5F File Offset: 0x001C3D5F
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveAssemble_keyword", false, null);
	}

	// Token: 0x0600497E RID: 18814 RVA: 0x001CDF94 File Offset: 0x001CC194
	public override void SetupDisplay()
	{
		base.Description = "";
		this.StatusText = "";
	}

	// Token: 0x0600497F RID: 18815 RVA: 0x001CDFAC File Offset: 0x001CC1AC
	public override void Update(float updateTime)
	{
		TwitchManager twitchManager = TwitchManager.Current;
		switch (this.GameEventState)
		{
		case ObjectiveTwitchVote.TwitchVoteStates.Start:
		{
			if (this.voteType == "" || !twitchManager.IsReady || !twitchManager.VotingManager.VotingEnabled)
			{
				base.CurrentValue = 1;
				this.Refresh();
				return;
			}
			TwitchVotingManager votingManager = twitchManager.VotingManager;
			votingManager.VoteStarted = (OnGameEventVoteAction)Delegate.Combine(votingManager.VoteStarted, new OnGameEventVoteAction(this.VoteStarted));
			twitchManager.VotingManager.QueueVote(this.voteType);
			this.GameEventState = ObjectiveTwitchVote.TwitchVoteStates.Waiting;
			return;
		}
		case ObjectiveTwitchVote.TwitchVoteStates.Waiting:
			break;
		case ObjectiveTwitchVote.TwitchVoteStates.Complete:
			base.CurrentValue = 1;
			this.Refresh();
			break;
		default:
			return;
		}
	}

	// Token: 0x06004980 RID: 18816 RVA: 0x001CE05B File Offset: 0x001CC25B
	[PublicizedFrom(EAccessModifier.Private)]
	public void VoteStarted()
	{
		if (TwitchManager.Current.VotingManager.CurrentVoteType.Name == this.voteType)
		{
			this.GameEventState = ObjectiveTwitchVote.TwitchVoteStates.Complete;
		}
	}

	// Token: 0x06004981 RID: 18817 RVA: 0x001C5CA4 File Offset: 0x001C3EA4
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		base.Complete = base.CurrentValue == 1;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x06004982 RID: 18818 RVA: 0x001CE088 File Offset: 0x001CC288
	public override BaseObjective Clone()
	{
		ObjectiveTwitchVote objectiveTwitchVote = new ObjectiveTwitchVote();
		this.CopyValues(objectiveTwitchVote);
		objectiveTwitchVote.voteType = this.voteType;
		return objectiveTwitchVote;
	}

	// Token: 0x06004983 RID: 18819 RVA: 0x001CE0AF File Offset: 0x001CC2AF
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(ObjectiveTwitchVote.PropVoteType, ref this.voteType);
	}

	// Token: 0x06004984 RID: 18820 RVA: 0x001CE0C9 File Offset: 0x001CC2C9
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("vote_type", this.voteType);
	}

	// Token: 0x04003A9E RID: 15006
	[PublicizedFrom(EAccessModifier.Protected)]
	public string voteType = "";

	// Token: 0x04003A9F RID: 15007
	[PublicizedFrom(EAccessModifier.Protected)]
	public float timeRemaining = 2f;

	// Token: 0x04003AA0 RID: 15008
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropVoteType = "vote_type";

	// Token: 0x04003AA1 RID: 15009
	[PublicizedFrom(EAccessModifier.Protected)]
	public ObjectiveTwitchVote.TwitchVoteStates GameEventState;

	// Token: 0x020009C9 RID: 2505
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum TwitchVoteStates
	{
		// Token: 0x04003AA3 RID: 15011
		Start,
		// Token: 0x04003AA4 RID: 15012
		Waiting,
		// Token: 0x04003AA5 RID: 15013
		Complete
	}
}
