using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x02001318 RID: 4888
public static class ThreadManager
{
	// Token: 0x140000FE RID: 254
	// (add) Token: 0x06009A8D RID: 39565 RVA: 0x003AB628 File Offset: 0x003A9828
	// (remove) Token: 0x06009A8E RID: 39566 RVA: 0x003AB65C File Offset: 0x003A985C
	public static event Action UpdateEv;

	// Token: 0x140000FF RID: 255
	// (add) Token: 0x06009A8F RID: 39567 RVA: 0x003AB690 File Offset: 0x003A9890
	// (remove) Token: 0x06009A90 RID: 39568 RVA: 0x003AB6C4 File Offset: 0x003A98C4
	public static event Action LateUpdateEv;

	// Token: 0x06009A91 RID: 39569 RVA: 0x003AB6F7 File Offset: 0x003A98F7
	public static void ReleaseTaskInfo(ThreadManager.TaskInfo _info)
	{
		if (((_info != null) ? _info.evStopped : null) != null)
		{
			_info.evStopped.Close();
			_info.evStopped = null;
		}
	}

	// Token: 0x1700127F RID: 4735
	// (get) Token: 0x06009A92 RID: 39570 RVA: 0x003AB719 File Offset: 0x003A9919
	public static TaskFactory MainThreadFactory
	{
		get
		{
			return ThreadManager.MainThreadScheduler.Factory;
		}
	}

	// Token: 0x06009A93 RID: 39571 RVA: 0x003AB728 File Offset: 0x003A9928
	[PublicizedFrom(EAccessModifier.Private)]
	public static ThreadManager.ThreadInfo startThread(string _name, ThreadManager.ThreadFunctionDelegate _threadDelegate, ThreadManager.ThreadFunctionDelegate _threadInit, ThreadManager.ThreadFunctionLoopDelegate _threadLoop, ThreadManager.ThreadFunctionEndDelegate _threadEnd, object _parameter, ThreadManager.ExitCallbackThread _exitCallback, bool _useRealThread = false, bool _isSilent = false)
	{
		ThreadManager.ThreadInfo threadInfo = new ThreadManager.ThreadInfo();
		threadInfo.parameter = _parameter;
		threadInfo.threadDelegate = _threadDelegate;
		threadInfo.threadInit = _threadInit;
		threadInfo.threadLoop = _threadLoop;
		threadInfo.threadEnd = _threadEnd;
		threadInfo.exitCallback = _exitCallback;
		threadInfo.isSilent = _isSilent;
		Dictionary<string, ThreadManager.ThreadInfo> activeThreads = ThreadManager.ActiveThreads;
		lock (activeThreads)
		{
			if (ThreadManager.ActiveThreads.ContainsKey(_name))
			{
				int num = 0;
				string text;
				do
				{
					num++;
					text = _name + num.ToString();
				}
				while (ThreadManager.ActiveThreads.ContainsKey(text));
				_name = text;
			}
			ThreadManager.ActiveThreads.Add(_name, threadInfo);
		}
		threadInfo.name = _name;
		if (_useRealThread)
		{
			Thread thread = new Thread(new ParameterizedThreadStart(ThreadManager.myThreadInvoke));
			thread.Name = _name;
			thread.Start(threadInfo);
			threadInfo.thread = thread;
		}
		else
		{
			ThreadPool.UnsafeQueueUserWorkItem(new WaitCallback(ThreadManager.myThreadInvoke), threadInfo);
		}
		return threadInfo;
	}

	// Token: 0x06009A94 RID: 39572 RVA: 0x003AB828 File Offset: 0x003A9A28
	public static ThreadManager.ThreadInfo StartThread(string _name, ThreadManager.ThreadFunctionDelegate _threadDelegate, object _parameter = null, ThreadManager.ExitCallbackThread _exitCallback = null, bool _useRealThread = false, bool _isSilent = false)
	{
		return ThreadManager.startThread(_name, _threadDelegate, null, null, null, _parameter, _exitCallback, _useRealThread, _isSilent);
	}

	// Token: 0x06009A95 RID: 39573 RVA: 0x003AB848 File Offset: 0x003A9A48
	public static ThreadManager.ThreadInfo StartThread(string _name, ThreadManager.ThreadFunctionDelegate _threadInit, ThreadManager.ThreadFunctionLoopDelegate _threadLoop, ThreadManager.ThreadFunctionEndDelegate _threadEnd, object _parameter = null, ThreadManager.ExitCallbackThread _exitCallback = null, bool _useRealThread = false, bool _isSilent = false)
	{
		return ThreadManager.startThread(_name, null, _threadInit, _threadLoop, _threadEnd, _parameter, _exitCallback, _useRealThread, _isSilent);
	}

	// Token: 0x06009A96 RID: 39574 RVA: 0x003AB868 File Offset: 0x003A9A68
	[PublicizedFrom(EAccessModifier.Private)]
	public static void myThreadInvoke(object _threadInfo)
	{
		ThreadManager.ThreadInfo threadInfo = (ThreadManager.ThreadInfo)_threadInfo;
		CustomSampler.Create("ThreadDelegate", false);
		if (!threadInfo.isSilent)
		{
			Log.Out("Started thread " + threadInfo.name);
		}
		Exception ex = null;
		try
		{
			if (threadInfo.threadDelegate != null)
			{
				threadInfo.threadDelegate(threadInfo);
			}
			else
			{
				if (threadInfo.threadInit != null)
				{
					threadInfo.threadInit(threadInfo);
				}
				bool flag = false;
				try
				{
					int num;
					do
					{
						num = threadInfo.threadLoop(threadInfo);
						if (num > 0)
						{
							Thread.Sleep(num);
						}
					}
					while (num >= 0);
				}
				catch (Exception ex2)
				{
					Log.Exception(ex2, "Exception in thread " + threadInfo.name + ":", "ThreadManager", new SdtdErrorCodes?(SdtdErrorCodes.ThreadException));
					ex = ex2;
					flag = true;
				}
				if (threadInfo.threadEnd != null)
				{
					threadInfo.threadEnd(threadInfo, flag);
				}
			}
		}
		catch (Exception ex3)
		{
			Log.Exception(ex3, "Exception in thread " + threadInfo.name + ":", "ThreadManager", new SdtdErrorCodes?(SdtdErrorCodes.ThreadException));
			ex = ex3;
		}
		finally
		{
			if (!threadInfo.isSilent)
			{
				Log.Out("Exited thread " + threadInfo.name);
			}
			Dictionary<string, ThreadManager.ThreadInfo> activeThreads = ThreadManager.ActiveThreads;
			lock (activeThreads)
			{
				ThreadManager.ActiveThreads.Remove(threadInfo.name);
			}
			threadInfo.evStopped.Set();
		}
		if (threadInfo.exitCallback != null)
		{
			threadInfo.exitCallback(threadInfo, ex);
		}
		Profiler.EndThreadProfiling();
	}

	// Token: 0x06009A97 RID: 39575 RVA: 0x003ABA10 File Offset: 0x003A9C10
	public static ThreadManager.TaskInfo AddSingleTask(ThreadManager.TaskFunctionDelegate _taskDelegate, object _parameter = null, ThreadManager.ExitCallbackTask _exitCallback = null, bool _endEvent = true)
	{
		ThreadManager.TaskInfo taskInfo = new ThreadManager.TaskInfo(_endEvent);
		taskInfo.taskDelegate = _taskDelegate;
		taskInfo.parameter = _parameter;
		taskInfo.exitCallback = _exitCallback;
		taskInfo.name = _taskDelegate.Method.Name;
		ThreadPool.UnsafeQueueUserWorkItem(ThreadManager.queuedTaskDelegate, taskInfo);
		return taskInfo;
	}

	// Token: 0x06009A98 RID: 39576 RVA: 0x003ABA58 File Offset: 0x003A9C58
	[PublicizedFrom(EAccessModifier.Private)]
	public static void myQueuedTaskInvoke(object _taskInfo)
	{
		ThreadManager.TaskInfo taskInfo = (ThreadManager.TaskInfo)_taskInfo;
		object obj = ThreadManager.lockObjectQueuedCounter;
		lock (obj)
		{
			ThreadManager.QueuedCount++;
		}
		Exception ex = null;
		try
		{
			taskInfo.taskDelegate(taskInfo);
		}
		catch (Exception ex2)
		{
			Log.Exception(ex2, "Exception in task", "ThreadManager", new SdtdErrorCodes?(SdtdErrorCodes.TaskException));
			ex = ex2;
		}
		finally
		{
			if (taskInfo.evStopped != null)
			{
				taskInfo.evStopped.Set();
			}
		}
		obj = ThreadManager.lockObjectQueuedCounter;
		lock (obj)
		{
			ThreadManager.QueuedCount--;
		}
		if (taskInfo.exitCallback != null)
		{
			taskInfo.exitCallback(taskInfo, ex);
		}
		Profiler.EndThreadProfiling();
	}

	// Token: 0x06009A99 RID: 39577 RVA: 0x003ABB4C File Offset: 0x003A9D4C
	public static void AddSingleTaskMainThread(string _name, ThreadManager.MainThreadTaskFunctionDelegate _func, object _parameter = null)
	{
		ThreadManager.MainThreadTaskInfo mainThreadTaskInfo = default(ThreadManager.MainThreadTaskInfo);
		mainThreadTaskInfo.taskDelegate = _func;
		mainThreadTaskInfo.parameter = _parameter;
		mainThreadTaskInfo.name = _name;
		object obj = ThreadManager.lockObjectMainThreadTasks;
		lock (obj)
		{
			ThreadManager.mainThreadTasks.Add(mainThreadTaskInfo);
		}
	}

	// Token: 0x06009A9A RID: 39578 RVA: 0x003ABBB0 File Offset: 0x003A9DB0
	public static void AddSingleTaskMainThread(string _name, Action _func)
	{
		ThreadManager.AddSingleTaskMainThread(_name, delegate(object _)
		{
			_func();
		}, null);
	}

	// Token: 0x06009A9B RID: 39579 RVA: 0x003ABBDD File Offset: 0x003A9DDD
	public static void RunTaskAfterFrames(Action _func, int _inFrames = 1)
	{
		ThreadManager.StartCoroutine(ThreadManager.runAfterFrames(_func, _inFrames));
	}

	// Token: 0x06009A9C RID: 39580 RVA: 0x003ABBEC File Offset: 0x003A9DEC
	public static void UpdateMainThreadTasks()
	{
		Action updateEv = ThreadManager.UpdateEv;
		if (updateEv != null)
		{
			updateEv();
		}
		try
		{
			ThreadManager.MainThreadScheduler.ProcessTasks();
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Failed processing tasks on main thread", "ThreadManager", new SdtdErrorCodes?(SdtdErrorCodes.TaskException));
		}
		int num = ThreadManager.mainThreadTasks.Count;
		if (num == 0)
		{
			return;
		}
		object obj = ThreadManager.lockObjectMainThreadTasks;
		lock (obj)
		{
			List<ThreadManager.MainThreadTaskInfo> list = ThreadManager.mainThreadTasks;
			ThreadManager.mainThreadTasks = ThreadManager.mainThreadTasksCopy;
			ThreadManager.mainThreadTasksCopy = list;
		}
		num = ThreadManager.mainThreadTasksCopy.Count;
		for (int i = 0; i < num; i++)
		{
			try
			{
				ThreadManager.MainThreadTaskInfo mainThreadTaskInfo = ThreadManager.mainThreadTasksCopy[i];
				mainThreadTaskInfo.taskDelegate(mainThreadTaskInfo.parameter);
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, "Failed processing task delegates", "ThreadManager", new SdtdErrorCodes?(SdtdErrorCodes.TaskException));
			}
		}
		ThreadManager.mainThreadTasksCopy.Clear();
	}

	// Token: 0x06009A9D RID: 39581 RVA: 0x003ABCF8 File Offset: 0x003A9EF8
	public static void LateUpdate()
	{
		Action lateUpdateEv = ThreadManager.LateUpdateEv;
		if (lateUpdateEv == null)
		{
			return;
		}
		lateUpdateEv();
	}

	// Token: 0x06009A9E RID: 39582 RVA: 0x003ABD0C File Offset: 0x003A9F0C
	public static void Shutdown()
	{
		Log.Out("Terminating threads");
		using (Dictionary<string, ThreadManager.ThreadInfo>.Enumerator enumerator = ThreadManager.ActiveThreads.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, ThreadManager.ThreadInfo> keyValuePair = enumerator.Current;
				keyValuePair.Value.RequestTermination();
			}
			goto IL_0082;
		}
		IL_0044:
		using (Dictionary<string, ThreadManager.ThreadInfo>.Enumerator enumerator = ThreadManager.ActiveThreads.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, ThreadManager.ThreadInfo> keyValuePair2 = enumerator.Current;
				keyValuePair2.Value.WaitForEnd(30);
			}
		}
		IL_0082:
		if (ThreadManager.ActiveThreads.Count <= 0)
		{
			return;
		}
		goto IL_0044;
	}

	// Token: 0x06009A9F RID: 39583 RVA: 0x003ABDC4 File Offset: 0x003A9FC4
	public static void SetMonoBehaviour(MonoBehaviour _monoBehaviour)
	{
		ThreadManager.monoBehaviour = _monoBehaviour;
	}

	// Token: 0x06009AA0 RID: 39584 RVA: 0x003ABDCC File Offset: 0x003A9FCC
	public static Coroutine StartCoroutine(IEnumerator _e)
	{
		if (!ThreadManager.IsMainThread())
		{
			ThreadManager.AddSingleTaskMainThread("Coroutine", delegate(object _taskInfo)
			{
				ThreadManager.StartCoroutine(_e);
			}, null);
			return null;
		}
		if (ThreadManager.monoBehaviour != null)
		{
			return ThreadManager.monoBehaviour.StartCoroutine(_e);
		}
		return null;
	}

	// Token: 0x06009AA1 RID: 39585 RVA: 0x003ABE25 File Offset: 0x003AA025
	public static void StopCoroutine(IEnumerator _e)
	{
		if (ThreadManager.monoBehaviour == null)
		{
			return;
		}
		ThreadManager.monoBehaviour.StopCoroutine(_e);
	}

	// Token: 0x06009AA2 RID: 39586 RVA: 0x003ABE40 File Offset: 0x003AA040
	public static void StopCoroutine(Coroutine _coroutine)
	{
		if (ThreadManager.monoBehaviour == null)
		{
			return;
		}
		ThreadManager.monoBehaviour.StopCoroutine(_coroutine);
	}

	// Token: 0x06009AA3 RID: 39587 RVA: 0x003ABE5B File Offset: 0x003AA05B
	public static void StopCoroutine(string _methodName)
	{
		if (ThreadManager.monoBehaviour == null)
		{
			return;
		}
		ThreadManager.monoBehaviour.StopCoroutine(_methodName);
	}

	// Token: 0x06009AA4 RID: 39588 RVA: 0x003ABE78 File Offset: 0x003AA078
	public static void RunCoroutine(IEnumerator _e, Action _iterCallback)
	{
		while (_e.MoveNext())
		{
			object obj = _e.Current;
			IEnumerator enumerator = obj as IEnumerator;
			if (enumerator != null)
			{
				ThreadManager.RunCoroutine(enumerator, _iterCallback);
			}
			else
			{
				_iterCallback();
			}
		}
	}

	// Token: 0x17001280 RID: 4736
	// (get) Token: 0x06009AA5 RID: 39589 RVA: 0x003ABEAD File Offset: 0x003AA0AD
	public static bool IsInSyncCoroutine
	{
		get
		{
			return ThreadManager.syncCoroutineNestingLevel > 0;
		}
	}

	// Token: 0x06009AA6 RID: 39590 RVA: 0x003ABEB8 File Offset: 0x003AA0B8
	public static void RunCoroutineSync(IEnumerator _func)
	{
		ThreadManager.syncCoroutineNestingLevel++;
		try
		{
			while (_func.MoveNext())
			{
				object obj = _func.Current;
				IEnumerator enumerator = obj as IEnumerator;
				if (enumerator != null)
				{
					ThreadManager.RunCoroutineSync(enumerator);
				}
			}
		}
		finally
		{
			ThreadManager.syncCoroutineNestingLevel--;
		}
	}

	// Token: 0x06009AA7 RID: 39591 RVA: 0x003ABF10 File Offset: 0x003AA110
	public static IEnumerator CoroutineWrapperWithExceptionCallback(IEnumerator _enumerator, Action<Exception> _exceptionHandler)
	{
		Stack<IEnumerator> stack = new Stack<IEnumerator>();
		stack.Push(_enumerator);
		while (stack.Count > 0)
		{
			IEnumerator enumerator = stack.Peek();
			object obj;
			try
			{
				if (!enumerator.MoveNext())
				{
					stack.Pop();
					continue;
				}
				obj = enumerator.Current;
			}
			catch (Exception ex)
			{
				_exceptionHandler(ex);
				yield break;
			}
			IEnumerator enumerator2 = obj as IEnumerator;
			if (enumerator2 != null)
			{
				stack.Push(enumerator2);
			}
			else
			{
				yield return obj;
			}
		}
		yield break;
	}

	// Token: 0x06009AA8 RID: 39592 RVA: 0x003ABF26 File Offset: 0x003AA126
	public static void SetMainThreadRef(Thread _mainThreadRef)
	{
		ThreadManager.MainThreadRef = _mainThreadRef;
		ThreadManager.MainThreadId = _mainThreadRef.ManagedThreadId;
	}

	// Token: 0x06009AA9 RID: 39593 RVA: 0x003ABF39 File Offset: 0x003AA139
	public static bool IsMainThread()
	{
		return Thread.CurrentThread.ManagedThreadId == ThreadManager.MainThreadId;
	}

	// Token: 0x06009AAA RID: 39594 RVA: 0x000027FC File Offset: 0x000009FC
	[Conditional("DEBUG")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void DebugLog(string _messagePart1, string _messagePart2 = null)
	{
	}

	// Token: 0x06009AAB RID: 39595 RVA: 0x003ABF4C File Offset: 0x003AA14C
	[PublicizedFrom(EAccessModifier.Private)]
	public static IEnumerator runAfterFrames(Action _func, int _inFrames)
	{
		int num;
		for (int i = 0; i < _inFrames; i = num + 1)
		{
			yield return null;
			num = i;
		}
		if (_func != null)
		{
			_func();
		}
		yield break;
	}

	// Token: 0x0400746B RID: 29803
	public const int cEndTime = -1;

	// Token: 0x0400746C RID: 29804
	[PublicizedFrom(EAccessModifier.Private)]
	public const int threadTerminationTimeout = 30;

	// Token: 0x0400746D RID: 29805
	public static Thread MainThreadRef;

	// Token: 0x0400746E RID: 29806
	[PublicizedFrom(EAccessModifier.Private)]
	public static int MainThreadId;

	// Token: 0x0400746F RID: 29807
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ManualTaskScheduler MainThreadScheduler = new ManualTaskScheduler();

	// Token: 0x04007472 RID: 29810
	public static Dictionary<string, ThreadManager.ThreadInfo> ActiveThreads = new Dictionary<string, ThreadManager.ThreadInfo>();

	// Token: 0x04007473 RID: 29811
	public static int QueuedCount;

	// Token: 0x04007474 RID: 29812
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object lockObjectQueuedCounter = new object();

	// Token: 0x04007475 RID: 29813
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object lockObjectMainThreadTasks = new object();

	// Token: 0x04007476 RID: 29814
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<ThreadManager.MainThreadTaskInfo> mainThreadTasks = new List<ThreadManager.MainThreadTaskInfo>(150);

	// Token: 0x04007477 RID: 29815
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<ThreadManager.MainThreadTaskInfo> mainThreadTasksCopy = new List<ThreadManager.MainThreadTaskInfo>(150);

	// Token: 0x04007478 RID: 29816
	[PublicizedFrom(EAccessModifier.Private)]
	public static MonoBehaviour monoBehaviour;

	// Token: 0x04007479 RID: 29817
	[PublicizedFrom(EAccessModifier.Private)]
	public static WaitCallback queuedTaskDelegate = new WaitCallback(ThreadManager.myQueuedTaskInvoke);

	// Token: 0x0400747A RID: 29818
	[PublicizedFrom(EAccessModifier.Private)]
	public static int syncCoroutineNestingLevel;

	// Token: 0x02001319 RID: 4889
	public class ThreadInfo
	{
		// Token: 0x06009AAC RID: 39596 RVA: 0x003ABF62 File Offset: 0x003AA162
		public void RequestTermination()
		{
			this.evRunning.Set();
		}

		// Token: 0x06009AAD RID: 39597 RVA: 0x003ABF70 File Offset: 0x003AA170
		public bool TerminationRequested()
		{
			return this.evRunning.WaitOne(0);
		}

		// Token: 0x06009AAE RID: 39598 RVA: 0x003ABF7E File Offset: 0x003AA17E
		public bool HasTerminated()
		{
			return this.evStopped.WaitOne(0);
		}

		// Token: 0x06009AAF RID: 39599 RVA: 0x003ABF8C File Offset: 0x003AA18C
		public void WaitForEnd(int timeout = 30)
		{
			this.RequestTermination();
			if (!this.evStopped.WaitOne(timeout * 1000))
			{
				Log.Error(string.Concat(new string[]
				{
					"Thread ",
					this.name,
					" did not finish within ",
					timeout.ToString(),
					"s. Request trace: ",
					StackTraceUtility.ExtractStackTrace()
				}));
				Thread thread = this.thread;
				if (thread == null)
				{
					return;
				}
				thread.Abort();
			}
		}

		// Token: 0x0400747B RID: 29819
		public object parameter;

		// Token: 0x0400747C RID: 29820
		public ThreadManager.ThreadFunctionDelegate threadDelegate;

		// Token: 0x0400747D RID: 29821
		public ThreadManager.ThreadFunctionDelegate threadInit;

		// Token: 0x0400747E RID: 29822
		public ThreadManager.ThreadFunctionLoopDelegate threadLoop;

		// Token: 0x0400747F RID: 29823
		public ThreadManager.ThreadFunctionEndDelegate threadEnd;

		// Token: 0x04007480 RID: 29824
		public string name;

		// Token: 0x04007481 RID: 29825
		public Thread thread;

		// Token: 0x04007482 RID: 29826
		public bool isSilent;

		// Token: 0x04007483 RID: 29827
		public readonly ManualResetEvent evRunning = new ManualResetEvent(false);

		// Token: 0x04007484 RID: 29828
		public readonly ManualResetEvent evStopped = new ManualResetEvent(false);

		// Token: 0x04007485 RID: 29829
		public ThreadManager.ExitCallbackThread exitCallback;

		// Token: 0x04007486 RID: 29830
		public object threadData;
	}

	// Token: 0x0200131A RID: 4890
	public class TaskInfo
	{
		// Token: 0x06009AB1 RID: 39601 RVA: 0x003AC026 File Offset: 0x003AA226
		public TaskInfo(bool _endEvent = true)
		{
			if (_endEvent)
			{
				this.evStopped = new ManualResetEvent(false);
			}
		}

		// Token: 0x06009AB2 RID: 39602 RVA: 0x003AC03D File Offset: 0x003AA23D
		public void WaitForEnd()
		{
			this.evStopped.WaitOne();
		}

		// Token: 0x04007487 RID: 29831
		public string name;

		// Token: 0x04007488 RID: 29832
		public ThreadManager.TaskFunctionDelegate taskDelegate;

		// Token: 0x04007489 RID: 29833
		public object parameter;

		// Token: 0x0400748A RID: 29834
		public ThreadManager.ExitCallbackTask exitCallback;

		// Token: 0x0400748B RID: 29835
		public ManualResetEvent evStopped;
	}

	// Token: 0x0200131B RID: 4891
	public struct MainThreadTaskInfo
	{
		// Token: 0x0400748C RID: 29836
		public string name;

		// Token: 0x0400748D RID: 29837
		public ThreadManager.MainThreadTaskFunctionDelegate taskDelegate;

		// Token: 0x0400748E RID: 29838
		public object parameter;
	}

	// Token: 0x0200131C RID: 4892
	// (Invoke) Token: 0x06009AB4 RID: 39604
	public delegate int ThreadFunctionLoopDelegate(ThreadManager.ThreadInfo _threadInfo);

	// Token: 0x0200131D RID: 4893
	// (Invoke) Token: 0x06009AB8 RID: 39608
	public delegate void ThreadFunctionEndDelegate(ThreadManager.ThreadInfo _threadInfo, bool _exitForException);

	// Token: 0x0200131E RID: 4894
	// (Invoke) Token: 0x06009ABC RID: 39612
	public delegate void ThreadFunctionDelegate(ThreadManager.ThreadInfo _threadInfo);

	// Token: 0x0200131F RID: 4895
	// (Invoke) Token: 0x06009AC0 RID: 39616
	public delegate void TaskFunctionDelegate(ThreadManager.TaskInfo _taskInfo);

	// Token: 0x02001320 RID: 4896
	// (Invoke) Token: 0x06009AC4 RID: 39620
	public delegate void MainThreadTaskFunctionDelegate(object _parameter);

	// Token: 0x02001321 RID: 4897
	// (Invoke) Token: 0x06009AC8 RID: 39624
	public delegate void ExitCallbackThread(ThreadManager.ThreadInfo _ti, Exception _e);

	// Token: 0x02001322 RID: 4898
	// (Invoke) Token: 0x06009ACC RID: 39628
	public delegate void ExitCallbackTask(ThreadManager.TaskInfo _ti, Exception _e);
}
