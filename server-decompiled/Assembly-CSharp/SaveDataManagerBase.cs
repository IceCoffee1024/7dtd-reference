using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x02000A3C RID: 2620
public abstract class SaveDataManagerBase : ISaveDataManager
{
	// Token: 0x17000886 RID: 2182
	// (get) Token: 0x06004E56 RID: 20054 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool AppliesSaveSizeLimit
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004E57 RID: 20055
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract Stream GetStream(SaveDataManagedPath path, FileMode mode, FileAccess access, FileShare share);

	// Token: 0x06004E58 RID: 20056
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void ReturnStream(Stream stream);

	// Token: 0x06004E59 RID: 20057 RVA: 0x001E1B38 File Offset: 0x001DFD38
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnCommitStarted()
	{
		object commitProgressLock = this.m_commitProgressLock;
		lock (commitProgressLock)
		{
			this.m_commitInProgress = true;
			this.m_commitInProgressChanged = true;
			this.QueueOnCommitTask();
		}
	}

	// Token: 0x06004E5A RID: 20058 RVA: 0x001E1B88 File Offset: 0x001DFD88
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnCommitFinished()
	{
		object commitProgressLock = this.m_commitProgressLock;
		lock (commitProgressLock)
		{
			this.m_commitInProgress = false;
			this.m_commitInProgressChanged = true;
			this.QueueOnCommitTask();
		}
	}

	// Token: 0x06004E5B RID: 20059 RVA: 0x001E1BD8 File Offset: 0x001DFDD8
	[PublicizedFrom(EAccessModifier.Private)]
	public void QueueOnCommitTask()
	{
		object commitProgressLock = this.m_commitProgressLock;
		lock (commitProgressLock)
		{
			if (!this.m_commitInProgressHasTask)
			{
				this.m_commitInProgressHasTask = true;
				ThreadManager.AddSingleTaskMainThread("SaveDataManager.OnCommitTask", new ThreadManager.MainThreadTaskFunctionDelegate(this.OnCommitTask), null);
			}
		}
	}

	// Token: 0x06004E5C RID: 20060 RVA: 0x001E1C3C File Offset: 0x001DFE3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnCommitTask(object _)
	{
		object commitProgressLock = this.m_commitProgressLock;
		bool commitInProgress;
		bool commitInProgressChanged;
		bool commitInProgressLast;
		lock (commitProgressLock)
		{
			commitInProgress = this.m_commitInProgress;
			commitInProgressChanged = this.m_commitInProgressChanged;
			commitInProgressLast = this.m_commitInProgressLast;
			this.m_commitInProgressChanged = false;
			this.m_commitInProgressLast = commitInProgress;
			this.m_commitInProgressHasTask = false;
		}
		if (commitInProgressLast != commitInProgress)
		{
			if (commitInProgress)
			{
				this.<OnCommitTask>g__FireCommitStarted|12_0();
				return;
			}
			this.<OnCommitTask>g__FireCommitFinished|12_1();
			return;
		}
		else
		{
			if (!commitInProgressChanged)
			{
				return;
			}
			if (!commitInProgress)
			{
				this.<OnCommitTask>g__FireCommitStarted|12_0();
				this.<OnCommitTask>g__FireCommitFinished|12_1();
				return;
			}
			this.<OnCommitTask>g__FireCommitFinished|12_1();
			this.<OnCommitTask>g__FireCommitStarted|12_0();
			return;
		}
	}

	// Token: 0x06004E5D RID: 20061 RVA: 0x001E1CD8 File Offset: 0x001DFED8
	[Conditional("DEBUG_SAVE_DATA_MANAGER")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void DebugLog(string text)
	{
		Log.Out("[SaveDataManagerBase] " + text);
	}

	// Token: 0x06004E5E RID: 20062 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Init()
	{
	}

	// Token: 0x06004E5F RID: 20063 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual SaveDataWriteMode GetWriteMode()
	{
		return SaveDataWriteMode.None;
	}

	// Token: 0x06004E60 RID: 20064 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetWriteMode(SaveDataWriteMode writeMode)
	{
	}

	// Token: 0x06004E61 RID: 20065 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Cleanup()
	{
	}

	// Token: 0x06004E62 RID: 20066 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RegisterRegionFileManager(RegionFileManager regionFileManager)
	{
	}

	// Token: 0x06004E63 RID: 20067 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void DeregisterRegionFileManager(RegionFileManager regionFileManager)
	{
	}

	// Token: 0x06004E64 RID: 20068 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual int CommitAsync()
	{
		return 0;
	}

	// Token: 0x06004E65 RID: 20069 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool IsCommitPending(int token)
	{
		return false;
	}

	// Token: 0x06004E66 RID: 20070 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void CommitSync()
	{
	}

	// Token: 0x06004E67 RID: 20071 RVA: 0x001E1CEA File Offset: 0x001DFEEA
	public virtual IEnumerator CommitCoroutine(Action<double> progressFeedback = null)
	{
		yield break;
	}

	// Token: 0x1400007A RID: 122
	// (add) Token: 0x06004E68 RID: 20072 RVA: 0x001E1CF4 File Offset: 0x001DFEF4
	// (remove) Token: 0x06004E69 RID: 20073 RVA: 0x001E1D2C File Offset: 0x001DFF2C
	public event Action CommitStarted;

	// Token: 0x1400007B RID: 123
	// (add) Token: 0x06004E6A RID: 20074 RVA: 0x001E1D64 File Offset: 0x001DFF64
	// (remove) Token: 0x06004E6B RID: 20075 RVA: 0x001E1D9C File Offset: 0x001DFF9C
	public event Action CommitFinished;

	// Token: 0x06004E6C RID: 20076 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool ShouldLimitSize()
	{
		return false;
	}

	// Token: 0x06004E6D RID: 20077 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void UpdateSizes()
	{
	}

	// Token: 0x06004E6E RID: 20078 RVA: 0x001E1DD4 File Offset: 0x001DFFD4
	public virtual SaveDataSizes GetSizes()
	{
		return default(SaveDataSizes);
	}

	// Token: 0x06004E6F RID: 20079 RVA: 0x001E1DEA File Offset: 0x001DFFEA
	public Stream ManagedFileOpen(SaveDataManagedPath path, FileMode mode, FileAccess access, FileShare share)
	{
		return new SaveDataManagerBase.WrappedStream(this, path, mode, access, share);
	}

	// Token: 0x06004E70 RID: 20080 RVA: 0x001E1DF7 File Offset: 0x001DFFF7
	public virtual void ManagedFileDelete(SaveDataManagedPath path)
	{
		SaveDataManager_Placeholder.Instance.ManagedFileDelete(path);
	}

	// Token: 0x06004E71 RID: 20081 RVA: 0x001E1E04 File Offset: 0x001E0004
	public virtual bool ManagedFileExists(SaveDataManagedPath path)
	{
		return SaveDataManager_Placeholder.Instance.ManagedFileExists(path);
	}

	// Token: 0x06004E72 RID: 20082 RVA: 0x001E1E11 File Offset: 0x001E0011
	public virtual DateTime ManagedFileGetLastWriteTimeUtc(SaveDataManagedPath path)
	{
		return SaveDataManager_Placeholder.Instance.ManagedFileGetLastWriteTimeUtc(path);
	}

	// Token: 0x06004E73 RID: 20083 RVA: 0x001E1E1E File Offset: 0x001E001E
	public virtual SdDirectoryInfo ManagedDirectoryCreateDirectory(SaveDataManagedPath path)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryCreateDirectory(path);
	}

	// Token: 0x06004E74 RID: 20084 RVA: 0x001E1E2B File Offset: 0x001E002B
	public virtual DateTime ManagedDirectoryGetLastWriteTimeUtc(SaveDataManagedPath path)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryGetLastWriteTimeUtc(path);
	}

	// Token: 0x06004E75 RID: 20085 RVA: 0x001E1E38 File Offset: 0x001E0038
	public virtual bool ManagedDirectoryExists(SaveDataManagedPath path)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryExists(path);
	}

	// Token: 0x06004E76 RID: 20086 RVA: 0x001E1E45 File Offset: 0x001E0045
	public virtual IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryEnumerateDirectories(path, searchPattern, searchOption);
	}

	// Token: 0x06004E77 RID: 20087 RVA: 0x001E1E54 File Offset: 0x001E0054
	public virtual IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryEnumerateFiles(path, searchPattern, searchOption);
	}

	// Token: 0x06004E78 RID: 20088 RVA: 0x001E1E63 File Offset: 0x001E0063
	public virtual IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFileSystemEntries(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryEnumerateFileSystemEntries(path, searchPattern, searchOption);
	}

	// Token: 0x06004E79 RID: 20089 RVA: 0x001E1E72 File Offset: 0x001E0072
	public virtual void ManagedDirectoryDelete(SaveDataManagedPath path, bool recursive)
	{
		SaveDataManager_Placeholder.Instance.ManagedDirectoryDelete(path, recursive);
	}

	// Token: 0x06004E7A RID: 20090 RVA: 0x001E1E80 File Offset: 0x001E0080
	public virtual long ManagedFileInfoLength(SaveDataManagedPath path)
	{
		return SaveDataManager_Placeholder.Instance.ManagedFileInfoLength(path);
	}

	// Token: 0x06004E7B RID: 20091 RVA: 0x001E1E8D File Offset: 0x001E008D
	public virtual IEnumerable<SdDirectoryInfo> ManagedDirectoryInfoEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryInfoEnumerateDirectories(path, searchPattern, searchOption);
	}

	// Token: 0x06004E7C RID: 20092 RVA: 0x001E1E9C File Offset: 0x001E009C
	public virtual IEnumerable<SdFileInfo> ManagedDirectoryInfoEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryInfoEnumerateFiles(path, searchPattern, searchOption);
	}

	// Token: 0x06004E7D RID: 20093 RVA: 0x001E1EAB File Offset: 0x001E00AB
	public virtual IEnumerable<SdFileSystemInfo> ManagedDirectoryInfoEnumerateFileSystemInfos(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.Instance.ManagedDirectoryInfoEnumerateFileSystemInfos(path, searchPattern, searchOption);
	}

	// Token: 0x06004E7E RID: 20094 RVA: 0x001E1EBA File Offset: 0x001E00BA
	[PublicizedFrom(EAccessModifier.Protected)]
	public SaveDataManagerBase()
	{
	}

	// Token: 0x06004E7F RID: 20095 RVA: 0x001E1ECD File Offset: 0x001E00CD
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public void <OnCommitTask>g__FireCommitStarted|12_0()
	{
		Action commitStarted = this.CommitStarted;
		if (commitStarted == null)
		{
			return;
		}
		commitStarted();
	}

	// Token: 0x06004E80 RID: 20096 RVA: 0x001E1EDF File Offset: 0x001E00DF
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public void <OnCommitTask>g__FireCommitFinished|12_1()
	{
		Action commitFinished = this.CommitFinished;
		if (commitFinished == null)
		{
			return;
		}
		commitFinished();
	}

	// Token: 0x04003CE7 RID: 15591
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly object m_commitProgressLock = new object();

	// Token: 0x04003CE8 RID: 15592
	[PublicizedFrom(EAccessModifier.Private)]
	public bool m_commitInProgress;

	// Token: 0x04003CE9 RID: 15593
	[PublicizedFrom(EAccessModifier.Private)]
	public bool m_commitInProgressChanged;

	// Token: 0x04003CEA RID: 15594
	[PublicizedFrom(EAccessModifier.Private)]
	public bool m_commitInProgressLast;

	// Token: 0x04003CEB RID: 15595
	[PublicizedFrom(EAccessModifier.Private)]
	public bool m_commitInProgressHasTask;

	// Token: 0x02000A3D RID: 2621
	[PublicizedFrom(EAccessModifier.Private)]
	public class WrappedStream : Stream, IDisposable
	{
		// Token: 0x06004E81 RID: 20097 RVA: 0x001E1EF1 File Offset: 0x001E00F1
		public WrappedStream(SaveDataManagerBase sdm, SaveDataManagedPath path, FileMode mode, FileAccess access, FileShare share)
		{
			this.sdm = sdm;
			this.stream = sdm.GetStream(path, mode, access, share);
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x001E1F12 File Offset: 0x001E0112
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (disposing)
				{
					this.sdm.ReturnStream(this.stream);
				}
				this.disposedValue = true;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06004E83 RID: 20099 RVA: 0x001E1F3E File Offset: 0x001E013E
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06004E84 RID: 20100 RVA: 0x001E1F4B File Offset: 0x001E014B
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06004E85 RID: 20101 RVA: 0x001E1F58 File Offset: 0x001E0158
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06004E86 RID: 20102 RVA: 0x001E1F65 File Offset: 0x001E0165
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06004E87 RID: 20103 RVA: 0x001E1F72 File Offset: 0x001E0172
		// (set) Token: 0x06004E88 RID: 20104 RVA: 0x001E1F7F File Offset: 0x001E017F
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x06004E89 RID: 20105 RVA: 0x001E1F8D File Offset: 0x001E018D
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x06004E8A RID: 20106 RVA: 0x001E1F9A File Offset: 0x001E019A
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.stream.Read(buffer, offset, count);
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x001E1FAA File Offset: 0x001E01AA
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x001E1FB9 File Offset: 0x001E01B9
		public override void SetLength(long value)
		{
			this.stream.SetLength(value);
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x001E1FC7 File Offset: 0x001E01C7
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x001E1FD7 File Offset: 0x001E01D7
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x001E1FEB File Offset: 0x001E01EB
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.stream.EndRead(asyncResult);
		}

		// Token: 0x06004E90 RID: 20112 RVA: 0x001E1FF9 File Offset: 0x001E01F9
		public override int ReadByte()
		{
			return this.stream.ReadByte();
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x001E2006 File Offset: 0x001E0206
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x001E201A File Offset: 0x001E021A
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.stream.EndWrite(asyncResult);
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x001E2028 File Offset: 0x001E0228
		public override void WriteByte(byte value)
		{
			this.stream.WriteByte(value);
		}

		// Token: 0x06004E94 RID: 20116 RVA: 0x001E2036 File Offset: 0x001E0236
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.stream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x001E2048 File Offset: 0x001E0248
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this.stream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06004E96 RID: 20118 RVA: 0x001E205A File Offset: 0x001E025A
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this.stream.FlushAsync(cancellationToken);
		}

		// Token: 0x04003CEE RID: 15598
		[PublicizedFrom(EAccessModifier.Private)]
		public bool disposedValue;

		// Token: 0x04003CEF RID: 15599
		[PublicizedFrom(EAccessModifier.Private)]
		public Stream stream;

		// Token: 0x04003CF0 RID: 15600
		[PublicizedFrom(EAccessModifier.Private)]
		public SaveDataManagerBase sdm;
	}
}
