using System;
using System.Collections.Generic;
using System.Linq;

namespace DynamicMusic.Legacy.ObjectModel
{
	// Token: 0x02001B0C RID: 6924
	public class Layer : Dictionary<int, InstrumentID>
	{
		// Token: 0x0600D086 RID: 53382 RVA: 0x004B79CD File Offset: 0x004B5BCD
		public Layer()
		{
			if (Layer.Random == null)
			{
				Layer.Random = GameRandomManager.Instance.CreateGameRandom();
			}
		}

		// Token: 0x0600D087 RID: 53383 RVA: 0x004B79EB File Offset: 0x004B5BEB
		public InstrumentID GetInstrumentID()
		{
			if (this.idQ == null || this.idQ.Count < 3)
			{
				this.PopulateQueue();
			}
			LayerReserve.AddLoad(this.idQ.ElementAt<InstrumentID>(1));
			return this.idQ.Dequeue();
		}

		// Token: 0x0600D088 RID: 53384 RVA: 0x004B7A28 File Offset: 0x004B5C28
		public void PopulateQueue()
		{
			if (this.idQ == null)
			{
				this.idQ = new Queue<InstrumentID>(base.Values.OrderBy<InstrumentID, int>((InstrumentID e) => Layer.Random.RandomRange(int.MaxValue)));
				LayerReserve.AddLoad(this.idQ.Peek());
				return;
			}
			this.RefillQueue();
		}

		// Token: 0x0600D089 RID: 53385 RVA: 0x004B7A89 File Offset: 0x004B5C89
		[PublicizedFrom(EAccessModifier.Private)]
		public void RefillQueue()
		{
			Array.ForEach<InstrumentID>(base.Values.OrderBy<InstrumentID, int>(delegate(InstrumentID e)
			{
				if (e.Name.Equals(this.idQ.Peek().Name) || e.Name.Equals(this.idQ.ElementAt<InstrumentID>(1).Name))
				{
					return int.MaxValue;
				}
				return Layer.Random.RandomRange(int.MaxValue);
			}).ToArray<InstrumentID>(), new Action<InstrumentID>(this.idQ.Enqueue));
		}

		// Token: 0x04009DEF RID: 40431
		[PublicizedFrom(EAccessModifier.Private)]
		public Queue<InstrumentID> idQ;

		// Token: 0x04009DF0 RID: 40432
		[PublicizedFrom(EAccessModifier.Private)]
		public static GameRandom Random;
	}
}
