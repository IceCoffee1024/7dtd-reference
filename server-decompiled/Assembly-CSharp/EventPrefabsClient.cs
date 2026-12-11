using System;

// Token: 0x02000938 RID: 2360
public class EventPrefabsClient
{
	// Token: 0x060043F3 RID: 17395 RVA: 0x001AA518 File Offset: 0x001A8718
	public EventPrefabsClient(PrefabCache prefabCache, DynamicPrefabDecorator dynamicPrefabDecorator)
	{
		this.prefabCache = prefabCache;
		this.dpd = dynamicPrefabDecorator;
	}

	// Token: 0x060043F4 RID: 17396 RVA: 0x001AA530 File Offset: 0x001A8730
	public void TryAdd(int id, string prefabName, byte rotation, Vector3i position)
	{
		if (this.dpd.GetPrefab(id) != null)
		{
			Log.Error(string.Format("[{0}] Cannot add prefab, prefab already exists with id {1}", "EventPrefabsClient", id));
			return;
		}
		Prefab prefabRotated = this.prefabCache.GetPrefabRotated(prefabName, (int)rotation, true, true, false, false);
		if (prefabRotated == null)
		{
			Log.Error("[EventPrefabsClient] Could not load prefab '" + prefabName + "'");
			return;
		}
		Log.Out(string.Format("EventPrefabsClient Add {0} {1}", id, prefabName));
		PrefabInstance prefabInstance = new PrefabInstance(id, prefabRotated.location, position, rotation, prefabRotated, 0);
		this.dpd.AddEventPrefab(prefabInstance);
		DecoManager.Instance.ClearDecoObjectsInArea(prefabInstance.boundingBoxPosition, prefabInstance.boundingBoxSize);
	}

	// Token: 0x060043F5 RID: 17397 RVA: 0x001AA5DC File Offset: 0x001A87DC
	public void Remove(int id, string prefabName, byte rotation, Vector3i position)
	{
		PrefabInstance prefab = this.dpd.GetPrefab(id);
		if (prefab == null)
		{
			Log.Error(string.Format("[{0}] Could not find prefab with id {1} to remove", "EventPrefabsClient", id));
			return;
		}
		if (prefab.prefab.PrefabName != prefabName)
		{
			Log.Error(string.Format("[{0}] trying to remove prefab with id {1} but it has a different name. Looking for: {2}, found: {3}", new object[]
			{
				"EventPrefabsClient",
				id,
				prefabName,
				prefab.prefab.PrefabName
			}));
			return;
		}
		if (prefab.boundingBoxPosition != position)
		{
			Log.Error(string.Format("[{0}] trying to remove prefab with id {1} but it has a different position. Looking for: {2}, found: {3}", new object[] { "EventPrefabsClient", id, position, prefab.boundingBoxPosition }));
			return;
		}
		if (prefab.rotation != rotation)
		{
			Log.Error(string.Format("[{0}] trying to remove prefab with id {1} but it has a different rotation. Looking for: {2}, found: {3}", new object[] { "EventPrefabsClient", id, rotation, prefab.rotation }));
			return;
		}
		Log.Out(string.Format("EventPrefabsClient Remove {0} {1}", id, prefabName));
		this.dpd.RemoveEventPrefab(prefab);
	}

	// Token: 0x04003710 RID: 14096
	[PublicizedFrom(EAccessModifier.Private)]
	public PrefabCache prefabCache;

	// Token: 0x04003711 RID: 14097
	[PublicizedFrom(EAccessModifier.Private)]
	public DynamicPrefabDecorator dpd;
}
