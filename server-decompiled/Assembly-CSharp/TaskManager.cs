using System;
using System.Threading;

// Token: 0x02001312 RID: 4882
public class TaskManager
{
	// Token: 0x1700127D RID: 4733
	// (get) Token: 0x06009A75 RID: 39541 RVA: 0x003AB270 File Offset: 0x003A9470
	public static bool Pending
	{
		get
		{
			return TaskManager.rootGroup.Pending;
		}
	}

	// Token: 0x06009A76 RID: 39542 RVA: 0x003AB27C File Offset: 0x003A947C
	public static void Init()
	{
		TaskManager.rootGroup = new TaskManager.TaskGroup(null);
		TaskManager.tasks = new WorkBatch<TaskManager.Task>();
	}

	// Token: 0x06009A77 RID: 39543 RVA: 0x003AB293 File Offset: 0x003A9493
	public static void Destroy()
	{
		TaskManager.WaitOnGroup(TaskManager.rootGroup);
	}

	// Token: 0x06009A78 RID: 39544 RVA: 0x003AB29F File Offset: 0x003A949F
	public static void Update()
	{
		TaskManager.tasks.DoWork(new Action<TaskManager.Task>(TaskManager.CompleteTask));
	}

	// Token: 0x06009A79 RID: 39545 RVA: 0x003AB2B7 File Offset: 0x003A94B7
	[PublicizedFrom(EAccessModifier.Private)]
	public static void CompleteTask(TaskManager.Task _task)
	{
		if (_task.Complete != null)
		{
			_task.Complete();
			TaskManager.OnTaskCompleted(_task);
		}
	}

	// Token: 0x06009A7A RID: 39546 RVA: 0x003AB2D2 File Offset: 0x003A94D2
	public static TaskManager.TaskGroup CreateGroup()
	{
		return new TaskManager.TaskGroup(TaskManager.rootGroup);
	}

	// Token: 0x06009A7B RID: 39547 RVA: 0x003AB2DE File Offset: 0x003A94DE
	public static TaskManager.TaskGroup CreateGroup(TaskManager.TaskGroup _parent)
	{
		return new TaskManager.TaskGroup(_parent);
	}

	// Token: 0x06009A7C RID: 39548 RVA: 0x003AB2E8 File Offset: 0x003A94E8
	public static void Schedule(Action _execute, Action _complete)
	{
		TaskManager.Task task = new TaskManager.Task(TaskManager.rootGroup, _execute, _complete);
		TaskManager.OnTaskCreated(task);
		ThreadManager.AddSingleTask(new ThreadManager.TaskFunctionDelegate(TaskManager.Execute), task, null, false);
	}

	// Token: 0x06009A7D RID: 39549 RVA: 0x003AB320 File Offset: 0x003A9520
	public static void Schedule(TaskManager.TaskGroup _group, Action _execute, Action _complete)
	{
		TaskManager.Task task = new TaskManager.Task(_group, _execute, _complete);
		TaskManager.OnTaskCreated(task);
		ThreadManager.AddSingleTask(new ThreadManager.TaskFunctionDelegate(TaskManager.Execute), task, null, false);
	}

	// Token: 0x06009A7E RID: 39550 RVA: 0x003AB351 File Offset: 0x003A9551
	public static void WaitOnGroup(TaskManager.TaskGroup _group)
	{
		if (!ThreadManager.MainThreadRef.Equals(Thread.CurrentThread))
		{
			throw new Exception("TaskManager.WaitOnGroup should only be called from the main thread.");
		}
		TaskManager.Update();
		while (_group.Pending)
		{
			Thread.Sleep(1);
			TaskManager.Update();
		}
	}

	// Token: 0x06009A7F RID: 39551 RVA: 0x003AB38C File Offset: 0x003A958C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Execute(ThreadManager.TaskInfo _info)
	{
		TaskManager.Task task = _info.parameter as TaskManager.Task;
		task.Execute();
		if (task.Complete != null)
		{
			TaskManager.tasks.Add(task);
			return;
		}
		TaskManager.OnTaskCompleted(task);
	}

	// Token: 0x06009A80 RID: 39552 RVA: 0x003AB3CC File Offset: 0x003A95CC
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnTaskCreated(TaskManager.Task task)
	{
		for (TaskManager.TaskGroup taskGroup = task.Group; taskGroup != null; taskGroup = taskGroup.parent)
		{
			Interlocked.Increment(ref taskGroup.pending);
		}
	}

	// Token: 0x06009A81 RID: 39553 RVA: 0x003AB3F8 File Offset: 0x003A95F8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnTaskCompleted(TaskManager.Task task)
	{
		for (TaskManager.TaskGroup taskGroup = task.Group; taskGroup != null; taskGroup = taskGroup.parent)
		{
			Interlocked.Decrement(ref taskGroup.pending);
		}
	}

	// Token: 0x0400745B RID: 29787
	[PublicizedFrom(EAccessModifier.Private)]
	public static TaskManager.TaskGroup rootGroup;

	// Token: 0x0400745C RID: 29788
	[PublicizedFrom(EAccessModifier.Private)]
	public static WorkBatch<TaskManager.Task> tasks;

	// Token: 0x02001313 RID: 4883
	public class TaskGroup
	{
		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06009A83 RID: 39555 RVA: 0x003AB424 File Offset: 0x003A9624
		public bool Pending
		{
			get
			{
				return Interlocked.CompareExchange(ref this.pending, 0, 0) != 0;
			}
		}

		// Token: 0x06009A84 RID: 39556 RVA: 0x003AB436 File Offset: 0x003A9636
		[PublicizedFrom(EAccessModifier.Internal)]
		public TaskGroup(TaskManager.TaskGroup _parent)
		{
			this.parent = _parent;
		}

		// Token: 0x0400745D RID: 29789
		[PublicizedFrom(EAccessModifier.Internal)]
		public TaskManager.TaskGroup parent;

		// Token: 0x0400745E RID: 29790
		[PublicizedFrom(EAccessModifier.Internal)]
		public int pending;
	}

	// Token: 0x02001314 RID: 4884
	[PublicizedFrom(EAccessModifier.Internal)]
	public class Task
	{
		// Token: 0x06009A85 RID: 39557 RVA: 0x003AB445 File Offset: 0x003A9645
		[PublicizedFrom(EAccessModifier.Internal)]
		public Task(TaskManager.TaskGroup _group, Action _execute, Action _complete)
		{
			this.Group = _group;
			this.Execute = _execute;
			this.Complete = _complete;
		}

		// Token: 0x0400745F RID: 29791
		[PublicizedFrom(EAccessModifier.Internal)]
		public TaskManager.TaskGroup Group;

		// Token: 0x04007460 RID: 29792
		[PublicizedFrom(EAccessModifier.Internal)]
		public Action Execute;

		// Token: 0x04007461 RID: 29793
		[PublicizedFrom(EAccessModifier.Internal)]
		public Action Complete;
	}
}
