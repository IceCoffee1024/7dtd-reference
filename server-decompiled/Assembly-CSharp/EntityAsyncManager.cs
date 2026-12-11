using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x0200048A RID: 1162
public class EntityAsyncManager
{
	// Token: 0x060023FB RID: 9211 RVA: 0x000DA15F File Offset: 0x000D835F
	public EntityAsyncManager(NetEntityPackageQueue netEntityPackageQueue)
	{
		this.netEntityPackageQueue = netEntityPackageQueue;
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x000DA188 File Offset: 0x000D8388
	public EntityAsyncManager.EntityCreateHandle StartCreateEntity(EntityCreationData _ecd, Action<EntityAsyncManager.EntityCreateHandle> _onComplete = null)
	{
		EntityFactory.CreateEntityOperation createEntityOperation = EntityFactory.CreateEntityAsync(_ecd);
		EntityAsyncManager.EntityCreateHandle entityCreateHandle = new EntityAsyncManager.EntityCreateHandle(this, createEntityOperation, _onComplete);
		if (!this.requestIdMap.TryAdd(entityCreateHandle.Id, entityCreateHandle))
		{
			throw new Exception(string.Format("Request already exists for entity id {0}. EntityCreationData: {1}", entityCreateHandle.Id, _ecd));
		}
		this.requestQueue.Enqueue(entityCreateHandle);
		return entityCreateHandle;
	}

	// Token: 0x060023FD RID: 9213 RVA: 0x000DA1E4 File Offset: 0x000D83E4
	public void Update()
	{
		EntityAsyncManager.EntityCreateHandle entityCreateHandle;
		while (this.requestQueue.TryPeek(out entityCreateHandle))
		{
			if (entityCreateHandle.IsCompleted)
			{
				this.requestQueue.Dequeue();
			}
			else
			{
				if (!entityCreateHandle.TryComplete())
				{
					break;
				}
				this.requestQueue.Dequeue();
			}
		}
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x000DA22C File Offset: 0x000D842C
	public bool IsEntityPending(int _entityId)
	{
		EntityAsyncManager.EntityCreateHandle entityCreateHandle;
		return this.requestIdMap.TryGetValue(_entityId, out entityCreateHandle) && !entityCreateHandle.IsCompleted;
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x000DA254 File Offset: 0x000D8454
	public void EnsureEntity(int _entityId)
	{
		EntityAsyncManager.EntityCreateHandle entityCreateHandle;
		if (!this.requestIdMap.TryGetValue(_entityId, out entityCreateHandle))
		{
			return;
		}
		EntityAsyncManager.LogWarning("force spawning pending entity " + entityCreateHandle.DebugInfo);
		entityCreateHandle.WaitForComplete();
		this.requestIdMap.Remove(entityCreateHandle.Id);
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x000DA2A0 File Offset: 0x000D84A0
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnCreateEntityRequestFinalized(int id)
	{
		this.requestIdMap.Remove(id);
		this.netEntityPackageQueue.ProcessPackagesForEntity(id);
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x000DA2BC File Offset: 0x000D84BC
	public void CompletePendingCreateTasks()
	{
		if (this.requestQueue.Count == 0)
		{
			return;
		}
		EntityAsyncManager.LogInfo(string.Format("completing {0} pending create tasks", this.requestQueue.Count));
		EntityAsyncManager.EntityCreateHandle entityCreateHandle;
		while (this.requestQueue.TryDequeue(out entityCreateHandle))
		{
			entityCreateHandle.WaitForComplete();
		}
		this.requestIdMap.Clear();
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x000DA319 File Offset: 0x000D8519
	public void Cleanup()
	{
		this.CompletePendingCreateTasks();
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x000DA321 File Offset: 0x000D8521
	[Conditional("DEBUG_ENTITY_ASYNC")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogDebug(string message)
	{
		Log.Out("[EntityAsync] " + message);
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x000DA321 File Offset: 0x000D8521
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogInfo(string message)
	{
		Log.Out("[EntityAsync] " + message);
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x000DA333 File Offset: 0x000D8533
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogWarning(string message)
	{
		Log.Warning("[EntityAsync] " + message);
	}

	// Token: 0x04001995 RID: 6549
	[PublicizedFrom(EAccessModifier.Private)]
	public Queue<EntityAsyncManager.EntityCreateHandle> requestQueue = new Queue<EntityAsyncManager.EntityCreateHandle>(64);

	// Token: 0x04001996 RID: 6550
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<int, EntityAsyncManager.EntityCreateHandle> requestIdMap = new Dictionary<int, EntityAsyncManager.EntityCreateHandle>(64);

	// Token: 0x04001997 RID: 6551
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly NetEntityPackageQueue netEntityPackageQueue;

	// Token: 0x0200048B RID: 1163
	public class EntityCreateHandle
	{
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x000DA345 File Offset: 0x000D8545
		// (set) Token: 0x06002407 RID: 9223 RVA: 0x000DA34D File Offset: 0x000D854D
		public bool IsCompleted
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x000DA356 File Offset: 0x000D8556
		public int Id
		{
			get
			{
				return this.op.EntityId;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x000DA363 File Offset: 0x000D8563
		public string DebugInfo
		{
			get
			{
				return this.op.DebugEntityInfo;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x000DA370 File Offset: 0x000D8570
		public Entity Entity
		{
			get
			{
				return this.op.entity;
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x000DA37D File Offset: 0x000D857D
		public EntityCreateHandle(EntityAsyncManager manager, EntityFactory.CreateEntityOperation op, Action<EntityAsyncManager.EntityCreateHandle> onComplete)
		{
			this.manager = manager;
			this.op = op;
			this.onComplete = onComplete;
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x000DA39C File Offset: 0x000D859C
		public bool TryComplete()
		{
			if (this.IsCompleted)
			{
				return true;
			}
			if (!this.op.IsLoadingComplete)
			{
				return false;
			}
			try
			{
				this.IsCompleted = true;
				this.op.CompleteEntity();
				Action<EntityAsyncManager.EntityCreateHandle> action = this.onComplete;
				if (action != null)
				{
					action(this);
				}
				this.onComplete = null;
			}
			finally
			{
				this.manager.OnCreateEntityRequestFinalized(this.Id);
			}
			return true;
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x000DA414 File Offset: 0x000D8614
		public Entity WaitForComplete()
		{
			this.op.WaitForLoadingComplete();
			if (!this.TryComplete())
			{
				return null;
			}
			return this.op.entity;
		}

		// Token: 0x04001998 RID: 6552
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly EntityAsyncManager manager;

		// Token: 0x04001999 RID: 6553
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly EntityFactory.CreateEntityOperation op;

		// Token: 0x0400199A RID: 6554
		[PublicizedFrom(EAccessModifier.Private)]
		public Action<EntityAsyncManager.EntityCreateHandle> onComplete;
	}
}
