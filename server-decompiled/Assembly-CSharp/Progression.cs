using System;
using System.Collections.Generic;
using System.IO;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine;

// Token: 0x02000AE7 RID: 2791
public class Progression
{
	// Token: 0x06005305 RID: 21253 RVA: 0x001FE198 File Offset: 0x001FC398
	public Progression()
	{
		this.ExpToNextLevel = this.getExpForLevel((float)(this.Level + 1));
	}

	// Token: 0x06005306 RID: 21254 RVA: 0x001FE204 File Offset: 0x001FC404
	public Progression(EntityAlive _parent)
	{
		this.parent = _parent;
		this.ExpToNextLevel = this.getExpForLevel((float)(this.Level + 1));
		this.SetupData();
	}

	// Token: 0x06005307 RID: 21255 RVA: 0x001FE27C File Offset: 0x001FC47C
	public Dictionary<int, ProgressionValue> GetDict()
	{
		return this.ProgressionValues.Dict;
	}

	// Token: 0x06005308 RID: 21256 RVA: 0x001FE289 File Offset: 0x001FC489
	public static int CalcId(string _name)
	{
		return Progression.ProgressionNameIds.Add(_name);
	}

	// Token: 0x06005309 RID: 21257 RVA: 0x001FE296 File Offset: 0x001FC496
	public ProgressionValue GetProgressionValue(int _id)
	{
		return this.ProgressionValues.Get(_id);
	}

	// Token: 0x0600530A RID: 21258 RVA: 0x001FE2A4 File Offset: 0x001FC4A4
	[PublicizedFrom(EAccessModifier.Protected)]
	public float getLevelFloat()
	{
		return (float)this.Level + (1f - (float)this.ExpToNextLevel / (float)this.GetExpForNextLevel());
	}

	// Token: 0x0600530B RID: 21259 RVA: 0x001FE2C3 File Offset: 0x001FC4C3
	[PublicizedFrom(EAccessModifier.Protected)]
	public int getExpForLevel(float _level)
	{
		return (int)Math.Min((float)Progression.BaseExpToLevel * Mathf.Pow(Progression.ExpMultiplier, _level), 2.1474836E+09f);
	}

	// Token: 0x0600530C RID: 21260 RVA: 0x001FE2E2 File Offset: 0x001FC4E2
	public int GetLevel()
	{
		return this.Level;
	}

	// Token: 0x0600530D RID: 21261 RVA: 0x001FE2EA File Offset: 0x001FC4EA
	public int GetExpForNextLevel()
	{
		return this.getExpForLevel((float)Mathf.Clamp(this.Level + 1, 0, Progression.ClampExpCostAtLevel));
	}

	// Token: 0x0600530E RID: 21262 RVA: 0x001FE306 File Offset: 0x001FC506
	public float GetLevelProgressPercentage()
	{
		return this.getLevelFloat() - (float)this.Level;
	}

	// Token: 0x0600530F RID: 21263 RVA: 0x001FE318 File Offset: 0x001FC518
	public void ModifyValue(PassiveEffects _effect, ref float _baseVal, ref float _percVal, FastTags<TagGroup.Global> _tags)
	{
		if (_effect == PassiveEffects.AttributeLevel)
		{
			return;
		}
		if (_effect == PassiveEffects.SkillLevel)
		{
			return;
		}
		if (_effect == PassiveEffects.PerkLevel)
		{
			return;
		}
		List<ProgressionValue> list;
		if (this.passiveEffects.TryGetValue(_effect, out list))
		{
			for (int i = 0; i < list.Count; i++)
			{
				ProgressionValue progressionValue = list[i];
				ProgressionClass progressionClass = progressionValue.ProgressionClass;
				if (progressionClass != null)
				{
					progressionClass.ModifyValue(this.parent, progressionValue, _effect, ref _baseVal, ref _percVal, _tags);
				}
			}
		}
	}

	// Token: 0x06005310 RID: 21264 RVA: 0x001FE37C File Offset: 0x001FC57C
	public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, PassiveEffects _effect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> _tags)
	{
		if (_effect == PassiveEffects.AttributeLevel)
		{
			return;
		}
		if (_effect == PassiveEffects.SkillLevel)
		{
			return;
		}
		if (_effect == PassiveEffects.PerkLevel)
		{
			return;
		}
		for (int i = 0; i < this.ProgressionValueQuickList.Count; i++)
		{
			ProgressionValue progressionValue = this.ProgressionValueQuickList[i];
			if (progressionValue != null)
			{
				ProgressionClass progressionClass = progressionValue.ProgressionClass;
				if (progressionClass != null && progressionClass.Effects != null && progressionClass.Effects.PassivesIndex != null && progressionClass.Effects.PassivesIndex.Contains(_effect))
				{
					progressionClass.GetModifiedValueData(_modValueSources, _sourceType, this.parent, progressionValue, _effect, ref _base_val, ref _perc_val, _tags);
				}
			}
		}
	}

	// Token: 0x06005311 RID: 21265 RVA: 0x001FE40C File Offset: 0x001FC60C
	public void Update()
	{
		if (this.timer <= 0f)
		{
			this.FireEvent(MinEventTypes.onSelfProgressionUpdate, this.parent.MinEventContext);
			this.timer = 1f;
		}
		else
		{
			this.timer -= Time.deltaTime;
		}
		this.parent.Buffs.SetCustomVar("_expdeficit", (float)this.ExpDeficit, true, CVarOperation.set, false);
	}

	// Token: 0x06005312 RID: 21266 RVA: 0x001FE478 File Offset: 0x001FC678
	public void FireEvent(MinEventTypes _eventType, MinEventParams _params)
	{
		if (this.eventList == null)
		{
			return;
		}
		for (int i = 0; i < this.eventList.Count; i++)
		{
			ProgressionValue progressionValue = this.eventList[i];
			ProgressionClass progressionClass = progressionValue.ProgressionClass;
			_params.ProgressionValue = progressionValue;
			progressionClass.FireEvent(_eventType, _params);
		}
	}

	// Token: 0x06005313 RID: 21267 RVA: 0x001FE4C8 File Offset: 0x001FC6C8
	public int AddLevelExp(int _exp, string _cvarXPName = "_xpOther", Progression.XPTypes _xpType = Progression.XPTypes.Other, bool useBonus = true, bool notifyUI = true, int _instigatorID = -1, ItemValue _itemValue = null)
	{
		if (this.parent as EntityPlayer == null)
		{
			return _exp;
		}
		this.parent.MinEventContext.Instigator = ((_instigatorID == -1) ? null : (this.parent.world.GetEntity(_instigatorID) as EntityAlive));
		float num = (float)_exp;
		if (useBonus)
		{
			if (this.xpFastTags == null)
			{
				this.xpFastTags = new FastTags<TagGroup.Global>[11];
				for (int i = 0; i < 11; i++)
				{
					this.xpFastTags[i] = FastTags<TagGroup.Global>.Parse(((Progression.XPTypes)i).ToStringCached<Progression.XPTypes>());
				}
			}
			num *= Progression.XPGain;
			PassiveEffects passiveEffects = PassiveEffects.PlayerExpGain;
			float num2 = num;
			EntityAlive entityAlive = this.parent;
			FastTags<TagGroup.Global> fastTags = this.xpFastTags[(int)_xpType];
			num = EffectManager.GetValue(passiveEffects, _itemValue, num2, entityAlive, null, fastTags, true, true, true, true, true, 1, true, false);
		}
		if (num > 214748370f)
		{
			num = 214748370f;
		}
		if (_xpType != Progression.XPTypes.Debug)
		{
			GameSparksCollector.IncrementCounter(GameSparksCollector.GSDataKey.XpEarnedBy, _xpType.ToStringCached<Progression.XPTypes>(), num, true, GameSparksCollector.GSDataCollection.SessionUpdates);
		}
		int level = this.Level;
		int skillPoints = this.SkillPoints;
		EntityPlayerLocal entityPlayerLocal = this.parent as EntityPlayerLocal;
		if (entityPlayerLocal && (Progression.ShowXPType == Progression.ShowXPTypes.All || Progression.ShowXPType == Progression.ShowXPTypes.NotificationsOnly))
		{
			entityPlayerLocal.PlayerUI.xui.CollectedItemList.AddIconNotification("ui_game_symbol_xp", (int)num, false);
		}
		this.AddLevelExpRecursive((int)num, _cvarXPName, notifyUI);
		if (this.Level != level)
		{
			Log.Out("{0} made level {1} (was {2}), exp for next level {3}", new object[]
			{
				this.parent.EntityName,
				this.Level,
				level,
				this.ExpToNextLevel
			});
			if (entityPlayerLocal && !Helper.IsEditingOrPlaytesting())
			{
				PlayerSkillPointEventData playerSkillPointEventData = new PlayerSkillPointEventData
				{
					ServerId = Helper.GetServerId(),
					SaveId = Helper.GetSaveId(),
					TransactionTimestamp = DateTime.UtcNow.ToString("O"),
					ElapsedTime = (int)(entityPlayerLocal.totalTimePlayed * 60f),
					PlayerLevel = this.Level,
					InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
					TransactionType = "Earn",
					Amount = this.SkillPoints - skillPoints,
					BalanceBefore = skillPoints,
					BalanceAfter = this.SkillPoints,
					TotalSpent = this.GetAllTimeSkillPointSpent(),
					SPSource = "character_level_up",
					SPTarget = null,
					SPTargetDetail = null,
					SPTargerLevel = null
				};
				ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerSkillPointEventData);
			}
		}
		return (int)num;
	}

	// Token: 0x06005314 RID: 21268 RVA: 0x000027FC File Offset: 0x000009FC
	public void OnDeath()
	{
	}

	// Token: 0x06005315 RID: 21269 RVA: 0x001FE75C File Offset: 0x001FC95C
	public void AddXPDeficit()
	{
		if (Progression.XPGain == 0f)
		{
			return;
		}
		this.ExpDeficit += (int)((float)this.GetExpForNextLevel() * EffectManager.GetValue(PassiveEffects.ExpDeficitPerDeathPercentage, null, 0.1f, this.parent, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false));
		this.ExpDeficit = Mathf.Clamp(this.ExpDeficit, 0, (int)((float)this.GetExpForNextLevel() * EffectManager.GetValue(PassiveEffects.ExpDeficitMaxPercentage, null, 0.5f, this.parent, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false)));
		this.ExpDeficitGained = true;
	}

	// Token: 0x06005316 RID: 21270 RVA: 0x001FE7F8 File Offset: 0x001FC9F8
	public void OnRespawnFromDeath()
	{
		if (!this.ExpDeficitGained)
		{
			return;
		}
		EntityPlayerLocal entityPlayerLocal = this.parent as EntityPlayerLocal;
		if (this.ExpDeficit == (int)((float)this.GetExpForNextLevel() * EffectManager.GetValue(PassiveEffects.ExpDeficitMaxPercentage, null, 0.5f, this.parent, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false)))
		{
			GameManager.ShowTooltip(entityPlayerLocal, Localization.Get("ttResurrectMaxXPLost", false, null), false, false, 0f);
		}
		else
		{
			GameManager.ShowTooltip(entityPlayerLocal, string.Format(Localization.Get("ttResurrectXPLost", false, null), EffectManager.GetValue(PassiveEffects.ExpDeficitPerDeathPercentage, null, 0.1f, this.parent, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false) * 100f), false, false, 0f);
		}
		this.ExpDeficitGained = false;
	}

	// Token: 0x06005317 RID: 21271 RVA: 0x001FE8C0 File Offset: 0x001FCAC0
	[PublicizedFrom(EAccessModifier.Private)]
	public void AddLevelExpRecursive(int exp, string _cvarXPName, bool notifyUI = true)
	{
		if (this.Level >= Progression.MaxLevel)
		{
			this.Level = Progression.MaxLevel;
			return;
		}
		this.parent.Buffs.IncrementCustomVar(_cvarXPName, (float)exp);
		int num;
		if (this.ExpDeficit > 0)
		{
			num = exp - this.ExpDeficit;
			this.ExpDeficit -= exp;
			this.ExpDeficit = Mathf.Clamp(this.ExpDeficit, 0, (int)((float)this.GetExpForNextLevel() * EffectManager.GetValue(PassiveEffects.ExpDeficitMaxPercentage, null, 0.5f, this.parent, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false)));
		}
		else
		{
			num = exp - this.ExpToNextLevel;
			this.ExpToNextLevel -= exp;
		}
		EntityPlayerLocal entityPlayerLocal = this.parent as EntityPlayerLocal;
		if (this.ExpDeficit <= 0)
		{
			int level = this.Level;
			if (this.ExpToNextLevel <= 0)
			{
				this.Level++;
				if (this.Level % Progression.SkillPointsGainRate == 0)
				{
					if (Progression.SkillPointMultiplier == 0f)
					{
						this.SkillPoints += Progression.SkillPointsPerLevel;
					}
					else
					{
						this.SkillPoints += (int)Math.Min((float)Progression.SkillPointsPerLevel * Mathf.Pow(Progression.SkillPointMultiplier, (float)this.Level), 2.1474836E+09f);
					}
				}
				if (entityPlayerLocal)
				{
					GameSparksCollector.PlayerLevelUp(entityPlayerLocal, this.Level);
				}
				this.ExpToNextLevel = this.GetExpForNextLevel();
			}
			if ((this.ExpToNextLevel > num || this.Level == Progression.MaxLevel) && level != this.Level && entityPlayerLocal && notifyUI)
			{
				GameManager.ShowTooltip(entityPlayerLocal, string.Format(Localization.Get("ttLevelUp", false, null), this.Level.ToString(), this.SkillPoints), string.Empty, "levelupplayer", null, false, false, 0f);
			}
		}
		if (num > 0)
		{
			this.AddLevelExpRecursive(num, _cvarXPName, true);
		}
	}

	// Token: 0x06005318 RID: 21272 RVA: 0x001FEAA0 File Offset: 0x001FCCA0
	public void SpendSkillPoints(int _points, string _progressionName)
	{
		ProgressionValue progressionValue = this.GetProgressionValue(_progressionName);
		int skillPoints = this.SkillPoints;
		if (progressionValue != null && progressionValue.ProgressionClass.CurrencyType == ProgressionCurrencyType.SP)
		{
			this.addProgressionCurrency(_points, progressionValue);
		}
		EntityPlayerLocal entityPlayerLocal = this.parent as EntityPlayerLocal;
		if (entityPlayerLocal && !Helper.IsEditingOrPlaytesting())
		{
			PlayerSkillPointEventData playerSkillPointEventData = new PlayerSkillPointEventData
			{
				ServerId = Helper.GetServerId(),
				SaveId = Helper.GetSaveId(),
				TransactionTimestamp = DateTime.UtcNow.ToString("O"),
				ElapsedTime = (int)(entityPlayerLocal.totalTimePlayed * 60f),
				PlayerLevel = this.Level,
				InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
				TransactionType = "Earn",
				Amount = _points,
				BalanceBefore = skillPoints,
				BalanceAfter = this.SkillPoints,
				TotalSpent = this.GetAllTimeSkillPointSpent(),
				SPSource = null,
				SPTarget = "perk_purchase",
				SPTargetDetail = _progressionName,
				SPTargerLevel = new int?(progressionValue.Level)
			};
			ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerSkillPointEventData);
		}
	}

	// Token: 0x06005319 RID: 21273 RVA: 0x001FEBCF File Offset: 0x001FCDCF
	public ProgressionValue GetProgressionValue(string _progressionName)
	{
		return this.ProgressionValues.Get(_progressionName);
	}

	// Token: 0x0600531A RID: 21274 RVA: 0x001FEBE0 File Offset: 0x001FCDE0
	public void GetPerkList(List<ProgressionValue> perkList, string _skillName)
	{
		perkList.Clear();
		for (int i = 0; i < this.ProgressionValueQuickList.Count; i++)
		{
			ProgressionValue progressionValue = this.ProgressionValueQuickList[i];
			if ((progressionValue.ProgressionClass.Type == ProgressionType.Perk || progressionValue.ProgressionClass.Type == ProgressionType.Book) && progressionValue.ProgressionClass.Parent.Name == _skillName)
			{
				perkList.Add(progressionValue);
			}
		}
	}

	// Token: 0x0600531B RID: 21275 RVA: 0x001FEC54 File Offset: 0x001FCE54
	[PublicizedFrom(EAccessModifier.Private)]
	public void addProgressionCurrency(int _currencyAmount, ProgressionValue _pv)
	{
		if (_pv == null)
		{
			return;
		}
		ProgressionClass progressionClass = _pv.ProgressionClass;
		if (_pv.Level >= progressionClass.MaxLevel)
		{
			if (_pv.Level > progressionClass.MaxLevel)
			{
				_pv.Level = progressionClass.MaxLevel;
			}
			return;
		}
		if (progressionClass.Type == ProgressionType.Skill)
		{
			_currencyAmount = (int)EffectManager.GetValue(PassiveEffects.SkillExpGain, null, (float)_currencyAmount, this.parent, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false);
		}
		int num = _currencyAmount - _pv.CostForNextLevel;
		_pv.CostForNextLevel -= _currencyAmount;
		if (_pv.CostForNextLevel <= 0)
		{
			int level = _pv.Level;
			_pv.Level = level + 1;
			_pv.CostForNextLevel = progressionClass.CalculatedCostForLevel(_pv.Level + 1);
		}
		if (num > 0)
		{
			this.addProgressionCurrency(num, _pv);
		}
	}

	// Token: 0x0600531C RID: 21276 RVA: 0x001FED14 File Offset: 0x001FCF14
	public byte[] ToBytes(bool _IsNetwork = false)
	{
		byte[] array = null;
		using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(true))
		{
			MemoryStream memoryStream = new MemoryStream();
			pooledBinaryWriter.SetBaseStream(memoryStream);
			this.Write(pooledBinaryWriter, _IsNetwork);
			array = memoryStream.ToArray();
			memoryStream.Dispose();
		}
		return array;
	}

	// Token: 0x0600531D RID: 21277 RVA: 0x001FED70 File Offset: 0x001FCF70
	public void Write(BinaryWriter _bw, bool _IsNetwork = false)
	{
		_bw.Write(3);
		_bw.Write((ushort)this.Level);
		_bw.Write(this.ExpToNextLevel);
		_bw.Write((ushort)this.SkillPoints);
		int count = this.ProgressionValues.Count;
		_bw.Write(count);
		foreach (KeyValuePair<int, ProgressionValue> keyValuePair in this.ProgressionValues.Dict)
		{
			keyValuePair.Value.Write(_bw, _IsNetwork);
		}
		_bw.Write(this.ExpDeficit);
	}

	// Token: 0x0600531E RID: 21278 RVA: 0x001FEE1C File Offset: 0x001FD01C
	public static Progression FromBytes(byte[] data, EntityAlive _parent)
	{
		Progression progression = null;
		try
		{
			using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
			{
				MemoryStream memoryStream = new MemoryStream(data);
				pooledBinaryReader.SetBaseStream(memoryStream);
				progression = Progression.Read(pooledBinaryReader, _parent);
				memoryStream.Dispose();
			}
		}
		catch
		{
			progression = null;
		}
		return progression;
	}

	// Token: 0x0600531F RID: 21279 RVA: 0x001FEE84 File Offset: 0x001FD084
	public static Progression Read(BinaryReader _br, EntityAlive _parent)
	{
		Progression progression = _parent.Progression;
		if (progression == null)
		{
			Log.Warning("Progression Read {0}, new", new object[] { _parent });
			progression = new Progression(_parent);
			_parent.Progression = progression;
		}
		byte b = _br.ReadByte();
		progression.Level = (int)_br.ReadUInt16();
		progression.ExpToNextLevel = _br.ReadInt32();
		progression.SkillPoints = (int)_br.ReadUInt16();
		int num = _br.ReadInt32();
		ProgressionValue progressionValue = new ProgressionValue();
		for (int i = 0; i < num; i++)
		{
			progressionValue.Read(_br);
			if (Progression.ProgressionClasses.ContainsKey(progressionValue.Name))
			{
				ProgressionValue progressionValue2 = progression.ProgressionValues.Get(progressionValue.Name);
				if (progressionValue2 != null)
				{
					progressionValue2.CopyFrom(progressionValue);
				}
				else
				{
					Log.Error("ProgressionValues missing " + progressionValue.Name);
					progressionValue2 = new ProgressionValue();
					progressionValue2.CopyFrom(progressionValue);
					progression.ProgressionValues.Add(progressionValue.Name, progressionValue2);
				}
			}
		}
		if (b > 2)
		{
			progression.ExpDeficit = _br.ReadInt32();
		}
		progression.SetupData();
		return progression;
	}

	// Token: 0x06005320 RID: 21280 RVA: 0x001FEF90 File Offset: 0x001FD190
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetupData()
	{
		foreach (KeyValuePair<string, ProgressionClass> keyValuePair in Progression.ProgressionClasses)
		{
			string name = keyValuePair.Value.Name;
			if (!this.ProgressionValues.Contains(name))
			{
				ProgressionValue progressionValue = new ProgressionValue(name)
				{
					Level = keyValuePair.Value.MinLevel,
					CostForNextLevel = keyValuePair.Value.CalculatedCostForLevel(this.Level + 1)
				};
				this.ProgressionValues.Add(name, progressionValue);
			}
		}
		this.ProgressionValueQuickList.Clear();
		foreach (KeyValuePair<int, ProgressionValue> keyValuePair2 in this.ProgressionValues.Dict)
		{
			this.ProgressionValueQuickList.Add(keyValuePair2.Value);
		}
		this.eventList.Clear();
		this.passiveEffects.Clear();
		for (int i = 0; i < this.ProgressionValueQuickList.Count; i++)
		{
			ProgressionValue progressionValue2 = this.ProgressionValueQuickList[i];
			ProgressionClass progressionClass = progressionValue2.ProgressionClass;
			if (progressionClass.HasEvents())
			{
				this.eventList.Add(progressionValue2);
			}
			MinEffectController effects = progressionClass.Effects;
			if (effects != null)
			{
				HashSet<PassiveEffects> passivesIndex = effects.PassivesIndex;
				if (passivesIndex != null)
				{
					foreach (PassiveEffects passiveEffects in passivesIndex)
					{
						List<ProgressionValue> list;
						if (!this.passiveEffects.TryGetValue(passiveEffects, out list))
						{
							list = new List<ProgressionValue>();
							this.passiveEffects.Add(passiveEffects, list);
						}
						list.Add(progressionValue2);
					}
				}
			}
		}
	}

	// Token: 0x06005321 RID: 21281 RVA: 0x001FF178 File Offset: 0x001FD378
	public void ClearProgressionClassLinks()
	{
		if (this.ProgressionValueQuickList == null)
		{
			return;
		}
		foreach (ProgressionValue progressionValue in this.ProgressionValueQuickList)
		{
			if (progressionValue != null)
			{
				progressionValue.ClearProgressionClassLink();
			}
		}
		this.SetupData();
	}

	// Token: 0x06005322 RID: 21282 RVA: 0x001FF1E0 File Offset: 0x001FD3E0
	public static void Cleanup()
	{
		if (Progression.ProgressionClasses != null)
		{
			Progression.ProgressionClasses.Clear();
		}
	}

	// Token: 0x06005323 RID: 21283 RVA: 0x001FF1F4 File Offset: 0x001FD3F4
	public void ResetProgression(bool _resetSkills = true, bool _resetBooks = false, bool _resetCrafting = false, string _source = null)
	{
		int num = 0;
		int i = 0;
		while (i < this.ProgressionValueQuickList.Count)
		{
			ProgressionValue progressionValue = this.ProgressionValueQuickList[i];
			ProgressionClass progressionClass = progressionValue.ProgressionClass;
			if (!progressionClass.IsBook)
			{
				goto IL_0039;
			}
			if (_resetBooks)
			{
				progressionValue.Level = 0;
				goto IL_0039;
			}
			IL_01DB:
			i++;
			continue;
			IL_0039:
			if (progressionClass.IsCrafting)
			{
				if (!_resetCrafting)
				{
					goto IL_01DB;
				}
				progressionValue.Level = 1;
			}
			if (!_resetSkills)
			{
				goto IL_01DB;
			}
			if (progressionClass.IsAttribute)
			{
				if (progressionValue.Level > 1)
				{
					for (int j = 2; j <= progressionValue.Level; j++)
					{
						num += progressionClass.CalculatedCostForLevel(j);
					}
					progressionValue.Level = 1;
					goto IL_01DB;
				}
				goto IL_01DB;
			}
			else
			{
				if (!progressionClass.IsPerk || progressionValue.Level <= 0)
				{
					goto IL_01DB;
				}
				for (int k = 1; k <= progressionValue.Level; k++)
				{
					num += progressionClass.CalculatedCostForLevel(k);
				}
				progressionValue.Level = 0;
				if (!Helper.IsEditingOrPlaytesting())
				{
					EntityPlayerLocal entityPlayerLocal = this.parent as EntityPlayerLocal;
					PlayerPerkProgressionEventData playerPerkProgressionEventData = new PlayerPerkProgressionEventData
					{
						ServerId = Helper.GetServerId(),
						SaveId = Helper.GetSaveId(),
						ProgressionEventTS = DateTime.UtcNow.ToString("O"),
						ElapsedTime = (int)(entityPlayerLocal.totalTimePlayed * 60f),
						InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
						PlayerLevel = entityPlayerLocal.Progression.Level,
						PerkSection = progressionClass.Parent.ParentName,
						PerkSubSection = null,
						PerkParent = progressionClass.ParentName,
						PerkName = progressionClass.Name,
						ChangeType = "Unlearn",
						ChangeSource = (_source ?? (entityPlayerLocal.IsDead() ? "PlayerPermaDeath" : "DrinkJarGrandpasForgettingElixir"))
					};
					ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerPerkProgressionEventData);
					goto IL_01DB;
				}
				break;
			}
		}
		EntityPlayerLocal entityPlayerLocal2 = this.parent as EntityPlayerLocal;
		if (entityPlayerLocal2 != null)
		{
			entityPlayerLocal2.PlayerUI.xui.Recipes.RefreshTrackedRecipe();
		}
		EntityPlayerLocal entityPlayerLocal3 = this.parent as EntityPlayerLocal;
		int skillPoints = this.SkillPoints;
		this.SkillPoints += num;
		if (entityPlayerLocal3 && !Helper.IsEditingOrPlaytesting() && num != 0)
		{
			PlayerSkillPointEventData playerSkillPointEventData = new PlayerSkillPointEventData
			{
				ServerId = Helper.GetServerId(),
				SaveId = Helper.GetSaveId(),
				TransactionTimestamp = DateTime.UtcNow.ToString("O"),
				ElapsedTime = (int)(entityPlayerLocal3.totalTimePlayed * 60f),
				PlayerLevel = entityPlayerLocal3.Progression.Level,
				InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
				TransactionType = "Refund",
				Amount = num,
				BalanceBefore = skillPoints,
				BalanceAfter = this.SkillPoints,
				TotalSpent = this.GetAllTimeSkillPointSpent(),
				SPSource = (_source ?? (entityPlayerLocal3.IsDead() ? "PlayerPermaDeath" : "DrinkJarGrandpasForgettingElixir")),
				SPTarget = null,
				SPTargetDetail = null,
				SPTargerLevel = null
			};
			ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerSkillPointEventData);
		}
	}

	// Token: 0x06005324 RID: 21284 RVA: 0x001FF548 File Offset: 0x001FD748
	public void RefreshPerks(string attribute)
	{
		for (int i = 0; i < this.ProgressionValueQuickList.Count; i++)
		{
			ProgressionValue progressionValue = this.ProgressionValueQuickList[i];
			ProgressionClass progressionClass = progressionValue.ProgressionClass;
			if (progressionClass.IsPerk && (attribute == "" || attribute.EqualsCaseInsensitive(progressionClass.ParentName)))
			{
				progressionValue.CalculatedLevel(this.parent);
			}
		}
	}

	// Token: 0x06005325 RID: 21285 RVA: 0x001FF5B0 File Offset: 0x001FD7B0
	public void UpdateForSandbox()
	{
		foreach (ProgressionClass progressionClass in Progression.ProgressionClasses.Values)
		{
			if (progressionClass.DisplayDataList != null)
			{
				progressionClass.UpdateForSandbox();
			}
		}
	}

	// Token: 0x06005326 RID: 21286 RVA: 0x001FF610 File Offset: 0x001FD810
	public int GetAllTimeSkillPointSpent()
	{
		int num = 0;
		for (int i = 0; i < this.ProgressionValueQuickList.Count; i++)
		{
			ProgressionValue progressionValue = this.ProgressionValueQuickList[i];
			ProgressionClass progressionClass = progressionValue.ProgressionClass;
			if (progressionClass.IsAttribute)
			{
				for (int j = 2; j <= progressionValue.Level; j++)
				{
					num += progressionClass.CalculatedCostForLevel(j);
				}
			}
			else if (progressionClass.IsPerk)
			{
				for (int k = 1; k <= progressionValue.Level; k++)
				{
					num += progressionClass.CalculatedCostForLevel(k);
				}
			}
		}
		return num;
	}

	// Token: 0x040040C1 RID: 16577
	public const byte cVersion = 3;

	// Token: 0x040040C2 RID: 16578
	public static int BaseExpToLevel;

	// Token: 0x040040C3 RID: 16579
	public static int ClampExpCostAtLevel;

	// Token: 0x040040C4 RID: 16580
	public static float ExpMultiplier;

	// Token: 0x040040C5 RID: 16581
	public static int MaxLevel;

	// Token: 0x040040C6 RID: 16582
	public static int SkillPointsPerLevelXML;

	// Token: 0x040040C7 RID: 16583
	public static int SkillPointsGainRate;

	// Token: 0x040040C8 RID: 16584
	public static int SkillPointsPerLevel;

	// Token: 0x040040C9 RID: 16585
	public static float SkillPointMultiplier;

	// Token: 0x040040CA RID: 16586
	public static Dictionary<string, ProgressionClass> ProgressionClasses;

	// Token: 0x040040CB RID: 16587
	[PublicizedFrom(EAccessModifier.Private)]
	public static DictionaryNameIdMapping ProgressionNameIds = new DictionaryNameIdMapping();

	// Token: 0x040040CC RID: 16588
	public bool bProgressionStatsChanged;

	// Token: 0x040040CD RID: 16589
	public int ExpToNextLevel;

	// Token: 0x040040CE RID: 16590
	public int ExpDeficit;

	// Token: 0x040040CF RID: 16591
	public int Level = 1;

	// Token: 0x040040D0 RID: 16592
	public int SkillPoints;

	// Token: 0x040040D1 RID: 16593
	public static float XPGain = 1f;

	// Token: 0x040040D2 RID: 16594
	[PublicizedFrom(EAccessModifier.Private)]
	public bool ExpDeficitGained;

	// Token: 0x040040D3 RID: 16595
	[PublicizedFrom(EAccessModifier.Private)]
	public DictionaryNameId<ProgressionValue> ProgressionValues = new DictionaryNameId<ProgressionValue>(Progression.ProgressionNameIds);

	// Token: 0x040040D4 RID: 16596
	[PublicizedFrom(EAccessModifier.Private)]
	public List<ProgressionValue> ProgressionValueQuickList = new List<ProgressionValue>();

	// Token: 0x040040D5 RID: 16597
	[PublicizedFrom(EAccessModifier.Private)]
	public List<ProgressionValue> eventList = new List<ProgressionValue>();

	// Token: 0x040040D6 RID: 16598
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<PassiveEffects, List<ProgressionValue>> passiveEffects = new Dictionary<PassiveEffects, List<ProgressionValue>>();

	// Token: 0x040040D7 RID: 16599
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityAlive parent;

	// Token: 0x040040D8 RID: 16600
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global>[] xpFastTags;

	// Token: 0x040040D9 RID: 16601
	public static Progression.ShowXPTypes ShowXPType = Progression.ShowXPTypes.All;

	// Token: 0x040040DA RID: 16602
	[PublicizedFrom(EAccessModifier.Private)]
	public float timer = 1f;

	// Token: 0x02000AE8 RID: 2792
	public enum XPTypes
	{
		// Token: 0x040040DC RID: 16604
		Kill,
		// Token: 0x040040DD RID: 16605
		Harvesting,
		// Token: 0x040040DE RID: 16606
		Upgrading,
		// Token: 0x040040DF RID: 16607
		Crafting,
		// Token: 0x040040E0 RID: 16608
		Selling,
		// Token: 0x040040E1 RID: 16609
		Quest,
		// Token: 0x040040E2 RID: 16610
		Looting,
		// Token: 0x040040E3 RID: 16611
		Party,
		// Token: 0x040040E4 RID: 16612
		Other,
		// Token: 0x040040E5 RID: 16613
		Repairing,
		// Token: 0x040040E6 RID: 16614
		Debug,
		// Token: 0x040040E7 RID: 16615
		Max
	}

	// Token: 0x02000AE9 RID: 2793
	public enum SkillTransactionType
	{
		// Token: 0x040040E9 RID: 16617
		Earn,
		// Token: 0x040040EA RID: 16618
		Spend,
		// Token: 0x040040EB RID: 16619
		Refund
	}

	// Token: 0x02000AEA RID: 2794
	public enum ShowXPTypes
	{
		// Token: 0x040040ED RID: 16621
		All,
		// Token: 0x040040EE RID: 16622
		BarOnly,
		// Token: 0x040040EF RID: 16623
		NotificationsOnly,
		// Token: 0x040040F0 RID: 16624
		None
	}
}
