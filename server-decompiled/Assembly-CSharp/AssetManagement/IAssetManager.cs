using System;
using UnityEngine;

namespace AssetManagement
{
	// Token: 0x02001B95 RID: 7061
	public interface IAssetManager
	{
		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x0600D373 RID: 54131
		int ActiveAssetCount { get; }

		// Token: 0x0600D374 RID: 54132
		AssetHandle<T> AcquireAsset<T>(string uri, bool ignoreDlcEntitlements = false) where T : global::UnityEngine.Object;

		// Token: 0x0600D375 RID: 54133
		AssetHandle<T> AcquireAssetAsync<T>(string uri, bool ignoreDlcEntitlements = false) where T : global::UnityEngine.Object;

		// Token: 0x0600D376 RID: 54134
		void Cleanup();
	}
}
