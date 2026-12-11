using System;
using UnityEngine;

namespace AssetManagement
{
	// Token: 0x02001B97 RID: 7063
	public class AssetHandle<T> where T : global::UnityEngine.Object
	{
		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x0600D37F RID: 54143 RVA: 0x004CC2BC File Offset: 0x004CA4BC
		public T Asset
		{
			get
			{
				LoadManager.AssetRequestTask<T> assetRequestTask = this.loadHandle;
				if (assetRequestTask == null)
				{
					return default(T);
				}
				return assetRequestTask.Asset;
			}
		}

		// Token: 0x0600D380 RID: 54144 RVA: 0x004CC2E2 File Offset: 0x004CA4E2
		public bool IsValid()
		{
			return this.loadHandle != null;
		}

		// Token: 0x0600D381 RID: 54145 RVA: 0x004CC2ED File Offset: 0x004CA4ED
		public bool IsComplete()
		{
			LoadManager.AssetRequestTask<T> assetRequestTask = this.loadHandle;
			return assetRequestTask == null || assetRequestTask.IsDone;
		}

		// Token: 0x0600D382 RID: 54146 RVA: 0x004CC300 File Offset: 0x004CA500
		public AssetHandle(AssetManager manager, string uri, LoadManager.AssetRequestTask<T> loadHandle)
		{
			this.manager = manager;
			this.Uri = uri;
			this.loadHandle = loadHandle;
		}

		// Token: 0x0600D383 RID: 54147 RVA: 0x004CC31D File Offset: 0x004CA51D
		public void WaitForComplete()
		{
			if (!this.IsValid())
			{
				return;
			}
			this.loadHandle.WaitForComplete();
		}

		// Token: 0x0600D384 RID: 54148 RVA: 0x004CC334 File Offset: 0x004CA534
		public InstanceHandle<T> CreateInstance()
		{
			if (!this.IsValid())
			{
				throw new Exception("Cannot create instance for " + this.Uri + ", load operation is not valid");
			}
			if (!this.loadHandle.IsDone)
			{
				throw new Exception("Cannot create instance for " + this.Uri + ", load operation still in progress");
			}
			return this.manager.TrackInstance<T>(this.Uri, global::UnityEngine.Object.Instantiate<T>(this.Asset));
		}

		// Token: 0x0600D385 RID: 54149 RVA: 0x004CC3A8 File Offset: 0x004CA5A8
		public void Release()
		{
			if (this.loadHandle == null)
			{
				Log.Error("Trying to release an invalid AssetHandle for " + this.Uri);
				return;
			}
			this.manager.Release(this.Uri);
			this.loadHandle.Release();
			this.loadHandle = null;
		}

		// Token: 0x0400A104 RID: 41220
		public readonly string Uri;

		// Token: 0x0400A105 RID: 41221
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly AssetManager manager;

		// Token: 0x0400A106 RID: 41222
		[PublicizedFrom(EAccessModifier.Private)]
		public LoadManager.AssetRequestTask<T> loadHandle;
	}
}
