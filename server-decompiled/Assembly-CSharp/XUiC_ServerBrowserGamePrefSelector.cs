using System;
using System.Globalization;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000DF0 RID: 3568
[Preserve]
public class XUiC_ServerBrowserGamePrefSelector : XUiController
{
	// Token: 0x17000C0A RID: 3082
	// (get) Token: 0x06006C89 RID: 27785 RVA: 0x002A9438 File Offset: 0x002A7638
	public GamePrefs.EnumType ValueType
	{
		get
		{
			return this.valueType;
		}
	}

	// Token: 0x17000C0B RID: 3083
	// (get) Token: 0x06006C8A RID: 27786 RVA: 0x002A9440 File Offset: 0x002A7640
	public GameInfoBool GameInfoBool
	{
		get
		{
			return this.gameInfoBool;
		}
	}

	// Token: 0x17000C0C RID: 3084
	// (get) Token: 0x06006C8B RID: 27787 RVA: 0x002A9448 File Offset: 0x002A7648
	public GameInfoInt GameInfoInt
	{
		get
		{
			return this.gameInfoInt;
		}
	}

	// Token: 0x17000C0D RID: 3085
	// (get) Token: 0x06006C8C RID: 27788 RVA: 0x002A9450 File Offset: 0x002A7650
	// (set) Token: 0x06006C8D RID: 27789 RVA: 0x002A9458 File Offset: 0x002A7658
	public Func<int, int> ValuePreDisplayModifierFunc
	{
		get
		{
			return this.valuePreDisplayModifierFunc;
		}
		set
		{
			this.valuePreDisplayModifierFunc = value;
			if (this.valuePreDisplayModifierFunc != null)
			{
				this.setupOptions();
			}
		}
	}

	// Token: 0x06006C8E RID: 27790 RVA: 0x002A9470 File Offset: 0x002A7670
	public override void Init()
	{
		base.Init();
		if (EnumUtils.TryParse<GameInfoBool>(this.viewComponent.ID, out this.gameInfoBool, false))
		{
			this.valueType = GamePrefs.EnumType.Bool;
		}
		else
		{
			this.gameInfoBool = (GameInfoBool)(-1);
		}
		if (EnumUtils.TryParse<GameInfoInt>(this.viewComponent.ID, out this.gameInfoInt, false))
		{
			this.valueType = GamePrefs.EnumType.Int;
		}
		else
		{
			this.gameInfoInt = (GameInfoInt)(-1);
		}
		this.controlCombo = base.GetChildById("ControlCombo").GetChildByType<XUiC_ComboBoxList<XUiC_ServerBrowserGamePrefSelector.GameOptionValue>>();
		this.controlCombo.OnValueChanged += this.ControlCombo_OnValueChanged;
		this.setupOptions();
	}

	// Token: 0x06006C8F RID: 27791 RVA: 0x002A9508 File Offset: 0x002A7708
	[XuiXmlAttribute("values", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValues(string _value)
	{
		if (_value.Length <= 0)
		{
			return;
		}
		string[] array = _value.Split(',', StringSplitOptions.None);
		this.valuesFromXml = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			this.valuesFromXml[i] = StringParsers.ParseSInt32(array[i], 0, -1, NumberStyles.Integer);
		}
	}

	// Token: 0x06006C90 RID: 27792 RVA: 0x002A9558 File Offset: 0x002A7758
	[XuiXmlAttribute("display_names", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeDisplayNames(string _value)
	{
		if (_value.Length <= 0)
		{
			return;
		}
		this.namesFromXml = _value.Split(',', StringSplitOptions.None);
		for (int i = 0; i < this.namesFromXml.Length; i++)
		{
			this.namesFromXml[i] = this.namesFromXml[i].Trim();
		}
	}

	// Token: 0x06006C91 RID: 27793 RVA: 0x002A95A6 File Offset: 0x002A77A6
	[XuiXmlAttribute("value_localization_prefix", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeValueLocalizationPrefix(string _value)
	{
		if (_value.Length > 0)
		{
			this.valueLocalizationPrefixFromXml = _value.Trim();
		}
	}

	// Token: 0x06006C92 RID: 27794 RVA: 0x002A95C0 File Offset: 0x002A77C0
	[PublicizedFrom(EAccessModifier.Private)]
	public string getGameInfoName()
	{
		GamePrefs.EnumType enumType = this.valueType;
		string text;
		if (enumType != GamePrefs.EnumType.Int)
		{
			if (enumType == GamePrefs.EnumType.Bool)
			{
				text = this.gameInfoBool.ToStringCached<GameInfoBool>();
			}
			else
			{
				text = null;
			}
		}
		else
		{
			text = this.gameInfoInt.ToStringCached<GameInfoInt>();
		}
		return text;
	}

	// Token: 0x06006C93 RID: 27795 RVA: 0x002A95FC File Offset: 0x002A77FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void setupOptions()
	{
		string[] array = null;
		if (this.valueType == GamePrefs.EnumType.Int)
		{
			if (this.valuesFromXml == null)
			{
				if (this.namesFromXml == null)
				{
					throw new Exception("Illegal option setup for " + this.getGameInfoName() + " (no values and no names specified)");
				}
				this.valuesFromXml = new int[this.namesFromXml.Length];
				for (int i = 0; i < this.valuesFromXml.Length; i++)
				{
					this.valuesFromXml[i] = i;
				}
			}
			array = new string[this.valuesFromXml.Length];
			if (this.namesFromXml == null || this.namesFromXml.Length != this.valuesFromXml.Length)
			{
				for (int j = 0; j < this.valuesFromXml.Length; j++)
				{
					if (this.namesFromXml != null && j < this.namesFromXml.Length)
					{
						array[j] = Localization.Get(this.namesFromXml[j], false, null);
					}
					else
					{
						int num = this.valuesFromXml[j];
						if (this.valuePreDisplayModifierFunc != null)
						{
							num = this.valuePreDisplayModifierFunc(num);
						}
						array[j] = string.Format(Localization.Get(this.valueLocalizationPrefixFromXml + ((num == 1) ? "" : "s"), false, null), num);
					}
				}
			}
			else
			{
				for (int k = 0; k < this.namesFromXml.Length; k++)
				{
					array[k] = Localization.Get(this.namesFromXml[k], false, null);
				}
			}
		}
		else if (this.valueType == GamePrefs.EnumType.Bool)
		{
			this.valuesFromXml = new int[] { 0, 1 };
			array = new string[]
			{
				Localization.Get("goOff", false, null),
				Localization.Get("goOn", false, null)
			};
		}
		this.controlCombo.Elements.Clear();
		XUiC_ServerBrowserGamePrefSelector.GameOptionValue gameOptionValue = new XUiC_ServerBrowserGamePrefSelector.GameOptionValue(int.MinValue, Localization.Get("goAnyValue", false, null));
		this.controlCombo.Elements.Add(gameOptionValue);
		if (this.valuesFromXml == null)
		{
			throw new Exception("Illegal option setup for " + this.getGameInfoName() + " (values still null)");
		}
		if (array == null)
		{
			throw new Exception("Illegal option setup for " + this.getGameInfoName() + " (names null)");
		}
		for (int l = 0; l < this.valuesFromXml.Length; l++)
		{
			gameOptionValue = new XUiC_ServerBrowserGamePrefSelector.GameOptionValue(this.valuesFromXml[l], array[l]);
			this.controlCombo.Elements.Add(gameOptionValue);
		}
	}

	// Token: 0x06006C94 RID: 27796 RVA: 0x002A9850 File Offset: 0x002A7A50
	[PublicizedFrom(EAccessModifier.Private)]
	public void ControlCombo_OnValueChanged(XUiController _sender, XUiC_ServerBrowserGamePrefSelector.GameOptionValue _oldValue, XUiC_ServerBrowserGamePrefSelector.GameOptionValue _newValue)
	{
		Action<XUiC_ServerBrowserGamePrefSelector> onValueChanged = this.OnValueChanged;
		if (onValueChanged == null)
		{
			return;
		}
		onValueChanged(this);
	}

	// Token: 0x06006C95 RID: 27797 RVA: 0x002A9864 File Offset: 0x002A7A64
	public void SetCurrentValue(object _value)
	{
		try
		{
			if (this.valueType == GamePrefs.EnumType.Int)
			{
				int num = (int)_value;
				bool flag = false;
				for (int i = 1; i < this.controlCombo.Elements.Count; i++)
				{
					if (this.controlCombo.Elements[i].Value == num)
					{
						this.controlCombo.SelectedIndex = i;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.controlCombo.SelectedIndex = this.controlCombo.MinIndex;
				}
			}
			else if (this.valueType == GamePrefs.EnumType.Bool)
			{
				this.controlCombo.SelectedIndex = (((bool)_value) ? 2 : 1);
			}
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Failed to set pref value", "Engine.XUi", new SdtdErrorCodes?(SdtdErrorCodes.XUiError));
		}
	}

	// Token: 0x06006C96 RID: 27798 RVA: 0x002A9930 File Offset: 0x002A7B30
	public XUiC_ServersList.UiServerFilter GetFilter()
	{
		int value = this.controlCombo.Value.Value;
		bool flag = value == int.MinValue;
		GamePrefs.EnumType enumType = this.valueType;
		string text;
		if (enumType != GamePrefs.EnumType.Int)
		{
			if (enumType != GamePrefs.EnumType.Bool)
			{
				throw new ArgumentOutOfRangeException();
			}
			text = this.gameInfoBool.ToStringCached<GameInfoBool>();
		}
		else
		{
			text = this.gameInfoInt.ToStringCached<GameInfoInt>();
		}
		string text2 = text;
		if (flag)
		{
			return new XUiC_ServersList.UiServerFilter(text2, XUiC_ServersList.EnumServerLists.Regular, null, IServerListInterface.ServerFilter.EServerFilterType.Any, 0, 0, false, null);
		}
		int num = 0;
		bool flag2 = false;
		enumType = this.valueType;
		Func<XUiC_ServersList.ListEntry, bool> func;
		IServerListInterface.ServerFilter.EServerFilterType eserverFilterType;
		if (enumType != GamePrefs.EnumType.Int)
		{
			if (enumType != GamePrefs.EnumType.Bool)
			{
				throw new ArgumentOutOfRangeException();
			}
			bool bValue = value == 1;
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoBool) == bValue;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.BoolValue;
			flag2 = bValue;
		}
		else
		{
			int iValue = value;
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) == iValue;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntValue;
			num = iValue;
		}
		return new XUiC_ServersList.UiServerFilter(text2, XUiC_ServersList.EnumServerLists.Regular, func, eserverFilterType, num, 0, flag2, null);
	}

	// Token: 0x04005314 RID: 21268
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxList<XUiC_ServerBrowserGamePrefSelector.GameOptionValue> controlCombo;

	// Token: 0x04005315 RID: 21269
	[PublicizedFrom(EAccessModifier.Private)]
	public int[] valuesFromXml;

	// Token: 0x04005316 RID: 21270
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] namesFromXml;

	// Token: 0x04005317 RID: 21271
	[PublicizedFrom(EAccessModifier.Private)]
	public string valueLocalizationPrefixFromXml;

	// Token: 0x04005318 RID: 21272
	[PublicizedFrom(EAccessModifier.Private)]
	public GamePrefs.EnumType valueType;

	// Token: 0x04005319 RID: 21273
	[PublicizedFrom(EAccessModifier.Private)]
	public GameInfoBool gameInfoBool;

	// Token: 0x0400531A RID: 21274
	[PublicizedFrom(EAccessModifier.Private)]
	public GameInfoInt gameInfoInt;

	// Token: 0x0400531B RID: 21275
	[PublicizedFrom(EAccessModifier.Private)]
	public Func<int, int> valuePreDisplayModifierFunc;

	// Token: 0x0400531C RID: 21276
	public Action<XUiC_ServerBrowserGamePrefSelector> OnValueChanged;

	// Token: 0x02000DF1 RID: 3569
	public struct GameOptionValue
	{
		// Token: 0x06006C98 RID: 27800 RVA: 0x002A9A22 File Offset: 0x002A7C22
		public GameOptionValue(int _value, string _displayName)
		{
			this.Value = _value;
			this.displayName = _displayName;
		}

		// Token: 0x06006C99 RID: 27801 RVA: 0x002A9A32 File Offset: 0x002A7C32
		public override string ToString()
		{
			return this.displayName;
		}

		// Token: 0x0400531D RID: 21277
		public readonly int Value;

		// Token: 0x0400531E RID: 21278
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string displayName;
	}
}
