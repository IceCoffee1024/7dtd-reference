using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

// Token: 0x0200112D RID: 4397
public static class LabelUrlUtils
{
	// Token: 0x06008B22 RID: 35618 RVA: 0x00352766 File Offset: 0x00350966
	public static void RegisterLabelUrlHandler(string _type, LabelUrlUtils.HandleTextClickUrlDelegate _clickHandler, LabelUrlUtils.HandleTextHoverUrlDelegate _hoverHandler)
	{
		if (LabelUrlUtils.urlHandlers.ContainsKey(_type))
		{
			Log.Warning("Registering a new label URL handler for the type '" + _type + "'");
		}
		LabelUrlUtils.urlHandlers[_type] = new LabelUrlUtils.SHandlerData(_clickHandler, _hoverHandler);
	}

	// Token: 0x06008B23 RID: 35619 RVA: 0x0035279C File Offset: 0x0035099C
	public static void HandleLabelUrlClick(XUiView _view, UILabel _label, HashSet<string> _allowedTypes = null)
	{
		LabelUrlUtils.SHandlerData shandlerData;
		string text;
		Dictionary<string, string> dictionary;
		if (LabelUrlUtils.tryGetDataForLabelPos(_view, _label, _allowedTypes, out shandlerData, out text, out dictionary))
		{
			LabelUrlUtils.HandleTextClickUrlDelegate clickDelegate = shandlerData.ClickDelegate;
			if (clickDelegate == null)
			{
				return;
			}
			clickDelegate(_view, text, dictionary);
		}
	}

	// Token: 0x06008B24 RID: 35620 RVA: 0x003527CC File Offset: 0x003509CC
	public static void HandleLabelUrlHover(XUiView _view, UILabel _label, HashSet<string> _allowedTypes, out bool _isOverUrl, out string _tooltipText)
	{
		LabelUrlUtils.SHandlerData shandlerData;
		string text;
		Dictionary<string, string> dictionary;
		if (LabelUrlUtils.tryGetDataForLabelPos(_view, _label, _allowedTypes, out shandlerData, out text, out dictionary) && shandlerData.HoverDelegate != null)
		{
			_isOverUrl = true;
			shandlerData.HoverDelegate(_view, text, dictionary, out _tooltipText);
			return;
		}
		_isOverUrl = false;
		_tooltipText = null;
	}

	// Token: 0x06008B25 RID: 35621 RVA: 0x0035280C File Offset: 0x00350A0C
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool tryGetDataForLabelPos(XUiView _view, UILabel _label, HashSet<string> _allowedTypes, out LabelUrlUtils.SHandlerData _handler, out string _fullUrlString, out Dictionary<string, string> _urlElements)
	{
		_handler = default(LabelUrlUtils.SHandlerData);
		_urlElements = null;
		_fullUrlString = _label.GetUrlAtPosition(UICamera.lastWorldPosition);
		if (string.IsNullOrEmpty(_fullUrlString))
		{
			return false;
		}
		if (_fullUrlString.StartsWith("http://") || _fullUrlString.StartsWith("https://"))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["Type"] = "HTTP";
			dictionary["Target"] = _fullUrlString;
			_urlElements = dictionary;
		}
		else
		{
			MatchCollection matchCollection = LabelUrlUtils.urlMatcher.Matches(_fullUrlString);
			if (matchCollection.Count == 0)
			{
				Log.Warning("Text URL ('" + _fullUrlString + "'): Invalid URL");
				return false;
			}
			_urlElements = new Dictionary<string, string>();
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				_urlElements[match.Groups[1].Value] = match.Groups[2].Value;
			}
		}
		string text;
		if (!_urlElements.TryGetValue("Type", out text))
		{
			Log.Warning(string.Concat(new string[] { "Text URL ('", _fullUrlString, "'): No explicit or implicit type defined in '", _fullUrlString, "'" }));
			return false;
		}
		if (!LabelUrlUtils.urlHandlers.TryGetValue(text, out _handler))
		{
			Log.Warning(string.Concat(new string[] { "Text URL ('", _fullUrlString, "'): No handler for type '", text, "'" }));
			return false;
		}
		if (_allowedTypes != null && !_allowedTypes.Contains(text))
		{
			Log.Warning(string.Concat(new string[] { "Text URL ('", _fullUrlString, "'): URL type '", text, "' not allowed on this label" }));
			return false;
		}
		return true;
	}

	// Token: 0x06008B26 RID: 35622 RVA: 0x003529F8 File Offset: 0x00350BF8
	public static string BuildUrlFunctionString(string _type)
	{
		return "[url=Type>" + _type + "]";
	}

	// Token: 0x06008B27 RID: 35623 RVA: 0x00352A0C File Offset: 0x00350C0C
	public static string BuildUrlFunctionString(string _type, [TupleElementNames(new string[] { "key", "value" })] ValueTuple<string, string> _param1)
	{
		return string.Concat(new string[] { "[url=Type>", _type, "|", _param1.Item1, ">", _param1.Item2, "]" });
	}

	// Token: 0x06008B28 RID: 35624 RVA: 0x00352A5C File Offset: 0x00350C5C
	public static string BuildUrlFunctionString(string _type, [TupleElementNames(new string[] { "key", "value" })] ValueTuple<string, string> _param1, [TupleElementNames(new string[] { "key", "value" })] ValueTuple<string, string> _param2)
	{
		return string.Concat(new string[]
		{
			"[url=Type>", _type, "|", _param1.Item1, ">", _param1.Item2, "|", _param2.Item1, ">", _param2.Item2,
			"]"
		});
	}

	// Token: 0x06008B29 RID: 35625 RVA: 0x00352AD0 File Offset: 0x00350CD0
	public static string BuildUrlFunctionString(string _type, [TupleElementNames(new string[] { "key", "value" })] ValueTuple<string, string> _param1, [TupleElementNames(new string[] { "key", "value" })] ValueTuple<string, string> _param2, [TupleElementNames(new string[] { "key", "value" })] ValueTuple<string, string> _param3)
	{
		return string.Concat(new string[]
		{
			"[url=Type>", _type, "|", _param1.Item1, ">", _param1.Item2, "|", _param2.Item1, ">", _param2.Item2,
			"|", _param3.Item1, ">", _param3.Item2, "]"
		});
	}

	// Token: 0x06008B2A RID: 35626 RVA: 0x00352B6C File Offset: 0x00350D6C
	[PublicizedFrom(EAccessModifier.Private)]
	static LabelUrlUtils()
	{
		LabelUrlUtils.RegisterLabelUrlHandler("Chat", new LabelUrlUtils.HandleTextClickUrlDelegate(LabelUrlUtils.handleChatTargetUrlClick), new LabelUrlUtils.HandleTextHoverUrlDelegate(LabelUrlUtils.handleChatTargetUrlHover));
		LabelUrlUtils.RegisterLabelUrlHandler("HTTP", new LabelUrlUtils.HandleTextClickUrlDelegate(LabelUrlUtils.handleHttpUrl), new LabelUrlUtils.HandleTextHoverUrlDelegate(LabelUrlUtils.handleHttpUrlHover));
	}

	// Token: 0x06008B2B RID: 35627 RVA: 0x00352BD8 File Offset: 0x00350DD8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void handleChatTargetUrlHover(XUiView _sender, string _sourceUrl, Dictionary<string, string> _urlElements, out string _tooltipText)
	{
		_tooltipText = null;
		string text;
		if (!_urlElements.TryGetValue("ChatType", out text))
		{
			Log.Warning("Chat URL ('" + _sourceUrl + "'): No ChatType defined");
			return;
		}
		string text2;
		_urlElements.TryGetValue("Sender", out text2);
		EChatType echatType;
		if (!EnumUtils.TryParse<EChatType>(text, out echatType, false))
		{
			Log.Warning(string.Concat(new string[] { "Chat URL ('", _sourceUrl, "'): Invalid chat type value '", text, "'" }));
			return;
		}
		string text3;
		if (XUiC_Chat.GetChatTargetTooltip(_sender.xui, echatType, text2, out text3))
		{
			_tooltipText = "Chat with: " + text3;
		}
	}

	// Token: 0x06008B2C RID: 35628 RVA: 0x00352C78 File Offset: 0x00350E78
	[PublicizedFrom(EAccessModifier.Private)]
	public static void handleChatTargetUrlClick(XUiView _sender, string _sourceUrl, Dictionary<string, string> _urlElements)
	{
		string text;
		if (!_urlElements.TryGetValue("ChatType", out text))
		{
			Log.Warning("Chat URL ('" + _sourceUrl + "'): No ChatType defined");
			return;
		}
		string text2;
		_urlElements.TryGetValue("Sender", out text2);
		EChatType echatType;
		if (!EnumUtils.TryParse<EChatType>(text, out echatType, false))
		{
			Log.Warning(string.Concat(new string[] { "Chat URL ('", _sourceUrl, "'): Invalid chat type value '", text, "'" }));
			return;
		}
		XUiC_Chat.SetChatTarget(_sender.xui, echatType, text2);
	}

	// Token: 0x06008B2D RID: 35629 RVA: 0x00352D04 File Offset: 0x00350F04
	[PublicizedFrom(EAccessModifier.Private)]
	public static void handleHttpUrlHover(XUiView _sender, string _sourceUrl, Dictionary<string, string> _urlElements, out string _tooltipText)
	{
		_tooltipText = null;
		string text;
		if (!_urlElements.TryGetValue("Target", out text))
		{
			Log.Warning("Web URL (" + _sourceUrl + "): No Target defined");
			return;
		}
		_tooltipText = text;
	}

	// Token: 0x06008B2E RID: 35630 RVA: 0x00352D3C File Offset: 0x00350F3C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void handleHttpUrl(XUiView _sender, string _sourceUrl, Dictionary<string, string> _urlElements)
	{
		string text;
		if (!_urlElements.TryGetValue("Target", out text))
		{
			Log.Warning("Web URL (" + _sourceUrl + "): No Target defined");
			return;
		}
		XUiC_MessageBoxWindowGroup.ShowUrlConfirmationDialog(_sender.xui, text, false, null, null, null, "", null, false);
	}

	// Token: 0x04006760 RID: 26464
	public const string LabelUrlTypeFieldName = "Type";

	// Token: 0x04006761 RID: 26465
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, LabelUrlUtils.SHandlerData> urlHandlers = new Dictionary<string, LabelUrlUtils.SHandlerData>();

	// Token: 0x04006762 RID: 26466
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Regex urlMatcher = new Regex("([^|]+)>([^|]+)", RegexOptions.Compiled | RegexOptions.Singleline);

	// Token: 0x0200112E RID: 4398
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly struct SHandlerData
	{
		// Token: 0x06008B2F RID: 35631 RVA: 0x00352D85 File Offset: 0x00350F85
		public SHandlerData(LabelUrlUtils.HandleTextClickUrlDelegate _clickDelegate, LabelUrlUtils.HandleTextHoverUrlDelegate _hoverDelegate)
		{
			this.ClickDelegate = _clickDelegate;
			this.HoverDelegate = _hoverDelegate;
		}

		// Token: 0x04006763 RID: 26467
		public readonly LabelUrlUtils.HandleTextClickUrlDelegate ClickDelegate;

		// Token: 0x04006764 RID: 26468
		public readonly LabelUrlUtils.HandleTextHoverUrlDelegate HoverDelegate;
	}

	// Token: 0x0200112F RID: 4399
	// (Invoke) Token: 0x06008B31 RID: 35633
	public delegate void HandleTextClickUrlDelegate(XUiView _sender, string _sourceUrl, Dictionary<string, string> _urlElements);

	// Token: 0x02001130 RID: 4400
	// (Invoke) Token: 0x06008B35 RID: 35637
	public delegate void HandleTextHoverUrlDelegate(XUiView _sender, string _sourceUrl, Dictionary<string, string> _urlElements, out string _tooltipText);
}
