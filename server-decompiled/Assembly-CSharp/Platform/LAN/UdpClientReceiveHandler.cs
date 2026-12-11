using System;
using System.Net;
using System.Net.Sockets;

namespace Platform.LAN
{
	// Token: 0x02001D4F RID: 7503
	public class UdpClientReceiveHandler
	{
		// Token: 0x0600DE40 RID: 56896 RVA: 0x004F0B00 File Offset: 0x004EED00
		public UdpClientReceiveHandler(UdpClient _udpClient)
		{
			this.udpClient = _udpClient;
		}

		// Token: 0x0600DE41 RID: 56897 RVA: 0x004F0B10 File Offset: 0x004EED10
		public bool BeginReceive()
		{
			this.remoteEP = null;
			this.message = null;
			try
			{
				this.isComplete = false;
				this.udpClient.BeginReceive(new AsyncCallback(UdpClientReceiveHandler.CompleteReceiveAsync), this);
				return true;
			}
			catch (SocketException ex)
			{
				Log.Warning(string.Format("LAN receive handler unable to start receive. {0} ErrorCode: {1}", "SocketException", ex.ErrorCode));
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, "LAN receive handler unable to start receive", "LAN", new SdtdErrorCodes?(SdtdErrorCodes.NetworkingError));
			}
			this.isComplete = true;
			return false;
		}

		// Token: 0x0600DE42 RID: 56898 RVA: 0x004F0BB4 File Offset: 0x004EEDB4
		[PublicizedFrom(EAccessModifier.Private)]
		public static void CompleteReceiveAsync(IAsyncResult _result)
		{
			((UdpClientReceiveHandler)_result.AsyncState).CompleteReceive(_result);
		}

		// Token: 0x0600DE43 RID: 56899 RVA: 0x004F0BC8 File Offset: 0x004EEDC8
		[PublicizedFrom(EAccessModifier.Private)]
		public void CompleteReceive(IAsyncResult _result)
		{
			try
			{
				this.message = this.udpClient.EndReceive(_result, ref this.remoteEP);
				this.length = this.message.Length;
				this.isComplete = true;
				return;
			}
			catch (ObjectDisposedException)
			{
			}
			catch (SocketException ex)
			{
				Log.Warning(string.Format("LAN receive handler unable to complete receive. {0} ErrorCode: {1}", "SocketException", ex.ErrorCode));
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, "LAN receive handler unable to complete receive", "LAN", new SdtdErrorCodes?(SdtdErrorCodes.NetworkingError));
			}
			this.remoteEP = null;
			this.message = null;
			this.length = 0;
			this.isComplete = true;
		}

		// Token: 0x0400A7E3 RID: 42979
		public readonly UdpClient udpClient;

		// Token: 0x0400A7E4 RID: 42980
		public IPEndPoint remoteEP;

		// Token: 0x0400A7E5 RID: 42981
		public byte[] message;

		// Token: 0x0400A7E6 RID: 42982
		public int length;

		// Token: 0x0400A7E7 RID: 42983
		public bool isComplete;
	}
}
