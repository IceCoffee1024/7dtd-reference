using System;

namespace Platform
{
	// Token: 0x02001C08 RID: 7176
	public interface IRemoteFileStorage
	{
		// Token: 0x0600D5F9 RID: 54777
		void Init(IPlatform _owner);

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x0600D5FA RID: 54778
		bool IsReady { get; }

		// Token: 0x17001B1B RID: 6939
		// (get) Token: 0x0600D5FB RID: 54779
		bool Unavailable { get; }

		// Token: 0x0600D5FC RID: 54780
		void GetFile(string _filename, IRemoteFileStorage.FileDownloadCompleteCallback _callback);

		// Token: 0x0600D5FD RID: 54781
		void GetCachedFile(string _filename, IRemoteFileStorage.FileDownloadCompleteCallback _callback);

		// Token: 0x0600D5FE RID: 54782
		bool CancelGetFile(string _filename, string reason);

		// Token: 0x02001C09 RID: 7177
		public enum EFileDownloadResult
		{
			// Token: 0x0400A2FB RID: 41723
			Ok,
			// Token: 0x0400A2FC RID: 41724
			EmptyFilename,
			// Token: 0x0400A2FD RID: 41725
			FileNotFound,
			// Token: 0x0400A2FE RID: 41726
			Other
		}

		// Token: 0x02001C0A RID: 7178
		// (Invoke) Token: 0x0600D600 RID: 54784
		public delegate void FileDownloadCompleteCallback(IRemoteFileStorage.EFileDownloadResult _result, string _errorName, byte[] _data);
	}
}
