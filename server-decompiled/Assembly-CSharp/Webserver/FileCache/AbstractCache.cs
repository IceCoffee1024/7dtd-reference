using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Webserver.FileCache
{
	// Token: 0x02001B77 RID: 7031
	public abstract class AbstractCache
	{
		// Token: 0x0600D2D3 RID: 53971
		public abstract byte[] GetFileContent(string _filename);

		// Token: 0x0600D2D4 RID: 53972
		[return: TupleElementNames(new string[] { "filesDropped", "bytesDropped" })]
		public abstract ValueTuple<int, int> Invalidate();

		// Token: 0x0600D2D5 RID: 53973 RVA: 0x004C6A52 File Offset: 0x004C4C52
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbstractCache()
		{
			AbstractCache.caches.Add(this);
		}

		// Token: 0x0600D2D6 RID: 53974 RVA: 0x004C6A68 File Offset: 0x004C4C68
		public static ValueTuple<int, int> InvalidateAllCaches()
		{
			int num = 0;
			int num2 = 0;
			foreach (AbstractCache abstractCache in AbstractCache.caches)
			{
				ValueTuple<int, int> valueTuple = abstractCache.Invalidate();
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				num += item;
				num2 += item2;
			}
			return new ValueTuple<int, int>(num, num2);
		}

		// Token: 0x0400A00A RID: 40970
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly List<AbstractCache> caches = new List<AbstractCache>();
	}
}
