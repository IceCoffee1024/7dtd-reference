using System;
using UnityEngine;

// Token: 0x02000BC9 RID: 3017
public class MovableSharedChunkObserver : IDisposable
{
	// Token: 0x06005AB9 RID: 23225 RVA: 0x00230C84 File Offset: 0x0022EE84
	public MovableSharedChunkObserver(SharedChunkObserverCache _observerCache)
	{
		this.cache = _observerCache;
	}

	// Token: 0x06005ABA RID: 23226 RVA: 0x00230C94 File Offset: 0x0022EE94
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~MovableSharedChunkObserver()
	{
		this.Dispose();
	}

	// Token: 0x06005ABB RID: 23227 RVA: 0x00230CC0 File Offset: 0x0022EEC0
	public void SetPosition(Vector3 newPosition)
	{
		Vector2i vector2i = new Vector2i(World.toChunkXZ(Utils.Fastfloor(newPosition.x)), World.toChunkXZ(Utils.Fastfloor(newPosition.z)));
		if (this.observer == null || this.observer.ChunkPos != vector2i)
		{
			if (this.observer != null)
			{
				this.observer.Dispose();
			}
			this.observer = this.cache.GetSharedObserverForChunk(vector2i);
		}
	}

	// Token: 0x06005ABC RID: 23228 RVA: 0x00230D34 File Offset: 0x0022EF34
	public void Dispose()
	{
		if (this.observer != null)
		{
			this.observer.Dispose();
			this.observer = null;
		}
	}

	// Token: 0x04004684 RID: 18052
	[PublicizedFrom(EAccessModifier.Private)]
	public ISharedChunkObserver observer;

	// Token: 0x04004685 RID: 18053
	[PublicizedFrom(EAccessModifier.Private)]
	public SharedChunkObserverCache cache;
}
