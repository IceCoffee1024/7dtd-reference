using System;
using System.IO;

namespace Platform.XBL.Save.MasterFileTable.V05
{
	// Token: 0x02001CDD RID: 7389
	public sealed class ContainerData : IDisposable, IMigratable
	{
		// Token: 0x17001BB3 RID: 7091
		// (get) Token: 0x0600DA65 RID: 55909 RVA: 0x004E3C37 File Offset: 0x004E1E37
		// (set) Token: 0x0600DA66 RID: 55910 RVA: 0x004E3C3F File Offset: 0x004E1E3F
		public ushort Version
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = 5;

		// Token: 0x17001BB4 RID: 7092
		// (get) Token: 0x0600DA67 RID: 55911 RVA: 0x004E3C48 File Offset: 0x004E1E48
		// (set) Token: 0x0600DA68 RID: 55912 RVA: 0x004E3C50 File Offset: 0x004E1E50
		public byte[] FutureData
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = Array.Empty<byte>();

		// Token: 0x17001BB5 RID: 7093
		// (get) Token: 0x0600DA69 RID: 55913 RVA: 0x004E3C59 File Offset: 0x004E1E59
		// (set) Token: 0x0600DA6A RID: 55914 RVA: 0x004E3C61 File Offset: 0x004E1E61
		public Node RootNode
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Node
		{
			Attributes = NodeAttributes.Directory
		};

		// Token: 0x0600DA6B RID: 55915 RVA: 0x004E3C6C File Offset: 0x004E1E6C
		public void Write(PooledBinaryWriter writer)
		{
			this.RootNode.Attributes = NodeAttributes.Directory;
			writer.Write(this.Version);
			int num = 0;
			long position = writer.BaseStream.Position;
			writer.Write(num);
			long position2 = writer.BaseStream.Position;
			writer.Write(this.FutureData);
			long position3 = writer.BaseStream.Position;
			num = (int)(position3 - position2);
			writer.BaseStream.Position = position;
			writer.Write(num);
			writer.BaseStream.Position = position3;
			this.RootNode.Write(writer);
		}

		// Token: 0x0600DA6C RID: 55916 RVA: 0x004E3CFC File Offset: 0x004E1EFC
		public void Read(PooledBinaryReader reader)
		{
			this.Version = reader.ReadUInt16();
			int num = reader.ReadInt32();
			long position = reader.BaseStream.Position;
			long position2 = reader.BaseStream.Position;
			this.FutureData = new byte[(int)((long)num - (position2 - position))];
			int num2;
			if (!reader.TryReadAllBytes(this.FutureData, out num2))
			{
				throw new IOException(string.Format("Expected {0} bytes to be read for future data but only got {1} bytes.", this.FutureData.Length, num2));
			}
			Migrator.ReadMigrate(reader.BaseStream, this.RootNode, "Node", Migrator.s_nodeMigrators);
			this.RootNode.Attributes = NodeAttributes.Directory;
		}

		// Token: 0x0600DA6D RID: 55917 RVA: 0x004E3DA5 File Offset: 0x004E1FA5
		public void Dispose()
		{
			Node rootNode = this.RootNode;
			if (rootNode != null)
			{
				rootNode.Dispose();
			}
			this.RootNode = null;
		}

		// Token: 0x0400A615 RID: 42517
		public const ushort VERSION = 5;
	}
}
