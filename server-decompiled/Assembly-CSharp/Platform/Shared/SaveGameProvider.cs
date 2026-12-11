using System;
using System.IO;

namespace Platform.Shared
{
	// Token: 0x02001D25 RID: 7461
	public class SaveGameProvider : SaveGameIOProviderFixedRoot, IPlatformSaveGameProvider, IPlatformSaveGameIOProvider
	{
		// Token: 0x0600DCE1 RID: 56545 RVA: 0x004EDEA8 File Offset: 0x004EC0A8
		public SaveGameProvider()
			: base(null)
		{
		}

		// Token: 0x0600DCE2 RID: 56546 RVA: 0x004EDEB1 File Offset: 0x004EC0B1
		public SaveGameProvider(string rootPath, long maxStorageSizeBytes = 0L)
			: base(rootPath)
		{
			this.m_maxStorageSizeBytes = maxStorageSizeBytes;
			this.UpdateSizes();
		}

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x0600DCE3 RID: 56547 RVA: 0x0001FF61 File Offset: 0x0001E161
		public ESaveGameProviderStatus Status
		{
			get
			{
				return ESaveGameProviderStatus.Ok;
			}
		}

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x0600DCE4 RID: 56548 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IPlatformSaveGameIOProvider Cache
		{
			get
			{
				return null;
			}
		}

		// Token: 0x14000138 RID: 312
		// (add) Token: 0x0600DCE5 RID: 56549 RVA: 0x004EDEC7 File Offset: 0x004EC0C7
		// (remove) Token: 0x0600DCE6 RID: 56550 RVA: 0x000027FC File Offset: 0x000009FC
		public event Action Initialized
		{
			add
			{
				value();
			}
			remove
			{
			}
		}

		// Token: 0x0600DCE7 RID: 56551 RVA: 0x000027FC File Offset: 0x000009FC
		public void Init(IPlatform _owner)
		{
		}

		// Token: 0x0600DCE8 RID: 56552 RVA: 0x000027FC File Offset: 0x000009FC
		public void Destroy()
		{
		}

		// Token: 0x0600DCE9 RID: 56553 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool ShouldBackup()
		{
			return true;
		}

		// Token: 0x0600DCEA RID: 56554 RVA: 0x0001FF61 File Offset: 0x0001E161
		public bool ShouldCommit()
		{
			return true;
		}

		// Token: 0x0600DCEB RID: 56555 RVA: 0x004D8189 File Offset: 0x004D6389
		public double GetCommitProgress()
		{
			return 1.0;
		}

		// Token: 0x0600DCEC RID: 56556 RVA: 0x000027FC File Offset: 0x000009FC
		public void Flush(bool waitForFlush)
		{
		}

		// Token: 0x0600DCED RID: 56557 RVA: 0x004EDECF File Offset: 0x004EC0CF
		public bool ShouldLimitSize()
		{
			return !string.IsNullOrEmpty(this.m_rootPath) && this.m_maxStorageSizeBytes > 0L;
		}

		// Token: 0x0600DCEE RID: 56558 RVA: 0x004EDEEC File Offset: 0x004EC0EC
		public void UpdateSizes()
		{
			if (this.ShouldLimitSize())
			{
				long num = 0L;
				foreach (string text in Directory.EnumerateFiles(this.m_rootPath, "*", SearchOption.AllDirectories))
				{
					FileInfo fileInfo = new FileInfo(text);
					num += fileInfo.Length;
				}
				this.m_currentSize = new SaveDataSizes(this.m_maxStorageSizeBytes, this.m_maxStorageSizeBytes - num);
			}
		}

		// Token: 0x0600DCEF RID: 56559 RVA: 0x004EDF70 File Offset: 0x004EC170
		public SaveDataSizes GetSizes()
		{
			return this.m_currentSize;
		}

		// Token: 0x0400A75A RID: 42842
		[PublicizedFrom(EAccessModifier.Private)]
		public long m_maxStorageSizeBytes;

		// Token: 0x0400A75B RID: 42843
		[PublicizedFrom(EAccessModifier.Private)]
		public SaveDataSizes m_currentSize;
	}
}
