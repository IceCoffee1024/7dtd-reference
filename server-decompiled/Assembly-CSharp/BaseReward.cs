using System;

// Token: 0x02000A02 RID: 2562
public abstract class BaseReward
{
	// Token: 0x1700082E RID: 2094
	// (get) Token: 0x06004BD7 RID: 19415 RVA: 0x001D99B6 File Offset: 0x001D7BB6
	// (set) Token: 0x06004BD8 RID: 19416 RVA: 0x001D99BE File Offset: 0x001D7BBE
	public string ID { get; set; }

	// Token: 0x1700082F RID: 2095
	// (get) Token: 0x06004BD9 RID: 19417 RVA: 0x001D99C7 File Offset: 0x001D7BC7
	// (set) Token: 0x06004BDA RID: 19418 RVA: 0x001D99CF File Offset: 0x001D7BCF
	public string Value { get; set; }

	// Token: 0x17000830 RID: 2096
	// (get) Token: 0x06004BDB RID: 19419 RVA: 0x001D99D8 File Offset: 0x001D7BD8
	// (set) Token: 0x06004BDC RID: 19420 RVA: 0x001D99E0 File Offset: 0x001D7BE0
	public Quest OwnerQuest { get; set; }

	// Token: 0x17000831 RID: 2097
	// (get) Token: 0x06004BDD RID: 19421 RVA: 0x001D99E9 File Offset: 0x001D7BE9
	// (set) Token: 0x06004BDE RID: 19422 RVA: 0x001D9A06 File Offset: 0x001D7C06
	public string Description
	{
		get
		{
			if (!this.displaySetup)
			{
				this.SetupReward();
				this.displaySetup = true;
			}
			return this.description;
		}
		set
		{
			this.description = value;
		}
	}

	// Token: 0x17000832 RID: 2098
	// (get) Token: 0x06004BDF RID: 19423 RVA: 0x001D9A0F File Offset: 0x001D7C0F
	// (set) Token: 0x06004BE0 RID: 19424 RVA: 0x001D9A2C File Offset: 0x001D7C2C
	public string ValueText
	{
		get
		{
			if (!this.displaySetup)
			{
				this.SetupReward();
				this.displaySetup = true;
			}
			return this.valueText;
		}
		set
		{
			this.valueText = value;
		}
	}

	// Token: 0x17000833 RID: 2099
	// (get) Token: 0x06004BE1 RID: 19425 RVA: 0x001D9A35 File Offset: 0x001D7C35
	// (set) Token: 0x06004BE2 RID: 19426 RVA: 0x001D9A52 File Offset: 0x001D7C52
	public string Icon
	{
		get
		{
			if (!this.displaySetup)
			{
				this.SetupReward();
				this.displaySetup = true;
			}
			return this.icon;
		}
		set
		{
			this.icon = value;
		}
	}

	// Token: 0x17000834 RID: 2100
	// (get) Token: 0x06004BE3 RID: 19427 RVA: 0x001D9A5B File Offset: 0x001D7C5B
	// (set) Token: 0x06004BE4 RID: 19428 RVA: 0x001D9A63 File Offset: 0x001D7C63
	public string IconAtlas { get; set; }

	// Token: 0x17000835 RID: 2101
	// (get) Token: 0x06004BE5 RID: 19429 RVA: 0x001D9A6C File Offset: 0x001D7C6C
	// (set) Token: 0x06004BE6 RID: 19430 RVA: 0x001D9A74 File Offset: 0x001D7C74
	public bool HiddenReward { get; set; }

	// Token: 0x17000836 RID: 2102
	// (get) Token: 0x06004BE7 RID: 19431 RVA: 0x001D9A7D File Offset: 0x001D7C7D
	// (set) Token: 0x06004BE8 RID: 19432 RVA: 0x001D9A85 File Offset: 0x001D7C85
	public bool Optional { get; set; }

	// Token: 0x17000837 RID: 2103
	// (get) Token: 0x06004BE9 RID: 19433 RVA: 0x001D9A8E File Offset: 0x001D7C8E
	// (set) Token: 0x06004BEA RID: 19434 RVA: 0x001D9A96 File Offset: 0x001D7C96
	public bool isChosenReward { get; set; }

	// Token: 0x17000838 RID: 2104
	// (get) Token: 0x06004BEB RID: 19435 RVA: 0x001D9A9F File Offset: 0x001D7C9F
	// (set) Token: 0x06004BEC RID: 19436 RVA: 0x001D9AA7 File Offset: 0x001D7CA7
	public bool isChainReward { get; set; }

	// Token: 0x17000839 RID: 2105
	// (get) Token: 0x06004BED RID: 19437 RVA: 0x001D9AB0 File Offset: 0x001D7CB0
	// (set) Token: 0x06004BEE RID: 19438 RVA: 0x001D9AB8 File Offset: 0x001D7CB8
	public bool isFixedLocation { get; set; }

	// Token: 0x1700083A RID: 2106
	// (get) Token: 0x06004BEF RID: 19439 RVA: 0x001D9AC1 File Offset: 0x001D7CC1
	// (set) Token: 0x06004BF0 RID: 19440 RVA: 0x001D9AC9 File Offset: 0x001D7CC9
	public BaseReward.ReceiveStages ReceiveStage { get; set; }

	// Token: 0x1700083B RID: 2107
	// (get) Token: 0x06004BF1 RID: 19441 RVA: 0x001D9AD2 File Offset: 0x001D7CD2
	// (set) Token: 0x06004BF2 RID: 19442 RVA: 0x001D9ADA File Offset: 0x001D7CDA
	public byte RewardIndex { get; set; }

	// Token: 0x06004BF3 RID: 19443 RVA: 0x001D9AE4 File Offset: 0x001D7CE4
	public BaseReward()
	{
		this.IconAtlas = "UIAtlas";
		this.ReceiveStage = BaseReward.ReceiveStages.QuestCompletion;
		this.isFixedLocation = false;
	}

	// Token: 0x06004BF4 RID: 19444 RVA: 0x001D9B34 File Offset: 0x001D7D34
	[PublicizedFrom(EAccessModifier.Protected)]
	public void CopyValues(BaseReward reward)
	{
		reward.ID = this.ID;
		reward.Value = this.Value;
		reward.ReceiveStage = this.ReceiveStage;
		reward.HiddenReward = this.HiddenReward;
		reward.Optional = this.Optional;
		reward.isChosenReward = this.isChosenReward;
		reward.isChainReward = this.isChainReward;
		reward.isFixedLocation = this.isFixedLocation;
		reward.RewardIndex = this.RewardIndex;
	}

	// Token: 0x06004BF5 RID: 19445 RVA: 0x001D9BAD File Offset: 0x001D7DAD
	public virtual void HandleVariables()
	{
		this.ID = this.OwnerQuest.ParseVariable(this.ID);
		this.Value = this.OwnerQuest.ParseVariable(this.Value);
	}

	// Token: 0x06004BF6 RID: 19446 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupReward()
	{
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void GiveReward(EntityPlayer player)
	{
	}

	// Token: 0x06004BF8 RID: 19448 RVA: 0x001D9BDD File Offset: 0x001D7DDD
	public void GiveReward()
	{
		this.GiveReward(this.OwnerQuest.OwnerJournal.OwnerPlayer);
	}

	// Token: 0x06004BF9 RID: 19449 RVA: 0x001D9BF5 File Offset: 0x001D7DF5
	public virtual ItemStack GetRewardItem()
	{
		return ItemStack.Empty;
	}

	// Token: 0x06004BFA RID: 19450 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual BaseReward Clone()
	{
		return null;
	}

	// Token: 0x06004BFB RID: 19451 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupGlobalRewardSettings()
	{
	}

	// Token: 0x06004BFC RID: 19452 RVA: 0x001D9BFC File Offset: 0x001D7DFC
	public virtual void Read(PooledBinaryReader _br)
	{
		this.RewardIndex = _br.ReadByte();
	}

	// Token: 0x06004BFD RID: 19453 RVA: 0x001D9C0A File Offset: 0x001D7E0A
	public virtual void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(this.RewardIndex);
	}

	// Token: 0x06004BFE RID: 19454 RVA: 0x001D9C18 File Offset: 0x001D7E18
	public virtual void ParseProperties(DynamicProperties properties)
	{
		if (properties.Values.ContainsKey(BaseReward.PropID))
		{
			this.ID = properties.Values[BaseReward.PropID];
		}
		if (properties.Values.ContainsKey(BaseReward.PropValue))
		{
			this.Value = properties.Values[BaseReward.PropValue];
		}
		if (properties.Values.ContainsKey(BaseReward.PropReceiveStage))
		{
			string text = properties.Values[BaseReward.PropReceiveStage];
			if (!(text == "start"))
			{
				if (!(text == "complete"))
				{
					if (text == "aftercomplete")
					{
						this.ReceiveStage = BaseReward.ReceiveStages.AfterCompleteNotification;
					}
				}
				else
				{
					this.ReceiveStage = BaseReward.ReceiveStages.QuestCompletion;
				}
			}
			else
			{
				this.ReceiveStage = BaseReward.ReceiveStages.QuestStart;
			}
		}
		if (properties.Values.ContainsKey(BaseReward.PropOptional))
		{
			bool flag;
			StringParsers.TryParseBool(properties.Values[BaseReward.PropOptional], out flag);
			this.Optional = flag;
		}
		if (properties.Values.ContainsKey(BaseReward.PropHidden))
		{
			bool flag2;
			StringParsers.TryParseBool(properties.Values[BaseReward.PropHidden], out flag2);
			this.HiddenReward = flag2;
		}
		if (properties.Values.ContainsKey(BaseReward.PropIsChosen))
		{
			bool flag3;
			StringParsers.TryParseBool(properties.Values[BaseReward.PropIsChosen], out flag3);
			this.isChosenReward = flag3;
		}
		if (properties.Values.ContainsKey(BaseReward.PropIsFixed))
		{
			bool flag4;
			StringParsers.TryParseBool(properties.Values[BaseReward.PropIsFixed], out flag4);
			this.isFixedLocation = flag4;
		}
		if (properties.Values.ContainsKey(BaseReward.PropIsChain))
		{
			bool flag5;
			StringParsers.TryParseBool(properties.Values[BaseReward.PropIsChain], out flag5);
			this.isChainReward = flag5;
		}
	}

	// Token: 0x06004BFF RID: 19455 RVA: 0x00032197 File Offset: 0x00030397
	public virtual string GetRewardText()
	{
		return "";
	}

	// Token: 0x04003BE1 RID: 15329
	[PublicizedFrom(EAccessModifier.Private)]
	public bool displaySetup;

	// Token: 0x04003BE2 RID: 15330
	[PublicizedFrom(EAccessModifier.Private)]
	public string description = "";

	// Token: 0x04003BE3 RID: 15331
	[PublicizedFrom(EAccessModifier.Private)]
	public string valueText = "";

	// Token: 0x04003BE4 RID: 15332
	[PublicizedFrom(EAccessModifier.Private)]
	public string icon = "";

	// Token: 0x04003BF0 RID: 15344
	public static string PropID = "id";

	// Token: 0x04003BF1 RID: 15345
	public static string PropValue = "value";

	// Token: 0x04003BF2 RID: 15346
	public static string PropOptional = "optional";

	// Token: 0x04003BF3 RID: 15347
	public static string PropReceiveStage = "stage";

	// Token: 0x04003BF4 RID: 15348
	public static string PropHidden = "hidden";

	// Token: 0x04003BF5 RID: 15349
	public static string PropIsChosen = "ischosen";

	// Token: 0x04003BF6 RID: 15350
	public static string PropIsChain = "chainreward";

	// Token: 0x04003BF7 RID: 15351
	public static string PropIsFixed = "isfixed";

	// Token: 0x02000A03 RID: 2563
	public enum RewardTypes
	{
		// Token: 0x04003BF9 RID: 15353
		Exp,
		// Token: 0x04003BFA RID: 15354
		Item,
		// Token: 0x04003BFB RID: 15355
		Level,
		// Token: 0x04003BFC RID: 15356
		Quest,
		// Token: 0x04003BFD RID: 15357
		Recipe,
		// Token: 0x04003BFE RID: 15358
		ShowTip,
		// Token: 0x04003BFF RID: 15359
		Skill,
		// Token: 0x04003C00 RID: 15360
		SkillPoints
	}

	// Token: 0x02000A04 RID: 2564
	public enum ReceiveStages
	{
		// Token: 0x04003C02 RID: 15362
		QuestStart,
		// Token: 0x04003C03 RID: 15363
		QuestCompletion,
		// Token: 0x04003C04 RID: 15364
		AfterCompleteNotification
	}
}
