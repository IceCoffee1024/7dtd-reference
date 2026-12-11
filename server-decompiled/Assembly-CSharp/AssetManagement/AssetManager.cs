using System;
using UnityEngine;

namespace AssetManagement
{
	// Token: 0x02001B96 RID: 7062
	public abstract class AssetManager : IAssetManager
	{
		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x0600D377 RID: 54135
		public abstract int ActiveAssetCount { get; }

		// Token: 0x0600D378 RID: 54136 RVA: 0x004CC234 File Offset: 0x004CA434
		public AssetHandle<T> AcquireAsset<T>(string uri, bool ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
		{
			LoadManager.AssetRequestTask<T> assetRequestTask = LoadManager.LoadAsset<T>(uri, null, null, false, true, ignoreDlcEntitlements);
			if (assetRequestTask.Asset == null)
			{
				return new AssetHandle<T>(this, uri, null);
			}
			return this.TrackAsset<T>(uri, assetRequestTask);
		}

		// Token: 0x0600D379 RID: 54137 RVA: 0x004CC274 File Offset: 0x004CA474
		public AssetHandle<T> AcquireAssetAsync<T>(string uri, bool ignoreDlcEntitlements = false) where T : global::UnityEngine.Object
		{
			LoadManager.AssetRequestTask<T> assetRequestTask = LoadManager.LoadAsset<T>(uri, null, null, false, false, ignoreDlcEntitlements);
			if (assetRequestTask.IsDone && assetRequestTask.Asset == null)
			{
				return new AssetHandle<T>(this, uri, null);
			}
			return this.TrackAsset<T>(uri, assetRequestTask);
		}

		// Token: 0x0600D37A RID: 54138
		[PublicizedFrom(EAccessModifier.Internal)]
		public abstract AssetHandle<T> TrackAsset<T>(string uri, LoadManager.AssetRequestTask<T> loadTask) where T : global::UnityEngine.Object;

		// Token: 0x0600D37B RID: 54139
		[PublicizedFrom(EAccessModifier.Internal)]
		public abstract InstanceHandle<T> TrackInstance<T>(string uri, T instance) where T : global::UnityEngine.Object;

		// Token: 0x0600D37C RID: 54140
		[PublicizedFrom(EAccessModifier.Internal)]
		public abstract void Release(string uri);

		// Token: 0x0600D37D RID: 54141
		public abstract void Cleanup();

		// Token: 0x0600D37E RID: 54142 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public AssetManager()
		{
		}
	}
}
