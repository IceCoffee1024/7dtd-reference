using System;
using System.Net;
using System.Net.Sockets;

namespace Platform.LAN
{
	// Token: 0x02001D4E RID: 7502
	public class UdpClientSendHandler
	{
		// Token: 0x0600DE3C RID: 56892 RVA: 0x004F09B7 File Offset: 0x004EEBB7
		public UdpClientSendHandler(UdpClient _udpClient)
		{
			this.udpClient = _udpClient;
		}

		// Token: 0x0600DE3D RID: 56893 RVA: 0x004F09C8 File Offset: 0x004EEBC8
		public bool BeginSend(byte[] _message, int _length, IPEndPoint _endPoint)
		{
			try
			{
				this.isComplete = false;
				this.udpClient.BeginSend(_message, _length, _endPoint, new AsyncCallback(UdpClientSendHandler.CompleteSendAsync), this);
				return true;
			}
			catch (SocketException ex)
			{
				Log.Warning(string.Format("LAN send handler unable to start send. {0} ErrorCode: {1}", "SocketException", ex.ErrorCode));
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, "LAN send handler unable to start send", "LAN", new SdtdErrorCodes?(SdtdErrorCodes.NetworkingError));
			}
			this.isComplete = true;
			return false;
		}

		// Token: 0x0600DE3E RID: 56894 RVA: 0x004F0A60 File Offset: 0x004EEC60
		[PublicizedFrom(EAccessModifier.Private)]
		public static void CompleteSendAsync(IAsyncResult _result)
		{
			((UdpClientSendHandler)_result.AsyncState).CompleteSend(_result);
		}

		// Token: 0x0600DE3F RID: 56895 RVA: 0x004F0A74 File Offset: 0x004EEC74
		[PublicizedFrom(EAccessModifier.Private)]
		public void CompleteSend(IAsyncResult _result)
		{
			try
			{
				this.udpClient.EndSend(_result);
			}
			catch (ObjectDisposedException)
			{
			}
			catch (SocketException ex)
			{
				Log.Warning(string.Format("LAN send handler unable to complete send. {0} ErrorCode: {1}", "SocketException", ex.ErrorCode));
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, "LAN send handler unable to complete send", "LAN", new SdtdErrorCodes?(SdtdErrorCodes.NetworkingError));
			}
			this.isComplete = true;
		}

		// Token: 0x0400A7E1 RID: 42977
		public readonly UdpClient udpClient;

		// Token: 0x0400A7E2 RID: 42978
		public bool isComplete;
	}
}
