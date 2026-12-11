using System;
using System.Collections.Generic;

// Token: 0x02001228 RID: 4648
public static class GameSparksCollector
{
	// Token: 0x170011DD RID: 4573
	// (get) Token: 0x06009423 RID: 37923 RVA: 0x00380A96 File Offset: 0x0037EC96
	// (set) Token: 0x06009424 RID: 37924 RVA: 0x00380A9D File Offset: 0x0037EC9D
	public static bool CollectGamePlayData { get; set; }

	// Token: 0x06009425 RID: 37925 RVA: 0x00380AA8 File Offset: 0x0037ECA8
	[PublicizedFrom(EAccessModifier.Private)]
	public static GSRequestData GetObject(string _keyString, GSRequestData _collection)
	{
		object obj = GameSparksCollector.lockObject;
		GSRequestData gsrequestData2;
		lock (obj)
		{
			GSRequestData gsrequestData = _collection.GetGSData(_keyString);
			if (gsrequestData != null)
			{
				gsrequestData2 = gsrequestData;
			}
			else
			{
				gsrequestData = new GSRequestData();
				_collection.Add(_keyString, gsrequestData);
				gsrequestData2 = gsrequestData;
			}
		}
		return gsrequestData2;
	}

	// Token: 0x06009426 RID: 37926 RVA: 0x00380B04 File Offset: 0x0037ED04
	[PublicizedFrom(EAccessModifier.Private)]
	public static ValueTuple<GSRequestData, string> GetRequestDataAndKey(GameSparksCollector.GSDataCollection _collectionType, GameSparksCollector.GSDataKey _key, string _subKey = null)
	{
		string text = _key.ToStringCached<GameSparksCollector.GSDataKey>();
		GSRequestData gsrequestData = ((_collectionType == GameSparksCollector.GSDataCollection.SessionUpdates) ? GameSparksCollector.dataUpdates : GameSparksCollector.dataSessionTotal);
		if (_subKey == null)
		{
			return new ValueTuple<GSRequestData, string>(gsrequestData, text);
		}
		return new ValueTuple<GSRequestData, string>(GameSparksCollector.GetObject(text, gsrequestData), _subKey);
	}

	// Token: 0x06009427 RID: 37927 RVA: 0x00380B44 File Offset: 0x0037ED44
	public static void SetValue(GameSparksCollector.GSDataKey _key, string _subKey, int _value, bool _isGamePlay = true, GameSparksCollector.GSDataCollection _collectionType = GameSparksCollector.GSDataCollection.SessionUpdates)
	{
		if (!_isGamePlay || GameSparksCollector.CollectGamePlayData)
		{
			object obj = GameSparksCollector.lockObject;
			lock (obj)
			{
				ValueTuple<GSRequestData, string> requestDataAndKey = GameSparksCollector.GetRequestDataAndKey(_collectionType, _key, _subKey);
				GSRequestData item = requestDataAndKey.Item1;
				string item2 = requestDataAndKey.Item2;
				item.AddNumber(item2, _value);
			}
		}
	}

	// Token: 0x06009428 RID: 37928 RVA: 0x00380BA8 File Offset: 0x0037EDA8
	public static void SetValue(GameSparksCollector.GSDataKey _key, string _subKey, string _value, bool _isGamePlay = true, GameSparksCollector.GSDataCollection _collectionType = GameSparksCollector.GSDataCollection.SessionUpdates)
	{
		if (!_isGamePlay || GameSparksCollector.CollectGamePlayData)
		{
			object obj = GameSparksCollector.lockObject;
			lock (obj)
			{
				ValueTuple<GSRequestData, string> requestDataAndKey = GameSparksCollector.GetRequestDataAndKey(_collectionType, _key, _subKey);
				GSRequestData item = requestDataAndKey.Item1;
				string item2 = requestDataAndKey.Item2;
				item.AddString(item2, _value);
			}
		}
	}

	// Token: 0x06009429 RID: 37929 RVA: 0x00380C0C File Offset: 0x0037EE0C
	public static void IncrementCounter(GameSparksCollector.GSDataKey _key, string _subKey, int _increment, bool _isGamePlay = true, GameSparksCollector.GSDataCollection _collectionType = GameSparksCollector.GSDataCollection.SessionUpdates)
	{
		if (!_isGamePlay || GameSparksCollector.CollectGamePlayData)
		{
			object obj = GameSparksCollector.lockObject;
			lock (obj)
			{
				ValueTuple<GSRequestData, string> requestDataAndKey = GameSparksCollector.GetRequestDataAndKey(_collectionType, _key, _subKey);
				GSRequestData item = requestDataAndKey.Item1;
				string item2 = requestDataAndKey.Item2;
				int num = item.GetInt(item2).GetValueOrDefault();
				num += _increment;
				item.AddNumber(item2, num);
			}
		}
	}

	// Token: 0x0600942A RID: 37930 RVA: 0x00380C88 File Offset: 0x0037EE88
	public static void IncrementCounter(GameSparksCollector.GSDataKey _key, string _subKey, float _increment, bool _isGamePlay = true, GameSparksCollector.GSDataCollection _collectionType = GameSparksCollector.GSDataCollection.SessionUpdates)
	{
		if (!_isGamePlay || GameSparksCollector.CollectGamePlayData)
		{
			object obj = GameSparksCollector.lockObject;
			lock (obj)
			{
				ValueTuple<GSRequestData, string> requestDataAndKey = GameSparksCollector.GetRequestDataAndKey(_collectionType, _key, _subKey);
				GSRequestData item = requestDataAndKey.Item1;
				string item2 = requestDataAndKey.Item2;
				float num = item.GetFloat(item2).GetValueOrDefault();
				num += _increment;
				item.AddNumber(item2, (double)num);
			}
		}
	}

	// Token: 0x0600942B RID: 37931 RVA: 0x00380D04 File Offset: 0x0037EF04
	public static void SetMax(GameSparksCollector.GSDataKey _key, string _subKey, int _currentValue, bool _isGamePlay = true, GameSparksCollector.GSDataCollection _collectionType = GameSparksCollector.GSDataCollection.SessionUpdates)
	{
		if (!_isGamePlay || GameSparksCollector.CollectGamePlayData)
		{
			object obj = GameSparksCollector.lockObject;
			lock (obj)
			{
				ValueTuple<GSRequestData, string> requestDataAndKey = GameSparksCollector.GetRequestDataAndKey(_collectionType, _key, _subKey);
				GSRequestData item = requestDataAndKey.Item1;
				string item2 = requestDataAndKey.Item2;
				int num = item.GetInt(item2) ?? int.MinValue;
				num = Math.Max(num, _currentValue);
				item.AddNumber(item2, num);
			}
		}
	}

	// Token: 0x0600942C RID: 37932 RVA: 0x00380D94 File Offset: 0x0037EF94
	public static GSRequestData GetSessionUpdateDataAndReset()
	{
		object obj = GameSparksCollector.lockObject;
		GSRequestData gsrequestData2;
		lock (obj)
		{
			GSRequestData gsrequestData = GameSparksCollector.dataUpdates;
			GameSparksCollector.dataUpdates = new GSRequestData();
			gsrequestData2 = gsrequestData;
		}
		return gsrequestData2;
	}

	// Token: 0x0600942D RID: 37933 RVA: 0x00380DE0 File Offset: 0x0037EFE0
	public static GSRequestData GetSessionTotalData(bool _reset)
	{
		if (!_reset)
		{
			return GameSparksCollector.dataSessionTotal;
		}
		object obj = GameSparksCollector.lockObject;
		GSRequestData gsrequestData2;
		lock (obj)
		{
			GSRequestData gsrequestData = GameSparksCollector.dataSessionTotal;
			GameSparksCollector.dataSessionTotal = new GSRequestData();
			gsrequestData2 = gsrequestData;
		}
		return gsrequestData2;
	}

	// Token: 0x0600942E RID: 37934 RVA: 0x00380E34 File Offset: 0x0037F034
	public static void PlayerLevelUp(EntityPlayerLocal _localPlayer, int _level)
	{
		if (_level == 15)
		{
			GameSparksCollector.SendSaveTimePlayed(GameSparksCollector.GSDataKey.HoursPlayedAtLevel15, _localPlayer);
			GameSparksCollector.SendSkillStats(GameSparksCollector.GSDataKey.SkillsPurchasedAtLevel15, _localPlayer);
			return;
		}
		if (_level == 30)
		{
			GameSparksCollector.SendSaveTimePlayed(GameSparksCollector.GSDataKey.HoursPlayedAtLevel30, _localPlayer);
			GameSparksCollector.SendSkillStats(GameSparksCollector.GSDataKey.SkillsPurchasedAtLevel30, _localPlayer);
			return;
		}
		if (_level != 50)
		{
			return;
		}
		GameSparksCollector.SendSaveTimePlayed(GameSparksCollector.GSDataKey.HoursPlayedAtLevel50, _localPlayer);
		GameSparksCollector.SendSkillStats(GameSparksCollector.GSDataKey.SkillsPurchasedAtLevel50, _localPlayer);
	}

	// Token: 0x0600942F RID: 37935 RVA: 0x00380E74 File Offset: 0x0037F074
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SendSkillStats(GameSparksCollector.GSDataKey _key, EntityPlayerLocal _localPlayer)
	{
		foreach (KeyValuePair<int, ProgressionValue> keyValuePair in _localPlayer.Progression.GetDict())
		{
			ProgressionClass progressionClass = keyValuePair.Value.ProgressionClass;
			for (int i = progressionClass.MinLevel + 1; i <= keyValuePair.Value.Level; i++)
			{
				string text;
				if (progressionClass.Parent == null || progressionClass.Parent == progressionClass)
				{
					text = string.Format("{0}_{1}", progressionClass.Name, i);
				}
				else
				{
					ProgressionClass progressionClass2 = progressionClass.Parent;
					while (progressionClass2.Parent != null && progressionClass2.Parent != progressionClass2)
					{
						progressionClass2 = progressionClass2.Parent;
					}
					text = string.Format("{0}_{1}_{2}", progressionClass2.Name, progressionClass.Name, i);
				}
				GameSparksCollector.SetValue(_key, text, 1, true, GameSparksCollector.GSDataCollection.SessionUpdates);
			}
		}
	}

	// Token: 0x06009430 RID: 37936 RVA: 0x00380F78 File Offset: 0x0037F178
	[PublicizedFrom(EAccessModifier.Private)]
	public static void SendSaveTimePlayed(GameSparksCollector.GSDataKey _key, EntityPlayerLocal _localPlayer)
	{
		int num = (int)(_localPlayer.totalTimePlayed / 60f);
		if (num > 0)
		{
			GameSparksCollector.SetValue(_key, null, num, true, GameSparksCollector.GSDataCollection.SessionUpdates);
		}
	}

	// Token: 0x04006E7D RID: 28285
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object lockObject = new object();

	// Token: 0x04006E7E RID: 28286
	[PublicizedFrom(EAccessModifier.Private)]
	public static GSRequestData dataUpdates = new GSRequestData();

	// Token: 0x04006E7F RID: 28287
	[PublicizedFrom(EAccessModifier.Private)]
	public static GSRequestData dataSessionTotal = new GSRequestData();

	// Token: 0x02001229 RID: 4649
	public enum GSDataKey
	{
		// Token: 0x04006E82 RID: 28290
		HoursPlayedAtLevel15,
		// Token: 0x04006E83 RID: 28291
		HoursPlayedAtLevel30,
		// Token: 0x04006E84 RID: 28292
		HoursPlayedAtLevel50,
		// Token: 0x04006E85 RID: 28293
		SkillsPurchasedAtLevel15,
		// Token: 0x04006E86 RID: 28294
		SkillsPurchasedAtLevel30,
		// Token: 0x04006E87 RID: 28295
		SkillsPurchasedAtLevel50,
		// Token: 0x04006E88 RID: 28296
		PlayerLevelAtHour,
		// Token: 0x04006E89 RID: 28297
		XpEarnedBy,
		// Token: 0x04006E8A RID: 28298
		PlayerDeathCauses,
		// Token: 0x04006E8B RID: 28299
		ZombiesKilledBy,
		// Token: 0x04006E8C RID: 28300
		CraftedItems,
		// Token: 0x04006E8D RID: 28301
		TraderItemsBought,
		// Token: 0x04006E8E RID: 28302
		VendingItemsBought,
		// Token: 0x04006E8F RID: 28303
		TraderMoneySpentOn,
		// Token: 0x04006E90 RID: 28304
		VendingMoneySpentOn,
		// Token: 0x04006E91 RID: 28305
		TotalMoneySpentOn,
		// Token: 0x04006E92 RID: 28306
		PeakConcurrentClients,
		// Token: 0x04006E93 RID: 28307
		PeakConcurrentPlayers,
		// Token: 0x04006E94 RID: 28308
		QuestTraderToTraderDistance,
		// Token: 0x04006E95 RID: 28309
		QuestAcceptedDistance,
		// Token: 0x04006E96 RID: 28310
		QuestOfferedDistance,
		// Token: 0x04006E97 RID: 28311
		QuestStarterTraderDistance,
		// Token: 0x04006E98 RID: 28312
		PlayerProfileIsCustom,
		// Token: 0x04006E99 RID: 28313
		PlayerArchetypeName,
		// Token: 0x04006E9A RID: 28314
		UsedTwitchIntegration
	}

	// Token: 0x0200122A RID: 4650
	public enum GSDataCollection
	{
		// Token: 0x04006E9C RID: 28316
		SessionTotal,
		// Token: 0x04006E9D RID: 28317
		SessionUpdates
	}
}
