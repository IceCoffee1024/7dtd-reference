using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Token: 0x02000002 RID: 2
public static class Log
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	// (remove) Token: 0x06000002 RID: 2 RVA: 0x00002084 File Offset: 0x00000284
	public static event Log.LogCallbackDelegate LogCallbacks;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000003 RID: 3 RVA: 0x000020B8 File Offset: 0x000002B8
	// (remove) Token: 0x06000004 RID: 4 RVA: 0x000020EC File Offset: 0x000002EC
	[Obsolete("Subscribe to Log.LogCallbacksExtendedData instead.")]
	public static event Log.LogCallbackExtendedDelegate LogCallbacksExtended;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000005 RID: 5 RVA: 0x00002120 File Offset: 0x00000320
	// (remove) Token: 0x06000006 RID: 6 RVA: 0x00002154 File Offset: 0x00000354
	public static event Log.LogCallbackExtendedDataDelegate LogCallbacksExtendedData;

	// Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
	static Log()
	{
		Application.logMessageReceivedThreaded += Log.UnityLogCallback;
		Log.InitLogStringBuilder();
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000021DD File Offset: 0x000003DD
	public static void AddOutputPath(string _path)
	{
		Log.additionalOutputPaths.Add(_path);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000021EC File Offset: 0x000003EC
	public static void WriteLine(string _logString)
	{
		object obj = Log.lockObject;
		lock (obj)
		{
			Console.WriteLine(_logString);
			foreach (string text in Log.additionalOutputPaths)
			{
				try
				{
					using (StreamWriter streamWriter = new StreamWriter(text, true))
					{
						streamWriter.WriteLine(_logString);
					}
				}
				catch (Exception)
				{
				}
			}
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000022A0 File Offset: 0x000004A0
	private static void UnityLogCallback(string _logString, string _stackTrace, LogType _type)
	{
		object obj = Log.lockObject;
		lock (obj)
		{
			LoggerData loggerData = default(LoggerData);
			DateTime dateTime;
			long num;
			string text = Log.formatMessage(_logString, _type, out dateTime, out num, in loggerData);
			DateTime dateTime2 = dateTime;
			long num2 = num;
			loggerData = new LoggerData("UNITY", null);
			Log.SendToLogListeners(text, _stackTrace, _type, dateTime2, num2, _logString, in loggerData);
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002310 File Offset: 0x00000510
	private static void SendToLogListeners(string _formattedMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime, string _message, in LoggerData _data = null)
	{
		Log.LogCallbackDelegate logCallbacks = Log.LogCallbacks;
		if (logCallbacks != null)
		{
			logCallbacks(_formattedMessage, _trace, _type);
		}
		Log.LogCallbackExtendedDelegate logCallbacksExtended = Log.LogCallbacksExtended;
		if (logCallbacksExtended != null)
		{
			logCallbacksExtended(_formattedMessage, _message, _trace, _type, _timestamp, _uptime);
		}
		Log.LogCallbackExtendedDataDelegate logCallbacksExtendedData = Log.LogCallbacksExtendedData;
		if (logCallbacksExtendedData == null)
		{
			return;
		}
		logCallbacksExtendedData(_formattedMessage, _message, _trace, _type, _timestamp, _uptime, in _data);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002361 File Offset: 0x00000561
	private static string formatUnityMessage(string _txt, in LoggerData _data = null)
	{
		return string.Format("{0}{1}", _data, _txt);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000237C File Offset: 0x0000057C
	private static void InitLogStringBuilder()
	{
		Log.logStringBuilder.Length = 20;
		Log.logStringBuilder.Capacity = 250;
		Log.logStringBuilder[4] = '-';
		Log.logStringBuilder[7] = '-';
		Log.logStringBuilder[10] = 'T';
		Log.logStringBuilder[13] = ':';
		Log.logStringBuilder[16] = ':';
		Log.logStringBuilder[19] = ' ';
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000023F8 File Offset: 0x000005F8
	private static void SetDateTime(DateTime _dt)
	{
		Log.logStringBuilder.Length = 20;
		Log.logStringBuilder[0] = (char)(_dt.Year / 1000 + 48);
		Log.logStringBuilder[1] = (char)(_dt.Year / 100 % 10 + 48);
		Log.logStringBuilder[2] = (char)(_dt.Year / 10 % 10 + 48);
		Log.logStringBuilder[3] = (char)(_dt.Year % 10 + 48);
		Log.logStringBuilder[5] = (char)(_dt.Month / 10 + 48);
		Log.logStringBuilder[6] = (char)(_dt.Month % 10 + 48);
		Log.logStringBuilder[8] = (char)(_dt.Day / 10 + 48);
		Log.logStringBuilder[9] = (char)(_dt.Day % 10 + 48);
		Log.logStringBuilder[11] = (char)(_dt.Hour / 10 + 48);
		Log.logStringBuilder[12] = (char)(_dt.Hour % 10 + 48);
		Log.logStringBuilder[14] = (char)(_dt.Minute / 10 + 48);
		Log.logStringBuilder[15] = (char)(_dt.Minute % 10 + 48);
		Log.logStringBuilder[17] = (char)(_dt.Second / 10 + 48);
		Log.logStringBuilder[18] = (char)(_dt.Second % 10 + 48);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002580 File Offset: 0x00000780
	private static string formatMessage(string _txt, LogType _logType, out DateTime _timestamp, out long _uptime, in LoggerData _data = null)
	{
		_timestamp = DateTime.Now;
		Log.SetDateTime(_timestamp);
		_uptime = Log.globalWatch.ElapsedMilliseconds;
		int num = 0;
		long num2 = _uptime;
		while (num2 > 0L || num < 4)
		{
			Log.logStringBuilder.Insert(Log.logStringBuilder.Length - num, (char)(num2 % 10L + 48L));
			num++;
			num2 /= 10L;
		}
		Log.logStringBuilder.Insert(Log.logStringBuilder.Length - 3, '.');
		string text;
		switch (_logType)
		{
		case LogType.Error:
			text = " ERR ";
			goto IL_00B8;
		case LogType.Assert:
			text = " ASS ";
			goto IL_00B8;
		case LogType.Warning:
			text = " WRN ";
			goto IL_00B8;
		case LogType.Exception:
			text = " EXC ";
			goto IL_00B8;
		}
		text = " INF ";
		IL_00B8:
		Log.logStringBuilder.Append(text);
		if (_data.Context != null)
		{
			Log.logStringBuilder.Append('[').Append(_data.Context).Append("] ");
		}
		if (_data.ErrorCode != null)
		{
			Log.logStringBuilder.Append(_data.ErrorCode).Append(": ");
		}
		Log.logStringBuilder.Append(_txt);
		return Log.logStringBuilder.ToString();
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000026C4 File Offset: 0x000008C4
	private static void masterLogStandalone(string _txt, LogType _logType, string _trace = null, in LoggerData _data = null)
	{
		object obj = Log.lockObject;
		lock (obj)
		{
			DateTime dateTime;
			long num;
			string text = Log.formatMessage(_txt, _logType, out dateTime, out num, in _data);
			Log.WriteLine(text);
			if (_trace != null)
			{
				Log.WriteLine(_trace);
			}
			Log.SendToLogListeners(text, _trace, _logType, dateTime, num, _txt, in _data);
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002724 File Offset: 0x00000924
	public static void Out(string _txt)
	{
		LoggerData loggerData;
		if (Log.isEditor)
		{
			loggerData = default(LoggerData);
			string text = Log.formatUnityMessage(_txt, in loggerData);
			object obj = Log.lockObject;
			lock (obj)
			{
				Debug.Log(text);
				return;
			}
		}
		LogType logType = LogType.Log;
		string text2 = null;
		loggerData = default(LoggerData);
		Log.masterLogStandalone(_txt, logType, text2, in loggerData);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000278C File Offset: 0x0000098C
	public static void Warning(string _txt)
	{
		LoggerData loggerData;
		if (Log.isEditor)
		{
			loggerData = default(LoggerData);
			string text = Log.formatUnityMessage(_txt, in loggerData);
			object obj = Log.lockObject;
			lock (obj)
			{
				Debug.LogWarning(text);
				return;
			}
		}
		LogType logType = LogType.Warning;
		string text2 = null;
		loggerData = default(LoggerData);
		Log.masterLogStandalone(_txt, logType, text2, in loggerData);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000027F4 File Offset: 0x000009F4
	public static void Error(string _txt)
	{
		LoggerData loggerData = default(LoggerData);
		Log.Error(_txt, in loggerData);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002810 File Offset: 0x00000A10
	public static void Error(string _txt, string _context, SdtdErrorCodes _errorCode)
	{
		LoggerData loggerData = new LoggerData(_context, new SdtdErrorCodes?(_errorCode));
		Log.Error(_txt, in loggerData);
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002834 File Offset: 0x00000A34
	public static void Error(string _txt, in LoggerData _data)
	{
		if (Log.isEditor)
		{
			string text = Log.formatUnityMessage(_txt, in _data);
			object obj = Log.lockObject;
			lock (obj)
			{
				Debug.LogError(text);
				return;
			}
		}
		Log.masterLogStandalone(_txt, LogType.Error, null, in _data);
	}

	// Token: 0x06000016 RID: 22 RVA: 0x0000288C File Offset: 0x00000A8C
	[Obsolete("Use Log.Exception(_e, _errorMessage, _context, _errorCode) instead.")]
	public static void Exception(Exception _e)
	{
		string text = null;
		LoggerData loggerData = default(LoggerData);
		Log.Exception(_e, text, in loggerData);
	}

	// Token: 0x06000017 RID: 23 RVA: 0x000028AC File Offset: 0x00000AAC
	public static void Exception(Exception _e, string _errorMessage = null, string _context = null, SdtdErrorCodes? _errorCode = null)
	{
		LoggerData loggerData = new LoggerData(_context, _errorCode);
		Log.Exception(_e, _errorMessage, in loggerData);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000028CC File Offset: 0x00000ACC
	public static void Exception(Exception _e, string _errorMessage, in LoggerData _data = null)
	{
		if (Log.isEditor)
		{
			object obj = Log.lockObject;
			lock (obj)
			{
				if (_errorMessage != null)
				{
					Debug.LogError(Log.formatUnityMessage(_errorMessage, in _data));
				}
				Debug.LogException(_e);
				return;
			}
		}
		string text = ((_errorMessage != null) ? (_errorMessage + "\n" + _e.Message) : _e.Message);
		if (_e.InnerException != null)
		{
			text = text + " ---> " + _e.InnerException.Message;
		}
		string text2 = StackTraceUtility.ExtractStringFromException(_e);
		text2 = text2.Substring(text2.IndexOf('\n') + 1);
		Log.masterLogStandalone(text, LogType.Exception, text2, in _data);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00002980 File Offset: 0x00000B80
	public static void Out(string _format, params object[] _values)
	{
		Log.Out(string.Format(_format, _values));
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0000298E File Offset: 0x00000B8E
	public static void Warning(string _format, params object[] _values)
	{
		Log.Warning(string.Format(_format, _values));
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0000299C File Offset: 0x00000B9C
	[Obsolete("Use Log.Error with an interpolated string instead, e.g. Log.Error($\"Failed {value}\").")]
	public static void Error(string _format, params object[] _values)
	{
		Log.Error(string.Format(_format, _values));
	}

	// Token: 0x04000001 RID: 1
	private const string UnityEditorLogContext = "UNITY";

	// Token: 0x04000005 RID: 5
	private static readonly bool isEditor = Application.isEditor;

	// Token: 0x04000006 RID: 6
	private static readonly object lockObject = new object();

	// Token: 0x04000007 RID: 7
	private static readonly List<string> additionalOutputPaths = new List<string>();

	// Token: 0x04000008 RID: 8
	private static readonly StringBuilder logStringBuilder = new StringBuilder();

	// Token: 0x04000009 RID: 9
	private static readonly MicroStopwatch globalWatch = new MicroStopwatch();

	// Token: 0x02000008 RID: 8
	// (Invoke) Token: 0x06000026 RID: 38
	public delegate void LogCallbackDelegate(string _msg, string _trace, LogType _type);

	// Token: 0x02000009 RID: 9
	// (Invoke) Token: 0x0600002A RID: 42
	[Obsolete("Subscribe to Log.LogCallbacksExtendedData (LogCallbackExtendedDataDelegate) instead.")]
	public delegate void LogCallbackExtendedDelegate(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime);

	// Token: 0x0200000A RID: 10
	// (Invoke) Token: 0x0600002E RID: 46
	public delegate void LogCallbackExtendedDataDelegate(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime, in LoggerData _data);
}
