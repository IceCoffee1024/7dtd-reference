using System;
using System.IO;
using System.Text;

namespace SharpEXR
{
	// Token: 0x02001727 RID: 5927
	public class EXRReader : IDisposable, IEXRReader
	{
		// Token: 0x0600B902 RID: 47362 RVA: 0x00447589 File Offset: 0x00445789
		public EXRReader(Stream stream, bool leaveOpen = false)
			: this(new BinaryReader(stream, Encoding.ASCII, leaveOpen))
		{
		}

		// Token: 0x0600B903 RID: 47363 RVA: 0x0044759D File Offset: 0x0044579D
		public EXRReader(BinaryReader reader)
		{
			this.reader = reader;
		}

		// Token: 0x0600B904 RID: 47364 RVA: 0x004475AC File Offset: 0x004457AC
		public byte ReadByte()
		{
			return this.reader.ReadByte();
		}

		// Token: 0x0600B905 RID: 47365 RVA: 0x004475B9 File Offset: 0x004457B9
		public int ReadInt32()
		{
			return this.reader.ReadInt32();
		}

		// Token: 0x0600B906 RID: 47366 RVA: 0x004475C6 File Offset: 0x004457C6
		public uint ReadUInt32()
		{
			return this.reader.ReadUInt32();
		}

		// Token: 0x0600B907 RID: 47367 RVA: 0x004475D3 File Offset: 0x004457D3
		public Half ReadHalf()
		{
			return Half.ToHalf(this.reader.ReadUInt16());
		}

		// Token: 0x0600B908 RID: 47368 RVA: 0x004475E5 File Offset: 0x004457E5
		public float ReadSingle()
		{
			return this.reader.ReadSingle();
		}

		// Token: 0x0600B909 RID: 47369 RVA: 0x004475F2 File Offset: 0x004457F2
		public double ReadDouble()
		{
			return this.reader.ReadDouble();
		}

		// Token: 0x0600B90A RID: 47370 RVA: 0x00447600 File Offset: 0x00445800
		public string ReadNullTerminatedString(int maxLength)
		{
			long position = this.reader.BaseStream.Position;
			StringBuilder stringBuilder = new StringBuilder();
			byte b;
			while ((b = this.reader.ReadByte()) != 0)
			{
				if (this.reader.BaseStream.Position - position > (long)maxLength)
				{
					throw new EXRFormatException("Null terminated string exceeded maximum length of " + maxLength.ToString() + " bytes.");
				}
				stringBuilder.Append((char)b);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600B90B RID: 47371 RVA: 0x00447678 File Offset: 0x00445878
		public string ReadString()
		{
			int num = this.ReadInt32();
			return this.ReadString(num);
		}

		// Token: 0x0600B90C RID: 47372 RVA: 0x00447694 File Offset: 0x00445894
		public string ReadString(int length)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < length; i++)
			{
				stringBuilder.Append((char)this.reader.ReadByte());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600B90D RID: 47373 RVA: 0x004476CB File Offset: 0x004458CB
		public byte[] ReadBytes(int count)
		{
			return this.reader.ReadBytes(count);
		}

		// Token: 0x0600B90E RID: 47374 RVA: 0x004476D9 File Offset: 0x004458D9
		public void CopyBytes(byte[] dest, int offset, int count)
		{
			if (this.reader.BaseStream.Read(dest, offset, count) != count)
			{
				throw new Exception("Less bytes read than expected");
			}
		}

		// Token: 0x0600B90F RID: 47375 RVA: 0x004476FC File Offset: 0x004458FC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B910 RID: 47376 RVA: 0x0044770C File Offset: 0x0044590C
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (disposing)
			{
				try
				{
					this.reader.Dispose();
				}
				catch
				{
				}
			}
			this.disposed = true;
		}

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x0600B911 RID: 47377 RVA: 0x0044774C File Offset: 0x0044594C
		// (set) Token: 0x0600B912 RID: 47378 RVA: 0x0044775F File Offset: 0x0044595F
		public int Position
		{
			get
			{
				return (int)this.reader.BaseStream.Position;
			}
			set
			{
				this.reader.BaseStream.Seek((long)value, SeekOrigin.Begin);
			}
		}

		// Token: 0x04008A4B RID: 35403
		[PublicizedFrom(EAccessModifier.Private)]
		public BinaryReader reader;

		// Token: 0x04008A4C RID: 35404
		[PublicizedFrom(EAccessModifier.Private)]
		public bool disposed;
	}
}
