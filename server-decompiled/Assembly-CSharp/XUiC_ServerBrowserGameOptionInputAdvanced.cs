using System;
using System.Text.RegularExpressions;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000DE6 RID: 3558
[Preserve]
public class XUiC_ServerBrowserGameOptionInputAdvanced : XUiController
{
	// Token: 0x06006C58 RID: 27736 RVA: 0x002A846C File Offset: 0x002A666C
	public override void Init()
	{
		base.Init();
		this.gameInfoInt = EnumUtils.Parse<GameInfoInt>(this.viewComponent.ID, false);
		this.valueField = base.GetChildById("value").GetChildByType<XUiC_TextInput>();
		this.valueField.OnChangeHandler += this.ControlText_OnChangeHandler;
	}

	// Token: 0x06006C59 RID: 27737 RVA: 0x002A84C3 File Offset: 0x002A66C3
	[PublicizedFrom(EAccessModifier.Private)]
	public void ControlText_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		if (!this.parse())
		{
			this.valueField.ActiveTextColor = Color.red;
			return;
		}
		this.valueField.ActiveTextColor = Color.white;
		Action<XUiC_ServerBrowserGameOptionInputAdvanced> onValueChanged = this.OnValueChanged;
		if (onValueChanged == null)
		{
			return;
		}
		onValueChanged(this);
	}

	// Token: 0x06006C5A RID: 27738 RVA: 0x002A8500 File Offset: 0x002A6700
	[PublicizedFrom(EAccessModifier.Private)]
	public bool parse()
	{
		string text = this.gameInfoInt.ToStringCached<GameInfoInt>();
		string text2 = this.valueField.Text;
		if (text2.Length == 0)
		{
			this.filter = new XUiC_ServersList.UiServerFilter(text, XUiC_ServersList.EnumServerLists.Regular, null, IServerListInterface.ServerFilter.EServerFilterType.Any, 0, 0, false, null);
			return true;
		}
		Match match = XUiC_ServerBrowserGameOptionInputAdvanced.rangeMatcher.Match(text2);
		if (match.Success)
		{
			int minVal;
			if (!StringParsers.TryParseSInt32(match.Groups[1].Value, out minVal))
			{
				return false;
			}
			int maxVal;
			if (!StringParsers.TryParseSInt32(match.Groups[2].Value, out maxVal))
			{
				return false;
			}
			this.filter = new XUiC_ServersList.UiServerFilter(text, XUiC_ServersList.EnumServerLists.Regular, delegate(XUiC_ServersList.ListEntry _entry)
			{
				int value2 = _entry.GameServerInfo.GetValue(this.gameInfoInt);
				return value2 >= minVal && value2 <= maxVal;
			}, IServerListInterface.ServerFilter.EServerFilterType.IntRange, minVal, maxVal, false, null);
			return true;
		}
		else
		{
			match = XUiC_ServerBrowserGameOptionInputAdvanced.comparisonMatcher.Match(text2);
			if (!match.Success)
			{
				return false;
			}
			string value3 = match.Groups[1].Value;
			int value;
			if (!StringParsers.TryParseSInt32(match.Groups[2].Value, out value))
			{
				return false;
			}
			int num = 0;
			int num2 = 0;
			uint num3 = <PrivateImplementationDetails>.ComputeStringHash(value3);
			Func<XUiC_ServersList.ListEntry, bool> func;
			IServerListInterface.ServerFilter.EServerFilterType eserverFilterType;
			if (num3 > 990687777U)
			{
				if (num3 <= 2428715011U)
				{
					if (num3 != 2166136261U)
					{
						if (num3 != 2415188796U)
						{
							if (num3 != 2428715011U)
							{
								goto IL_037C;
							}
							if (!(value3 == "!="))
							{
								goto IL_037C;
							}
							goto IL_035F;
						}
						else if (!(value3 == "=<"))
						{
							goto IL_037C;
						}
					}
					else
					{
						if (value3 == null)
						{
							goto IL_037C;
						}
						if (value3.Length != 0)
						{
							goto IL_037C;
						}
						goto IL_0306;
					}
				}
				else if (num3 != 2431966415U)
				{
					if (num3 != 2448744034U)
					{
						if (num3 != 2499223986U)
						{
							goto IL_037C;
						}
						if (!(value3 == "<="))
						{
							goto IL_037C;
						}
					}
					else
					{
						if (!(value3 == "=>"))
						{
							goto IL_037C;
						}
						goto IL_0323;
					}
				}
				else
				{
					if (!(value3 == "=="))
					{
						goto IL_037C;
					}
					goto IL_0306;
				}
				func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) <= value;
				eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMax;
				num2 = value;
				goto IL_0382;
			}
			if (num3 <= 604802540U)
			{
				if (num3 != 284975636U)
				{
					if (num3 != 604802540U)
					{
						goto IL_037C;
					}
					if (!(value3 == "!"))
					{
						goto IL_037C;
					}
					goto IL_035F;
				}
				else
				{
					if (!(value3 == ">="))
					{
						goto IL_037C;
					}
					goto IL_0323;
				}
			}
			else if (num3 != 940354920U)
			{
				if (num3 != 957132539U)
				{
					if (num3 != 990687777U)
					{
						goto IL_037C;
					}
					if (!(value3 == ">"))
					{
						goto IL_037C;
					}
					func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) > value;
					eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMin;
					num = value + 1;
					goto IL_0382;
				}
				else
				{
					if (!(value3 == "<"))
					{
						goto IL_037C;
					}
					func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) < value;
					eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMax;
					num2 = value - 1;
					goto IL_0382;
				}
			}
			else if (!(value3 == "="))
			{
				goto IL_037C;
			}
			IL_0306:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) == value;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntValue;
			num = value;
			goto IL_0382;
			IL_0323:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) >= value;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMin;
			num = value;
			goto IL_0382;
			IL_035F:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) != value;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntNotValue;
			num = value;
			goto IL_0382;
			IL_037C:
			throw new ArgumentOutOfRangeException();
			IL_0382:
			this.filter = new XUiC_ServersList.UiServerFilter(text, XUiC_ServersList.EnumServerLists.Regular, func, eserverFilterType, num, num2, false, null);
			return true;
		}
	}

	// Token: 0x06006C5B RID: 27739 RVA: 0x002A88A9 File Offset: 0x002A6AA9
	public XUiC_ServersList.UiServerFilter GetFilter()
	{
		return this.filter;
	}

	// Token: 0x040052E8 RID: 21224
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput valueField;

	// Token: 0x040052E9 RID: 21225
	[PublicizedFrom(EAccessModifier.Private)]
	public GameInfoInt gameInfoInt;

	// Token: 0x040052EA RID: 21226
	public Action<XUiC_ServerBrowserGameOptionInputAdvanced> OnValueChanged;

	// Token: 0x040052EB RID: 21227
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ServersList.UiServerFilter filter;

	// Token: 0x040052EC RID: 21228
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex rangeMatcher = new Regex("^\\s*(\\d+)\\s*-\\s*(\\d+)\\s*$");

	// Token: 0x040052ED RID: 21229
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex comparisonMatcher = new Regex("^\\s*(|<|<=|=|==|>=|>|!|!=)\\s*(\\d+)\\s*$");
}
