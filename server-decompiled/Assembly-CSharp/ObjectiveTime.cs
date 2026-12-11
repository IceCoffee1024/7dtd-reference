using System;
using System.Collections.Generic;
using System.Globalization;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020009C3 RID: 2499
[Preserve]
public class ObjectiveTime : BaseObjective
{
	// Token: 0x170007EB RID: 2027
	// (get) Token: 0x06004941 RID: 18753 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Time;
		}
	}

	// Token: 0x170007EC RID: 2028
	// (get) Token: 0x06004942 RID: 18754 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool UpdateUI
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007ED RID: 2029
	// (get) Token: 0x06004943 RID: 18755 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool ShowInQuestLog
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007EE RID: 2030
	// (get) Token: 0x06004944 RID: 18756 RVA: 0x001CB99C File Offset: 0x001C9B9C
	public override string StatusText
	{
		get
		{
			if (this.currentTime > 0f)
			{
				return XUiM_PlayerBuffs.GetTimeString(this.currentTime);
			}
			if (base.Optional)
			{
				base.ObjectiveState = BaseObjective.ObjectiveStates.Failed;
				return Localization.Get("failed", false, null);
			}
			base.ObjectiveState = BaseObjective.ObjectiveStates.Complete;
			return Localization.Get("completed", false, null);
		}
	}

	// Token: 0x06004945 RID: 18757 RVA: 0x001CB9F1 File Offset: 0x001C9BF1
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveTime_keyword", false, null);
		this.dayLengthInSeconds = GamePrefs.GetInt(EnumGamePrefs.DayNightLength) * 60;
	}

	// Token: 0x06004946 RID: 18758 RVA: 0x001CBA15 File Offset: 0x001C9C15
	public override void SetupDisplay()
	{
		base.Description = string.Format("{0}:", this.keyword);
	}

	// Token: 0x06004947 RID: 18759 RVA: 0x001C7A49 File Offset: 0x001C5C49
	public override void AddHooks()
	{
		QuestEventManager.Current.AddObjectiveToBeUpdated(this);
	}

	// Token: 0x06004948 RID: 18760 RVA: 0x001C9AAA File Offset: 0x001C7CAA
	public override void RemoveHooks()
	{
		QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
	}

	// Token: 0x06004949 RID: 18761 RVA: 0x001CBA30 File Offset: 0x001C9C30
	public override void Refresh()
	{
		this.SetupDisplay();
		if (base.Optional)
		{
			base.Complete = this.currentTime > 0f;
		}
		else
		{
			base.Complete = this.currentTime <= 0f;
		}
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x0600494A RID: 18762 RVA: 0x001CBA8D File Offset: 0x001C9C8D
	public override void Read(PooledBinaryReader _br)
	{
		this.currentTime = (float)_br.ReadUInt16();
		this.currentValue = 1;
	}

	// Token: 0x0600494B RID: 18763 RVA: 0x001CBAA3 File Offset: 0x001C9CA3
	public override void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((ushort)this.currentTime);
	}

	// Token: 0x0600494C RID: 18764 RVA: 0x001CBAB2 File Offset: 0x001C9CB2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectiveTime objectiveTime = (ObjectiveTime)objective;
		objectiveTime.currentTime = this.currentTime;
		objectiveTime.overrideType = this.overrideType;
		objectiveTime.overrideOffset = this.overrideOffset;
	}

	// Token: 0x0600494D RID: 18765 RVA: 0x001CBAE4 File Offset: 0x001C9CE4
	public override BaseObjective Clone()
	{
		ObjectiveTime objectiveTime = new ObjectiveTime();
		this.CopyValues(objectiveTime);
		return objectiveTime;
	}

	// Token: 0x0600494E RID: 18766 RVA: 0x001CBB00 File Offset: 0x001C9D00
	public override void Update(float updateTime)
	{
		if (this.firstRun)
		{
			if (this.overrideType == ObjectiveTime.OverrideTypes.VoteTime && TwitchManager.HasInstance && TwitchManager.Current.IsVoting)
			{
				this.currentTime = TwitchManager.Current.VotingManager.VoteTimeRemaining + this.overrideOffset;
				this.firstRun = false;
				return;
			}
			if (this.Value.EqualsCaseInsensitive("day"))
			{
				this.currentTime = (float)this.dayLengthInSeconds;
			}
			else
			{
				this.currentTime = StringParsers.ParseFloat(this.Value, 0, -1, NumberStyles.Any);
			}
			this.firstRun = false;
		}
		this.currentTime -= updateTime;
		if (this.currentTime < 0f)
		{
			this.Refresh();
			base.HandleRemoveHooks();
		}
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x001CBBBF File Offset: 0x001C9DBF
	public override void HandleFailed()
	{
		this.currentTime = 0f;
		base.Complete = false;
	}

	// Token: 0x06004950 RID: 18768 RVA: 0x001CBBD3 File Offset: 0x001C9DD3
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(ObjectiveTime.PropTime, ref this.Value);
		properties.ParseEnum<ObjectiveTime.OverrideTypes>(ObjectiveTime.PropOverrideType, ref this.overrideType);
		properties.ParseFloat(ObjectiveTime.PropOverrideOffset, ref this.overrideOffset);
	}

	// Token: 0x06004951 RID: 18769 RVA: 0x001CBC10 File Offset: 0x001C9E10
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("time", this.Value);
		parameters.Add("override_type", this.overrideType);
		parameters.Add("override_offset", this.overrideOffset);
	}

	// Token: 0x04003A5F RID: 14943
	[PublicizedFrom(EAccessModifier.Private)]
	public float currentTime;

	// Token: 0x04003A60 RID: 14944
	[PublicizedFrom(EAccessModifier.Private)]
	public ObjectiveTime.OverrideTypes overrideType;

	// Token: 0x04003A61 RID: 14945
	[PublicizedFrom(EAccessModifier.Private)]
	public float overrideOffset;

	// Token: 0x04003A62 RID: 14946
	[PublicizedFrom(EAccessModifier.Private)]
	public bool firstRun = true;

	// Token: 0x04003A63 RID: 14947
	public static string PropTime = "time";

	// Token: 0x04003A64 RID: 14948
	public static string PropOverrideType = "override_type";

	// Token: 0x04003A65 RID: 14949
	public static string PropOverrideOffset = "override_offset";

	// Token: 0x04003A66 RID: 14950
	[PublicizedFrom(EAccessModifier.Private)]
	public int dayLengthInSeconds;

	// Token: 0x020009C4 RID: 2500
	[PublicizedFrom(EAccessModifier.Private)]
	public enum OverrideTypes
	{
		// Token: 0x04003A68 RID: 14952
		None,
		// Token: 0x04003A69 RID: 14953
		VoteTime
	}
}
