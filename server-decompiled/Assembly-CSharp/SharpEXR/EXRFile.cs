using System;
using System.Collections.Generic;
using System.IO;
using SharpEXR.AttributeTypes;

namespace SharpEXR
{
	// Token: 0x02001720 RID: 5920
	public class EXRFile
	{
		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x0600B8B3 RID: 47283 RVA: 0x00445990 File Offset: 0x00443B90
		// (set) Token: 0x0600B8B4 RID: 47284 RVA: 0x00445998 File Offset: 0x00443B98
		public EXRVersion Version
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x0600B8B5 RID: 47285 RVA: 0x004459A1 File Offset: 0x00443BA1
		// (set) Token: 0x0600B8B6 RID: 47286 RVA: 0x004459A9 File Offset: 0x00443BA9
		public List<EXRHeader> Headers
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x0600B8B7 RID: 47287 RVA: 0x004459B2 File Offset: 0x00443BB2
		// (set) Token: 0x0600B8B8 RID: 47288 RVA: 0x004459BA File Offset: 0x00443BBA
		public List<OffsetTable> OffsetTables
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x0600B8B9 RID: 47289 RVA: 0x004459C3 File Offset: 0x00443BC3
		// (set) Token: 0x0600B8BA RID: 47290 RVA: 0x004459CB File Offset: 0x00443BCB
		public List<EXRPart> Parts
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x0600B8BC RID: 47292 RVA: 0x004459D4 File Offset: 0x00443BD4
		public void Read(IEXRReader reader)
		{
			if (reader.ReadInt32() != 20000630)
			{
				throw new EXRFormatException("Invalid or corrupt EXR layout: First four bytes were not 20000630.");
			}
			int num = reader.ReadInt32();
			this.Version = new EXRVersion(num);
			this.Headers = new List<EXRHeader>();
			if (this.Version.IsMultiPart)
			{
				for (;;)
				{
					EXRHeader exrheader = new EXRHeader();
					exrheader.Read(this, reader);
					if (exrheader.IsEmpty)
					{
						break;
					}
					this.Headers.Add(exrheader);
				}
				throw new NotImplementedException("Multi part EXR files are not currently supported");
			}
			if (this.Version.IsSinglePartTiled)
			{
				throw new NotImplementedException("Tiled EXR files are not currently supported");
			}
			EXRHeader exrheader2 = new EXRHeader();
			exrheader2.Read(this, reader);
			this.Headers.Add(exrheader2);
			this.OffsetTables = new List<OffsetTable>();
			foreach (EXRHeader exrheader3 in this.Headers)
			{
				int num2;
				if (this.Version.IsMultiPart)
				{
					num2 = exrheader3.ChunkCount;
				}
				else if (this.Version.IsSinglePartTiled)
				{
					num2 = 0;
				}
				else
				{
					EXRCompression compression = exrheader3.Compression;
					Box2I dataWindow = exrheader3.DataWindow;
					int scanLinesPerBlock = EXRFile.GetScanLinesPerBlock(compression);
					num2 = (int)Math.Ceiling((double)dataWindow.Height / (double)scanLinesPerBlock);
				}
				OffsetTable offsetTable = new OffsetTable(num2);
				offsetTable.Read(reader, num2);
				this.OffsetTables.Add(offsetTable);
			}
		}

		// Token: 0x0600B8BD RID: 47293 RVA: 0x00445B5C File Offset: 0x00443D5C
		public static int GetScanLinesPerBlock(EXRCompression compression)
		{
			switch (compression)
			{
			case EXRCompression.ZIP:
			case EXRCompression.PXR24:
				return 16;
			case EXRCompression.PIZ:
			case EXRCompression.B44:
			case EXRCompression.B44A:
				return 32;
			default:
				return 1;
			}
		}

		// Token: 0x0600B8BE RID: 47294 RVA: 0x00445B84 File Offset: 0x00443D84
		public static int GetBytesPerPixel(ImageDestFormat format)
		{
			switch (format)
			{
			case ImageDestFormat.RGB8:
			case ImageDestFormat.BGR8:
				return 3;
			case ImageDestFormat.RGBA8:
			case ImageDestFormat.PremultipliedRGBA8:
			case ImageDestFormat.BGRA8:
			case ImageDestFormat.PremultipliedBGRA8:
				return 4;
			case ImageDestFormat.RGB16:
			case ImageDestFormat.BGR16:
				return 6;
			case ImageDestFormat.RGBA16:
			case ImageDestFormat.PremultipliedRGBA16:
			case ImageDestFormat.BGRA16:
			case ImageDestFormat.PremultipliedBGRA16:
				return 8;
			case ImageDestFormat.RGB32:
			case ImageDestFormat.BGR32:
				return 12;
			case ImageDestFormat.RGBA32:
			case ImageDestFormat.PremultipliedRGBA32:
			case ImageDestFormat.BGRA32:
			case ImageDestFormat.PremultipliedBGRA32:
				return 16;
			default:
				throw new ArgumentException("Unrecognized destination format", "format");
			}
		}

		// Token: 0x0600B8BF RID: 47295 RVA: 0x00445C00 File Offset: 0x00443E00
		public static int GetBitsPerPixel(ImageDestFormat format)
		{
			switch (format)
			{
			case ImageDestFormat.RGB8:
			case ImageDestFormat.RGBA8:
			case ImageDestFormat.PremultipliedRGBA8:
			case ImageDestFormat.BGR8:
			case ImageDestFormat.BGRA8:
			case ImageDestFormat.PremultipliedBGRA8:
				return 8;
			case ImageDestFormat.RGB16:
			case ImageDestFormat.RGBA16:
			case ImageDestFormat.PremultipliedRGBA16:
			case ImageDestFormat.BGR16:
			case ImageDestFormat.BGRA16:
			case ImageDestFormat.PremultipliedBGRA16:
				return 16;
			case ImageDestFormat.RGB32:
			case ImageDestFormat.RGBA32:
			case ImageDestFormat.PremultipliedRGBA32:
			case ImageDestFormat.BGR32:
			case ImageDestFormat.BGRA32:
			case ImageDestFormat.PremultipliedBGRA32:
				return 32;
			default:
				throw new ArgumentException("Unrecognized destination format", "format");
			}
		}

		// Token: 0x0600B8C0 RID: 47296 RVA: 0x00445C74 File Offset: 0x00443E74
		public static EXRFile FromFile(string file)
		{
			EXRReader exrreader = new EXRReader(new FileStream(file, FileMode.Open, FileAccess.Read), false);
			EXRFile exrfile = EXRFile.FromReader(exrreader);
			exrreader.Dispose();
			return exrfile;
		}

		// Token: 0x0600B8C1 RID: 47297 RVA: 0x00445C9C File Offset: 0x00443E9C
		public static EXRFile FromStream(Stream stream)
		{
			EXRReader exrreader = new EXRReader(new BinaryReader(stream));
			EXRFile exrfile = EXRFile.FromReader(exrreader);
			exrreader.Dispose();
			return exrfile;
		}

		// Token: 0x0600B8C2 RID: 47298 RVA: 0x00445CC4 File Offset: 0x00443EC4
		public static EXRFile FromReader(IEXRReader reader)
		{
			EXRFile exrfile = new EXRFile();
			exrfile.Read(reader);
			exrfile.Parts = new List<EXRPart>();
			for (int i = 0; i < exrfile.Headers.Count; i++)
			{
				EXRPart exrpart = new EXRPart(exrfile.Version, exrfile.Headers[i], exrfile.OffsetTables[i]);
				exrfile.Parts.Add(exrpart);
			}
			return exrfile;
		}
	}
}
