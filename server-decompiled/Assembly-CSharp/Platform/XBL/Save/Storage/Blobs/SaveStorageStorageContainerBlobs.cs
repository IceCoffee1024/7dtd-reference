using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;

namespace Platform.XBL.Save.Storage.Blobs
{
	// Token: 0x02001CCB RID: 7371
	public sealed class SaveStorageStorageContainerBlobs : ISaveStorageContainer, IDisposable
	{
		// Token: 0x0600D9F0 RID: 55792 RVA: 0x004E138A File Offset: 0x004DF58A
		[PublicizedFrom(EAccessModifier.Private)]
		public static void LogWarning(string text)
		{
			Log.Warning("[XBL: SaveStorageStorageContainerBlobs] " + text);
		}

		// Token: 0x0600D9F1 RID: 55793 RVA: 0x004E139C File Offset: 0x004DF59C
		[PublicizedFrom(EAccessModifier.Private)]
		public static void LogError(string text)
		{
			Log.Error("[XBL: SaveStorageStorageContainerBlobs] " + text);
		}

		// Token: 0x0600D9F2 RID: 55794 RVA: 0x004E13AE File Offset: 0x004DF5AE
		[Conditional("DEBUG_SAVE_DATA_MANAGER")]
		[PublicizedFrom(EAccessModifier.Private)]
		public static void LogTrace(string text)
		{
			Log.Out("[XBL: SaveStorageStorageContainerBlobs] " + text);
		}

		// Token: 0x0600D9F3 RID: 55795 RVA: 0x004E13C0 File Offset: 0x004DF5C0
		public SaveStorageStorageContainerBlobs(string containerName, XGameSaveProviderHandle gameSaveProviderHandle, SingleThreadTaskScheduler taskScheduler)
		{
			using (this.m_lastAccessHelper.CreateScope())
			{
				bool flag = false;
				try
				{
					this.m_containerName = containerName;
					this.m_taskScheduler = taskScheduler;
					this.m_gameSaveProviderHandle = gameSaveProviderHandle;
					this.m_operationsInput = new ConcurrentQueue<SaveStorageStorageContainerBlobs.BlobOperation>();
					this.m_operationsInputLatest = new ConcurrentDictionary<string, SaveStorageStorageContainerBlobs.BlobOperation>();
					this.m_processOperationsToDo = new List<SaveStorageStorageContainerBlobs.BlobOperation>();
					this.m_processOperationsCurrent = new Dictionary<string, SaveStorageStorageContainerBlobs.BlobOperation>();
					this.m_processOperationsTaskWaitSkipTaskSource = new TaskCompletionSource<bool>();
					this.m_processOperationsTaskCancellationTokenProvider = new CancellationTokenSource();
					if (!Unity.XGamingRuntime.Interop.HR.FAILED(this.m_taskScheduler.ExecuteAndWait<int>(() => SDK.XGameSaveCreateContainer(this.m_gameSaveProviderHandle, this.m_containerName, out this.m_gameSaveContainerHandle))))
					{
						flag = true;
					}
				}
				finally
				{
					if (!flag)
					{
						this.Dispose();
					}
				}
			}
		}

		// Token: 0x0600D9F4 RID: 55796 RVA: 0x004E14A8 File Offset: 0x004DF6A8
		public void Dispose()
		{
			this.m_disposed = true;
			try
			{
				CancellationTokenSource processOperationsTaskCancellationTokenProvider = this.m_processOperationsTaskCancellationTokenProvider;
				if (processOperationsTaskCancellationTokenProvider != null)
				{
					processOperationsTaskCancellationTokenProvider.Cancel();
				}
			}
			catch (AggregateException ex)
			{
				SaveStorageStorageContainerBlobs.LogError(string.Format("Error while cancelling process operations task: {0}", ex));
			}
			TaskCompletionSource<bool> processOperationsTaskWaitSkipTaskSource = this.m_processOperationsTaskWaitSkipTaskSource;
			if (processOperationsTaskWaitSkipTaskSource != null)
			{
				processOperationsTaskWaitSkipTaskSource.SetResult(true);
			}
			this.m_processOperationsTaskWaitSkipTaskSource = null;
			object processOperationsTaskLock = this.m_processOperationsTaskLock;
			lock (processOperationsTaskLock)
			{
				if (this.m_processOperationsTask != null)
				{
					try
					{
						this.m_processOperationsTask.Wait();
					}
					catch (AggregateException ex2)
					{
						SaveStorageStorageContainerBlobs.LogError(string.Format("Error while waiting for process operations task to complete: {0}", ex2));
					}
					this.m_processOperationsTask = null;
				}
			}
			CancellationTokenSource processOperationsTaskCancellationTokenProvider2 = this.m_processOperationsTaskCancellationTokenProvider;
			if (processOperationsTaskCancellationTokenProvider2 != null)
			{
				processOperationsTaskCancellationTokenProvider2.Dispose();
			}
			this.m_processOperationsTaskCancellationTokenProvider = null;
			this.m_processOperationsCurrent = null;
			this.m_processOperationsToDo = null;
			this.m_operationsInputLatest = null;
			this.m_operationsInput = null;
			if (this.m_gameSaveContainerHandle != null)
			{
				this.m_taskScheduler.ExecuteAndWait(delegate
				{
					SDK.XGameSaveCloseContainer(this.m_gameSaveContainerHandle);
				});
				this.m_gameSaveContainerHandle = null;
			}
			this.m_gameSaveProviderHandle = null;
			this.m_taskScheduler = null;
		}

		// Token: 0x17001BA6 RID: 7078
		// (get) Token: 0x0600D9F5 RID: 55797 RVA: 0x004E15E0 File Offset: 0x004DF7E0
		public bool IsDisposed
		{
			get
			{
				return this.m_disposed;
			}
		}

		// Token: 0x17001BA7 RID: 7079
		// (get) Token: 0x0600D9F6 RID: 55798 RVA: 0x004E15E8 File Offset: 0x004DF7E8
		public string Name
		{
			get
			{
				return this.m_containerName;
			}
		}

		// Token: 0x17001BA8 RID: 7080
		// (get) Token: 0x0600D9F7 RID: 55799 RVA: 0x004E15F0 File Offset: 0x004DF7F0
		public DateTime LastAccessed
		{
			get
			{
				return this.m_lastAccessHelper.Time;
			}
		}

		// Token: 0x0600D9F8 RID: 55800 RVA: 0x004E1600 File Offset: 0x004DF800
		public void Flush(bool waitForFlush)
		{
			Task task = this.StartProcessOperationsTask();
			if (task.IsCompleted)
			{
				return;
			}
			this.m_processOperationsTaskWaitSkipTaskSource.SetResult(true);
			this.m_processOperationsTaskWaitSkipTaskSource = new TaskCompletionSource<bool>();
			if (waitForFlush)
			{
				try
				{
					task.Wait();
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0600D9F9 RID: 55801 RVA: 0x004E1654 File Offset: 0x004DF854
		public bool TryEnumerateBlobInfos(out Unity.XGamingRuntime.XGameSaveBlobInfo[] blobInfos)
		{
			bool flag;
			using (this.m_lastAccessHelper.CreateScope())
			{
				Unity.XGamingRuntime.XGameSaveBlobInfo[] blobInfosTemp = null;
				int num = this.m_taskScheduler.ExecuteAndWait<int>(() => SDK.XGameSaveEnumerateBlobInfo(this.m_gameSaveContainerHandle, out blobInfosTemp));
				if (this.m_operationsInputLatest.Count <= 0)
				{
					blobInfos = blobInfosTemp;
				}
				else
				{
					Dictionary<string, Unity.XGamingRuntime.XGameSaveBlobInfo> dictionary = blobInfosTemp.ToDictionary<Unity.XGamingRuntime.XGameSaveBlobInfo, string>((Unity.XGamingRuntime.XGameSaveBlobInfo blobInfo) => blobInfo.Name);
					foreach (KeyValuePair<string, SaveStorageStorageContainerBlobs.BlobOperation> keyValuePair in this.m_operationsInputLatest)
					{
						string text;
						SaveStorageStorageContainerBlobs.BlobOperation blobOperation;
						keyValuePair.Deconstruct(out text, out blobOperation);
						string text2 = text;
						SaveStorageStorageContainerBlobs.BlobOperation blobOperation2 = blobOperation;
						using (RefCountedBuffer refCountedBuffer = blobOperation2.CreateRef())
						{
							if (refCountedBuffer == null)
							{
								if (!blobOperation2.IsDisposed)
								{
									dictionary.Remove(text2);
								}
							}
							else
							{
								uint length = (uint)refCountedBuffer.Length;
								if (!refCountedBuffer.IsDisposed)
								{
									dictionary[text2] = new Unity.XGamingRuntime.XGameSaveBlobInfo
									{
										Name = text2,
										Size = length
									};
								}
							}
						}
					}
					blobInfos = dictionary.Values.ToArray<Unity.XGamingRuntime.XGameSaveBlobInfo>();
				}
				flag = Unity.XGamingRuntime.Interop.HR.SUCCEEDED(num);
			}
			return flag;
		}

		// Token: 0x0600D9FA RID: 55802 RVA: 0x004E17FC File Offset: 0x004DF9FC
		public Unity.XGamingRuntime.XGameSaveBlobInfo GetBlobInfo(string blobName)
		{
			Unity.XGamingRuntime.XGameSaveBlobInfo xgameSaveBlobInfo;
			using (this.m_lastAccessHelper.CreateScope())
			{
				SaveStorageStorageContainerBlobs.BlobOperation blobOperation;
				if (this.m_operationsInputLatest.TryGetValue(blobName, out blobOperation))
				{
					using (RefCountedBuffer refCountedBuffer = blobOperation.CreateRef())
					{
						if (refCountedBuffer == null)
						{
							if (blobOperation.IsDisposed)
							{
								return null;
							}
						}
						else
						{
							uint length = (uint)refCountedBuffer.Length;
							if (!refCountedBuffer.IsDisposed)
							{
								return new Unity.XGamingRuntime.XGameSaveBlobInfo
								{
									Name = blobName,
									Size = length
								};
							}
						}
					}
				}
				Unity.XGamingRuntime.XGameSaveBlobInfo[] blobInfos = null;
				int num = this.m_taskScheduler.ExecuteAndWait<int>(() => SDK.XGameSaveEnumerateBlobInfoByName(this.m_gameSaveContainerHandle, blobName, out blobInfos));
				if (Unity.XGamingRuntime.Interop.HR.FAILED(num))
				{
					GameCoreSaveHelpers.NonTraceLogHR(num, string.Concat(new string[] { "Enumerate Blobs with prefix '", blobName, "' in Container '", this.m_containerName, "'." }));
					xgameSaveBlobInfo = null;
				}
				else
				{
					foreach (Unity.XGamingRuntime.XGameSaveBlobInfo xgameSaveBlobInfo2 in blobInfos)
					{
						if (xgameSaveBlobInfo2.Name == blobName)
						{
							return xgameSaveBlobInfo2;
						}
					}
					xgameSaveBlobInfo = null;
				}
			}
			return xgameSaveBlobInfo;
		}

		// Token: 0x0600D9FB RID: 55803 RVA: 0x004E1988 File Offset: 0x004DFB88
		public RefCountedBuffer[] GetBlobs(string[] blobNames, StringSpan debugIdentifier)
		{
			RefCountedBuffer[] array4;
			using (this.m_lastAccessHelper.CreateScope())
			{
				string text = null;
				string text2 = null;
				int num = 0;
				Dictionary<string, RefCountedBuffer> blobNamesToBuffer = new Dictionary<string, RefCountedBuffer>();
				bool flag = false;
				try
				{
					if (this.m_operationsInputLatest.Count > 0)
					{
						foreach (string text3 in blobNames)
						{
							SaveStorageStorageContainerBlobs.BlobOperation blobOperation;
							if (this.m_operationsInputLatest.TryGetValue(text3, out blobOperation))
							{
								if (blobOperation.Delete)
								{
									throw new IOException("Failed to read deleted blob named '" + text3 + "'.");
								}
								RefCountedBuffer refCountedBuffer = blobOperation.CreateRef();
								if (refCountedBuffer != null && !refCountedBuffer.IsDisposed)
								{
									blobNamesToBuffer[text3] = refCountedBuffer;
								}
							}
						}
					}
					int count = blobNamesToBuffer.Count;
					string[] blobNamesToRead = blobNames.Where<string>((string blobName) => !blobNamesToBuffer.ContainsKey(blobName)).ToArray<string>();
					if (blobNamesToRead.Length != 0)
					{
						Stopwatch stopwatch = new Stopwatch();
						XGameSaveBlob[] blobs = null;
						for (;;)
						{
							using (ManualResetEventSlim done = new ManualResetEventSlim())
							{
								int hr = -1;
								XGameSaveReadBlobDataCompleted <>9__3;
								this.m_taskScheduler.ExecuteAndWait<int>(delegate
								{
									XGameSaveContainerHandle gameSaveContainerHandle = this.m_gameSaveContainerHandle;
									string[] blobNamesToRead2 = blobNamesToRead;
									XGameSaveReadBlobDataCompleted xgameSaveReadBlobDataCompleted;
									if ((xgameSaveReadBlobDataCompleted = <>9__3) == null)
									{
										xgameSaveReadBlobDataCompleted = (<>9__3 = delegate(int hresult, XGameSaveBlob[] saveBlobs)
										{
											hr = hresult;
											blobs = saveBlobs;
											done.Set();
										});
									}
									return SDK.XGameSaveReadBlobDataAsync(gameSaveContainerHandle, blobNamesToRead2, xgameSaveReadBlobDataCompleted);
								});
								stopwatch.Start();
								while (!done.IsSet)
								{
									done.Wait(SaveStorageStorageContainerBlobs.GetBlobsWaitReportingInterval);
									TimeSpan elapsed = stopwatch.Elapsed;
									if (elapsed >= SaveStorageStorageContainerBlobs.GetBlobsWaitReportingInterval)
									{
										string text4 = "Read Blob(s) named '{0}' for '{1}' in Container '{2}' has been waiting for {3:F3} s.";
										object[] array = new object[4];
										int num2 = 0;
										string text5;
										if ((text5 = text) == null)
										{
											text5 = (text = string.Join("', '", blobNamesToRead));
										}
										array[num2] = text5;
										int num3 = 1;
										string text6;
										if ((text6 = text2) == null)
										{
											text6 = (text2 = debugIdentifier.ToString());
										}
										array[num3] = text6;
										array[2] = this.m_containerName;
										array[3] = elapsed.TotalSeconds;
										SaveStorageStorageContainerBlobs.LogWarning(string.Format(text4, array));
									}
								}
								stopwatch.Stop();
								if (!Unity.XGamingRuntime.Interop.HR.SUCCEEDED(hr))
								{
									if (num >= 10 || (hr != -2147024638 && hr != -2147024882))
									{
										int hr2 = hr;
										string[] array2 = new string[7];
										array2[0] = "Read Blob(s) named '";
										int num4 = 1;
										string text7;
										if ((text7 = text) == null)
										{
											text7 = (text = string.Join("', '", blobNamesToRead));
										}
										array2[num4] = text7;
										array2[2] = "' for '";
										int num5 = 3;
										string text8;
										if ((text8 = text2) == null)
										{
											text8 = (text2 = debugIdentifier.ToString());
										}
										array2[num5] = text8;
										array2[4] = "' in Container '";
										array2[5] = this.m_containerName;
										array2[6] = "'.";
										GameCoreSaveHelpers.NonTraceLogHR(hr2, string.Concat(array2));
										throw new IOException("Failed to read blob(s).");
									}
									num++;
									continue;
								}
							}
							break;
						}
						foreach (XGameSaveBlob xgameSaveBlob in blobs)
						{
							blobNamesToBuffer[xgameSaveBlob.Info.Name] = RefCountedBuffer.CreateFromExisting(xgameSaveBlob.Data);
						}
					}
					RefCountedBuffer[] array3 = blobNames.Select<string, RefCountedBuffer>((string blobName) => blobNamesToBuffer[blobName]).ToArray<RefCountedBuffer>();
					flag = true;
					array4 = array3;
				}
				finally
				{
					if (!flag)
					{
						foreach (RefCountedBuffer refCountedBuffer2 in blobNamesToBuffer.Values)
						{
							if (refCountedBuffer2 != null)
							{
								refCountedBuffer2.Dispose();
							}
						}
					}
				}
			}
			return array4;
		}

		// Token: 0x0600D9FC RID: 55804 RVA: 0x004E1DA4 File Offset: 0x004DFFA4
		public void SetBlob(string blobName, RefCountedBuffer blobData)
		{
			using (this.m_lastAccessHelper.CreateScope())
			{
				this.EnqueueBlobOperation(new SaveStorageStorageContainerBlobs.BlobOperation(blobName, blobData));
			}
		}

		// Token: 0x0600D9FD RID: 55805 RVA: 0x004E1DEC File Offset: 0x004DFFEC
		public void DeleteBlob(string blobName)
		{
			using (this.m_lastAccessHelper.CreateScope())
			{
				this.EnqueueBlobOperation(new SaveStorageStorageContainerBlobs.BlobOperation(blobName, null));
			}
		}

		// Token: 0x0600D9FE RID: 55806 RVA: 0x004E1E34 File Offset: 0x004E0034
		public int GetQueuedUsed()
		{
			int num = 0;
			foreach (SaveStorageStorageContainerBlobs.BlobOperation blobOperation in this.m_operationsInputLatest.Values)
			{
				using (RefCountedBuffer refCountedBuffer = blobOperation.CreateRef())
				{
					if (refCountedBuffer != null)
					{
						num += refCountedBuffer.Length;
					}
				}
			}
			return num;
		}

		// Token: 0x0600D9FF RID: 55807 RVA: 0x004E1EAC File Offset: 0x004E00AC
		[PublicizedFrom(EAccessModifier.Private)]
		public Task StartProcessOperationsTask()
		{
			object processOperationsTaskLock = this.m_processOperationsTaskLock;
			Task task;
			lock (processOperationsTaskLock)
			{
				Task processOperationsTask = this.m_processOperationsTask;
				if (processOperationsTask != null)
				{
					task = processOperationsTask;
				}
				else if (this.m_operationsInput.Count <= 0)
				{
					task = Task.CompletedTask;
				}
				else
				{
					CancellationToken cancellationToken = this.m_processOperationsTaskCancellationTokenProvider.Token;
					Task waitSkipTask = this.m_processOperationsTaskWaitSkipTaskSource.Task;
					Task task2 = this.m_taskScheduler.Factory.StartNew<Task>(() => this.ProcessOperations(cancellationToken, waitSkipTask), cancellationToken).Unwrap();
					this.m_processOperationsTask = task2;
					task = task2;
				}
			}
			return task;
		}

		// Token: 0x0600DA00 RID: 55808 RVA: 0x004E1F74 File Offset: 0x004E0174
		[PublicizedFrom(EAccessModifier.Private)]
		public void EnqueueBlobOperation(SaveStorageStorageContainerBlobs.BlobOperation operation)
		{
			if (LaunchPrefs.GameCoreBlobOperationQueueMaxTotalSize.Value > 0 && this.m_operationsTotalSize > LaunchPrefs.GameCoreBlobOperationQueueMaxTotalSize.Value)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				TimeSpan timeSpan = TimeSpan.Zero;
				while (this.m_operationsTotalSize > LaunchPrefs.GameCoreBlobOperationQueueMaxTotalSize.Value)
				{
					Thread.Sleep(50);
					if (stopwatch.Elapsed > timeSpan + SaveStorageStorageContainerBlobs.EnqueueBlobOperationWaitReportingInterval)
					{
						timeSpan += SaveStorageStorageContainerBlobs.EnqueueBlobOperationWaitReportingInterval;
						SaveStorageStorageContainerBlobs.LogWarning(string.Format("Waiting for blob operations to be processed to free up space for {0:F3}s. Total size: {1}.", timeSpan.TotalSeconds, this.m_operationsTotalSize.FormatSize(true)));
					}
				}
			}
			Interlocked.Add(ref this.m_operationsTotalSize, operation.Size);
			this.m_operationsInputLatest[operation.Name] = operation;
			this.m_operationsInput.Enqueue(operation);
			this.StartProcessOperationsTask();
		}

		// Token: 0x0600DA01 RID: 55809 RVA: 0x004E2054 File Offset: 0x004E0254
		[PublicizedFrom(EAccessModifier.Private)]
		public async Task ProcessOperations(CancellationToken cancellationToken, Task waitSkipTask)
		{
			await Task.WhenAny(new Task[]
			{
				Task.Delay(SaveStorageStorageContainerBlobs.BlobQueueDelay, cancellationToken),
				waitSkipTask
			});
			try
			{
				while (this.m_operationsInput.Count > 0 || this.m_processOperationsToDo.Count > 0)
				{
					this.<ProcessOperations>g__DoSingleUpdate|40_0();
				}
			}
			catch (Exception ex)
			{
				SaveStorageStorageContainerBlobs.LogError(string.Format("Error processing blob operations: {0}", ex));
			}
			finally
			{
				this.m_processOperationsCurrent.Clear();
				object processOperationsTaskLock = this.m_processOperationsTaskLock;
				bool flag = false;
				try
				{
					Monitor.Enter(processOperationsTaskLock, ref flag);
					this.m_processOperationsTask = null;
				}
				finally
				{
					int num;
					if (num < 0 && flag)
					{
						Monitor.Exit(processOperationsTaskLock);
					}
				}
			}
		}

		// Token: 0x0600DA05 RID: 55813 RVA: 0x004E2108 File Offset: 0x004E0308
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Private)]
		public void <ProcessOperations>g__DoSingleUpdate|40_0()
		{
			using (this.m_lastAccessHelper.CreateScope())
			{
				SaveStorageStorageContainerBlobs.BlobOperation blobOperation;
				while (this.m_operationsInput.TryDequeue(out blobOperation))
				{
					this.m_processOperationsToDo.Add(blobOperation);
				}
				this.m_processOperationsCurrent.Clear();
				int num = 0;
				int num2 = -1;
				for (int i = 0; i < this.m_processOperationsToDo.Count; i++)
				{
					SaveStorageStorageContainerBlobs.BlobOperation blobOperation2 = this.m_processOperationsToDo[i];
					using (RefCountedBuffer refCountedBuffer = blobOperation2.CreateRef())
					{
						SaveStorageStorageContainerBlobs.BlobOperation valueOrDefault = this.m_processOperationsCurrent.GetValueOrDefault(blobOperation2.Name);
						using (RefCountedBuffer refCountedBuffer2 = ((valueOrDefault != null) ? valueOrDefault.CreateRef() : null))
						{
							if (refCountedBuffer2 != null)
							{
								num -= refCountedBuffer2.Length;
							}
							if (refCountedBuffer != null)
							{
								num += refCountedBuffer.Length;
							}
							if (num <= 16777216)
							{
								num2 = i;
							}
							this.m_processOperationsCurrent[blobOperation2.Name] = blobOperation2;
						}
					}
				}
				if (num2 >= 0)
				{
					this.m_processOperationsCurrent.Clear();
					for (int j = 0; j <= num2; j++)
					{
						SaveStorageStorageContainerBlobs.BlobOperation blobOperation3 = this.m_processOperationsToDo[j];
						this.m_processOperationsCurrent[blobOperation3.Name] = blobOperation3;
					}
					XGameSaveUpdateHandle updateHandle = null;
					int num3 = this.m_taskScheduler.ExecuteAndWait<int>(() => SDK.XGameSaveCreateUpdate(this.m_gameSaveContainerHandle, this.m_containerName, out updateHandle));
					if (Unity.XGamingRuntime.Interop.HR.FAILED(num3))
					{
						GameCoreSaveHelpers.NonTraceLogHR(num3, string.Format("Create Update Handle for Container '{0}' for {1} operation(s).", this.m_containerName, this.m_processOperationsCurrent.Count));
						throw new IOException(string.Format("Failed to create update handle. {0} (0x{1:X8})", XblHelpers.GetHRName(num3), num3));
					}
					try
					{
						using (Dictionary<string, SaveStorageStorageContainerBlobs.BlobOperation>.ValueCollection.Enumerator enumerator = this.m_processOperationsCurrent.Values.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SaveStorageStorageContainerBlobs.BlobOperation op = enumerator.Current;
								if (op.Delete)
								{
									int num4 = this.m_taskScheduler.ExecuteAndWait<int>(() => SDK.XGameSaveSubmitBlobDelete(updateHandle, op.Name));
									if (Unity.XGamingRuntime.Interop.HR.FAILED(num4))
									{
										GameCoreSaveHelpers.NonTraceLogHR(num4, string.Concat(new string[] { "Delete Blob Data named '", op.Name, "' for Container '", this.m_containerName, "'." }));
										throw new IOException(string.Format("Failed to delete blob. {0} (0x{1:X8})", XblHelpers.GetHRName(num4), num4));
									}
								}
							}
						}
						foreach (SaveStorageStorageContainerBlobs.BlobOperation blobOperation4 in this.m_processOperationsCurrent.Values)
						{
							if (!blobOperation4.Delete)
							{
								using (RefCountedBuffer refCountedBuffer3 = blobOperation4.CreateRef())
								{
									if (refCountedBuffer3.Offset != 0)
									{
										throw new NotSupportedException("Non-zero offsets are currently not supported.");
									}
									int num5 = SDK.XGameSaveSubmitBlobWrite(updateHandle, blobOperation4.Name, refCountedBuffer3.BufferRaw, (ulong)((long)refCountedBuffer3.Length));
									if (Unity.XGamingRuntime.Interop.HR.FAILED(num5))
									{
										GameCoreSaveHelpers.NonTraceLogHR(num5, string.Concat(new string[] { "Write Blob Data named '", blobOperation4.Name, "' for Container '", this.m_containerName, "'." }));
										throw new IOException(string.Format("Failed to write blob data. {0} (0x{1:X8})", XblHelpers.GetHRName(num5), num5));
									}
								}
							}
						}
						int num6 = this.m_taskScheduler.ExecuteAndWait<int>(() => SDK.XGameSaveSubmitUpdate(updateHandle));
						if (Unity.XGamingRuntime.Interop.HR.FAILED(num6))
						{
							GameCoreSaveHelpers.NonTraceLogHR(num6, string.Format("Submit Update for Container '{0}' for {1} operation(s).", this.m_containerName, this.m_processOperationsCurrent.Count));
							throw new IOException(string.Format("Failed to submit update. {0} (0x{1:X8})", XblHelpers.GetHRName(num6), num6));
						}
					}
					finally
					{
						this.m_taskScheduler.ExecuteAndWait(delegate
						{
							SDK.XGameSaveCloseUpdate(updateHandle);
						});
					}
					for (int k = 0; k <= num2; k++)
					{
						SaveStorageStorageContainerBlobs.BlobOperation blobOperation5 = this.m_processOperationsToDo[k];
						Interlocked.Add(ref this.m_operationsTotalSize, -blobOperation5.Size);
						blobOperation5.Dispose();
						((ICollection<KeyValuePair<string, SaveStorageStorageContainerBlobs.BlobOperation>>)this.m_operationsInputLatest).Remove(new KeyValuePair<string, SaveStorageStorageContainerBlobs.BlobOperation>(blobOperation5.Name, blobOperation5));
					}
					this.m_processOperationsToDo.RemoveRange(0, num2 + 1);
				}
			}
		}

		// Token: 0x0400A5C4 RID: 42436
		[PublicizedFrom(EAccessModifier.Private)]
		public const int MaxBlobSize = 16777216;

		// Token: 0x0400A5C5 RID: 42437
		[PublicizedFrom(EAccessModifier.Private)]
		public const int MaxUpdateSize = 16777216;

		// Token: 0x0400A5C6 RID: 42438
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly TimeSpan GetBlobsWaitReportingInterval = TimeSpan.FromSeconds(1.0);

		// Token: 0x0400A5C7 RID: 42439
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly TimeSpan EnqueueBlobOperationWaitReportingInterval = TimeSpan.FromSeconds(1.0);

		// Token: 0x0400A5C8 RID: 42440
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly TimeSpan BlobQueueDelay = TimeSpan.FromSeconds(5.0);

		// Token: 0x0400A5C9 RID: 42441
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LastAccessHelper m_lastAccessHelper = new LastAccessHelper();

		// Token: 0x0400A5CA RID: 42442
		[PublicizedFrom(EAccessModifier.Private)]
		public bool m_disposed;

		// Token: 0x0400A5CB RID: 42443
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string m_containerName;

		// Token: 0x0400A5CC RID: 42444
		[PublicizedFrom(EAccessModifier.Private)]
		public SingleThreadTaskScheduler m_taskScheduler;

		// Token: 0x0400A5CD RID: 42445
		[PublicizedFrom(EAccessModifier.Private)]
		public XGameSaveProviderHandle m_gameSaveProviderHandle;

		// Token: 0x0400A5CE RID: 42446
		[PublicizedFrom(EAccessModifier.Private)]
		public XGameSaveContainerHandle m_gameSaveContainerHandle;

		// Token: 0x0400A5CF RID: 42447
		[PublicizedFrom(EAccessModifier.Private)]
		public ConcurrentQueue<SaveStorageStorageContainerBlobs.BlobOperation> m_operationsInput;

		// Token: 0x0400A5D0 RID: 42448
		[PublicizedFrom(EAccessModifier.Private)]
		public ConcurrentDictionary<string, SaveStorageStorageContainerBlobs.BlobOperation> m_operationsInputLatest;

		// Token: 0x0400A5D1 RID: 42449
		[PublicizedFrom(EAccessModifier.Private)]
		public int m_operationsTotalSize;

		// Token: 0x0400A5D2 RID: 42450
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly object m_processOperationsTaskLock = new object();

		// Token: 0x0400A5D3 RID: 42451
		[PublicizedFrom(EAccessModifier.Private)]
		public List<SaveStorageStorageContainerBlobs.BlobOperation> m_processOperationsToDo;

		// Token: 0x0400A5D4 RID: 42452
		[PublicizedFrom(EAccessModifier.Private)]
		public Dictionary<string, SaveStorageStorageContainerBlobs.BlobOperation> m_processOperationsCurrent;

		// Token: 0x0400A5D5 RID: 42453
		[PublicizedFrom(EAccessModifier.Private)]
		public TaskCompletionSource<bool> m_processOperationsTaskWaitSkipTaskSource;

		// Token: 0x0400A5D6 RID: 42454
		[PublicizedFrom(EAccessModifier.Private)]
		public CancellationTokenSource m_processOperationsTaskCancellationTokenProvider;

		// Token: 0x0400A5D7 RID: 42455
		[PublicizedFrom(EAccessModifier.Private)]
		public Task m_processOperationsTask;

		// Token: 0x02001CCC RID: 7372
		[PublicizedFrom(EAccessModifier.Private)]
		public sealed class BlobOperation : IDisposable
		{
			// Token: 0x0600DA06 RID: 55814 RVA: 0x004E263C File Offset: 0x004E083C
			public BlobOperation(string name, RefCountedBuffer buffer)
			{
				this.m_name = name;
				this.m_delete = buffer == null;
				this.m_buffer = ((buffer != null) ? buffer.CreateRef() : null);
				if (this.m_buffer != null && this.m_buffer.Offset != 0)
				{
					this.Dispose();
					throw new ArgumentException("Non-zero offsets are currently not supported.", "buffer");
				}
			}

			// Token: 0x0600DA07 RID: 55815 RVA: 0x004E269D File Offset: 0x004E089D
			[PublicizedFrom(EAccessModifier.Private)]
			public void Dispose(bool disposing)
			{
				if (!disposing)
				{
					Log.Error("BlobOperation is being finalized. It should be disposed properly.");
					return;
				}
				this.m_disposed = true;
				RefCountedBuffer buffer = this.m_buffer;
				if (buffer != null)
				{
					buffer.Dispose();
				}
				this.m_buffer = null;
			}

			// Token: 0x0600DA08 RID: 55816 RVA: 0x004E26CC File Offset: 0x004E08CC
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600DA09 RID: 55817 RVA: 0x004E26DC File Offset: 0x004E08DC
			[PublicizedFrom(EAccessModifier.Protected)]
			public ~BlobOperation()
			{
				this.Dispose(false);
			}

			// Token: 0x17001BA9 RID: 7081
			// (get) Token: 0x0600DA0A RID: 55818 RVA: 0x004E270C File Offset: 0x004E090C
			public bool IsDisposed
			{
				get
				{
					return this.m_disposed;
				}
			}

			// Token: 0x17001BAA RID: 7082
			// (get) Token: 0x0600DA0B RID: 55819 RVA: 0x004E2714 File Offset: 0x004E0914
			public string Name
			{
				get
				{
					return this.m_name;
				}
			}

			// Token: 0x17001BAB RID: 7083
			// (get) Token: 0x0600DA0C RID: 55820 RVA: 0x004E271C File Offset: 0x004E091C
			public int Size
			{
				get
				{
					RefCountedBuffer buffer = this.m_buffer;
					if (buffer == null)
					{
						return 0;
					}
					return buffer.Length;
				}
			}

			// Token: 0x0600DA0D RID: 55821 RVA: 0x004E272F File Offset: 0x004E092F
			public RefCountedBuffer CreateRef()
			{
				RefCountedBuffer buffer = this.m_buffer;
				if (buffer == null)
				{
					return null;
				}
				return buffer.CreateRef();
			}

			// Token: 0x17001BAC RID: 7084
			// (get) Token: 0x0600DA0E RID: 55822 RVA: 0x004E2742 File Offset: 0x004E0942
			public bool Delete
			{
				get
				{
					return this.m_delete;
				}
			}

			// Token: 0x0400A5D8 RID: 42456
			[PublicizedFrom(EAccessModifier.Private)]
			public readonly string m_name;

			// Token: 0x0400A5D9 RID: 42457
			[PublicizedFrom(EAccessModifier.Private)]
			public readonly bool m_delete;

			// Token: 0x0400A5DA RID: 42458
			[PublicizedFrom(EAccessModifier.Private)]
			public RefCountedBuffer m_buffer;

			// Token: 0x0400A5DB RID: 42459
			[PublicizedFrom(EAccessModifier.Private)]
			public bool m_disposed;
		}
	}
}
