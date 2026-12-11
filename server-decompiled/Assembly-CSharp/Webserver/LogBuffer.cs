using System;
using System.Collections.Generic;
using UnityEngine;

namespace Webserver
{
	// Token: 0x02001B29 RID: 6953
	public class LogBuffer
	{
		// Token: 0x14000119 RID: 281
		// (add) Token: 0x0600D12A RID: 53546 RVA: 0x004BAA08 File Offset: 0x004B8C08
		// (remove) Token: 0x0600D12B RID: 53547 RVA: 0x004BAA3C File Offset: 0x004B8C3C
		public static event Action<LogBuffer.LogEntry> EntryAdded;

		// Token: 0x0600D12C RID: 53548 RVA: 0x004BAA6F File Offset: 0x004B8C6F
		public static void Init()
		{
			if (LogBuffer.instance == null)
			{
				LogBuffer.instance = new LogBuffer();
			}
		}

		// Token: 0x0600D12D RID: 53549 RVA: 0x004BAA82 File Offset: 0x004B8C82
		[PublicizedFrom(EAccessModifier.Private)]
		public LogBuffer()
		{
			Log.LogCallbacksExtendedData += new Log.LogCallbackExtendedDataDelegate(this.LogCallback);
		}

		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x0600D12E RID: 53550 RVA: 0x004BAAB1 File Offset: 0x004B8CB1
		public static LogBuffer Instance
		{
			get
			{
				LogBuffer logBuffer;
				if ((logBuffer = LogBuffer.instance) == null)
				{
					logBuffer = (LogBuffer.instance = new LogBuffer());
				}
				return logBuffer;
			}
		}

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x0600D12F RID: 53551 RVA: 0x004BAAC8 File Offset: 0x004B8CC8
		public int OldestLine
		{
			get
			{
				List<LogBuffer.LogEntry> list = this.logEntries;
				int num;
				lock (list)
				{
					num = this.listOffset;
				}
				return num;
			}
		}

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x0600D130 RID: 53552 RVA: 0x004BAB0C File Offset: 0x004B8D0C
		public int LatestLine
		{
			get
			{
				List<LogBuffer.LogEntry> list = this.logEntries;
				int num;
				lock (list)
				{
					num = this.listOffset + this.logEntries.Count - 1;
				}
				return num;
			}
		}

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x0600D131 RID: 53553 RVA: 0x004BAB5C File Offset: 0x004B8D5C
		public int StoredLines
		{
			get
			{
				List<LogBuffer.LogEntry> list = this.logEntries;
				int count;
				lock (list)
				{
					count = this.logEntries.Count;
				}
				return count;
			}
		}

		// Token: 0x17001A71 RID: 6769
		public LogBuffer.LogEntry this[int _index]
		{
			get
			{
				List<LogBuffer.LogEntry> list = this.logEntries;
				lock (list)
				{
					if (_index >= this.listOffset && _index < this.listOffset + this.logEntries.Count)
					{
						return this.logEntries[_index];
					}
				}
				return null;
			}
		}

		// Token: 0x0600D133 RID: 53555 RVA: 0x004BAC10 File Offset: 0x004B8E10
		[PublicizedFrom(EAccessModifier.Private)]
		public void LogCallback(string _formattedMsg, string _plainMsg, string _trace, LogType _type, DateTime _timestamp, long _uptime, in LoggerData _data = null)
		{
			List<LogBuffer.LogEntry> list = this.logEntries;
			lock (list)
			{
				LogBuffer.LogEntry logEntry = new LogBuffer.LogEntry(this.listOffset + this.logEntries.Count, _timestamp, _plainMsg, _trace, _type, _uptime);
				this.logEntries.Add(logEntry);
				Action<LogBuffer.LogEntry> entryAdded = LogBuffer.EntryAdded;
				if (entryAdded != null)
				{
					entryAdded(logEntry);
				}
				if (this.logEntries.Count > 3000)
				{
					this.listOffset += this.logEntries.Count - 3000;
					this.logEntries.RemoveRange(0, this.logEntries.Count - 3000);
				}
			}
		}

		// Token: 0x0600D134 RID: 53556 RVA: 0x004BACD8 File Offset: 0x004B8ED8
		public List<LogBuffer.LogEntry> GetRange(ref int _start, int _count, out int _end)
		{
			List<LogBuffer.LogEntry> list = this.logEntries;
			List<LogBuffer.LogEntry> range;
			lock (list)
			{
				int num;
				if (_count < 0)
				{
					_count = -_count;
					if (_start >= this.listOffset + this.logEntries.Count)
					{
						_start = this.listOffset + this.logEntries.Count - 1;
					}
					_end = _start;
					if (_start < this.listOffset)
					{
						return this.emptyList;
					}
					_start -= _count - 1;
					if (_start < this.listOffset)
					{
						_start = this.listOffset;
					}
					num = _start - this.listOffset;
					_end++;
					_count = _end - _start;
				}
				else
				{
					if (_start < this.listOffset)
					{
						_start = this.listOffset;
					}
					if (_start >= this.listOffset + this.logEntries.Count)
					{
						_end = _start;
						return this.emptyList;
					}
					num = _start - this.listOffset;
					if (num + _count > this.logEntries.Count)
					{
						_count = this.logEntries.Count - num;
					}
					_end = _start + _count;
				}
				range = this.logEntries.GetRange(num, _count);
			}
			return range;
		}

		// Token: 0x04009E5B RID: 40539
		[PublicizedFrom(EAccessModifier.Private)]
		public const int maxEntries = 3000;

		// Token: 0x04009E5C RID: 40540
		[PublicizedFrom(EAccessModifier.Private)]
		public static LogBuffer instance;

		// Token: 0x04009E5D RID: 40541
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<LogBuffer.LogEntry> logEntries = new List<LogBuffer.LogEntry>();

		// Token: 0x04009E5E RID: 40542
		[PublicizedFrom(EAccessModifier.Private)]
		public int listOffset;

		// Token: 0x04009E60 RID: 40544
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<LogBuffer.LogEntry> emptyList = new List<LogBuffer.LogEntry>();

		// Token: 0x02001B2A RID: 6954
		public class LogEntry
		{
			// Token: 0x0600D135 RID: 53557 RVA: 0x004BAE08 File Offset: 0x004B9008
			public LogEntry(int _messageId, DateTime _timestamp, string _message, string _trace, LogType _type, long _uptime)
			{
				this.MessageId = _messageId;
				this.Timestamp = _timestamp;
				this.IsoTime = _timestamp.ToString("o");
				this.Message = _message;
				this.Trace = _trace;
				this.Type = _type;
				this.Uptime = _uptime;
			}

			// Token: 0x04009E61 RID: 40545
			public readonly int MessageId;

			// Token: 0x04009E62 RID: 40546
			public readonly DateTime Timestamp;

			// Token: 0x04009E63 RID: 40547
			public readonly string IsoTime;

			// Token: 0x04009E64 RID: 40548
			public readonly string Message;

			// Token: 0x04009E65 RID: 40549
			public readonly string Trace;

			// Token: 0x04009E66 RID: 40550
			public readonly LogType Type;

			// Token: 0x04009E67 RID: 40551
			public readonly long Uptime;
		}
	}
}
