using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;

namespace WorldGenerationEngineFinal
{
	// Token: 0x0200178D RID: 6029
	[BurstCompile(CompileSynchronously = true)]
	public class RawStamp
	{
		// Token: 0x0600BB0A RID: 47882 RVA: 0x00451137 File Offset: 0x0044F337
		[BurstCompile(CompileSynchronously = true)]
		public static void SmoothAlpha(ref RawStamp.Data d, int _boxSize)
		{
			RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.Invoke(ref d, _boxSize);
		}

		// Token: 0x0600BB0B RID: 47883 RVA: 0x00451140 File Offset: 0x0044F340
		public void BoxAlpha()
		{
			for (int i = 0; i < this.height; i += 4)
			{
				for (int j = 0; j < this.width; j += 4)
				{
					int num = j + i * this.width;
					double num2 = 0.0;
					for (int k = 0; k < 4; k++)
					{
						for (int l = 0; l < 4; l++)
						{
							num2 += (double)this.data.alphaPixels[num + l + k * this.width];
						}
					}
					num2 /= 16.0;
					for (int m = 0; m < 4; m++)
					{
						for (int n = 0; n < 4; n++)
						{
							this.data.alphaPixels[num + n + m * this.width] = (float)num2;
						}
					}
				}
			}
		}

		// Token: 0x0600BB0C RID: 47884 RVA: 0x0045121E File Offset: 0x0044F41E
		public void Clear()
		{
			this.data.heightPixels.Dispose();
			this.data.alphaPixels.Dispose();
			this.data.waterPixels.Dispose();
		}

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x0600BB0D RID: 47885 RVA: 0x00451250 File Offset: 0x0044F450
		public int width
		{
			get
			{
				return this.data.width;
			}
		}

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x0600BB0E RID: 47886 RVA: 0x0045125D File Offset: 0x0044F45D
		public int height
		{
			get
			{
				return this.data.height;
			}
		}

		// Token: 0x0600BB10 RID: 47888 RVA: 0x0045126C File Offset: 0x0044F46C
		[BurstCompile(CompileSynchronously = true)]
		[PublicizedFrom(EAccessModifier.Internal)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SmoothAlpha$BurstManaged(ref RawStamp.Data d, int _boxSize)
		{
			NativeArray<float> nativeArray = new NativeArray<float>(d.alphaPixels.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < d.height; i++)
			{
				for (int j = 0; j < d.width; j++)
				{
					float num = 0f;
					int num2 = 0;
					for (int k = -1; k < _boxSize; k++)
					{
						int num3 = i + k;
						if (num3 < d.height)
						{
							for (int l = -1; l < _boxSize; l++)
							{
								int num4 = j + l;
								if (num4 < d.width)
								{
									num += d.alphaPixels[num4 + num3 * d.width];
									num2++;
								}
							}
						}
					}
					num /= (float)num2;
					nativeArray[j + i * d.width] = num;
				}
			}
			d.alphaPixels.Dispose();
			d.alphaPixels = nativeArray;
		}

		// Token: 0x04008BBD RID: 35773
		public string name;

		// Token: 0x04008BBE RID: 35774
		public RawStamp.Data data;

		// Token: 0x0200178E RID: 6030
		public struct Data
		{
			// Token: 0x04008BBF RID: 35775
			public float heightConst;

			// Token: 0x04008BC0 RID: 35776
			public NativeArray<float> heightPixels;

			// Token: 0x04008BC1 RID: 35777
			public float alphaConst;

			// Token: 0x04008BC2 RID: 35778
			public NativeArray<float> alphaPixels;

			// Token: 0x04008BC3 RID: 35779
			public NativeArray<float> waterPixels;

			// Token: 0x04008BC4 RID: 35780
			public int width;

			// Token: 0x04008BC5 RID: 35781
			public int height;
		}

		// Token: 0x0200178F RID: 6031
		// (Invoke) Token: 0x0600BB12 RID: 47890
		[PublicizedFrom(EAccessModifier.Internal)]
		public delegate void SmoothAlpha_0000BABD$PostfixBurstDelegate(ref RawStamp.Data d, int _boxSize);

		// Token: 0x02001790 RID: 6032
		[PublicizedFrom(EAccessModifier.Internal)]
		public static class SmoothAlpha_0000BABD$BurstDirectCall
		{
			// Token: 0x0600BB15 RID: 47893 RVA: 0x0045134E File Offset: 0x0044F54E
			[BurstDiscard]
			[PublicizedFrom(EAccessModifier.Private)]
			public static void GetFunctionPointerDiscard(ref IntPtr A_0)
			{
				if (RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.Pointer == 0)
				{
					RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.DeferredCompilation, methodof(RawStamp.SmoothAlpha$BurstManaged(ref RawStamp.Data, int)).MethodHandle, typeof(RawStamp.SmoothAlpha_0000BABD$PostfixBurstDelegate).TypeHandle);
				}
				A_0 = RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.Pointer;
			}

			// Token: 0x0600BB16 RID: 47894 RVA: 0x0045137C File Offset: 0x0044F57C
			[PublicizedFrom(EAccessModifier.Private)]
			public static IntPtr GetFunctionPointer()
			{
				IntPtr intPtr = (IntPtr)0;
				RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
				return intPtr;
			}

			// Token: 0x0600BB17 RID: 47895 RVA: 0x00451394 File Offset: 0x0044F594
			public static void Constructor()
			{
				RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(RawStamp.SmoothAlpha(ref RawStamp.Data, int)).MethodHandle);
			}

			// Token: 0x0600BB18 RID: 47896 RVA: 0x000027FC File Offset: 0x000009FC
			public static void Initialize()
			{
			}

			// Token: 0x0600BB19 RID: 47897 RVA: 0x004513A5 File Offset: 0x0044F5A5
			// Note: this type is marked as 'beforefieldinit'.
			[PublicizedFrom(EAccessModifier.Private)]
			static SmoothAlpha_0000BABD$BurstDirectCall()
			{
				RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.Constructor();
			}

			// Token: 0x0600BB1A RID: 47898 RVA: 0x004513AC File Offset: 0x0044F5AC
			public static void Invoke(ref RawStamp.Data d, int _boxSize)
			{
				if (BurstCompiler.IsEnabled)
				{
					IntPtr functionPointer = RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.GetFunctionPointer();
					if (functionPointer != 0)
					{
						calli(System.Void(WorldGenerationEngineFinal.RawStamp/Data&,System.Int32), ref d, _boxSize, functionPointer);
						return;
					}
				}
				RawStamp.SmoothAlpha$BurstManaged(ref d, _boxSize);
			}

			// Token: 0x04008BC6 RID: 35782
			[PublicizedFrom(EAccessModifier.Private)]
			public static IntPtr Pointer;

			// Token: 0x04008BC7 RID: 35783
			[PublicizedFrom(EAccessModifier.Private)]
			public static IntPtr DeferredCompilation;
		}
	}
}
