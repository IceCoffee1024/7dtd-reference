using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020003A1 RID: 929
public static class DynamicMeshServer
{
	// Token: 0x06001BA8 RID: 7080 RVA: 0x000A4388 File Offset: 0x000A2588
	public static void OnClientConnect(ClientInfo info)
	{
		DynamicMeshServer.GetData(info.entityId);
		if (DynamicMeshManager.DoLog)
		{
			DynamicMeshManager.LogMsg("User " + info.entityId.ToString() + " joined dynamic meshes: " + DynamicMeshServer.ClientData.Count.ToString());
		}
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x000A43DC File Offset: 0x000A25DC
	public static void OnClientDisconnect(ClientInfo info)
	{
		int entityId = info.entityId;
		Log.Out("Client disconnected from dy mesh: Id: " + entityId.ToString() + " Total: " + DynamicMeshServer.ClientData.Count.ToString());
		try
		{
			DynamicMeshServer.ClientData.Remove(entityId);
		}
		catch (Exception ex)
		{
			Log.Error("Client removal error: " + ex.Message);
		}
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x000A4454 File Offset: 0x000A2654
	public static void CleanUp()
	{
		DynamicMeshServer.ClientData.Clear();
		DynamicMeshServer.DelayedClientChecks.Clear();
		DynamicMeshItem dynamicMeshItem;
		while (DynamicMeshServer.SyncReleaseQueue.TryDequeue(out dynamicMeshItem))
		{
		}
		DynamicMeshSyncRequest dynamicMeshSyncRequest;
		while (DynamicMeshServer.SyncRequests.TryDequeue(out dynamicMeshSyncRequest))
		{
		}
		DynamicMeshServer.ActiveSyncs.Clear();
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x000A449C File Offset: 0x000A269C
	public static void SendToAllClients(DynamicMeshItem item, bool isDelete)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.ClientCount() == 0)
		{
			return;
		}
		DynamicMeshSyncRequest dynamicMeshSyncRequest = DynamicMeshSyncRequest.Create(item, isDelete);
		DynamicMeshServer.SyncRequests.Enqueue(dynamicMeshSyncRequest);
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x000A44C9 File Offset: 0x000A26C9
	public static void SyncRelease(DynamicMeshItem item)
	{
		if (item == null)
		{
			return;
		}
		DynamicMeshServer.SyncReleaseQueue.Enqueue(item);
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x000A44DC File Offset: 0x000A26DC
	public static void Update()
	{
		for (;;)
		{
			DynamicMeshItem item;
			if (!DynamicMeshServer.SyncReleaseQueue.TryDequeue(out item))
			{
				break;
			}
			DynamicMeshSyncRequest dynamicMeshSyncRequest = DynamicMeshServer.ActiveSyncs.FirstOrDefault<DynamicMeshSyncRequest>((DynamicMeshSyncRequest d) => d.Item.WorldPosition.x == item.WorldPosition.x && d.Item.WorldPosition.z == item.WorldPosition.z);
			if (dynamicMeshSyncRequest == null)
			{
				Log.Warning("Active sync could not be found to be cleared: " + item.ToDebugLocation());
			}
			else
			{
				dynamicMeshSyncRequest.SyncComplete = true;
			}
		}
		DynamicMeshSyncRequest dynamicMeshSyncRequest2;
		if (DynamicMeshServer.ActiveSyncs.Count < DynamicMeshServer.MaxActiveSyncs && DynamicMeshServer.SyncRequests.TryDequeue(out dynamicMeshSyncRequest2))
		{
			dynamicMeshSyncRequest2.Initiated = new DateTime?(DateTime.Now);
			DynamicMeshServer.ActiveSyncs.Add(dynamicMeshSyncRequest2);
		}
		for (int i = DynamicMeshServer.ActiveSyncs.Count - 1; i >= 0; i--)
		{
			DynamicMeshSyncRequest dynamicMeshSyncRequest3 = DynamicMeshServer.ActiveSyncs[i];
			if (dynamicMeshSyncRequest3.SyncComplete || SingletonMonoBehaviour<ConnectionManager>.Instance.ClientCount() == 0)
			{
				DynamicMeshThread.ChunkDataQueue.ManuallyReleaseBytes(dynamicMeshSyncRequest3.Data);
				if (DynamicMeshManager.DoLogNet)
				{
					int num = (int)(DateTime.Now - dynamicMeshSyncRequest3.Initiated.Value).TotalMilliseconds;
					Log.Out(string.Concat(new string[]
					{
						"Package for ",
						(dynamicMeshSyncRequest3.ClientId == -1) ? "all" : dynamicMeshSyncRequest3.ClientId.ToString(),
						" took ",
						num.ToString(),
						"ms for ",
						dynamicMeshSyncRequest3.Length.ToString(),
						" bytes"
					}));
				}
				DynamicMeshServer.ActiveSyncs.RemoveAt(i);
			}
			else if (!dynamicMeshSyncRequest3.HasData)
			{
				if (dynamicMeshSyncRequest3.IsDelete || dynamicMeshSyncRequest3.TryGetData())
				{
					NetPackageDynamicMesh package = NetPackageManager.GetPackage<NetPackageDynamicMesh>();
					package.Setup(dynamicMeshSyncRequest3.Item, dynamicMeshSyncRequest3.Data);
					package.PresumedLength = dynamicMeshSyncRequest3.Length;
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(package, false, dynamicMeshSyncRequest3.ClientId, -1, -1, null, 192, false);
				}
			}
			else if (dynamicMeshSyncRequest3.SecondsAttempted > 20)
			{
				Log.Warning("Sync waited more than 20 seconds. Removing...");
				DynamicMeshServer.ActiveSyncs.Remove(dynamicMeshSyncRequest3);
				break;
			}
		}
		using (Dictionary<int, DynamicMeshClientConnection>.ValueCollection.Enumerator enumerator = DynamicMeshServer.ClientData.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DynamicMeshClientConnection con = enumerator.Current;
				if ((con.SendMessage || con.TriggerSend) && con.ItemsToSend.Count > 0)
				{
					con.SendMessage = false;
					ConcurrentQueue<DynamicMeshSyncRequest> concurrentQueue = null;
					if (!con.ItemsToSend.ContainsKey(con.LastKey))
					{
						EntityPlayer entityPlayer = GameManager.Instance.World.GetPlayers().FirstOrDefault<EntityPlayer>((EntityPlayer d) => d.entityId == con.EntityId);
						Vector3 playerPos = ((entityPlayer == null) ? Vector3.zero : entityPlayer.GetPosition());
						ValueTuple<int, int> valueTuple = (from d in con.ItemsToSend.Keys.ToList<ValueTuple<int, int>>()
							orderby Math.Abs(Mathf.Sqrt(Mathf.Pow(playerPos.x - (float)d.Item1, 2f) + Mathf.Pow(playerPos.z - (float)d.Item2, 2f)))
							select d).FirstOrDefault<ValueTuple<int, int>>();
						con.LastKey = valueTuple;
						if (DynamicMeshManager.DoLog || DynamicMeshManager.DoLogNet)
						{
							float num2 = Math.Abs(Mathf.Sqrt(Mathf.Pow(playerPos.x - (float)valueTuple.Item1, 2f) + Mathf.Pow(playerPos.z - (float)valueTuple.Item2, 2f)));
							int count = con.ItemsToSend[valueTuple].Count;
							string[] array = new string[6];
							array[0] = "Switching key to ";
							int num3 = 1;
							ValueTuple<int, int> valueTuple2 = valueTuple;
							array[num3] = valueTuple2.ToString();
							array[2] = " Dist: ";
							array[3] = num2.ToString();
							array[4] = "   Items: ";
							array[5] = count.ToString();
							Log.Out(string.Concat(array));
						}
					}
					DynamicMeshSyncRequest dynamicMeshSyncRequest4;
					if (!con.ItemsToSend.TryGetValue(con.LastKey, out concurrentQueue))
					{
						if (!DynamicMeshManager.DoLog || DynamicMeshManager.DoLogNet)
						{
							Log.Out("Could not find last key to skipping");
						}
					}
					else if (concurrentQueue.Count == 0)
					{
						con.ItemsToSend.TryRemove(con.LastKey, out concurrentQueue);
					}
					else if (concurrentQueue.TryDequeue(out dynamicMeshSyncRequest4))
					{
						DynamicMeshServer.SyncRequests.Enqueue(dynamicMeshSyncRequest4);
						con.LastSend = DateTime.Now;
					}
				}
			}
		}
		if (DynamicMeshServer.debugTime < Time.time)
		{
			if (DynamicMeshManager.DoLog || DynamicMeshManager.DoLogNet)
			{
				DynamicMeshManager.LogMsg(string.Concat(new string[]
				{
					"Dyn Mesh Server update. ",
					DynamicMeshServer.ClientData.Count.ToString(),
					"   Prefabs: ",
					DynamicMeshManager.Instance.PrefabCheck.ToString(),
					" buff: ",
					DynamicMeshManager.Instance.BufferRegionLoadRequests.Count.ToString(),
					"  chunkData: ",
					DynamicMeshManager.Instance.ChunkMeshData.Count.ToString(),
					"   Primary: ",
					DynamicMeshThread.PrimaryQueue.Count.ToString(),
					"   Secondary: ",
					DynamicMeshThread.SecondaryQueue.Count.ToString()
				}));
			}
			DynamicMeshServer.debugTime = Time.time + 10f;
		}
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x000A4AB0 File Offset: 0x000A2CB0
	public static void ChunkRequested(long key, bool isFinal, ClientInfo client)
	{
		DynamicMeshClientConnection data = DynamicMeshServer.GetData(client.entityId);
		data.RequestedChunks.Enqueue(key);
		if (isFinal)
		{
			data.FinalChunks.Add(key);
		}
	}

	// Token: 0x06001BAF RID: 7087 RVA: 0x000A4AE4 File Offset: 0x000A2CE4
	public static DynamicMeshClientConnection GetData(int entityId)
	{
		DynamicMeshClientConnection dynamicMeshClientConnection;
		if (!DynamicMeshServer.ClientData.TryGetValue(entityId, out dynamicMeshClientConnection))
		{
			dynamicMeshClientConnection = new DynamicMeshClientConnection(entityId);
			DynamicMeshServer.ClientData.Add(entityId, dynamicMeshClientConnection);
		}
		return dynamicMeshClientConnection;
	}

	// Token: 0x06001BB0 RID: 7088 RVA: 0x000A4B14 File Offset: 0x000A2D14
	public static DynamicMeshClientConnection GetData(NetPackage package)
	{
		return DynamicMeshServer.GetData(package.Sender.entityId);
	}

	// Token: 0x06001BB1 RID: 7089 RVA: 0x000A4B26 File Offset: 0x000A2D26
	public static void ClientMessageRecieved(NetPackageDynamicClientArrive package)
	{
		DynamicMeshServer.GetData(package).UpdateItemsToSend(package);
	}

	// Token: 0x06001BB2 RID: 7090 RVA: 0x000A4B34 File Offset: 0x000A2D34
	public static void ProcessDelayedPackages()
	{
		if (DynamicMeshManager.DoLog)
		{
			DynamicMeshManager.LogMsg("==Processing delayed packages: " + DynamicMeshServer.DelayedClientChecks.Count.ToString());
		}
		foreach (NetPackageDynamicClientArrive netPackageDynamicClientArrive in DynamicMeshServer.DelayedClientChecks)
		{
			DynamicMeshServer.GetData(netPackageDynamicClientArrive).UpdateItemsToSend(netPackageDynamicClientArrive);
		}
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x000A4BB4 File Offset: 0x000A2DB4
	public static void ClientReadyForNextMesh(NetPackageDynamicMesh package)
	{
		DynamicMeshServer.GetData(package).SendMessage = true;
	}

	// Token: 0x040011D9 RID: 4569
	public static Dictionary<int, DynamicMeshClientConnection> ClientData = new Dictionary<int, DynamicMeshClientConnection>();

	// Token: 0x040011DA RID: 4570
	public static List<NetPackageDynamicClientArrive> DelayedClientChecks = new List<NetPackageDynamicClientArrive>();

	// Token: 0x040011DB RID: 4571
	public static bool AutoSend = false;

	// Token: 0x040011DC RID: 4572
	public static DynamicMeshServerType ConnectionType = DynamicMeshServerType.Mesh;

	// Token: 0x040011DD RID: 4573
	[PublicizedFrom(EAccessModifier.Private)]
	public static float debugTime = 0f;

	// Token: 0x040011DE RID: 4574
	public static bool ResendPackages = true;

	// Token: 0x040011DF RID: 4575
	public static bool ShowSender = true;

	// Token: 0x040011E0 RID: 4576
	public static ConcurrentQueue<DynamicMeshSyncRequest> SyncRequests = new ConcurrentQueue<DynamicMeshSyncRequest>();

	// Token: 0x040011E1 RID: 4577
	public static List<DynamicMeshSyncRequest> ActiveSyncs = new List<DynamicMeshSyncRequest>();

	// Token: 0x040011E2 RID: 4578
	[PublicizedFrom(EAccessModifier.Private)]
	public static ConcurrentQueue<DynamicMeshItem> SyncReleaseQueue = new ConcurrentQueue<DynamicMeshItem>();

	// Token: 0x040011E3 RID: 4579
	public static int MaxActiveSyncs = 10;
}
