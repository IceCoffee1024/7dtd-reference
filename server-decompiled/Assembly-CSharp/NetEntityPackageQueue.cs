using System;
using System.Collections.Generic;

// Token: 0x020007A2 RID: 1954
public class NetEntityPackageQueue
{
	// Token: 0x06003A55 RID: 14933 RVA: 0x0017BB57 File Offset: 0x00179D57
	public NetEntityPackageQueue(World world)
	{
		this.world = world;
	}

	// Token: 0x06003A56 RID: 14934 RVA: 0x0017BB73 File Offset: 0x00179D73
	public bool HasPackagesForEntity(int entityId)
	{
		return this.entityPackageQueues.ContainsKey(entityId);
	}

	// Token: 0x06003A57 RID: 14935 RVA: 0x0017BB84 File Offset: 0x00179D84
	public void EnqueueNetPackageForEntity(int entityId, NetPackage netPackage)
	{
		Queue<NetPackage> queue;
		if (!this.entityPackageQueues.TryGetValue(entityId, out queue))
		{
			queue = new Queue<NetPackage>(10);
			this.entityPackageQueues.Add(entityId, queue);
		}
		queue.Enqueue(netPackage);
	}

	// Token: 0x06003A58 RID: 14936 RVA: 0x0017BBC0 File Offset: 0x00179DC0
	public void ProcessPackagesForEntity(int entityId)
	{
		Queue<NetPackage> queue;
		if (!this.entityPackageQueues.Remove(entityId, out queue))
		{
			return;
		}
		NetPackage netPackage;
		while (queue.TryDequeue(out netPackage))
		{
			netPackage.ProcessPackage(this.world, GameManager.Instance);
			NetPackageManager.FreePackage(netPackage);
		}
	}

	// Token: 0x06003A59 RID: 14937 RVA: 0x0017BC04 File Offset: 0x00179E04
	public void Cleanup()
	{
		foreach (Queue<NetPackage> queue in this.entityPackageQueues.Values)
		{
			NetPackage netPackage;
			while (queue.TryDequeue(out netPackage))
			{
				NetPackageManager.FreePackage(netPackage);
			}
		}
		this.entityPackageQueues.Clear();
	}

	// Token: 0x04002FA9 RID: 12201
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly World world;

	// Token: 0x04002FAA RID: 12202
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<int, Queue<NetPackage>> entityPackageQueues = new Dictionary<int, Queue<NetPackage>>(64);
}
