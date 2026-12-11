using System;
using System.Collections.Generic;
using MusicUtils.Enums;
using UniLinq;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AB1 RID: 6833
	[Preserve]
	public class ContentQueue
	{
		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x0600CEBD RID: 52925 RVA: 0x0001FF61 File Offset: 0x0001E161
		[Preserve]
		public bool IsReady
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600CEBE RID: 52926 RVA: 0x004B3148 File Offset: 0x004B1348
		public ContentQueue(SectionType _section, LayerType _layer)
		{
			this.section = _section;
			this.layer = _layer;
			this.count = (from e in Content.AllContent.OfType<LayeredContent>()
				where e.Section == this.section && e.Layer == this.layer
				select e).Count<LayeredContent>();
		}

		// Token: 0x0600CEBF RID: 52927 RVA: 0x004B319C File Offset: 0x004B139C
		public LayeredContent Next()
		{
			if (this.queue.Count < this.count / 2)
			{
				(from e in Content.AllContent.OfType<LayeredContent>()
					where e.Section == this.section && e.Layer == this.layer && !this.queue.Contains(e)
					orderby ContentQueue.rng.RandomInt
					select e).ToList<LayeredContent>().ForEach(new Action<LayeredContent>(this.queue.Enqueue));
			}
			return this.queue.Dequeue();
		}

		// Token: 0x0600CEC0 RID: 52928 RVA: 0x004B3223 File Offset: 0x004B1423
		public void Clear()
		{
			this.queue.Clear();
		}

		// Token: 0x04009D0D RID: 40205
		[PublicizedFrom(EAccessModifier.Private)]
		public static GameRandom rng = GameRandomManager.Instance.CreateGameRandom();

		// Token: 0x04009D0E RID: 40206
		[PublicizedFrom(EAccessModifier.Private)]
		public SectionType section;

		// Token: 0x04009D0F RID: 40207
		[PublicizedFrom(EAccessModifier.Private)]
		public LayerType layer;

		// Token: 0x04009D10 RID: 40208
		[PublicizedFrom(EAccessModifier.Private)]
		public int count;

		// Token: 0x04009D11 RID: 40209
		[PublicizedFrom(EAccessModifier.Private)]
		public Queue<LayeredContent> queue = new Queue<LayeredContent>();
	}
}
