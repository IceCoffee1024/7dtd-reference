using System;
using System.Collections.Generic;

// Token: 0x02001317 RID: 4887
public class ThreadedFileWriterQueue
{
	// Token: 0x06009A89 RID: 39561 RVA: 0x003AB462 File Offset: 0x003A9662
	public ThreadedFileWriterQueue(string taskName, string filepath)
	{
		this.taskName = taskName;
		this.filepath = filepath;
	}

	// Token: 0x06009A8A RID: 39562 RVA: 0x003AB490 File Offset: 0x003A9690
	public void Write(PooledExpandableMemoryStream stream, bool waitForComplete = false)
	{
		object obj = this.threadLock;
		ThreadManager.ThreadInfo threadInfo;
		lock (obj)
		{
			this.memoryStreams.Enqueue(stream);
			if (this.writerThread == null)
			{
				this.writerThread = ThreadManager.StartThread(this.taskName, new ThreadManager.ThreadFunctionDelegate(this.WriteSaveFileThread), null, null, false, true);
			}
			threadInfo = this.writerThread;
		}
		if (waitForComplete)
		{
			threadInfo.WaitForEnd(30);
		}
	}

	// Token: 0x06009A8B RID: 39563 RVA: 0x003AB514 File Offset: 0x003A9714
	[PublicizedFrom(EAccessModifier.Private)]
	public void WriteSaveFileThread(ThreadManager.ThreadInfo threadInfo)
	{
		for (;;)
		{
			object obj = this.threadLock;
			PooledExpandableMemoryStream pooledExpandableMemoryStream;
			lock (obj)
			{
				if (!this.memoryStreams.TryDequeue(out pooledExpandableMemoryStream))
				{
					this.writerThread = null;
					break;
				}
			}
			try
			{
				StreamUtils.WriteStreamToFile(pooledExpandableMemoryStream, this.filepath);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "[" + this.taskName + "] Error while writing to file " + ex.Message, "ThreadedFileWriterQueue", new SdtdErrorCodes?(SdtdErrorCodes.FileWriteError));
			}
			MemoryPools.poolMemoryStream.FreeSync(pooledExpandableMemoryStream);
		}
	}

	// Token: 0x04007466 RID: 29798
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string taskName;

	// Token: 0x04007467 RID: 29799
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string filepath;

	// Token: 0x04007468 RID: 29800
	[PublicizedFrom(EAccessModifier.Private)]
	public object threadLock = new object();

	// Token: 0x04007469 RID: 29801
	[PublicizedFrom(EAccessModifier.Private)]
	public ThreadManager.ThreadInfo writerThread;

	// Token: 0x0400746A RID: 29802
	[PublicizedFrom(EAccessModifier.Private)]
	public Queue<PooledExpandableMemoryStream> memoryStreams = new Queue<PooledExpandableMemoryStream>();
}
