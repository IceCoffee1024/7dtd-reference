using System;
using Unity.XGamingRuntime;

namespace Platform.XBL.Save.Storage
{
	// Token: 0x02001CC2 RID: 7362
	public interface ISaveStorageContainer : IDisposable
	{
		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x0600D9BE RID: 55742
		bool IsDisposed { get; }

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x0600D9BF RID: 55743
		string Name { get; }

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x0600D9C0 RID: 55744
		DateTime LastAccessed { get; }

		// Token: 0x0600D9C1 RID: 55745
		void Flush(bool waitForFlush);

		// Token: 0x0600D9C2 RID: 55746
		bool TryEnumerateBlobInfos(out XGameSaveBlobInfo[] blobInfos);

		// Token: 0x0600D9C3 RID: 55747
		XGameSaveBlobInfo GetBlobInfo(string blobName);

		// Token: 0x0600D9C4 RID: 55748 RVA: 0x004E0BDC File Offset: 0x004DEDDC
		RefCountedBuffer GetBlob(string blobName, StringSpan debugIdentifier)
		{
			return this.GetBlobs(new string[] { blobName }, debugIdentifier)[0];
		}

		// Token: 0x0600D9C5 RID: 55749
		RefCountedBuffer[] GetBlobs(string[] blobNames, StringSpan debugIdentifier);

		// Token: 0x0600D9C6 RID: 55750
		void SetBlob(string blobName, RefCountedBuffer blobData);

		// Token: 0x0600D9C7 RID: 55751
		void DeleteBlob(string blobName);

		// Token: 0x0400A5AF RID: 42415
		public const string RootSaveContainerName = "root";
	}
}
