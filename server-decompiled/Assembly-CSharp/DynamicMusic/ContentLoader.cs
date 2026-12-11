using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DynamicMusic
{
	// Token: 0x02001AB6 RID: 6838
	public class ContentLoader
	{
		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x0600CED5 RID: 52949 RVA: 0x004B33EE File Offset: 0x004B15EE
		public static ContentLoader Instance
		{
			get
			{
				if (ContentLoader.instance == null)
				{
					ContentLoader.instance = new ContentLoader();
				}
				return ContentLoader.instance;
			}
		}

		// Token: 0x0600CED6 RID: 52950 RVA: 0x004B3406 File Offset: 0x004B1606
		public void Start()
		{
			this.LoadQueue = new Queue<IEnumerator>();
			this.Loader = GameManager.Instance.StartCoroutine(this.Load());
		}

		// Token: 0x0600CED7 RID: 52951 RVA: 0x004B3429 File Offset: 0x004B1629
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator Load()
		{
			for (;;)
			{
				yield return new WaitUntil(() => this.LoadQueue.Count > 0);
				IEnumerator enumerator = this.LoadQueue.Dequeue();
				yield return enumerator;
			}
			yield break;
		}

		// Token: 0x0600CED8 RID: 52952 RVA: 0x004B3438 File Offset: 0x004B1638
		public void Cleanup()
		{
			if (this.Loader != null)
			{
				GameManager.Instance.StopCoroutine(this.Loader);
			}
			if (this.LoadQueue != null)
			{
				this.LoadQueue.Clear();
			}
			this.Loader = null;
			this.LoadQueue = null;
		}

		// Token: 0x04009D1B RID: 40219
		public static ContentLoader instance;

		// Token: 0x04009D1C RID: 40220
		[PublicizedFrom(EAccessModifier.Private)]
		public Coroutine Loader;

		// Token: 0x04009D1D RID: 40221
		public Queue<IEnumerator> LoadQueue;
	}
}
