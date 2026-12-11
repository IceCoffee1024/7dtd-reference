using System;
using System.IO;

// Token: 0x0200095C RID: 2396
public class PrefabInsideDataFile
{
	// Token: 0x060045A0 RID: 17824 RVA: 0x0000640C File Offset: 0x0000460C
	public PrefabInsideDataFile()
	{
	}

	// Token: 0x060045A1 RID: 17825 RVA: 0x001BA9B6 File Offset: 0x001B8BB6
	public PrefabInsideDataFile(PrefabInsideDataFile _other)
	{
		this.size = _other.size;
		this.data = _other.data;
	}

	// Token: 0x060045A2 RID: 17826 RVA: 0x001BA9D6 File Offset: 0x001B8BD6
	public void Init(Vector3i _size)
	{
		this.size = _size;
		this.data = null;
	}

	// Token: 0x060045A3 RID: 17827 RVA: 0x001BA9E6 File Offset: 0x001B8BE6
	[PublicizedFrom(EAccessModifier.Private)]
	public void Alloc()
	{
		this.data = new byte[this.size.x * this.size.y * this.size.z + 7 >> 3];
	}

	// Token: 0x060045A4 RID: 17828 RVA: 0x001BAA1A File Offset: 0x001B8C1A
	public void Add(int _offset)
	{
		if (this.data == null)
		{
			this.Alloc();
		}
		byte[] array = this.data;
		int num = _offset >> 3;
		array[num] |= (byte)(1 << (_offset & 7));
	}

	// Token: 0x060045A5 RID: 17829 RVA: 0x001BAA48 File Offset: 0x001B8C48
	public void Add(int x, int y, int z)
	{
		int num = x + y * this.size.x + z * this.size.x * this.size.y;
		this.Add(num);
	}

	// Token: 0x060045A6 RID: 17830 RVA: 0x001BAA88 File Offset: 0x001B8C88
	public bool Contains(int x, int y, int z)
	{
		if (this.data == null)
		{
			return false;
		}
		int num = x + y * this.size.x + z * this.size.x * this.size.y;
		return ((int)this.data[num >> 3] & (1 << (num & 7))) > 0;
	}

	// Token: 0x060045A7 RID: 17831 RVA: 0x001BAADF File Offset: 0x001B8CDF
	public PrefabInsideDataFile Clone()
	{
		return new PrefabInsideDataFile(this);
	}

	// Token: 0x060045A8 RID: 17832 RVA: 0x001BAAE8 File Offset: 0x001B8CE8
	public void Load(string _filename, Vector3i _size)
	{
		this.Init(_size);
		if (!SdFile.Exists(_filename))
		{
			return;
		}
		try
		{
			using (Stream stream = SdFile.OpenRead(_filename))
			{
				using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
				{
					pooledBinaryReader.SetBaseStream(stream);
					try
					{
						this.Read(pooledBinaryReader);
					}
					catch (Exception ex)
					{
						Log.Exception(ex, string.Format("PrefabInsideDataFile Load {0}, expected data len {1}. Probably outdated ins file, please re-save to fix. Read error:", _filename, this.data.Length), "Engine.Prefabs", new SdtdErrorCodes?(SdtdErrorCodes.FileReadError));
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Log.Exception(ex2, "Failed to load PrefabInsideDataFile " + _filename, "Engine.Prefabs", new SdtdErrorCodes?(SdtdErrorCodes.PrefabLoadError));
		}
	}

	// Token: 0x060045A9 RID: 17833 RVA: 0x001BABC8 File Offset: 0x001B8DC8
	[PublicizedFrom(EAccessModifier.Private)]
	public void Read(BinaryReader _br)
	{
		int num = (int)_br.ReadByte();
		int num2 = _br.ReadInt32();
		if (num <= 1)
		{
			for (int i = 0; i < num2; i++)
			{
				int num3 = (int)_br.ReadByte();
				int num4 = (int)_br.ReadByte();
				int num5 = (int)_br.ReadByte();
				this.Add(num3, num4, num5);
			}
			return;
		}
		if (num2 > 0)
		{
			this.Alloc();
			_br.Read(this.data, 0, num2);
		}
	}

	// Token: 0x060045AA RID: 17834 RVA: 0x001BAC2C File Offset: 0x001B8E2C
	public void Save(string _filename)
	{
		try
		{
			using (Stream stream = SdFile.Open(_filename, FileMode.Create))
			{
				using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(false))
				{
					pooledBinaryWriter.SetBaseStream(stream);
					this.Write(pooledBinaryWriter);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Failed to save " + _filename, "Engine.Prefabs", new SdtdErrorCodes?(SdtdErrorCodes.FileWriteError));
		}
	}

	// Token: 0x060045AB RID: 17835 RVA: 0x001BACC0 File Offset: 0x001B8EC0
	[PublicizedFrom(EAccessModifier.Private)]
	public void Write(BinaryWriter _bw)
	{
		_bw.Write(2);
		int num = ((this.data != null) ? this.data.Length : 0);
		_bw.Write(num);
		if (num > 0)
		{
			_bw.Write(this.data, 0, num);
		}
	}

	// Token: 0x0400383B RID: 14395
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cSaveVersion = 2;

	// Token: 0x0400383C RID: 14396
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i size;

	// Token: 0x0400383D RID: 14397
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;
}
