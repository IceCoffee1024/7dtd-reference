using System;
using System.Globalization;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000DEB RID: 3563
[Preserve]
public class XUiC_ServerBrowserGameOptionInputSimple : XUiController
{
	// Token: 0x06006C6F RID: 27759 RVA: 0x002A8C48 File Offset: 0x002A6E48
	public override void Init()
	{
		base.Init();
		this.gameInfoInt = EnumUtils.Parse<GameInfoInt>(this.viewComponent.ID, false);
		this.value = base.GetChildById("value").GetChildByType<XUiC_TextInput>();
		this.value.OnChangeHandler += this.ControlText_OnChangeHandler;
		XUiController childById = base.GetChildById("comparison");
		childById.OnPress += this.ComparisonLabel_OnPress;
		this.comparisonLabel = (XUiV_Label)childById.ViewComponent;
	}

	// Token: 0x06006C70 RID: 27760 RVA: 0x002A8CD0 File Offset: 0x002A6ED0
	[PublicizedFrom(EAccessModifier.Private)]
	public void ComparisonLabel_OnPress(XUiController _sender, int _mouseButton)
	{
		this.currentComparison = this.currentComparison.CycleEnum(XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Smaller, XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Larger, false, true);
		XUiV_Label xuiV_Label = this.comparisonLabel;
		string text;
		switch (this.currentComparison)
		{
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Smaller:
			text = "<";
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.SmallerEquals:
			text = "<=";
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Equals:
			text = "=";
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.LargerEquals:
			text = ">=";
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Larger:
			text = ">";
			break;
		default:
			text = this.comparisonLabel.Text;
			break;
		}
		xuiV_Label.Text = text;
		Action<XUiC_ServerBrowserGameOptionInputSimple> onValueChanged = this.OnValueChanged;
		if (onValueChanged == null)
		{
			return;
		}
		onValueChanged(this);
	}

	// Token: 0x06006C71 RID: 27761 RVA: 0x002A8D68 File Offset: 0x002A6F68
	[PublicizedFrom(EAccessModifier.Private)]
	public void ControlText_OnChangeHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		Action<XUiC_ServerBrowserGameOptionInputSimple> onValueChanged = this.OnValueChanged;
		if (onValueChanged == null)
		{
			return;
		}
		onValueChanged(this);
	}

	// Token: 0x06006C72 RID: 27762 RVA: 0x002A8D7C File Offset: 0x002A6F7C
	public XUiC_ServersList.UiServerFilter GetFilter()
	{
		string text = this.gameInfoInt.ToStringCached<GameInfoInt>();
		if (this.value.Text.Length == 0 || this.value.Text == "-")
		{
			return new XUiC_ServersList.UiServerFilter(text, XUiC_ServersList.EnumServerLists.Regular, null, IServerListInterface.ServerFilter.EServerFilterType.Any, 0, 0, false, null);
		}
		int filterVal = StringParsers.ParseSInt32(this.value.Text, 0, -1, NumberStyles.Integer);
		int num = 0;
		int num2 = 0;
		Func<XUiC_ServersList.ListEntry, bool> func;
		IServerListInterface.ServerFilter.EServerFilterType eserverFilterType;
		switch (this.currentComparison)
		{
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Smaller:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) < filterVal;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMax;
			num2 = filterVal - 1;
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.SmallerEquals:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) <= filterVal;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMax;
			num2 = filterVal;
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Equals:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) == filterVal;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntValue;
			num = filterVal;
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.LargerEquals:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) >= filterVal;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMin;
			num = filterVal;
			break;
		case XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Larger:
			func = (XUiC_ServersList.ListEntry _entry) => _entry.GameServerInfo.GetValue(this.gameInfoInt) > filterVal;
			eserverFilterType = IServerListInterface.ServerFilter.EServerFilterType.IntMin;
			num = filterVal + 1;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return new XUiC_ServersList.UiServerFilter(text, XUiC_ServersList.EnumServerLists.Regular, func, eserverFilterType, num, num2, false, null);
	}

	// Token: 0x040052FA RID: 21242
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label comparisonLabel;

	// Token: 0x040052FB RID: 21243
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput value;

	// Token: 0x040052FC RID: 21244
	[PublicizedFrom(EAccessModifier.Private)]
	public GameInfoInt gameInfoInt;

	// Token: 0x040052FD RID: 21245
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ServerBrowserGameOptionInputSimple.EComparisonType currentComparison = XUiC_ServerBrowserGameOptionInputSimple.EComparisonType.Equals;

	// Token: 0x040052FE RID: 21246
	public Action<XUiC_ServerBrowserGameOptionInputSimple> OnValueChanged;

	// Token: 0x02000DEC RID: 3564
	[PublicizedFrom(EAccessModifier.Private)]
	public enum EComparisonType
	{
		// Token: 0x04005300 RID: 21248
		Smaller,
		// Token: 0x04005301 RID: 21249
		SmallerEquals,
		// Token: 0x04005302 RID: 21250
		Equals,
		// Token: 0x04005303 RID: 21251
		LargerEquals,
		// Token: 0x04005304 RID: 21252
		Larger
	}
}
