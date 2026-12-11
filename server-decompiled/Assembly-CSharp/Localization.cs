using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Noemax.GZip;
using Platform;
using UnityEngine;

// Token: 0x0200129C RID: 4764
public static class Localization
{
	// Token: 0x17001229 RID: 4649
	// (get) Token: 0x06009726 RID: 38694 RVA: 0x00390C2C File Offset: 0x0038EE2C
	// (set) Token: 0x06009727 RID: 38695 RVA: 0x00390C33 File Offset: 0x0038EE33
	public static bool LocalizationChecks
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x140000FA RID: 250
	// (add) Token: 0x06009728 RID: 38696 RVA: 0x00390C3C File Offset: 0x0038EE3C
	// (remove) Token: 0x06009729 RID: 38697 RVA: 0x00390C70 File Offset: 0x0038EE70
	public static event Action<string> LanguageSelected;

	// Token: 0x1700122A RID: 4650
	// (get) Token: 0x0600972A RID: 38698 RVA: 0x00390CA3 File Offset: 0x0038EEA3
	public static Dictionary<string, string[]> Dictionary
	{
		get
		{
			Localization.checkLoaded(false);
			return Localization.mDictionary;
		}
	}

	// Token: 0x1700122B RID: 4651
	// (get) Token: 0x0600972B RID: 38699 RVA: 0x00390CB0 File Offset: 0x0038EEB0
	public static string[] KnownLanguages
	{
		get
		{
			Localization.checkLoaded(true);
			return Localization.allLanguages.ToArray();
		}
	}

	// Token: 0x1700122C RID: 4652
	// (get) Token: 0x0600972C RID: 38700 RVA: 0x00390CC2 File Offset: 0x0038EEC2
	// (set) Token: 0x0600972D RID: 38701 RVA: 0x00390CFE File Offset: 0x0038EEFE
	public static string ActiveLanguage
	{
		get
		{
			Localization.checkLoaded(true);
			if (Localization.currentLanguageIndex >= 0)
			{
				return Localization.allLanguages[Localization.currentLanguageIndex];
			}
			if (Localization.allLanguages.ContainsCaseInsensitive("english"))
			{
				return "english";
			}
			return "";
		}
		set
		{
			Debug.Log("Language selected: " + value);
		}
	}

	// Token: 0x1700122D RID: 4653
	// (get) Token: 0x0600972E RID: 38702 RVA: 0x00390D10 File Offset: 0x0038EF10
	public static string RequestedLanguage
	{
		get
		{
			string launchArgument = GameUtils.GetLaunchArgument("language");
			if (!string.IsNullOrEmpty(launchArgument))
			{
				return launchArgument;
			}
			if (!string.IsNullOrEmpty(Localization.platformLanguage))
			{
				return Localization.platformLanguage;
			}
			return "english";
		}
	}

	// Token: 0x1700122E RID: 4654
	// (get) Token: 0x0600972F RID: 38703 RVA: 0x00390D49 File Offset: 0x0038EF49
	public static int TotalKeys
	{
		get
		{
			Localization.checkLoaded(false);
			return Localization.mDictionary.Count;
		}
	}

	// Token: 0x1700122F RID: 4655
	// (get) Token: 0x06009730 RID: 38704 RVA: 0x00390D5B File Offset: 0x0038EF5B
	// (set) Token: 0x06009731 RID: 38705 RVA: 0x00390D62 File Offset: 0x0038EF62
	public static byte[] PatchedData
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06009732 RID: 38706 RVA: 0x00390D6A File Offset: 0x0038EF6A
	[PublicizedFrom(EAccessModifier.Private)]
	public static void checkLoaded(bool _throwExc = false)
	{
		if (Localization.mDictionary == null)
		{
			Localization.LoadAndSelectLanguage(false);
		}
		if (Localization.mDictionary == null && _throwExc)
		{
			throw new Exception("Localization could not be loaded");
		}
	}

	// Token: 0x06009733 RID: 38707 RVA: 0x00390D94 File Offset: 0x0038EF94
	public static void Init()
	{
		if (Localization.initialized)
		{
			return;
		}
		Localization.initialized = true;
		string launchArgument = GameUtils.GetLaunchArgument("language");
		if (!string.IsNullOrEmpty(launchArgument))
		{
			Log.Out("Localization language from command line: " + launchArgument);
		}
		else
		{
			string @string = GamePrefs.GetString(EnumGamePrefs.Language);
			if (!string.IsNullOrEmpty(@string))
			{
				Localization.platformLanguage = @string;
				Log.Out("Localization language from prefs: " + @string);
			}
			else
			{
				PlatformManager.NativePlatform.Api.ClientApiInitialized += delegate
				{
					IUtils utils = PlatformManager.NativePlatform.Utils;
					Localization.platformLanguage = ((utils != null) ? utils.GetAppLanguage() : null) ?? "english";
					Localization.LoadAndSelectLanguage(false);
					Log.Out("Localization language from platform: " + Localization.platformLanguage);
				};
			}
		}
		Localization.LoadAndSelectLanguage(false);
		Localization.LocalizationChecks = GameUtils.GetLaunchArgument("localizationchecks") != null;
	}

	// Token: 0x06009734 RID: 38708 RVA: 0x00390E46 File Offset: 0x0038F046
	public static bool ReloadBaseLocalization()
	{
		return Localization.LoadAndSelectLanguage(true);
	}

	// Token: 0x06009735 RID: 38709 RVA: 0x00390E4E File Offset: 0x0038F04E
	public static bool LoadAndSelectLanguage(bool _forceReload = false)
	{
		if (_forceReload)
		{
			Localization.mDictionary = null;
			Localization.mDictionaryCaseInsensitive = null;
		}
		return (Localization.mDictionary != null || Localization.loadBaseDictionaries()) && Localization.selectLanguage();
	}

	// Token: 0x06009736 RID: 38710 RVA: 0x00390E74 File Offset: 0x0038F074
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool loadBaseDictionaries()
	{
		Localization.allLanguages.Clear();
		Localization.patchedCells.Clear();
		Localization.mDictionary = new Dictionary<string, string[]>();
		Localization.mDictionaryCaseInsensitive = new CaseInsensitiveStringDictionary<string[]>();
		if (!Localization.loadCsv(GameIO.GetGameDir("Data/Config") + "/Localization.csv", false))
		{
			Localization.mDictionary = null;
			Localization.mDictionaryCaseInsensitive = null;
			return false;
		}
		Localization.updateLanguages();
		Localization.WriteCsv();
		return true;
	}

	// Token: 0x06009737 RID: 38711 RVA: 0x00390EE0 File Offset: 0x0038F0E0
	public static bool LoadPatchDictionaries(string _modName, string _folder, bool _loadingInGame)
	{
		Localization.checkLoaded(true);
		string text = _folder + "/Localization.csv";
		if (SdFile.Exists(text))
		{
			Log.Out("[MODS] Loading localization from mod: " + _modName);
			if (!Localization.loadCsv(text, true))
			{
				Log.Error("[MODS] Could not load localization from " + text);
			}
		}
		Localization.updateLanguages();
		Localization.selectLanguage();
		return true;
	}

	// Token: 0x06009738 RID: 38712 RVA: 0x00390F3C File Offset: 0x0038F13C
	public static bool LoadServerPatchDictionary(byte[] _data)
	{
		Localization.checkLoaded(true);
		if (!Localization.loadCsv(_data, true, true))
		{
			Log.Error("Could not load localization from server!");
		}
		Localization.updateLanguages();
		Localization.selectLanguage();
		return true;
	}

	// Token: 0x06009739 RID: 38713 RVA: 0x00390F64 File Offset: 0x0038F164
	public static void UnloadMetaData()
	{
		string[] array;
		Localization.mDictionary.TryGetValue("KEY", out array);
		if (array == null)
		{
			Log.Error("Failed unloading Localization metadata columns, could not find header entry!");
			return;
		}
		int[] array2 = new int[Localization.ignoredMetaColumnNames.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = -1;
		}
		for (int j = 0; j < Localization.ignoredMetaColumnNames.Length; j++)
		{
			string text = Localization.ignoredMetaColumnNames[j];
			for (int k = 0; k < array.Length; k++)
			{
				if (array[k].EqualsCaseInsensitive(text))
				{
					array2[j] = k;
					break;
				}
			}
		}
		foreach (KeyValuePair<string, string[]> keyValuePair in Localization.mDictionary)
		{
			string text2;
			string[] array3;
			keyValuePair.Deconstruct(out text2, out array3);
			string text3 = text2;
			string[] array4 = array3;
			if (!text3.EqualsCaseInsensitive("KEY"))
			{
				foreach (int num in array2)
				{
					if (num >= 0 && num < array4.Length)
					{
						array4[num] = null;
					}
				}
			}
		}
	}

	// Token: 0x0600973A RID: 38714 RVA: 0x0039107C File Offset: 0x0038F27C
	public static void UnloadUnusedLanguages()
	{
		string[] array;
		Localization.mDictionary.TryGetValue("KEY", out array);
		if (array == null)
		{
			Log.Error("Failed unloading Localization metadata columns, could not find header entry!");
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].EqualsCaseInsensitive("UsedInMainMenu"))
			{
				num = i;
			}
			if (array[i].EqualsCaseInsensitive("KeepLoaded"))
			{
				num2 = i;
			}
		}
		foreach (KeyValuePair<string, string[]> keyValuePair in Localization.mDictionary)
		{
			string text;
			string[] array2;
			keyValuePair.Deconstruct(out text, out array2);
			string text2 = text;
			string[] array3 = array2;
			if (!text2.EqualsCaseInsensitive("KEY") && (num2 < 0 || num2 >= array3.Length || string.IsNullOrEmpty(array3[num2])))
			{
				for (int j = 0; j < array3.Length; j++)
				{
					if (j != num && j != Localization.currentLanguageIndex && j != Localization.defaultLanguageIndex)
					{
						array3[j] = null;
					}
				}
			}
		}
	}

	// Token: 0x0600973B RID: 38715 RVA: 0x00391180 File Offset: 0x0038F380
	[PublicizedFrom(EAccessModifier.Private)]
	[return: TupleElementNames(new string[] { "defaultLanguage", "userLanguage" })]
	public static ValueTuple<int, int> findUserLanguageColumns(string[] _headerColumns, string _userLanguage)
	{
		if (_headerColumns == null || _headerColumns.Length == 0)
		{
			return new ValueTuple<int, int>(-1, -1);
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < _headerColumns.Length; i++)
		{
			if (_headerColumns[i].EqualsCaseInsensitive("english"))
			{
				num2 = i;
			}
			if (_headerColumns[i].EqualsCaseInsensitive(_userLanguage))
			{
				num = i;
			}
		}
		return new ValueTuple<int, int>(num2, num);
	}

	// Token: 0x0600973C RID: 38716 RVA: 0x003911D4 File Offset: 0x0038F3D4
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool selectLanguage()
	{
		if (Localization.mDictionary == null)
		{
			return false;
		}
		string[] array;
		Localization.mDictionary.TryGetValue("KEY", out array);
		ValueTuple<int, int> valueTuple = Localization.findUserLanguageColumns(array, Localization.RequestedLanguage);
		Localization.defaultLanguageIndex = valueTuple.Item1;
		Localization.currentLanguageIndex = valueTuple.Item2;
		UIRoot.Broadcast("OnLocalize");
		Action<string> languageSelected = Localization.LanguageSelected;
		if (languageSelected != null)
		{
			languageSelected(Localization.ActiveLanguage);
		}
		return Localization.currentLanguageIndex >= 0;
	}

	// Token: 0x0600973D RID: 38717 RVA: 0x00391248 File Offset: 0x0038F448
	[PublicizedFrom(EAccessModifier.Private)]
	public static void updateLanguages()
	{
		Localization.UnloadMetaData();
		Localization.allLanguages.Clear();
		Localization.languageToColumnIndex.Clear();
		if (Localization.mDictionary == null)
		{
			return;
		}
		for (int i = 0; i < Localization.mDictionary["KEY"].Length; i++)
		{
			string text = Localization.mDictionary["KEY"][i];
			Localization.allLanguages.Add(text);
			Localization.languageToColumnIndex[text] = i;
		}
	}

	// Token: 0x0600973E RID: 38718 RVA: 0x003912BC File Offset: 0x0038F4BC
	public static void WriteCsv()
	{
		new MicroStopwatch(true);
		using (PooledMemoryStream pooledMemoryStream = MemoryPools.poolMS.AllocSync(true))
		{
			using (TextWriter textWriter = new StreamWriter(pooledMemoryStream, Encoding.UTF8, 1024, true))
			{
				textWriter.Write("KEY");
				string[] array = Localization.mDictionary["KEY"];
				for (int i = 0; i < array.Length; i++)
				{
					textWriter.Write(",");
					textWriter.Write(array[i]);
				}
				textWriter.WriteLine();
				int num = array.Length;
				foreach (KeyValuePair<string, bool[]> keyValuePair in Localization.patchedCells)
				{
					if (Localization.mDictionaryCaseInsensitive.TryGetValue(keyValuePair.Key, out array))
					{
						textWriter.Write(keyValuePair.Key);
						int j;
						for (j = 0; j < array.Length; j++)
						{
							textWriter.Write(',');
							if (keyValuePair.Value[j])
							{
								string text = array[j] ?? "";
								text = text.Replace("\n", "\\n");
								bool flag = text.IndexOf('"') >= 0 || text.IndexOf(',') >= 0;
								if (flag)
								{
									textWriter.Write('"');
									text = text.Replace("\"", "\"\"");
								}
								textWriter.Write(text);
								if (flag)
								{
									textWriter.Write('"');
								}
							}
						}
						while (j < num)
						{
							textWriter.Write(',');
							j++;
						}
						textWriter.WriteLine();
					}
				}
			}
			pooledMemoryStream.Position = 0L;
			using (PooledMemoryStream pooledMemoryStream2 = MemoryPools.poolMS.AllocSync(true))
			{
				using (DeflateOutputStream deflateOutputStream = new DeflateOutputStream(pooledMemoryStream2, 3))
				{
					StreamUtils.StreamCopy(pooledMemoryStream, deflateOutputStream, null, true);
					Localization.PatchedData = pooledMemoryStream2.ToArray();
				}
			}
		}
	}

	// Token: 0x0600973F RID: 38719 RVA: 0x0039152C File Offset: 0x0038F72C
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool getLanguageEntry(string[] _entry, int _languageColumn, out string _result, string _localizationCheckPrefix = "L_")
	{
		if (_languageColumn < 0 || _languageColumn >= _entry.Length)
		{
			_result = null;
			return false;
		}
		string text = _entry[_languageColumn];
		if (string.IsNullOrEmpty(text))
		{
			_result = null;
			return false;
		}
		if (!Localization.LocalizationChecks)
		{
			_result = text;
		}
		else
		{
			_result = _localizationCheckPrefix + text;
		}
		return true;
	}

	// Token: 0x06009740 RID: 38720 RVA: 0x00391570 File Offset: 0x0038F770
	public static string Get(string _key, bool _caseInsensitive = false, string _languageName = null)
	{
		Localization.checkLoaded(false);
		if (string.IsNullOrEmpty(_key))
		{
			return "";
		}
		int num = -1;
		if (!string.IsNullOrEmpty(_languageName) && !Localization.languageToColumnIndex.TryGetValue(_languageName, out num))
		{
			Log.Warning(string.Concat(new string[] { "[Localization] Requested '", _key, "' for non-existing language '", _languageName, "'" }));
			return _key;
		}
		string[] array;
		if ((_caseInsensitive ? Localization.mDictionaryCaseInsensitive : Localization.mDictionary).TryGetValue(_key, out array))
		{
			string text2;
			if (num < 0)
			{
				string text;
				if (Localization.getLanguageEntry(array, Localization.currentLanguageIndex, out text, "L_") || Localization.getLanguageEntry(array, Localization.defaultLanguageIndex, out text, "LE_"))
				{
					return text;
				}
			}
			else if (Localization.getLanguageEntry(array, num, out text2, "L_"))
			{
				return text2;
			}
		}
		if (Localization.LocalizationChecks)
		{
			return "UL_" + _key;
		}
		return _key;
	}

	// Token: 0x06009741 RID: 38721 RVA: 0x00391649 File Offset: 0x0038F849
	public static bool Exists(string _key, bool _caseInsensitive = false)
	{
		Localization.checkLoaded(false);
		if (string.IsNullOrEmpty(_key))
		{
			return false;
		}
		if (!_caseInsensitive)
		{
			return Localization.mDictionary.ContainsKey(_key);
		}
		return Localization.mDictionaryCaseInsensitive.ContainsKey(_key);
	}

	// Token: 0x06009742 RID: 38722 RVA: 0x00391675 File Offset: 0x0038F875
	public static bool TryGet(string _key, out string _localizedString)
	{
		if (!Localization.Exists(_key, false))
		{
			_localizedString = _key;
			return false;
		}
		_localizedString = Localization.Get(_key, false, null);
		return true;
	}

	// Token: 0x06009743 RID: 38723 RVA: 0x00391690 File Offset: 0x0038F890
	public static string FormatListAnd(params object[] _items)
	{
		return Localization.formatListX("listAndTwo", "listAndStart", "listAndMiddle", "listAndEnd", _items);
	}

	// Token: 0x06009744 RID: 38724 RVA: 0x003916AC File Offset: 0x0038F8AC
	public static string FormatListOr(params object[] _items)
	{
		return Localization.formatListX("listOrTwo", "listOrStart", "listOrMiddle", "listOrEnd", _items);
	}

	// Token: 0x06009745 RID: 38725 RVA: 0x003916C8 File Offset: 0x0038F8C8
	[PublicizedFrom(EAccessModifier.Private)]
	public static string formatListX(string _listXTwo, string _listXStart, string _listXMiddle, string _listXEnd, object[] _items)
	{
		Localization.<>c__DisplayClass56_0 CS$<>8__locals1;
		CS$<>8__locals1._listXStart = _listXStart;
		CS$<>8__locals1._items = _items;
		CS$<>8__locals1._listXMiddle = _listXMiddle;
		CS$<>8__locals1._listXEnd = _listXEnd;
		int num = CS$<>8__locals1._items.Length;
		string text;
		if (num > 0)
		{
			if (num != 1)
			{
				if (num != 2)
				{
					text = Localization.<formatListX>g__FormatThreeOrMore|56_0(ref CS$<>8__locals1);
				}
				else
				{
					text = string.Format(Localization.Get(_listXTwo, false, null), CS$<>8__locals1._items);
				}
			}
			else
			{
				text = CS$<>8__locals1._items[0].ToString();
			}
		}
		else
		{
			text = string.Empty;
		}
		return text;
	}

	// Token: 0x06009746 RID: 38726 RVA: 0x00391744 File Offset: 0x0038F944
	public static IEnumerable<KeyValuePair<string, string[]>> EnumerateAll()
	{
		foreach (KeyValuePair<string, string[]> keyValuePair in Localization.mDictionary)
		{
			yield return keyValuePair;
		}
		Dictionary<string, string[]>.Enumerator enumerator = default(Dictionary<string, string[]>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x06009747 RID: 38727 RVA: 0x00391750 File Offset: 0x0038F950
	public static string GetCurrentLocale()
	{
		string activeLanguage = Localization.ActiveLanguage;
		uint num = <PrivateImplementationDetails>.ComputeStringHash(activeLanguage);
		if (num <= 2499415067U)
		{
			if (num <= 599131013U)
			{
				if (num != 380651494U)
				{
					if (num != 505713757U)
					{
						if (num == 599131013U)
						{
							if (activeLanguage == "french")
							{
								return "fr-FR";
							}
						}
					}
					else if (activeLanguage == "brazilian")
					{
						return "pt-BR";
					}
				}
				else if (activeLanguage == "russian")
				{
					return "ru-RU";
				}
			}
			else if (num != 1901528810U)
			{
				if (num != 2471602315U)
				{
					if (num == 2499415067U)
					{
						if (activeLanguage == "english")
						{
							return "en-US";
						}
					}
				}
				else if (activeLanguage == "italian")
				{
					return "it-IT";
				}
			}
			else if (activeLanguage == "japanese")
			{
				return "ja-JP";
			}
		}
		else if (num <= 3210859552U)
		{
			if (num != 2805355685U)
			{
				if (num != 3180870988U)
				{
					if (num == 3210859552U)
					{
						if (activeLanguage == "koreana")
						{
							return "ko-KR";
						}
					}
				}
				else if (activeLanguage == "polish")
				{
					return "pl-PL";
				}
			}
			else if (activeLanguage == "schinese")
			{
				return "zh-Hans";
			}
		}
		else if (num <= 3405445907U)
		{
			if (num != 3264533134U)
			{
				if (num == 3405445907U)
				{
					if (activeLanguage == "german")
					{
						return "de-DE";
					}
				}
			}
			else if (activeLanguage == "tchinese")
			{
				return "zh-Hant";
			}
		}
		else if (num != 3719199419U)
		{
			if (num == 3739448251U)
			{
				if (activeLanguage == "turkish")
				{
					return "tr-TR";
				}
			}
		}
		else if (activeLanguage == "spanish")
		{
			return "es-ES";
		}
		throw new Exception("No language code mapping found for Language \"" + Localization.ActiveLanguage + "\".");
	}

	// Token: 0x06009748 RID: 38728 RVA: 0x003919AB File Offset: 0x0038FBAB
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool loadCsv(string _filename, bool _patch = false)
	{
		return Localization.loadCsv(SdFile.ReadAllBytes(_filename), _patch, false);
	}

	// Token: 0x06009749 RID: 38729 RVA: 0x003919BC File Offset: 0x0038FBBC
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool loadCsv(byte[] _asset, bool _patch = false, bool _serverData = false)
	{
		ByteReader byteReader = new ByteReader(_asset);
		BetterList<string> betterList = byteReader.ReadCSV();
		if (betterList.size < 2)
		{
			return false;
		}
		betterList.buffer[0] = "KEY";
		if (!string.Equals(betterList.buffer[0], "KEY", StringComparison.OrdinalIgnoreCase))
		{
			Log.Error("Invalid localization CSV file. The first value is expected to be 'KEY', followed by language columns.\nInstead found '" + betterList.buffer[0] + "'");
			return false;
		}
		int[] array = null;
		int num = 0;
		int num2 = -1;
		if (!_patch)
		{
			Localization.mDictionary.Clear();
			Localization.mDictionaryCaseInsensitive.Clear();
		}
		else
		{
			string[] array2 = Localization.mDictionary["KEY"];
			num = array2.Length;
			array = new int[betterList.size];
			for (int i = 1; i < betterList.size; i++)
			{
				string text = betterList.buffer[i];
				if (!Localization.languageHeaderMatcher.IsMatch(text) && !text.StartsWith("context", StringComparison.OrdinalIgnoreCase))
				{
					Log.Error(string.Format("Invalid localization CSV file. The first row has to contain the column definition header. Column {0} is not a valid column definition (must be a non-empty string consisting of latin characters only): '{1}'", i + 1, text));
					return false;
				}
				int j;
				for (j = 0; j < array2.Length; j++)
				{
					if (text.EqualsCaseInsensitive(array2[j]))
					{
						array[i] = j;
						break;
					}
				}
				if (j >= array2.Length)
				{
					array[i] = num++;
				}
			}
			for (int k = 0; k < array2.Length; k++)
			{
				if (array2[k].EqualsCaseInsensitive("UsedInMainMenu"))
				{
					num2 = k;
					break;
				}
			}
		}
		while (betterList != null)
		{
			Localization.addCsv(betterList, array, num, num2, _serverData);
			betterList = byteReader.ReadCSV();
		}
		return true;
	}

	// Token: 0x0600974A RID: 38730 RVA: 0x00391B44 File Offset: 0x0038FD44
	[PublicizedFrom(EAccessModifier.Private)]
	public static void addCsv(BetterList<string> _temp, int[] _colTranslationTable, int _newLength, int _origColIndexUsedInMainMenu, bool _serverData = false)
	{
		if (_temp.size < 2)
		{
			return;
		}
		string text = _temp.buffer[0];
		if (string.IsNullOrEmpty(text))
		{
			Log.Warning("Localization: Entry missing a key! Please check Localization file. Skipping entry...");
			return;
		}
		if (_colTranslationTable != null)
		{
			string[] array;
			if (Localization.mDictionaryCaseInsensitive.TryGetValue(text, out array))
			{
				if (_serverData && _origColIndexUsedInMainMenu >= 0 && !string.IsNullOrEmpty(array[_origColIndexUsedInMainMenu]))
				{
					return;
				}
				if (array.Length < _newLength)
				{
					Array.Resize<string>(ref array, _newLength);
				}
				bool[] array2;
				if (Localization.patchedCells.TryGetValue(text, out array2))
				{
					if (array2.Length < _newLength)
					{
						Array.Resize<bool>(ref array2, _newLength);
					}
				}
				else
				{
					array2 = new bool[_newLength];
				}
				int num = 1;
				while (num < _temp.size && num < _colTranslationTable.Length)
				{
					if (!string.IsNullOrEmpty(_temp.buffer[num]))
					{
						int num2 = _colTranslationTable[num];
						array[num2] = _temp.buffer[num];
						array2[num2] = true;
					}
					num++;
				}
				if (_origColIndexUsedInMainMenu < 0 || string.IsNullOrEmpty(array[_origColIndexUsedInMainMenu]))
				{
					Localization.patchedCells[text] = array2;
				}
			}
			else
			{
				array = new string[_newLength];
				bool[] array3 = new bool[_newLength];
				int num3 = 1;
				while (num3 < _temp.size && num3 < _colTranslationTable.Length)
				{
					int num4 = _colTranslationTable[num3];
					array[num4] = _temp.buffer[num3];
					array3[num4] = true;
					num3++;
				}
				Localization.patchedCells.Add(text, array3);
			}
			Localization.mDictionary[text] = array;
			Localization.mDictionaryCaseInsensitive[text] = array;
			return;
		}
		string[] array4 = new string[_temp.size - 1];
		for (int i = 1; i < _temp.size; i++)
		{
			array4[i - 1] = _temp.buffer[i];
		}
		if (Localization.mDictionary.TryAdd(text, array4))
		{
			Localization.mDictionaryCaseInsensitive.Add(text, array4);
			return;
		}
		Log.Warning("Localization: Duplicate key \"" + text + "\" found! Please check Localization file. Skipping entry...");
	}

	// Token: 0x0600974B RID: 38731 RVA: 0x00391D00 File Offset: 0x0038FF00
	public static int EstimateOwnedBytes()
	{
		int num = 0;
		foreach (KeyValuePair<string, string[]> keyValuePair in Localization.mDictionary)
		{
			string text;
			string[] array;
			keyValuePair.Deconstruct(out text, out array);
			string text2 = text;
			string[] array2 = array;
			num += MemoryTracker.GetSize(text2);
			num += MemoryTracker.GetSize<string>(array2);
			foreach (string text3 in array2)
			{
				num += MemoryTracker.GetSize(text3);
			}
		}
		return num;
	}

	// Token: 0x0600974D RID: 38733 RVA: 0x00391E10 File Offset: 0x00390010
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static string <formatListX>g__FormatThreeOrMore|56_0(ref Localization.<>c__DisplayClass56_0 A_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder.AppendFormat(Localization.Get(A_0._listXStart, false, null), A_0._items[0], A_0._items[1]);
		for (int i = 2; i < A_0._items.Length - 1; i++)
		{
			stringBuilder2.AppendFormat(Localization.Get(A_0._listXMiddle, false, null), stringBuilder, A_0._items[i]);
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder stringBuilder4 = stringBuilder;
			stringBuilder = stringBuilder3;
			stringBuilder2 = stringBuilder4;
			stringBuilder2.Clear();
		}
		StringBuilder stringBuilder5 = stringBuilder2;
		string text = Localization.Get(A_0._listXEnd, false, null);
		object obj = stringBuilder;
		object[] items = A_0._items;
		stringBuilder5.AppendFormat(text, obj, items[items.Length - 1]);
		return stringBuilder2.ToString();
	}

	// Token: 0x04007136 RID: 28982
	public const string DefaultLanguage = "english";

	// Token: 0x04007137 RID: 28983
	public const string HeaderKey = "KEY";

	// Token: 0x04007138 RID: 28984
	[PublicizedFrom(EAccessModifier.Private)]
	public const string KeepLoadedColumnName = "KeepLoaded";

	// Token: 0x04007139 RID: 28985
	[PublicizedFrom(EAccessModifier.Private)]
	public const string UsedInMainMenuColumnName = "UsedInMainMenu";

	// Token: 0x0400713A RID: 28986
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string[] ignoredMetaColumnNames = new string[] { "File", "Type", "NoTranslate", "Context / Alternate Text" };

	// Token: 0x0400713B RID: 28987
	public const string MainLocalizationFilename = "Localization.csv";

	// Token: 0x0400713D RID: 28989
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<string> allLanguages = new List<string>();

	// Token: 0x0400713E RID: 28990
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, int> languageToColumnIndex = new CaseInsensitiveStringDictionary<int>();

	// Token: 0x0400713F RID: 28991
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, string[]> mDictionary;

	// Token: 0x04007140 RID: 28992
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, string[]> mDictionaryCaseInsensitive;

	// Token: 0x04007141 RID: 28993
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, bool[]> patchedCells = new Dictionary<string, bool[]>();

	// Token: 0x04007142 RID: 28994
	[PublicizedFrom(EAccessModifier.Private)]
	public static int defaultLanguageIndex = -1;

	// Token: 0x04007143 RID: 28995
	[PublicizedFrom(EAccessModifier.Private)]
	public static int currentLanguageIndex = -1;

	// Token: 0x04007145 RID: 28997
	[PublicizedFrom(EAccessModifier.Private)]
	public static string platformLanguage;

	// Token: 0x04007146 RID: 28998
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool initialized;

	// Token: 0x04007148 RID: 29000
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex languageHeaderMatcher = new Regex("^[A-Za-z]+$");
}
