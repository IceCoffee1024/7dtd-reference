using System;
using System.IO;

namespace Platform.Local
{
	// Token: 0x02001D40 RID: 7488
	public class RemoteFileStorage : IRemoteFileStorage
	{
		// Token: 0x0600DDDF RID: 56799 RVA: 0x000027FC File Offset: 0x000009FC
		public void Init(IPlatform _owner)
		{
		}

		// Token: 0x17001C5A RID: 7258
		// (get) Token: 0x0600DDE0 RID: 56800 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool IsReady
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001C5B RID: 7259
		// (get) Token: 0x0600DDE1 RID: 56801 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool Unavailable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600DDE2 RID: 56802 RVA: 0x004EFEA4 File Offset: 0x004EE0A4
		public void GetFile(string _filename, IRemoteFileStorage.FileDownloadCompleteCallback _callback)
		{
			if (_callback == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(_filename))
			{
				_callback(IRemoteFileStorage.EFileDownloadResult.EmptyFilename, null, null);
				return;
			}
			string text = GameIO.GetApplicationPath() + "/fakeRemoteFileStorage/" + _filename;
			if (!File.Exists(text))
			{
				_callback(IRemoteFileStorage.EFileDownloadResult.FileNotFound, "", null);
				return;
			}
			try
			{
				byte[] array = File.ReadAllBytes(text);
				_callback(IRemoteFileStorage.EFileDownloadResult.Ok, null, array);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "ReadFile (" + _filename + ") failed:", "LocalRFS", new SdtdErrorCodes?(SdtdErrorCodes.FileReadError));
				_callback(IRemoteFileStorage.EFileDownloadResult.Other, ex.Message, null);
			}
		}

		// Token: 0x0600DDE3 RID: 56803 RVA: 0x000883A8 File Offset: 0x000865A8
		public void GetCachedFile(string _filename, IRemoteFileStorage.FileDownloadCompleteCallback _callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DDE4 RID: 56804 RVA: 0x000883A8 File Offset: 0x000865A8
		public bool CancelGetFile(string _filename, string _cancelReason)
		{
			throw new NotImplementedException();
		}
	}
}
