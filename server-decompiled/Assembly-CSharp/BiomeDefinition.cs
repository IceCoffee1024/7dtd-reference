using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000C15 RID: 3093
public class BiomeDefinition
{
	// Token: 0x06005DE7 RID: 24039 RVA: 0x0024AD16 File Offset: 0x00248F16
	public static string LocalizedBiomeName(BiomeDefinition.BiomeType _biomeType)
	{
		return Localization.Get("biome_" + _biomeType.ToStringCached<BiomeDefinition.BiomeType>(), false, null);
	}

	// Token: 0x06005DE8 RID: 24040 RVA: 0x0024AD30 File Offset: 0x00248F30
	public BiomeDefinition(byte _id, byte _subId, string _name, uint _color, int _radiationLevel, string _buff)
	{
		this.m_Id = _id;
		this.m_BiomeType = (BiomeDefinition.BiomeType)(Enum.IsDefined(typeof(BiomeDefinition.BiomeType), (int)this.m_Id) ? this.m_Id : 0);
		this.subId = _subId;
		this.m_sBiomeName = _name;
		this.LocalizedName = Localization.Get("biome_" + _name, false, null);
		this.m_SpectrumName = this.m_sBiomeName;
		this.m_uiColor = _color;
		this.m_RadiationLevel = _radiationLevel;
		this.m_Layers = new List<BiomeLayer>();
		this.m_DecoBlocks = new List<BiomeBlockDecoration>();
		this.m_DistantDecoBlocks = new List<BiomeBlockDecoration>();
		this.m_DecoPrefabs = new List<BiomePrefabDecoration>();
		this.m_DecoBluffs = new List<BiomeBluffDecoration>();
		this.Buff = _buff;
		this.InitWeather();
	}

	// Token: 0x06005DE9 RID: 24041 RVA: 0x0024AE5F File Offset: 0x0024905F
	public void AddLayer(BiomeLayer _layer)
	{
		this.m_Layers.Add(_layer);
		this.TotalLayerDepth += _layer.m_Depth;
	}

	// Token: 0x06005DEA RID: 24042 RVA: 0x0024AE80 File Offset: 0x00249080
	public void AddDecoBlock(BiomeBlockDecoration _deco)
	{
		this.m_DecoBlocks.Add(_deco);
		if (Block.BlocksLoaded)
		{
			Block block = _deco.blockValues[0].Block;
			if (block != null && block.IsDistantDecoration)
			{
				this.m_DistantDecoBlocks.Add(_deco);
			}
		}
	}

	// Token: 0x06005DEB RID: 24043 RVA: 0x0024AEC9 File Offset: 0x002490C9
	public void AddDecoPrefab(BiomePrefabDecoration _deco)
	{
		this.m_DecoPrefabs.Add(_deco);
	}

	// Token: 0x06005DEC RID: 24044 RVA: 0x0024AED7 File Offset: 0x002490D7
	public void AddBluff(BiomeBluffDecoration _deco)
	{
		this.m_DecoBluffs.Add(_deco);
	}

	// Token: 0x06005DED RID: 24045 RVA: 0x0024AEE5 File Offset: 0x002490E5
	public void AddReplacement(int _sourceId, int _targetId)
	{
		this.Replacements[_sourceId] = _targetId;
	}

	// Token: 0x06005DEE RID: 24046 RVA: 0x0024AEF4 File Offset: 0x002490F4
	public void addSubBiome(BiomeDefinition _subbiome)
	{
		this.subbiomes.Add(_subbiome);
	}

	// Token: 0x06005DEF RID: 24047 RVA: 0x0024AF02 File Offset: 0x00249102
	public override bool Equals(object obj)
	{
		return obj is BiomeDefinition && ((BiomeDefinition)obj).m_Id == this.m_Id;
	}

	// Token: 0x06005DF0 RID: 24048 RVA: 0x0024AF21 File Offset: 0x00249121
	public override int GetHashCode()
	{
		return (int)this.m_Id;
	}

	// Token: 0x06005DF1 RID: 24049 RVA: 0x0024AF29 File Offset: 0x00249129
	public override string ToString()
	{
		return this.m_sBiomeName;
	}

	// Token: 0x06005DF2 RID: 24050 RVA: 0x0024AF31 File Offset: 0x00249131
	public static uint GetBiomeColor(BiomeDefinition.BiomeType _type)
	{
		return BiomeDefinition.BiomeColors[(int)_type];
	}

	// Token: 0x06005DF3 RID: 24051 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void InitWeather()
	{
	}

	// Token: 0x06005DF4 RID: 24052 RVA: 0x0024AF3C File Offset: 0x0024913C
	public BiomeDefinition.WeatherGroup AddWeatherGroup(string _name, float _prob, float _duration, Vector2 _delay, string _buffName)
	{
		BiomeDefinition.WeatherGroup weatherGroup = new BiomeDefinition.WeatherGroup();
		weatherGroup.name = _name;
		weatherGroup.stormLevel = ((!_name.StartsWith("storm")) ? 0 : (_name.Contains("build") ? 1 : 2));
		weatherGroup.prob = _prob;
		weatherGroup.duration = (int)(_duration * 1000f);
		weatherGroup.delay.x = (int)(_delay.x * 1000f);
		weatherGroup.delay.y = (int)(_delay.y * 1000f);
		if (!string.IsNullOrEmpty(_buffName))
		{
			weatherGroup.buffName = _buffName;
		}
		this.weatherGroups.Add(weatherGroup);
		return weatherGroup;
	}

	// Token: 0x06005DF5 RID: 24053 RVA: 0x0024AFE4 File Offset: 0x002491E4
	public void SetupWeather()
	{
		float num = 0f;
		for (int i = 0; i < this.weatherGroups.Count; i++)
		{
			BiomeDefinition.WeatherGroup weatherGroup = this.weatherGroups[i];
			num += weatherGroup.prob;
			weatherGroup.probabilities.Normalize();
		}
		num += 1E-06f;
		for (int j = 0; j < this.weatherGroups.Count; j++)
		{
			this.weatherGroups[j].prob /= num;
		}
	}

	// Token: 0x06005DF6 RID: 24054 RVA: 0x0024B065 File Offset: 0x00249265
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float WeatherGetValue(BiomeDefinition.Probabilities.ProbType _type)
	{
		return this.weatherValues[(int)_type];
	}

	// Token: 0x06005DF7 RID: 24055 RVA: 0x0024B06F File Offset: 0x0024926F
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WeatherSetValue(BiomeDefinition.Probabilities.ProbType _type, float _value)
	{
		this.weatherValues[(int)_type] = _value;
	}

	// Token: 0x06005DF8 RID: 24056 RVA: 0x0024B07C File Offset: 0x0024927C
	public void WeatherRandomize(float _rand)
	{
		float num = 0f;
		for (int i = 0; i < this.weatherGroups.Count; i++)
		{
			BiomeDefinition.WeatherGroup weatherGroup = this.weatherGroups[i];
			num += weatherGroup.prob;
			if (_rand < num)
			{
				this.SelectWeatherGroup(i);
				return;
			}
		}
	}

	// Token: 0x06005DF9 RID: 24057 RVA: 0x0024B0C8 File Offset: 0x002492C8
	public bool WeatherRandomize(string _weatherGroup)
	{
		int num = this.FindWeatherGroupIndex(_weatherGroup);
		if (num >= 0)
		{
			this.SelectWeatherGroup(num);
			return true;
		}
		return false;
	}

	// Token: 0x06005DFA RID: 24058 RVA: 0x0024B0EC File Offset: 0x002492EC
	public int WeatherGetDuration(string _weatherGroup)
	{
		BiomeDefinition.WeatherGroup weatherGroup = this.FindWeatherGroup(_weatherGroup);
		if (weatherGroup != null)
		{
			return weatherGroup.duration;
		}
		return 0;
	}

	// Token: 0x06005DFB RID: 24059 RVA: 0x0024B10C File Offset: 0x0024930C
	public int WeatherGetDuration(string _weatherGroup, out Vector2i _delay)
	{
		BiomeDefinition.WeatherGroup weatherGroup = this.FindWeatherGroup(_weatherGroup);
		if (weatherGroup != null)
		{
			_delay = weatherGroup.delay;
			return weatherGroup.duration;
		}
		_delay = Vector2i.zero;
		return 0;
	}

	// Token: 0x06005DFC RID: 24060 RVA: 0x0024B144 File Offset: 0x00249344
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeDefinition.WeatherGroup FindWeatherGroup(string _name)
	{
		for (int i = 0; i < this.weatherGroups.Count; i++)
		{
			BiomeDefinition.WeatherGroup weatherGroup = this.weatherGroups[i];
			if (weatherGroup.name == _name)
			{
				return weatherGroup;
			}
		}
		return null;
	}

	// Token: 0x06005DFD RID: 24061 RVA: 0x0024B188 File Offset: 0x00249388
	[PublicizedFrom(EAccessModifier.Private)]
	public int FindWeatherGroupIndex(string _name)
	{
		for (int i = 0; i < this.weatherGroups.Count; i++)
		{
			if (this.weatherGroups[i].name == _name)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06005DFE RID: 24062 RVA: 0x0024B1C8 File Offset: 0x002493C8
	[PublicizedFrom(EAccessModifier.Private)]
	public void SelectWeatherGroup(int _index)
	{
		BiomeDefinition.WeatherGroup weatherGroup = this.weatherGroups[_index];
		this.weatherName = weatherGroup.name;
		this.weatherSpectrum = weatherGroup.spectrum;
		this.currentWeatherGroupIndex = _index;
		this.currentWeatherGroup = weatherGroup;
		for (int i = 0; i < 5; i++)
		{
			float randomValue = weatherGroup.probabilities.GetRandomValue((BiomeDefinition.Probabilities.ProbType)i);
			this.weatherValues[i] = randomValue;
		}
	}

	// Token: 0x06005DFF RID: 24063 RVA: 0x0024B22C File Offset: 0x0024942C
	public void SetWeatherGroup(int _index)
	{
		this.currentWeatherGroupIndex = _index;
		BiomeDefinition.WeatherGroup weatherGroup = this.weatherGroups[_index];
		this.currentWeatherGroup = weatherGroup;
		this.weatherSpectrum = weatherGroup.spectrum;
	}

	// Token: 0x040048A4 RID: 18596
	public float currentPlayerIntensity;

	// Token: 0x040048A5 RID: 18597
	public const string BiomeNameLocalizationPrefix = "biome_";

	// Token: 0x040048A6 RID: 18598
	public static string[] BiomeNames = new string[]
	{
		"any", "snow", "forest", "pine_forest", "plains", "desert", "water", "radiated", "wasteland", "burnt_forest",
		"city", "city_wasteland", "wasteland_hub", "caveFloor", "caveCeiling"
	};

	// Token: 0x040048A7 RID: 18599
	public static uint[] BiomeColors = new uint[]
	{
		0U, 16777215U, 0U, 16384U, 0U, 16770167U, 25599U, 0U, 16754688U, 12189951U,
		8421504U, 12632256U, 10526880U, 0U, 0U
	};

	// Token: 0x040048A8 RID: 18600
	public readonly byte m_Id;

	// Token: 0x040048A9 RID: 18601
	public readonly BiomeDefinition.BiomeType m_BiomeType;

	// Token: 0x040048AA RID: 18602
	public byte subId;

	// Token: 0x040048AB RID: 18603
	public readonly string m_sBiomeName;

	// Token: 0x040048AC RID: 18604
	public readonly string LocalizedName;

	// Token: 0x040048AD RID: 18605
	public uint m_uiColor;

	// Token: 0x040048AE RID: 18606
	public string m_SpectrumName;

	// Token: 0x040048AF RID: 18607
	public static Dictionary<string, byte> nameToId;

	// Token: 0x040048B0 RID: 18608
	public int m_RadiationLevel;

	// Token: 0x040048B1 RID: 18609
	public int Difficulty = 1;

	// Token: 0x040048B2 RID: 18610
	public List<BiomeLayer> m_Layers;

	// Token: 0x040048B3 RID: 18611
	public List<BiomeBlockDecoration> m_DecoBlocks;

	// Token: 0x040048B4 RID: 18612
	public List<BiomeBlockDecoration> m_DistantDecoBlocks;

	// Token: 0x040048B5 RID: 18613
	public List<BiomePrefabDecoration> m_DecoPrefabs;

	// Token: 0x040048B6 RID: 18614
	public List<BiomeBluffDecoration> m_DecoBluffs;

	// Token: 0x040048B7 RID: 18615
	public List<BiomeDefinition.WeatherGroup> weatherGroups = new List<BiomeDefinition.WeatherGroup>();

	// Token: 0x040048B8 RID: 18616
	public string weatherName;

	// Token: 0x040048B9 RID: 18617
	public int currentWeatherGroupIndex;

	// Token: 0x040048BA RID: 18618
	public BiomeDefinition.WeatherGroup currentWeatherGroup;

	// Token: 0x040048BB RID: 18619
	public SpectrumWeatherType weatherSpectrum;

	// Token: 0x040048BC RID: 18620
	[PublicizedFrom(EAccessModifier.Private)]
	public float[] weatherValues = new float[5];

	// Token: 0x040048BD RID: 18621
	public int TotalLayerDepth;

	// Token: 0x040048BE RID: 18622
	public List<BiomeDefinition> subbiomes = new List<BiomeDefinition>();

	// Token: 0x040048BF RID: 18623
	public float noiseFreq = 0.03f;

	// Token: 0x040048C0 RID: 18624
	public float noiseMin = 0.2f;

	// Token: 0x040048C1 RID: 18625
	public float noiseMax = 1f;

	// Token: 0x040048C2 RID: 18626
	public Vector2 noiseOffset;

	// Token: 0x040048C3 RID: 18627
	public Dictionary<int, int> Replacements = new Dictionary<int, int>();

	// Token: 0x040048C4 RID: 18628
	public float GameStageMod;

	// Token: 0x040048C5 RID: 18629
	public float GameStageBonus;

	// Token: 0x040048C6 RID: 18630
	public float LootStageMod;

	// Token: 0x040048C7 RID: 18631
	public float LootStageBonus;

	// Token: 0x040048C8 RID: 18632
	public int LootStageMin = -1;

	// Token: 0x040048C9 RID: 18633
	public int LootStageMax = -1;

	// Token: 0x040048CA RID: 18634
	public string Buff;

	// Token: 0x02000C16 RID: 3094
	public enum BiomeType
	{
		// Token: 0x040048CC RID: 18636
		Any,
		// Token: 0x040048CD RID: 18637
		Snow,
		// Token: 0x040048CE RID: 18638
		Forest,
		// Token: 0x040048CF RID: 18639
		PineForest,
		// Token: 0x040048D0 RID: 18640
		Plains,
		// Token: 0x040048D1 RID: 18641
		Desert,
		// Token: 0x040048D2 RID: 18642
		Water,
		// Token: 0x040048D3 RID: 18643
		Radiated,
		// Token: 0x040048D4 RID: 18644
		Wasteland,
		// Token: 0x040048D5 RID: 18645
		burnt_forest,
		// Token: 0x040048D6 RID: 18646
		city,
		// Token: 0x040048D7 RID: 18647
		city_wasteland,
		// Token: 0x040048D8 RID: 18648
		wasteland_hub,
		// Token: 0x040048D9 RID: 18649
		caveFloor,
		// Token: 0x040048DA RID: 18650
		caveCeiling
	}

	// Token: 0x02000C17 RID: 3095
	public class Probabilities
	{
		// Token: 0x06005E01 RID: 24065 RVA: 0x0024B310 File Offset: 0x00249510
		public Probabilities()
		{
			this.probabilities = new List<Vector3>[5];
			for (int i = 0; i < 5; i++)
			{
				this.probabilities[i] = new List<Vector3>();
			}
		}

		// Token: 0x06005E02 RID: 24066 RVA: 0x0024B348 File Offset: 0x00249548
		public void AddProbability(BiomeDefinition.Probabilities.ProbType _type, Vector2 _range, float _probability)
		{
			this.probabilities[(int)_type].Add(new Vector3(_range.x, _range.y, _probability));
		}

		// Token: 0x06005E03 RID: 24067 RVA: 0x0024B378 File Offset: 0x00249578
		public Vector2 CalcMinMaxPossibleValue(BiomeDefinition.Probabilities.ProbType type)
		{
			Vector2 vector = new Vector2(float.MaxValue, float.MinValue);
			List<Vector3> list = this.probabilities[(int)type];
			for (int i = 0; i < list.Count; i++)
			{
				Vector3 vector2 = list[i];
				if (vector2.x < vector.x)
				{
					vector.x = vector2.x;
				}
				if (vector2.y > vector.y)
				{
					vector.y = vector2.y;
				}
			}
			return vector;
		}

		// Token: 0x06005E04 RID: 24068 RVA: 0x0024B3F0 File Offset: 0x002495F0
		public float GetRandomValue(BiomeDefinition.Probabilities.ProbType _type)
		{
			GameRandom gameRandom = GameManager.Instance.World.GetGameRandom();
			float randomFloat = gameRandom.RandomFloat;
			float num = 0f;
			List<Vector3> list = this.probabilities[(int)_type];
			for (int i = 0; i < list.Count; i++)
			{
				Vector3 vector = list[i];
				num += vector.z;
				if (randomFloat < num)
				{
					float randomFloat2 = gameRandom.RandomFloat;
					return vector.x * randomFloat2 + vector.y * (1f - randomFloat2);
				}
			}
			return 0f;
		}

		// Token: 0x06005E05 RID: 24069 RVA: 0x0024B47C File Offset: 0x0024967C
		public void Normalize()
		{
			for (int i = 0; i < 5; i++)
			{
				List<Vector3> list = this.probabilities[i];
				float num = 0f;
				for (int j = 0; j < list.Count; j++)
				{
					num += list[j].z;
				}
				for (int k = 0; k < list.Count; k++)
				{
					Vector3 vector = list[k];
					vector.z /= num;
					list[k] = vector;
				}
			}
		}

		// Token: 0x040048DB RID: 18651
		public const int ProbTypeCount = 5;

		// Token: 0x040048DC RID: 18652
		[PublicizedFrom(EAccessModifier.Private)]
		public List<Vector3>[] probabilities;

		// Token: 0x02000C18 RID: 3096
		public enum ProbType
		{
			// Token: 0x040048DE RID: 18654
			Temperature,
			// Token: 0x040048DF RID: 18655
			Precipitation,
			// Token: 0x040048E0 RID: 18656
			CloudThickness,
			// Token: 0x040048E1 RID: 18657
			Wind,
			// Token: 0x040048E2 RID: 18658
			Fog,
			// Token: 0x040048E3 RID: 18659
			Count
		}
	}

	// Token: 0x02000C19 RID: 3097
	public class WeatherGroup
	{
		// Token: 0x06005E06 RID: 24070 RVA: 0x0024B4F9 File Offset: 0x002496F9
		public void AddProbability(BiomeDefinition.Probabilities.ProbType _type, Vector2 _range, float _probability)
		{
			this.probabilities.AddProbability(_type, _range, _probability);
		}

		// Token: 0x040048E4 RID: 18660
		public string name;

		// Token: 0x040048E5 RID: 18661
		public int stormLevel;

		// Token: 0x040048E6 RID: 18662
		public float prob;

		// Token: 0x040048E7 RID: 18663
		public int duration;

		// Token: 0x040048E8 RID: 18664
		public Vector2i delay;

		// Token: 0x040048E9 RID: 18665
		public string buffName;

		// Token: 0x040048EA RID: 18666
		public SpectrumWeatherType spectrum;

		// Token: 0x040048EB RID: 18667
		public BiomeDefinition.Probabilities probabilities = new BiomeDefinition.Probabilities();
	}
}
