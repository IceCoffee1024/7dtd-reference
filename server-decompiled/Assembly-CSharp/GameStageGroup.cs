using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x02000B0D RID: 2829
public sealed class GameStageGroup
{
	// Token: 0x060053CD RID: 21453 RVA: 0x00202F9C File Offset: 0x0020119C
	public GameStageGroup(GameStageDefinition _spawner)
	{
		this.spawner = _spawner;
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x00202FAC File Offset: 0x002011AC
	public static void AddGameStageGroup(string _fullName, GameStageGroup _group)
	{
		string text = GameStageGroup.CleanName(_fullName);
		GameStageGroup.groups.Add(text, _group);
		GameStageGroup.groupsFullName.Add(_fullName, _group);
	}

	// Token: 0x060053CF RID: 21455 RVA: 0x00202FD8 File Offset: 0x002011D8
	public static GameStageGroup TryGet(string _name)
	{
		GameStageGroup gameStageGroup;
		if (GameStageGroup.groups.TryGetValue(_name, out gameStageGroup))
		{
			return gameStageGroup;
		}
		return null;
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x00202FF7 File Offset: 0x002011F7
	public static void Clear()
	{
		GameStageGroup.groups.Clear();
		GameStageGroup.groupsFullName.Clear();
	}

	// Token: 0x17000931 RID: 2353
	// (get) Token: 0x060053D1 RID: 21457 RVA: 0x0020300D File Offset: 0x0020120D
	public static Dictionary<string, GameStageGroup> Groups
	{
		get
		{
			return GameStageGroup.groupsFullName;
		}
	}

	// Token: 0x060053D2 RID: 21458 RVA: 0x00203014 File Offset: 0x00201214
	public static string CleanName(string _name)
	{
		if (_name.Length > 0 && char.IsDigit(_name[0]))
		{
			_name = _name.Substring(1);
		}
		else if (_name.StartsWith("S_"))
		{
			int num = 2;
			if (_name.StartsWith("S_-"))
			{
				num = 3;
			}
			return _name.Substring(num).Replace("_", "");
		}
		return _name;
	}

	// Token: 0x060053D3 RID: 21459 RVA: 0x0020307C File Offset: 0x0020127C
	public static string MakeDisplayName(string _name)
	{
		bool flag = false;
		foreach (char c in _name)
		{
			if (!char.IsDigit(c))
			{
				if (char.IsUpper(c) && flag)
				{
					GameStageGroup.stringBuilder.Append(' ');
				}
				GameStageGroup.stringBuilder.Append(c);
				flag = true;
			}
		}
		_name = GameStageGroup.stringBuilder.ToString();
		GameStageGroup.stringBuilder.Clear();
		return _name;
	}

	// Token: 0x040041A9 RID: 16809
	public const string cDefaultGroupName = "GroupGenericZombie";

	// Token: 0x040041AA RID: 16810
	public readonly GameStageDefinition spawner;

	// Token: 0x040041AB RID: 16811
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, GameStageGroup> groups = new Dictionary<string, GameStageGroup>();

	// Token: 0x040041AC RID: 16812
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, GameStageGroup> groupsFullName = new Dictionary<string, GameStageGroup>();

	// Token: 0x040041AD RID: 16813
	[PublicizedFrom(EAccessModifier.Private)]
	public static StringBuilder stringBuilder = new StringBuilder();
}
