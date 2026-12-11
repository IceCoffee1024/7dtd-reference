using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001761 RID: 5985
	public class DataMap<T> where T : struct
	{
		// Token: 0x0600BA29 RID: 47657 RVA: 0x0044ADC8 File Offset: 0x00448FC8
		public DataMap(int tileWidth, T defaultValue)
		{
			this.width = tileWidth;
			int num = this.width * this.width;
			this.data = new T[num];
			for (int i = 0; i < num; i++)
			{
				this.data[i] = defaultValue;
			}
		}

		// Token: 0x0600BA2A RID: 47658 RVA: 0x0044AE15 File Offset: 0x00449015
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public T Get(int x, int y)
		{
			return this.data[x + y * this.width];
		}

		// Token: 0x0600BA2B RID: 47659 RVA: 0x0044AE2C File Offset: 0x0044902C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Set(int x, int y, T _value)
		{
			this.data[x + y * this.width] = _value;
		}

		// Token: 0x0600BA2C RID: 47660 RVA: 0x0044AE44 File Offset: 0x00449044
		public void Replace(T _old, T _new)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			int num = this.width * this.width;
			for (int i = 0; i < num; i++)
			{
				if (@default.Equals(this.data[i], _old))
				{
					this.data[i] = _new;
				}
			}
		}

		// Token: 0x04008B1B RID: 35611
		public int width;

		// Token: 0x04008B1C RID: 35612
		[PublicizedFrom(EAccessModifier.Private)]
		public T[] data;
	}
}
