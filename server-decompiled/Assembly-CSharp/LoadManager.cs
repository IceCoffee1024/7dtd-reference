using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

// Token: 0x02001289 RID: 4745
public static class LoadManager
{
	// Token: 0x17001210 RID: 4624
	// (get) Token: 0x0600969C RID: 38556 RVA: 0x0038F8EF File Offset: 0x0038DAEF
	public static bool IsInitialised
	{
		get
		{
			return LoadManager.addressablesCaseMap != null;
		}
	}

	// Token: 0x0600969D RID: 38557 RVA: 0x0038F8FC File Offset: 0x0038DAFC
	public static void Init()
	{
		LoadManager.forceLoadSync = false;
		LoadManager.rootGroup = new LoadManager.LoadGroup(null);
		LoadManager.loadRequests = new WorkBatch<LoadManager.LoadTask>();
		LoadManager.deferedLoadRequests = new List<LoadManager.LoadTask>();
		LoadManager.updateRequestAction = new Action<LoadManager.LoadTask>(LoadManager.UpdateRequest);
		Addressables.InitializeAsync().WaitForCompletion();
		LoadManager.addressablesCaseMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
		{
			foreach (object obj in resourceLocator.Keys)
			{
				string text = obj as string;
				if (text != null && !LoadManager.addressablesCaseMap.TryAdd(text, text))
				{
					Log.Error("Error adding " + text + " to Addressables dictionary, case-insensitive duplicate found.");
				}
			}
		}
	}

	// Token: 0x0600969E RID: 38558 RVA: 0x0038F9F4 File Offset: 0x0038DBF4
	public static void InitSync()
	{
		LoadManager.Init();
		LoadManager.forceLoadSync = true;
	}

	// Token: 0x0600969F RID: 38559 RVA: 0x0038FA04 File Offset: 0x0038DC04
	public static void Update()
	{
		List<LoadManager.LoadTask> list = LoadManager.deferedLoadRequests;
		lock (list)
		{
			int num = LoadManager.loadRequests.Count();
			if (LoadManager.deferedLoadRequests.Count > 0 && num < 64)
			{
				int num2 = Mathf.Min(64 - num, LoadManager.deferedLoadRequests.Count);
				for (int i = 0; i < num2; i++)
				{
					LoadManager.AddTask(LoadManager.deferedLoadRequests[i].Group, LoadManager.deferedLoadRequests[i]);
				}
				LoadManager.deferedLoadRequests.RemoveRange(0, num2);
			}
		}
		LoadManager.loadRequests.DoWork(LoadManager.updateRequestAction);
	}

	// Token: 0x060096A0 RID: 38560 RVA: 0x0038FABC File Offset: 0x0038DCBC
	[PublicizedFrom(EAccessModifier.Private)]
	public static void UpdateRequest(LoadManager.LoadTask _request)
	{
		if (_request.INTERNAL_IsPending)
		{
			_request.Update();
			LoadManager.loadRequests.Add(_request);
			return;
		}
		_request.Complete();
		_request.Group.DecrementPending();
	}

	// Token: 0x060096A1 RID: 38561 RVA: 0x0038FAE9 File Offset: 0x0038DCE9
	[PublicizedFrom(EAccessModifier.Private)]
	public static void RemoveRequest(LoadManager.LoadTask _request)
	{
		if (LoadManager.loadRequests.Remove(_request))
		{
			_request.Group.DecrementPending();
		}
	}

	// Token: 0x060096A2 RID: 38562 RVA: 0x0038FB03 File Offset: 0x0038DD03
	public static void Destroy()
	{
		LoadManager.loadRequests.Clear();
	}

	// Token: 0x060096A3 RID: 38563 RVA: 0x0038FB0F File Offset: 0x0038DD0F
	public static LoadManager.LoadGroup CreateGroup()
	{
		return new LoadManager.LoadGroup(LoadManager.rootGroup);
	}

	// Token: 0x060096A4 RID: 38564 RVA: 0x0038FB1B File Offset: 0x0038DD1B
	public static LoadManager.LoadGroup CreateGroup(LoadManager.LoadGroup _parent)
	{
		return new LoadManager.LoadGroup(_parent);
	}

	// Token: 0x060096A5 RID: 38565 RVA: 0x0038FB24 File Offset: 0x0038DD24
	public static LoadManager.CoroutineTask AddTask(IEnumerator _task, LoadManager.CompletionCallback _callback = null, LoadManager.LoadGroup _lg = null)
	{
		if (_lg == null)
		{
			_lg = LoadManager.rootGroup;
		}
		_lg.IncrementPending();
		LoadManager.CoroutineTask coroutineTask = new LoadManager.CoroutineTask(_lg, _task, _callback);
		LoadManager.loadRequests.Add(coroutineTask);
		return coroutineTask;
	}

	// Token: 0x060096A6 RID: 38566 RVA: 0x0038FB58 File Offset: 0x0038DD58
	public static LoadManager.AssetRequestTask<T> LoadAsset<T>(DataLoader.DataPathIdentifier _identifier, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		if (ThreadManager.IsInSyncCoroutine)
		{
			_loadSync = true;
		}
		if (_identifier.IsBundle)
		{
			AssetBundleManager.Instance.LoadAssetBundle(_identifier.BundlePath, _identifier.FromMod);
			return LoadManager.LoadAssetFromBundle<T>(_identifier, _callback, _lg, _deferLoading, _loadSync);
		}
		if (_identifier.Location == DataLoader.DataPathIdentifier.AssetLocation.Addressable)
		{
			return LoadManager.LoadAssetFromAddressables<T>(_identifier.AssetName, _callback, _lg, _deferLoading, _loadSync, _ignoreDlcEntitlements);
		}
		return LoadManager.LoadAssetFromResources<T>(_identifier.AssetName, _callback, _lg, _deferLoading, _loadSync);
	}

	// Token: 0x060096A7 RID: 38567 RVA: 0x0038FBC6 File Offset: 0x0038DDC6
	public static LoadManager.AssetRequestTask<T> LoadAsset<T>(string _uri, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		return LoadManager.LoadAsset<T>(DataLoader.ParseDataPathIdentifier(_uri), _callback, _lg, _deferLoading, _loadSync, _ignoreDlcEntitlements);
	}

	// Token: 0x060096A8 RID: 38568 RVA: 0x0038FBDA File Offset: 0x0038DDDA
	public static LoadManager.AssetRequestTask<T> LoadAsset<T>(string _bundlePath, string _assetName, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false) where T : global::UnityEngine.Object
	{
		return LoadManager.LoadAsset<T>(new DataLoader.DataPathIdentifier(_assetName, _bundlePath, false), _callback, _lg, _deferLoading, _loadSync, false);
	}

	// Token: 0x060096A9 RID: 38569 RVA: 0x0038FBF0 File Offset: 0x0038DDF0
	public static LoadManager.ResourceRequestTask<T> LoadAssetFromResources<T>(string _resourcePath, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false) where T : global::UnityEngine.Object
	{
		if (_lg == null)
		{
			_lg = LoadManager.rootGroup;
		}
		if (ThreadManager.IsInSyncCoroutine && ThreadManager.IsMainThread())
		{
			_loadSync = true;
		}
		LoadManager.ResourceRequestTask<T> resourceRequestTask = new LoadManager.ResourceRequestTask<T>(_lg, !_loadSync, _resourcePath, _callback);
		LoadManager.addOrExecLoadTask(_lg, resourceRequestTask, _deferLoading, _loadSync);
		return resourceRequestTask;
	}

	// Token: 0x060096AA RID: 38570 RVA: 0x0038FC34 File Offset: 0x0038DE34
	[PublicizedFrom(EAccessModifier.Private)]
	public static LoadManager.AssetBundleRequestTask<T> LoadAssetFromBundle<T>(DataLoader.DataPathIdentifier _identifier, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false) where T : global::UnityEngine.Object
	{
		if (_lg == null)
		{
			_lg = LoadManager.rootGroup;
		}
		LoadManager.AssetBundleRequestTask<T> assetBundleRequestTask = new LoadManager.AssetBundleRequestTask<T>(_lg, !_loadSync, _identifier, _callback);
		LoadManager.addOrExecLoadTask(_lg, assetBundleRequestTask, _deferLoading, _loadSync);
		return assetBundleRequestTask;
	}

	// Token: 0x060096AB RID: 38571 RVA: 0x0038FC64 File Offset: 0x0038DE64
	public static LoadManager.AddressableRequestTask<T> LoadAssetFromAddressables<T>(object _key, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		if (_lg == null)
		{
			_lg = LoadManager.rootGroup;
		}
		if (!_ignoreDlcEntitlements && !EntitlementManager.Instance.HasEntitlement(_key))
		{
			Log.Error(string.Format("Tried to load asset without proper DLC entitlement. Missing {0}", EntitlementManager.Instance.GetSetForAsset(_key)));
			return LoadManager.AddressableRequestTask<T>.Empty();
		}
		LoadManager.LoadGroup loadGroup = _lg;
		bool flag = !_loadSync;
		string text = _key as string;
		LoadManager.AddressableRequestTask<T> addressableRequestTask = new LoadManager.AddressableRequestTask<T>(loadGroup, flag, (text != null) ? LoadManager.GetAddressablesCase(text) : _key, _callback);
		LoadManager.addOrExecLoadTask(_lg, addressableRequestTask, _deferLoading, _loadSync);
		return addressableRequestTask;
	}

	// Token: 0x060096AC RID: 38572 RVA: 0x0038FCDC File Offset: 0x0038DEDC
	public static LoadManager.AddressableRequestTask<T> LoadAssetFromAddressables<T>(string _folderAddress, string _assetPath, Action<T> _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false, bool _ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
	{
		return LoadManager.LoadAssetFromAddressables<T>(_folderAddress + "/" + _assetPath, _callback, _lg, _deferLoading, _loadSync, _ignoreDlcEntitlements);
	}

	// Token: 0x060096AD RID: 38573 RVA: 0x0038FCF8 File Offset: 0x0038DEF8
	public static LoadManager.AddressableAssetsRequestTask<T> LoadAssetsFromAddressables<T>(string _label, Func<string, bool> _addressFilter = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false) where T : global::UnityEngine.Object
	{
		if (_lg == null)
		{
			_lg = LoadManager.rootGroup;
		}
		LoadManager.AddressableAssetsRequestTask<T> addressableAssetsRequestTask = new LoadManager.AddressableAssetsRequestTask<T>(_lg, !_loadSync, _label, _addressFilter);
		LoadManager.addOrExecLoadTask(_lg, addressableAssetsRequestTask, _deferLoading, _loadSync);
		return addressableAssetsRequestTask;
	}

	// Token: 0x060096AE RID: 38574 RVA: 0x0038FD28 File Offset: 0x0038DF28
	public static void ReleaseAddressable<T>(T _obj)
	{
		Addressables.Release<T>(_obj);
	}

	// Token: 0x060096AF RID: 38575 RVA: 0x0038FD30 File Offset: 0x0038DF30
	public static LoadManager.FileLoadTask LoadFile(string _path, LoadManager.FileLoadCallback _callback = null, LoadManager.LoadGroup _lg = null, bool _deferLoading = false, bool _loadSync = false)
	{
		if (_lg == null)
		{
			_lg = LoadManager.rootGroup;
		}
		LoadManager.FileLoadTask fileLoadTask = new LoadManager.FileLoadTask(_lg, !_loadSync, _path, _callback);
		LoadManager.addOrExecLoadTask(_lg, fileLoadTask, _deferLoading, _loadSync);
		return fileLoadTask;
	}

	// Token: 0x060096B0 RID: 38576 RVA: 0x0038FD60 File Offset: 0x0038DF60
	public static IEnumerator WaitAll(IEnumerable<LoadManager.LoadTask> _tasks)
	{
		foreach (LoadManager.LoadTask task in _tasks)
		{
			while (!task.IsDone)
			{
				yield return null;
			}
			task = null;
		}
		IEnumerator<LoadManager.LoadTask> enumerator = null;
		yield break;
		yield break;
	}

	// Token: 0x060096B1 RID: 38577 RVA: 0x0038FD70 File Offset: 0x0038DF70
	[PublicizedFrom(EAccessModifier.Private)]
	public static void addOrExecLoadTask(LoadManager.LoadGroup _lg, LoadManager.LoadTask _task, bool _deferLoading = false, bool _loadSync = false)
	{
		if (!LoadManager.forceLoadSync && !_loadSync)
		{
			_lg.IncrementPending();
			if (!_deferLoading)
			{
				LoadManager.AddTask(_lg, _task);
				return;
			}
			List<LoadManager.LoadTask> list = LoadManager.deferedLoadRequests;
			lock (list)
			{
				LoadManager.deferedLoadRequests.Add(_task);
				return;
			}
		}
		_task.LoadSync();
	}

	// Token: 0x060096B2 RID: 38578 RVA: 0x0038FDD8 File Offset: 0x0038DFD8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void AddTask(LoadManager.LoadGroup _lg, LoadManager.LoadTask _task)
	{
		if (GameManager.IsDedicatedServer)
		{
			_task.LoadSync();
			_lg.DecrementPending();
			return;
		}
		if (_task.Load())
		{
			LoadManager.loadRequests.Add(_task);
			return;
		}
		_lg.DecrementPending();
		_task.Complete();
	}

	// Token: 0x060096B3 RID: 38579 RVA: 0x0038FE10 File Offset: 0x0038E010
	public static string GetAddressablesCase(string key)
	{
		if (LoadManager.addressablesCaseMap == null)
		{
			Log.Error("Addressables Case Map not initialised - are you calling GetAddressablesCase before LoadManager.Init?");
		}
		if (string.IsNullOrEmpty(key))
		{
			return key;
		}
		string text;
		if (LoadManager.addressablesCaseMap.TryGetValue(key, out text))
		{
			return text;
		}
		return key;
	}

	// Token: 0x04007105 RID: 28933
	[PublicizedFrom(EAccessModifier.Private)]
	public static Action<LoadManager.LoadTask> updateRequestAction;

	// Token: 0x04007106 RID: 28934
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, string> addressablesCaseMap;

	// Token: 0x04007107 RID: 28935
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool forceLoadSync;

	// Token: 0x04007108 RID: 28936
	[PublicizedFrom(EAccessModifier.Private)]
	public static LoadManager.LoadGroup rootGroup;

	// Token: 0x04007109 RID: 28937
	[PublicizedFrom(EAccessModifier.Private)]
	public static WorkBatch<LoadManager.LoadTask> loadRequests;

	// Token: 0x0400710A RID: 28938
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<LoadManager.LoadTask> deferedLoadRequests;

	// Token: 0x0200128A RID: 4746
	// (Invoke) Token: 0x060096B5 RID: 38581
	public delegate void CompletionCallback();

	// Token: 0x0200128B RID: 4747
	// (Invoke) Token: 0x060096B9 RID: 38585
	public delegate void FileLoadCallback(byte[] _content);

	// Token: 0x0200128C RID: 4748
	public class LoadGroup
	{
		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x060096BC RID: 38588 RVA: 0x0038FE4A File Offset: 0x0038E04A
		public bool Pending
		{
			get
			{
				return Interlocked.CompareExchange(ref this.pending, 0, 0) != 0;
			}
		}

		// Token: 0x060096BD RID: 38589 RVA: 0x0038FE5C File Offset: 0x0038E05C
		[PublicizedFrom(EAccessModifier.Internal)]
		public LoadGroup(LoadManager.LoadGroup _parent)
		{
			this.parent = _parent;
			this.pending = 0;
		}

		// Token: 0x060096BE RID: 38590 RVA: 0x0038FE74 File Offset: 0x0038E074
		[PublicizedFrom(EAccessModifier.Internal)]
		public void IncrementPending()
		{
			if (GameManager.IsDedicatedServer)
			{
				return;
			}
			for (LoadManager.LoadGroup loadGroup = this; loadGroup != null; loadGroup = loadGroup.parent)
			{
				Interlocked.Increment(ref loadGroup.pending);
			}
		}

		// Token: 0x060096BF RID: 38591 RVA: 0x0038FEA4 File Offset: 0x0038E0A4
		[PublicizedFrom(EAccessModifier.Internal)]
		public void DecrementPending()
		{
			if (GameManager.IsDedicatedServer)
			{
				return;
			}
			for (LoadManager.LoadGroup loadGroup = this; loadGroup != null; loadGroup = loadGroup.parent)
			{
				Interlocked.Decrement(ref loadGroup.pending);
			}
		}

		// Token: 0x0400710B RID: 28939
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LoadManager.LoadGroup parent;

		// Token: 0x0400710C RID: 28940
		[PublicizedFrom(EAccessModifier.Private)]
		public int pending;
	}

	// Token: 0x0200128D RID: 4749
	public abstract class LoadTask : CustomYieldInstruction
	{
		// Token: 0x060096C0 RID: 38592 RVA: 0x0038FED3 File Offset: 0x0038E0D3
		[PublicizedFrom(EAccessModifier.Protected)]
		public LoadTask(LoadManager.LoadGroup _group, bool _loadAsync)
		{
			this.group = _group;
			this.loadAsync = _loadAsync;
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x060096C1 RID: 38593
		public abstract bool IsDone { get; }

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x060096C2 RID: 38594
		public abstract bool INTERNAL_IsPending { get; }

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x060096C3 RID: 38595 RVA: 0x0038FEE9 File Offset: 0x0038E0E9
		public override bool keepWaiting
		{
			get
			{
				return this.INTERNAL_IsPending;
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x060096C4 RID: 38596 RVA: 0x0038FEF1 File Offset: 0x0038E0F1
		public LoadManager.LoadGroup Group
		{
			get
			{
				return this.group;
			}
		}

		// Token: 0x060096C5 RID: 38597
		public abstract bool Load();

		// Token: 0x060096C6 RID: 38598
		public abstract void LoadSync();

		// Token: 0x060096C7 RID: 38599 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Update()
		{
		}

		// Token: 0x060096C8 RID: 38600
		public abstract void Complete();

		// Token: 0x060096C9 RID: 38601 RVA: 0x0038FEF9 File Offset: 0x0038E0F9
		public void WaitForComplete()
		{
			this.CompleteNow();
			LoadManager.RemoveRequest(this);
		}

		// Token: 0x060096CA RID: 38602
		[PublicizedFrom(EAccessModifier.Protected)]
		public abstract void CompleteNow();

		// Token: 0x0400710D RID: 28941
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LoadManager.LoadGroup group;

		// Token: 0x0400710E RID: 28942
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly bool loadAsync;

		// Token: 0x0400710F RID: 28943
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool loadStarted;
	}

	// Token: 0x0200128E RID: 4750
	public class AssetBundleLoadTask : LoadManager.LoadTask
	{
		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060096CB RID: 38603 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool INTERNAL_IsPending
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x060096CC RID: 38604 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override bool IsDone
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060096CD RID: 38605 RVA: 0x0038FF07 File Offset: 0x0038E107
		public AssetBundleLoadTask(LoadManager.LoadGroup _group, bool _loadAsync, Action<AssetBundle> _callback)
			: base(_group, _loadAsync)
		{
			this.callback = _callback;
		}

		// Token: 0x060096CE RID: 38606 RVA: 0x000883A8 File Offset: 0x000865A8
		public override bool Load()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060096CF RID: 38607 RVA: 0x000883A8 File Offset: 0x000865A8
		public override void LoadSync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060096D0 RID: 38608 RVA: 0x000883A8 File Offset: 0x000865A8
		public override void Complete()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060096D1 RID: 38609 RVA: 0x000883A8 File Offset: 0x000865A8
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04007110 RID: 28944
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Action<AssetBundle> callback;
	}

	// Token: 0x0200128F RID: 4751
	public abstract class AssetRequestTask<T> : LoadManager.LoadTask where T : global::UnityEngine.Object
	{
		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x060096D2 RID: 38610 RVA: 0x0038FF18 File Offset: 0x0038E118
		public override bool keepWaiting
		{
			get
			{
				return this.INTERNAL_IsPending || !this.assetRetrieved;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x060096D3 RID: 38611 RVA: 0x0038FF2D File Offset: 0x0038E12D
		public override bool IsDone
		{
			get
			{
				return this.assetRetrieved;
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x060096D4 RID: 38612 RVA: 0x0038FF35 File Offset: 0x0038E135
		public T Asset
		{
			get
			{
				return this.asset;
			}
		}

		// Token: 0x060096D5 RID: 38613 RVA: 0x0038FF3D File Offset: 0x0038E13D
		[PublicizedFrom(EAccessModifier.Protected)]
		public AssetRequestTask(LoadManager.LoadGroup _group, bool _loadAsync, Action<T> _callback)
			: base(_group, _loadAsync)
		{
			this.callback = _callback;
		}

		// Token: 0x060096D6 RID: 38614 RVA: 0x0038FF4E File Offset: 0x0038E14E
		public virtual LoadManager.IAssetHandle GetHandle()
		{
			return LoadManager.DummyHandle.Instance;
		}

		// Token: 0x060096D7 RID: 38615 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Release()
		{
		}

		// Token: 0x04007111 RID: 28945
		[PublicizedFrom(EAccessModifier.Protected)]
		public readonly Action<T> callback;

		// Token: 0x04007112 RID: 28946
		[PublicizedFrom(EAccessModifier.Protected)]
		public T asset;

		// Token: 0x04007113 RID: 28947
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool assetRetrieved;
	}

	// Token: 0x02001290 RID: 4752
	public abstract class AssetsRequestTask<T> : LoadManager.LoadTask where T : global::UnityEngine.Object
	{
		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x060096D8 RID: 38616 RVA: 0x0038FF55 File Offset: 0x0038E155
		public override bool keepWaiting
		{
			get
			{
				return this.INTERNAL_IsPending || !this.assetsRetrieved;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x060096D9 RID: 38617 RVA: 0x0038FF6A File Offset: 0x0038E16A
		public override bool IsDone
		{
			get
			{
				return this.assetsRetrieved;
			}
		}

		// Token: 0x060096DA RID: 38618 RVA: 0x0038FF72 File Offset: 0x0038E172
		[PublicizedFrom(EAccessModifier.Protected)]
		public AssetsRequestTask(LoadManager.LoadGroup _group, bool _loadAsync)
			: base(_group, _loadAsync)
		{
		}

		// Token: 0x060096DB RID: 38619
		public abstract void CollectResults(List<T> _results);

		// Token: 0x04007114 RID: 28948
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool assetsRetrieved;
	}

	// Token: 0x02001291 RID: 4753
	public class ResourceRequestTask<T> : LoadManager.AssetRequestTask<T> where T : global::UnityEngine.Object
	{
		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x060096DC RID: 38620 RVA: 0x0038FF7C File Offset: 0x0038E17C
		public override bool INTERNAL_IsPending
		{
			get
			{
				return this.loadAsync && !this.asyncCancelled && (!this.loadStarted || (this.request != null && !this.request.isDone));
			}
		}

		// Token: 0x060096DD RID: 38621 RVA: 0x0038FFB2 File Offset: 0x0038E1B2
		public ResourceRequestTask(LoadManager.LoadGroup _group, bool _loadAsync, string _assetPath, Action<T> _callback)
			: base(_group, _loadAsync, _callback)
		{
			this.assetPath = _assetPath;
		}

		// Token: 0x060096DE RID: 38622 RVA: 0x0038FFC5 File Offset: 0x0038E1C5
		public override bool Load()
		{
			this.request = Resources.LoadAsync<T>(this.assetPath);
			this.loadStarted = true;
			return this.request != null;
		}

		// Token: 0x060096DF RID: 38623 RVA: 0x0038FFE8 File Offset: 0x0038E1E8
		public override void LoadSync()
		{
			this.asset = Resources.Load<T>(this.assetPath);
			this.assetRetrieved = true;
			if (this.callback != null)
			{
				this.callback(this.asset);
			}
		}

		// Token: 0x060096E0 RID: 38624 RVA: 0x0039001C File Offset: 0x0038E21C
		public override void Complete()
		{
			if (this.INTERNAL_IsPending)
			{
				throw new Exception("ResourceRequestTask still pending.");
			}
			this.asset = this.request.asset as T;
			this.assetRetrieved = true;
			if (this.callback == null)
			{
				return;
			}
			this.callback(this.asset);
		}

		// Token: 0x060096E1 RID: 38625 RVA: 0x00390078 File Offset: 0x0038E278
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			if (this.loadAsync)
			{
				if (this.assetRetrieved)
				{
					throw new Exception("ResourceRequestTask async already completed.");
				}
				if (this.request != null)
				{
					Log.Warning("ResourceRequestTask async WaitForComplete is not supported, asset " + this.assetPath + " will be loaded again sync");
				}
				this.asyncCancelled = true;
				this.LoadSync();
			}
		}

		// Token: 0x04007115 RID: 28949
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string assetPath;

		// Token: 0x04007116 RID: 28950
		[PublicizedFrom(EAccessModifier.Private)]
		public ResourceRequest request;

		// Token: 0x04007117 RID: 28951
		[PublicizedFrom(EAccessModifier.Private)]
		public bool asyncCancelled;
	}

	// Token: 0x02001292 RID: 4754
	public class AssetBundleRequestTask<T> : LoadManager.AssetRequestTask<T> where T : global::UnityEngine.Object
	{
		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x060096E2 RID: 38626 RVA: 0x003900CF File Offset: 0x0038E2CF
		public override bool INTERNAL_IsPending
		{
			get
			{
				return this.loadAsync && !this.asyncCancelled && (!this.loadStarted || (this.request != null && !this.request.IsDone));
			}
		}

		// Token: 0x060096E3 RID: 38627 RVA: 0x00390105 File Offset: 0x0038E305
		public AssetBundleRequestTask(LoadManager.LoadGroup _group, bool _loadAsync, DataLoader.DataPathIdentifier _identifier, Action<T> _callback)
			: base(_group, _loadAsync, _callback)
		{
			this.identifier = _identifier;
			if (typeof(T) == typeof(Transform))
			{
				this.isGameObject = true;
			}
		}

		// Token: 0x060096E4 RID: 38628 RVA: 0x0039013C File Offset: 0x0038E33C
		public override bool Load()
		{
			if (this.isGameObject)
			{
				this.request = AssetBundleManager.Instance.GetAsync<GameObject>(this.identifier.BundlePath, this.identifier.AssetName, this.identifier.FromMod);
			}
			else
			{
				this.request = AssetBundleManager.Instance.GetAsync<T>(this.identifier.BundlePath, this.identifier.AssetName, this.identifier.FromMod);
			}
			this.loadStarted = true;
			return this.request != null;
		}

		// Token: 0x060096E5 RID: 38629 RVA: 0x003901C8 File Offset: 0x0038E3C8
		public override void LoadSync()
		{
			if (this.isGameObject)
			{
				GameObject gameObject = AssetBundleManager.Instance.Get<GameObject>(this.identifier.BundlePath, this.identifier.AssetName, this.identifier.FromMod);
				if (gameObject != null)
				{
					this.asset = gameObject.GetComponent<T>();
				}
			}
			else
			{
				this.asset = AssetBundleManager.Instance.Get<T>(this.identifier.BundlePath, this.identifier.AssetName, this.identifier.FromMod);
			}
			this.assetRetrieved = true;
			if (this.callback != null)
			{
				this.callback(this.asset);
			}
		}

		// Token: 0x060096E6 RID: 38630 RVA: 0x00390274 File Offset: 0x0038E474
		public override void Complete()
		{
			if (this.INTERNAL_IsPending)
			{
				throw new Exception("AssetBundleRequestTask still pending.");
			}
			if (this.isGameObject)
			{
				GameObject gameObject = this.request.Asset as GameObject;
				if (gameObject != null)
				{
					this.asset = gameObject.GetComponent<T>();
				}
			}
			else
			{
				this.asset = this.request.Asset as T;
			}
			this.assetRetrieved = true;
			if (this.callback == null)
			{
				return;
			}
			this.callback(this.asset);
		}

		// Token: 0x060096E7 RID: 38631 RVA: 0x00390300 File Offset: 0x0038E500
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			if (this.loadAsync)
			{
				if (this.assetRetrieved)
				{
					throw new Exception("AssetBundleRequestTask async already completed.");
				}
				if (this.request != null)
				{
					Log.Warning(string.Concat(new string[]
					{
						"AssetBundleRequestTask async WaitForComplete is not supported, asset ",
						this.identifier.AssetName,
						" from ",
						this.identifier.BundlePath,
						" will be loaded again sync"
					}));
				}
				this.asyncCancelled = true;
				this.LoadSync();
			}
		}

		// Token: 0x04007118 RID: 28952
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly DataLoader.DataPathIdentifier identifier;

		// Token: 0x04007119 RID: 28953
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly bool isGameObject;

		// Token: 0x0400711A RID: 28954
		[PublicizedFrom(EAccessModifier.Private)]
		public AssetBundleManager.AssetBundleRequestTFP request;

		// Token: 0x0400711B RID: 28955
		[PublicizedFrom(EAccessModifier.Private)]
		public bool asyncCancelled;
	}

	// Token: 0x02001293 RID: 4755
	public class AddressableRequestTask<T> : LoadManager.AssetRequestTask<T> where T : global::UnityEngine.Object
	{
		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060096E8 RID: 38632 RVA: 0x00390384 File Offset: 0x0038E584
		public override bool INTERNAL_IsPending
		{
			get
			{
				return this.loadAsync && (!this.loadStarted || (this.request.IsValid() && !this.request.IsDone) || (this.gameObjectRequest.IsValid() && !this.gameObjectRequest.IsDone));
			}
		}

		// Token: 0x060096E9 RID: 38633 RVA: 0x003903DC File Offset: 0x0038E5DC
		public AddressableRequestTask(LoadManager.LoadGroup _group, bool _loadAsync, object _key, Action<T> _callback)
			: base(_group, _loadAsync, _callback)
		{
			this.key = _key;
			if (typeof(T) == typeof(Transform))
			{
				this.isGameObject = true;
			}
		}

		// Token: 0x060096EA RID: 38634 RVA: 0x00390411 File Offset: 0x0038E611
		[PublicizedFrom(EAccessModifier.Private)]
		public void StartRequest()
		{
			if (this.loadStarted)
			{
				return;
			}
			if (this.isGameObject)
			{
				this.gameObjectRequest = Addressables.LoadAssetAsync<GameObject>(this.key);
			}
			else
			{
				this.request = Addressables.LoadAssetAsync<T>(this.key);
			}
			this.loadStarted = true;
		}

		// Token: 0x060096EB RID: 38635 RVA: 0x0039044F File Offset: 0x0038E64F
		public override bool Load()
		{
			this.StartRequest();
			return this.request.IsValid() || this.gameObjectRequest.IsValid();
		}

		// Token: 0x060096EC RID: 38636 RVA: 0x00390474 File Offset: 0x0038E674
		public override void LoadSync()
		{
			this.StartRequest();
			if (this.isGameObject)
			{
				this.gameObjectRequest.WaitForCompletion();
				GameObject result = this.gameObjectRequest.Result;
				if (result != null)
				{
					this.asset = result.GetComponent<T>();
				}
			}
			else
			{
				this.request.WaitForCompletion();
				this.asset = this.request.Result;
			}
			this.assetRetrieved = true;
			if (this.callback != null)
			{
				this.callback(this.asset);
			}
		}

		// Token: 0x060096ED RID: 38637 RVA: 0x003904FC File Offset: 0x0038E6FC
		public override void Complete()
		{
			if (this.INTERNAL_IsPending)
			{
				throw new Exception("AddressableRequestTask still pending.");
			}
			if (this.isGameObject)
			{
				GameObject result = this.gameObjectRequest.Result;
				if (result != null)
				{
					this.asset = result.GetComponent<T>();
				}
			}
			else
			{
				this.asset = this.request.Result;
			}
			this.assetRetrieved = true;
			if (this.callback == null)
			{
				return;
			}
			this.callback(this.asset);
		}

		// Token: 0x060096EE RID: 38638 RVA: 0x00390579 File Offset: 0x0038E779
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			if (this.loadAsync)
			{
				if (this.assetRetrieved)
				{
					throw new Exception("AddressableRequestTask async already completed.");
				}
				this.LoadSync();
			}
		}

		// Token: 0x060096EF RID: 38639 RVA: 0x0039059C File Offset: 0x0038E79C
		public override LoadManager.IAssetHandle GetHandle()
		{
			if (this.isGameObject)
			{
				return new LoadManager.AddressableAssetHandle<GameObject>(this.gameObjectRequest);
			}
			return new LoadManager.AddressableAssetHandle<T>(this.request);
		}

		// Token: 0x060096F0 RID: 38640 RVA: 0x003905BD File Offset: 0x0038E7BD
		public override void Release()
		{
			this.asset = default(T);
			if (this.isGameObject)
			{
				Addressables.Release<GameObject>(this.gameObjectRequest);
				return;
			}
			Addressables.Release<T>(this.request);
		}

		// Token: 0x060096F1 RID: 38641 RVA: 0x003905EA File Offset: 0x0038E7EA
		public static LoadManager.AddressableRequestTask<T> Empty()
		{
			return LoadManager.AddressableRequestTask<T>.emptyInstance;
		}

		// Token: 0x0400711C RID: 28956
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly object key;

		// Token: 0x0400711D RID: 28957
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly bool isGameObject;

		// Token: 0x0400711E RID: 28958
		[PublicizedFrom(EAccessModifier.Private)]
		public AsyncOperationHandle<T> request;

		// Token: 0x0400711F RID: 28959
		[PublicizedFrom(EAccessModifier.Private)]
		public AsyncOperationHandle<GameObject> gameObjectRequest;

		// Token: 0x04007120 RID: 28960
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly LoadManager.EmptyAddressableRequestTask<T> emptyInstance = new LoadManager.EmptyAddressableRequestTask<T>();
	}

	// Token: 0x02001294 RID: 4756
	[PublicizedFrom(EAccessModifier.Private)]
	public class EmptyAddressableRequestTask<T> : LoadManager.AddressableRequestTask<T> where T : global::UnityEngine.Object
	{
		// Token: 0x060096F3 RID: 38643 RVA: 0x003905FD File Offset: 0x0038E7FD
		public EmptyAddressableRequestTask()
			: base(null, true, null, null)
		{
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060096F4 RID: 38644 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override bool INTERNAL_IsPending
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060096F5 RID: 38645 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool IsDone
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060096F6 RID: 38646 RVA: 0x00010C96 File Offset: 0x0000EE96
		public override bool Load()
		{
			return false;
		}

		// Token: 0x060096F7 RID: 38647 RVA: 0x000027FC File Offset: 0x000009FC
		public override void LoadSync()
		{
		}

		// Token: 0x060096F8 RID: 38648 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Complete()
		{
		}

		// Token: 0x060096F9 RID: 38649 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Release()
		{
		}

		// Token: 0x060096FA RID: 38650 RVA: 0x0038FF4E File Offset: 0x0038E14E
		public override LoadManager.IAssetHandle GetHandle()
		{
			return LoadManager.DummyHandle.Instance;
		}
	}

	// Token: 0x02001295 RID: 4757
	public class AddressableAssetsRequestTask<T> : LoadManager.AssetsRequestTask<T> where T : global::UnityEngine.Object
	{
		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060096FB RID: 38651 RVA: 0x00390609 File Offset: 0x0038E809
		public override bool INTERNAL_IsPending
		{
			get
			{
				return this.loadAsync && (!this.loadStarted || !this.assetRequestStarted || (this.assetsRequest.IsValid() && !this.assetsRequest.IsDone));
			}
		}

		// Token: 0x060096FC RID: 38652 RVA: 0x00390644 File Offset: 0x0038E844
		public AddressableAssetsRequestTask(LoadManager.LoadGroup _group, bool _loadAsync, string _label, Func<string, bool> _addressFilter = null)
			: base(_group, _loadAsync)
		{
			this.label = _label;
			this.addressFilter = _addressFilter;
		}

		// Token: 0x060096FD RID: 38653 RVA: 0x0039065D File Offset: 0x0038E85D
		[PublicizedFrom(EAccessModifier.Private)]
		public void StartLocationsRequest()
		{
			if (this.loadStarted)
			{
				return;
			}
			this.loadStarted = true;
			this.locationRequest = Addressables.LoadResourceLocationsAsync(this.label, typeof(T));
		}

		// Token: 0x060096FE RID: 38654 RVA: 0x0039068C File Offset: 0x0038E88C
		[PublicizedFrom(EAccessModifier.Private)]
		public void StartAssetsRequest()
		{
			if (this.assetRequestStarted)
			{
				return;
			}
			IList<IResourceLocation> list;
			if (this.addressFilter != null)
			{
				list = new List<IResourceLocation>();
				using (IEnumerator<IResourceLocation> enumerator = this.locationRequest.Result.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IResourceLocation resourceLocation = enumerator.Current;
						if (this.addressFilter(resourceLocation.PrimaryKey))
						{
							list.Add(resourceLocation);
						}
					}
					goto IL_006B;
				}
			}
			list = this.locationRequest.Result;
			IL_006B:
			if (list.Count > 0)
			{
				this.assetsRequest = Addressables.LoadAssetsAsync<T>(list, null);
			}
			this.assetRequestStarted = true;
			if (!this.assetsRequest.IsValid() || this.assetsRequest.IsDone)
			{
				this.Complete();
			}
		}

		// Token: 0x060096FF RID: 38655 RVA: 0x00390754 File Offset: 0x0038E954
		public override void Update()
		{
			base.Update();
			if (!this.loadAsync)
			{
				return;
			}
			if (this.locationRequest.IsValid() && this.locationRequest.IsDone)
			{
				this.StartAssetsRequest();
			}
		}

		// Token: 0x06009700 RID: 38656 RVA: 0x00390785 File Offset: 0x0038E985
		public override bool Load()
		{
			this.StartLocationsRequest();
			return this.locationRequest.IsValid();
		}

		// Token: 0x06009701 RID: 38657 RVA: 0x00390798 File Offset: 0x0038E998
		public override void LoadSync()
		{
			this.StartLocationsRequest();
			if (this.locationRequest.IsValid())
			{
				this.locationRequest.WaitForCompletion();
				this.StartAssetsRequest();
				if (this.assetsRequest.IsValid())
				{
					this.assetsRequest.WaitForCompletion();
				}
			}
			this.Complete();
		}

		// Token: 0x06009702 RID: 38658 RVA: 0x003907E9 File Offset: 0x0038E9E9
		public override void Complete()
		{
			if (this.INTERNAL_IsPending)
			{
				throw new Exception("AddressableAssetsRequestTask still pending.");
			}
			this.assetsRetrieved = true;
		}

		// Token: 0x06009703 RID: 38659 RVA: 0x00390805 File Offset: 0x0038EA05
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			if (this.loadAsync)
			{
				if (this.assetsRetrieved)
				{
					throw new Exception("AddressableAssetsRequestTask async already completed.");
				}
				this.LoadSync();
			}
		}

		// Token: 0x06009704 RID: 38660 RVA: 0x00390828 File Offset: 0x0038EA28
		public override void CollectResults(List<T> _results)
		{
			if (!this.assetsRetrieved)
			{
				Log.Warning("Collecting Addressable assets request results before operation has completed");
			}
			if (this.assetsRequest.IsValid() && this.assetsRetrieved)
			{
				foreach (T t in this.assetsRequest.Result)
				{
					_results.Add(t);
				}
			}
		}

		// Token: 0x04007121 RID: 28961
		[PublicizedFrom(EAccessModifier.Private)]
		public string label;

		// Token: 0x04007122 RID: 28962
		[PublicizedFrom(EAccessModifier.Private)]
		public Func<string, bool> addressFilter;

		// Token: 0x04007123 RID: 28963
		[PublicizedFrom(EAccessModifier.Private)]
		public AsyncOperationHandle<IList<IResourceLocation>> locationRequest;

		// Token: 0x04007124 RID: 28964
		[PublicizedFrom(EAccessModifier.Private)]
		public bool assetRequestStarted;

		// Token: 0x04007125 RID: 28965
		[PublicizedFrom(EAccessModifier.Private)]
		public AsyncOperationHandle<IList<T>> assetsRequest;
	}

	// Token: 0x02001296 RID: 4758
	public class CoroutineTask : LoadManager.LoadTask
	{
		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x06009705 RID: 38661 RVA: 0x003908A4 File Offset: 0x0038EAA4
		public override bool INTERNAL_IsPending
		{
			get
			{
				return !this.isDone;
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x06009706 RID: 38662 RVA: 0x003908AF File Offset: 0x0038EAAF
		public override bool IsDone
		{
			get
			{
				return !this.INTERNAL_IsPending;
			}
		}

		// Token: 0x06009707 RID: 38663 RVA: 0x003908BA File Offset: 0x0038EABA
		public CoroutineTask(LoadManager.LoadGroup _group, IEnumerator _task, LoadManager.CompletionCallback _callback)
			: base(_group, true)
		{
			this.task = _task;
			this.callback = _callback;
		}

		// Token: 0x06009708 RID: 38664 RVA: 0x0001FF61 File Offset: 0x0001E161
		public override bool Load()
		{
			return true;
		}

		// Token: 0x06009709 RID: 38665 RVA: 0x003908D2 File Offset: 0x0038EAD2
		public override void LoadSync()
		{
			throw new Exception("CoroutineTask doesn't support synchronous loading.");
		}

		// Token: 0x0600970A RID: 38666 RVA: 0x003908DE File Offset: 0x0038EADE
		public override void Update()
		{
			this.isDone = !this.task.MoveNext();
		}

		// Token: 0x0600970B RID: 38667 RVA: 0x003908F4 File Offset: 0x0038EAF4
		public override void Complete()
		{
			if (this.callback != null)
			{
				this.callback();
			}
		}

		// Token: 0x0600970C RID: 38668 RVA: 0x003908D2 File Offset: 0x0038EAD2
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			throw new Exception("CoroutineTask doesn't support synchronous loading.");
		}

		// Token: 0x04007126 RID: 28966
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly IEnumerator task;

		// Token: 0x04007127 RID: 28967
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LoadManager.CompletionCallback callback;

		// Token: 0x04007128 RID: 28968
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isDone;
	}

	// Token: 0x02001297 RID: 4759
	public class FileLoadTask : LoadManager.LoadTask
	{
		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x0600970D RID: 38669 RVA: 0x00390909 File Offset: 0x0038EB09
		public override bool INTERNAL_IsPending
		{
			get
			{
				return !this.isDone;
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x0600970E RID: 38670 RVA: 0x003908AF File Offset: 0x0038EAAF
		public override bool IsDone
		{
			get
			{
				return !this.INTERNAL_IsPending;
			}
		}

		// Token: 0x0600970F RID: 38671 RVA: 0x00390916 File Offset: 0x0038EB16
		public FileLoadTask(LoadManager.LoadGroup _group, bool _loadAsync, string _path, LoadManager.FileLoadCallback _callback)
			: base(_group, _loadAsync)
		{
			this.path = _path;
			this.callback = _callback;
		}

		// Token: 0x06009710 RID: 38672 RVA: 0x0039092F File Offset: 0x0038EB2F
		public override bool Load()
		{
			this.asyncLoadTask = ThreadManager.AddSingleTask(delegate(ThreadManager.TaskInfo _threadInfo)
			{
				try
				{
					this.content = SdFile.ReadAllBytes(this.path);
				}
				catch (Exception ex)
				{
					Log.Out("LoadManager.FileLoadTask.Load - Failed to load file: " + ex.Message);
					Log.Out(ex.StackTrace);
				}
				this.isDone = true;
			}, null, null, true);
			this.loadStarted = true;
			return true;
		}

		// Token: 0x06009711 RID: 38673 RVA: 0x00390954 File Offset: 0x0038EB54
		public override void LoadSync()
		{
			try
			{
				this.content = SdFile.ReadAllBytes(this.path);
			}
			catch (Exception ex)
			{
				Log.Out("LoadManager.FileLoadTask.LoadSync - Failed to load file: " + ex.Message);
				Log.Out(ex.StackTrace);
			}
			this.isDone = true;
			if (this.callback != null)
			{
				this.callback(this.content);
			}
			this.isCompleted = true;
		}

		// Token: 0x06009712 RID: 38674 RVA: 0x003909D0 File Offset: 0x0038EBD0
		public override void Complete()
		{
			if (this.isDone)
			{
				if (this.callback != null)
				{
					this.callback(this.content);
				}
				this.isCompleted = true;
				return;
			}
			throw new Exception("[LoadManager] FileLoadTask still pending.");
		}

		// Token: 0x06009713 RID: 38675 RVA: 0x00390A08 File Offset: 0x0038EC08
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void CompleteNow()
		{
			if (this.loadAsync)
			{
				if (this.isCompleted)
				{
					throw new Exception("AssetBundleRequestTask async already completed.");
				}
				if (this.asyncLoadTask == null)
				{
					throw new Exception("AssetBundleRequestTask async has not started.");
				}
				this.asyncLoadTask.WaitForEnd();
				this.Complete();
			}
		}

		// Token: 0x04007129 RID: 28969
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly string path;

		// Token: 0x0400712A RID: 28970
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LoadManager.FileLoadCallback callback;

		// Token: 0x0400712B RID: 28971
		[PublicizedFrom(EAccessModifier.Private)]
		public byte[] content;

		// Token: 0x0400712C RID: 28972
		[PublicizedFrom(EAccessModifier.Private)]
		public volatile bool isDone;

		// Token: 0x0400712D RID: 28973
		[PublicizedFrom(EAccessModifier.Private)]
		public ThreadManager.TaskInfo asyncLoadTask;

		// Token: 0x0400712E RID: 28974
		[PublicizedFrom(EAccessModifier.Private)]
		public bool isCompleted;
	}

	// Token: 0x02001298 RID: 4760
	public interface IAssetHandle
	{
		// Token: 0x06009715 RID: 38677
		LoadManager.IAssetHandle Copy();

		// Token: 0x06009716 RID: 38678
		void Release();
	}

	// Token: 0x02001299 RID: 4761
	public class AddressableAssetHandle<T> : LoadManager.IAssetHandle where T : global::UnityEngine.Object
	{
		// Token: 0x06009717 RID: 38679 RVA: 0x00390AB0 File Offset: 0x0038ECB0
		public AddressableAssetHandle(AsyncOperationHandle<T> _handle)
		{
			this.handle = Addressables.ResourceManager.Acquire<T>(_handle);
		}

		// Token: 0x06009718 RID: 38680 RVA: 0x00390AC9 File Offset: 0x0038ECC9
		public LoadManager.IAssetHandle Copy()
		{
			return new LoadManager.AddressableAssetHandle<T>(this.handle);
		}

		// Token: 0x06009719 RID: 38681 RVA: 0x00390AD6 File Offset: 0x0038ECD6
		public void Release()
		{
			this.handle.Release();
		}

		// Token: 0x0600971A RID: 38682 RVA: 0x00390AE3 File Offset: 0x0038ECE3
		public override string ToString()
		{
			return this.handle.DebugName ?? "";
		}

		// Token: 0x0400712F RID: 28975
		[PublicizedFrom(EAccessModifier.Private)]
		public AsyncOperationHandle<T> handle;
	}

	// Token: 0x0200129A RID: 4762
	public class DummyHandle : LoadManager.IAssetHandle
	{
		// Token: 0x0600971B RID: 38683 RVA: 0x0038FF4E File Offset: 0x0038E14E
		public LoadManager.IAssetHandle Copy()
		{
			return LoadManager.DummyHandle.Instance;
		}

		// Token: 0x0600971C RID: 38684 RVA: 0x000027FC File Offset: 0x000009FC
		public void Release()
		{
		}

		// Token: 0x04007130 RID: 28976
		public static LoadManager.DummyHandle Instance = new LoadManager.DummyHandle();
	}
}
