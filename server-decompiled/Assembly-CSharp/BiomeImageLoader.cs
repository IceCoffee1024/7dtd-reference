using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000C5B RID: 3163
public struct BiomeImageLoader
{
	// Token: 0x06005FC5 RID: 24517 RVA: 0x002616A8 File Offset: 0x0025F8A8
	[PublicizedFrom(EAccessModifier.Private)]
	public static uint BiomeValueFromARGB32(BiomeImageLoader.BiomePixel _argb)
	{
		uint num = (uint)((uint)_argb.c2 << 16);
		uint num2 = (uint)((uint)_argb.c3 << 8);
		uint c = (uint)_argb.c4;
		return num | num2 | c;
	}

	// Token: 0x06005FC6 RID: 24518 RVA: 0x002616D4 File Offset: 0x0025F8D4
	[PublicizedFrom(EAccessModifier.Private)]
	public static uint BiomeValueFromRGBA32(BiomeImageLoader.BiomePixel _rgba)
	{
		uint num = (uint)((uint)_rgba.c1 << 16);
		uint num2 = (uint)((uint)_rgba.c2 << 8);
		uint c = (uint)_rgba.c3;
		return num | num2 | c;
	}

	// Token: 0x06005FC7 RID: 24519 RVA: 0x00261700 File Offset: 0x0025F900
	public BiomeImageLoader(Texture2D _biomesTex, Dictionary<uint, BiomeDefinition> _biomeDefinitions)
	{
		if (_biomesTex.format == TextureFormat.ARGB32)
		{
			this.toBiomeValue = BiomeImageLoader.fromARGB32;
		}
		else
		{
			if (_biomesTex.format != TextureFormat.RGBA32)
			{
				throw new Exception(string.Format("Unsupported biome texture format: {0}", _biomesTex.format));
			}
			this.toBiomeValue = BiomeImageLoader.fromRGBA32;
		}
		this.biomesTex = _biomesTex;
		this.biomeDefinitions = _biomeDefinitions;
		int num = 16;
		this.biomeMap = new GridCompressedData<byte>(this.biomesTex.width, this.biomesTex.height, num, num);
		this.isError = false;
		this.lastBiomeValue = 0U;
		this.biomeId = byte.MaxValue;
	}

	// Token: 0x06005FC8 RID: 24520 RVA: 0x002617A1 File Offset: 0x0025F9A1
	public IEnumerator Load()
	{
		this.isError = false;
		this.lastBiomeValue = 0U;
		this.biomeId = byte.MaxValue;
		MicroStopwatch msw = new MicroStopwatch(true);
		NativeArray<BiomeImageLoader.BiomePixel> biomePixs = this.biomesTex.GetPixelData<BiomeImageLoader.BiomePixel>(0);
		int blockSize = this.biomeMap.cellSizeX;
		int blockIndex = 0;
		int num5;
		for (int blockY = 0; blockY < this.biomeMap.heightCells; blockY = num5 + 1)
		{
			for (int blockX = 0; blockX < this.biomeMap.widthCells; blockX = num5 + 1)
			{
				int num = blockY * this.biomeMap.cellSizeY;
				int num2 = blockX * this.biomeMap.cellSizeX;
				int num3 = num2 + num * this.biomesTex.width;
				BiomeImageLoader.BiomePixel biomePixel = biomePixs[num2 + num * this.biomesTex.width];
				uint num4 = this.toBiomeValue(biomePixel);
				this.biomeMap.SetSameValue(blockIndex, this.GetBiomeId(num4));
				for (int i = 0; i < blockSize; i++)
				{
					for (int j = 0; j < blockSize; j++)
					{
						num3 = num2 + j + (num + i) * this.biomesTex.width;
						num4 = this.toBiomeValue(biomePixs[num3]);
						this.biomeMap.SetValue(blockIndex, j, i, this.GetBiomeId(num4));
					}
				}
				if (num3 % 8192 == 0 && msw.ElapsedMilliseconds > (long)Constants.cMaxLoadTimePerFrameMillis)
				{
					yield return null;
					msw.ResetAndRestart();
				}
				num5 = blockIndex;
				blockIndex = num5 + 1;
				num5 = blockX;
			}
			num5 = blockY;
		}
		biomePixs.Dispose();
		yield break;
	}

	// Token: 0x06005FC9 RID: 24521 RVA: 0x002617B8 File Offset: 0x0025F9B8
	[PublicizedFrom(EAccessModifier.Private)]
	public byte GetBiomeId(uint iBiomeValue)
	{
		if (this.lastBiomeValue != iBiomeValue)
		{
			this.lastBiomeValue = iBiomeValue;
			BiomeDefinition biomeDefinition;
			if (this.biomeDefinitions.TryGetValue(iBiomeValue, out biomeDefinition))
			{
				this.biomeId = biomeDefinition.m_Id;
			}
		}
		return this.biomeId;
	}

	// Token: 0x06005FCA RID: 24522 RVA: 0x002617F8 File Offset: 0x0025F9F8
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 BiomeIdToColor32(uint iBiomeValue)
	{
		byte b = (byte)((iBiomeValue >> 16) & 255U);
		byte b2 = (byte)((iBiomeValue >> 8) & 255U);
		byte b3 = (byte)(iBiomeValue & 255U);
		return new Color32(b, b2, b3, 0);
	}

	// Token: 0x04004B49 RID: 19273
	[PublicizedFrom(EAccessModifier.Private)]
	public static BiomeImageLoader.PixelToBiomeValue fromARGB32 = new BiomeImageLoader.PixelToBiomeValue(BiomeImageLoader.BiomeValueFromARGB32);

	// Token: 0x04004B4A RID: 19274
	[PublicizedFrom(EAccessModifier.Private)]
	public static BiomeImageLoader.PixelToBiomeValue fromRGBA32 = new BiomeImageLoader.PixelToBiomeValue(BiomeImageLoader.BiomeValueFromRGBA32);

	// Token: 0x04004B4B RID: 19275
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeImageLoader.PixelToBiomeValue toBiomeValue;

	// Token: 0x04004B4C RID: 19276
	[PublicizedFrom(EAccessModifier.Private)]
	public Texture2D biomesTex;

	// Token: 0x04004B4D RID: 19277
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<uint, BiomeDefinition> biomeDefinitions;

	// Token: 0x04004B4E RID: 19278
	public GridCompressedData<byte> biomeMap;

	// Token: 0x04004B4F RID: 19279
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isError;

	// Token: 0x04004B50 RID: 19280
	[PublicizedFrom(EAccessModifier.Private)]
	public uint lastBiomeValue;

	// Token: 0x04004B51 RID: 19281
	[PublicizedFrom(EAccessModifier.Private)]
	public byte biomeId;

	// Token: 0x02000C5C RID: 3164
	[PublicizedFrom(EAccessModifier.Private)]
	public struct BiomePixel
	{
		// Token: 0x04004B52 RID: 19282
		public byte c1;

		// Token: 0x04004B53 RID: 19283
		public byte c2;

		// Token: 0x04004B54 RID: 19284
		public byte c3;

		// Token: 0x04004B55 RID: 19285
		public byte c4;
	}

	// Token: 0x02000C5D RID: 3165
	// (Invoke) Token: 0x06005FCD RID: 24525
	[PublicizedFrom(EAccessModifier.Private)]
	public delegate uint PixelToBiomeValue(BiomeImageLoader.BiomePixel pix);
}
