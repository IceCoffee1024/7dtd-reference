using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Webserver.UrlHandlers;

namespace Webserver.SSE
{
	// Token: 0x02001B69 RID: 7017
	public abstract class AbsEvent
	{
		// Token: 0x0600D288 RID: 53896 RVA: 0x004C51FC File Offset: 0x004C33FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbsEvent(SseHandler _parent, bool _reuseEncodingBuffer = true, string _name = null)
		{
			this.Name = _name ?? base.GetType().Name;
			this.parent = _parent;
			if (_reuseEncodingBuffer)
			{
				this.encodingBuffer = new byte[1048576];
			}
		}

		// Token: 0x0600D289 RID: 53897 RVA: 0x004C5260 File Offset: 0x004C3460
		public void AddListener(SseClient _client)
		{
			this.totalOpened++;
			this.currentlyOpen++;
			this.openClients.Add(_client);
			this.logConnectionState("Connection opened", _client);
		}

		// Token: 0x0600D28A RID: 53898 RVA: 0x004C5296 File Offset: 0x004C3496
		[PublicizedFrom(EAccessModifier.Protected)]
		public void SendData(string _eventName, string _data)
		{
			this.sendQueue.Enqueue(new ValueTuple<string, string>(_eventName, _data));
			this.parent.SignalSendQueue();
		}

		// Token: 0x0600D28B RID: 53899 RVA: 0x004C52B8 File Offset: 0x004C34B8
		public void ProcessSendQueue()
		{
			while (this.sendQueue.HasData())
			{
				ValueTuple<string, string> valueTuple = this.sendQueue.Dequeue();
				string item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				this.stringBuilder.Append("event: ");
				this.stringBuilder.AppendLine(item);
				this.stringBuilder.Append("data: ");
				this.stringBuilder.AppendLine(item2);
				this.stringBuilder.AppendLine("");
				string text = this.stringBuilder.ToString();
				this.stringBuilder.Clear();
				byte[] bytes;
				int num;
				if (this.encodingBuffer != null)
				{
					bytes = this.encodingBuffer;
					try
					{
						num = Encoding.UTF8.GetBytes(text, 0, text.Length, bytes, 0);
						goto IL_00E5;
					}
					catch (ArgumentException ex)
					{
						Log.Exception(ex, "[Web] [SSE] '" + this.Name + "': Exception while encoding data for output, most likely exceeding buffer size:", "WebServer", new SdtdErrorCodes?(SdtdErrorCodes.EncodingError));
						break;
					}
					goto IL_00D4;
				}
				goto IL_00D4;
				IL_00E5:
				this.sendBufToListeners(bytes, num);
				continue;
				IL_00D4:
				bytes = Encoding.UTF8.GetBytes(text);
				num = bytes.Length;
				goto IL_00E5;
			}
		}

		// Token: 0x0600D28C RID: 53900 RVA: 0x004C53D4 File Offset: 0x004C35D4
		[PublicizedFrom(EAccessModifier.Private)]
		public void sendBufToListeners(byte[] _bytes, int _bytesToSend)
		{
			for (int i = this.openClients.Count - 1; i >= 0; i--)
			{
				this.openClients[i].Write(_bytes, _bytesToSend);
			}
		}

		// Token: 0x0600D28D RID: 53901 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int DefaultPermissionLevel()
		{
			return 0;
		}

		// Token: 0x0600D28E RID: 53902 RVA: 0x004C5410 File Offset: 0x004C3610
		[PublicizedFrom(EAccessModifier.Private)]
		public void logConnectionState(string _message, SseClient _client)
		{
			Log.Out(string.Format("[Web] [SSE] '{0}': {1} from {2} (Left open: {3}, total opened: {4}, closed: {5})", new object[] { this.Name, _message, _client.RemoteEndpoint, this.currentlyOpen, this.totalOpened, this.totalClosed }));
		}

		// Token: 0x0600D28F RID: 53903 RVA: 0x004C5472 File Offset: 0x004C3672
		public void ClientClosed(SseClient _client)
		{
			if (this.openClients.Remove(_client))
			{
				this.currentlyOpen--;
				this.totalClosed++;
				this.logConnectionState("Closed connection", _client);
			}
		}

		// Token: 0x04009FDB RID: 40923
		[PublicizedFrom(EAccessModifier.Private)]
		public const int encodingBufferSize = 1048576;

		// Token: 0x04009FDC RID: 40924
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly SseHandler parent;

		// Token: 0x04009FDD RID: 40925
		public readonly string Name;

		// Token: 0x04009FDE RID: 40926
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly byte[] encodingBuffer;

		// Token: 0x04009FDF RID: 40927
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly StringBuilder stringBuilder = new StringBuilder();

		// Token: 0x04009FE0 RID: 40928
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<SseClient> openClients = new List<SseClient>();

		// Token: 0x04009FE1 RID: 40929
		[TupleElementNames(new string[] { "_eventName", "_data" })]
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly BlockingQueue<ValueTuple<string, string>> sendQueue = new BlockingQueue<ValueTuple<string, string>>();

		// Token: 0x04009FE2 RID: 40930
		[PublicizedFrom(EAccessModifier.Private)]
		public int currentlyOpen;

		// Token: 0x04009FE3 RID: 40931
		[PublicizedFrom(EAccessModifier.Private)]
		public int totalOpened;

		// Token: 0x04009FE4 RID: 40932
		[PublicizedFrom(EAccessModifier.Private)]
		public int totalClosed;
	}
}
