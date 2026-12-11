using System;
using UnityEngine;

namespace AssetManagement
{
	// Token: 0x02001B98 RID: 7064
	public struct InstanceHandle<T> where T : global::UnityEngine.Object
	{
		// Token: 0x0600D386 RID: 54150 RVA: 0x004CC3F6 File Offset: 0x004CA5F6
		public InstanceHandle(T instance)
		{
			this.Uri = null;
			this.Instance = instance;
			this.manager = null;
		}

		// Token: 0x0600D387 RID: 54151 RVA: 0x004CC40D File Offset: 0x004CA60D
		public InstanceHandle(AssetManager manager, string uri, T instance)
		{
			this.Uri = uri;
			this.Instance = instance;
			this.manager = manager;
		}

		// Token: 0x0600D388 RID: 54152 RVA: 0x004CC424 File Offset: 0x004CA624
		public InstanceHandle<T> Clone()
		{
			T t = global::UnityEngine.Object.Instantiate<T>(this.Instance);
			if (this.manager == null)
			{
				return new InstanceHandle<T>(t);
			}
			return this.manager.TrackInstance<T>(this.Uri, t);
		}

		// Token: 0x0600D389 RID: 54153 RVA: 0x004CC45E File Offset: 0x004CA65E
		public void Destroy()
		{
			if (this.Instance)
			{
				global::UnityEngine.Object.Destroy(this.Instance);
			}
			AssetManager assetManager = this.manager;
			if (assetManager == null)
			{
				return;
			}
			assetManager.Release(this.Uri);
		}

		// Token: 0x0600D38A RID: 54154 RVA: 0x004CC498 File Offset: 0x004CA698
		public void Release()
		{
			AssetManager assetManager = this.manager;
			if (assetManager == null)
			{
				return;
			}
			assetManager.Release(this.Uri);
		}

		// Token: 0x0400A107 RID: 41223
		public readonly string Uri;

		// Token: 0x0400A108 RID: 41224
		public readonly T Instance;

		// Token: 0x0400A109 RID: 41225
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly AssetManager manager;
	}
}
