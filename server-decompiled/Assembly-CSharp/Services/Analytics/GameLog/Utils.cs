using System;
using System.Xml.Linq;
using BhvrAnalyticsServices.Interfaces;
using UnityEngine;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016C2 RID: 5826
	public static class Utils
	{
		// Token: 0x0600B5F3 RID: 46579 RVA: 0x004404C1 File Offset: 0x0043E6C1
		public static void EnableGameLogs()
		{
			Log.LogCallbacksExtendedData -= new Log.LogCallbackExtendedDataDelegate(Utils.LogOnLogCallbacksGameLog);
			Log.LogCallbacksExtendedData += new Log.LogCallbackExtendedDataDelegate(Utils.LogOnLogCallbacksGameLog);
			ServiceProvider.Instance.Get<IAnalyticsService>().GameLogsEnabled = true;
		}

		// Token: 0x0600B5F4 RID: 46580 RVA: 0x004404F5 File Offset: 0x0043E6F5
		public static void DisableGameLogs()
		{
			Log.LogCallbacksExtendedData -= new Log.LogCallbackExtendedDataDelegate(Utils.LogOnLogCallbacksGameLog);
			ServiceProvider.Instance.Get<IAnalyticsService>().GameLogsEnabled = false;
		}

		// Token: 0x0600B5F5 RID: 46581 RVA: 0x00440518 File Offset: 0x0043E718
		public static void UpdateConfig(XmlFile xmlFile)
		{
			XElement root = xmlFile.XmlDoc.Root;
			if (root == null)
			{
				Log.Out(string.Format("Could not load GameLog xml config from file {0}", xmlFile));
				return;
			}
			Utils._versionEnabled = true;
			foreach (XElement xelement in root.Elements(Utils.ElementPlatform))
			{
				string text;
				if (!xelement.TryGetAttribute(Utils.AttributeName, out text))
				{
					throw new XmlLoadException("GameLogConfig", xelement, "Platform node attribute 'name' missing");
				}
				if (text.Equals(Utils.PlatformDefault, StringComparison.OrdinalIgnoreCase) || text.Equals(Application.platform.ToStringCached<RuntimePlatform>(), StringComparison.OrdinalIgnoreCase))
				{
					foreach (XElement xelement2 in xelement.Elements())
					{
						string text3;
						if (xelement2.Name == Utils.ElementEnabled)
						{
							string text2;
							Utils._gameLogEnabled = xelement2.TryGetAttribute(Utils.AttributeValue, out text2) && text2.Equals("true", StringComparison.OrdinalIgnoreCase);
						}
						else if (xelement2.Name == Utils.ElementExcludedVersions && xelement2.TryGetAttribute(Utils.AttributeValue, out text3))
						{
							foreach (string text4 in text3.Split(",", StringSplitOptions.None))
							{
								if (Constants.cVersionInformation.SerializableString.ContainsCaseInsensitive(text4.Trim()))
								{
									Utils._versionEnabled = false;
									break;
								}
							}
						}
					}
				}
			}
			if (Utils._gameLogEnabled && Utils._versionEnabled)
			{
				Utils.EnableGameLogs();
				return;
			}
			Utils.DisableGameLogs();
		}

		// Token: 0x0600B5F6 RID: 46582 RVA: 0x0044070C File Offset: 0x0043E90C
		[PublicizedFrom(EAccessModifier.Private)]
		public static void LogOnLogCallbacksGameLog(string formattedMessage, string plainMessage, string trace, LogType type, DateTime timestamp, long uptime, in LoggerData data = null)
		{
			if (Application.isEditor)
			{
				return;
			}
			if (type == LogType.Exception)
			{
				ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(new LoggerEventData(plainMessage, trace, type.ToStringCached<LogType>(), in data));
			}
		}

		// Token: 0x04008849 RID: 34889
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool _gameLogEnabled = true;

		// Token: 0x0400884A RID: 34890
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool _versionEnabled = true;

		// Token: 0x0400884B RID: 34891
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly string PlatformDefault = "DEFAULT";

		// Token: 0x0400884C RID: 34892
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly string ElementPlatform = "platform";

		// Token: 0x0400884D RID: 34893
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly string ElementEnabled = "enabled";

		// Token: 0x0400884E RID: 34894
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly string ElementExcludedVersions = "excludedversions";

		// Token: 0x0400884F RID: 34895
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly string AttributeValue = "value";

		// Token: 0x04008850 RID: 34896
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly string AttributeName = "name";
	}
}
