using System;
using System.IO;

namespace Platform.XBL.Save.MasterFileTable.Latest
{
	// Token: 0x02001CEC RID: 7404
	public sealed class ContainerData : IDisposable, IMigratable
	{
		// Token: 0x17001BCE RID: 7118
		// (get) Token: 0x0600DB0A RID: 56074 RVA: 0x004E6C13 File Offset: 0x004E4E13
		// (set) Token: 0x0600DB0B RID: 56075 RVA: 0x004E6C1B File Offset: 0x004E4E1B
		public ushort Version
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = 6;

		// Token: 0x17001BCF RID: 7119
		// (get) Token: 0x0600DB0C RID: 56076 RVA: 0x004E6C24 File Offset: 0x004E4E24
		// (set) Token: 0x0600DB0D RID: 56077 RVA: 0x004E6C2C File Offset: 0x004E4E2C
		public byte[] FutureData
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = Array.Empty<byte>();

		// Token: 0x17001BD0 RID: 7120
		// (get) Token: 0x0600DB0E RID: 56078 RVA: 0x004E6C35 File Offset: 0x004E4E35
		// (set) Token: 0x0600DB0F RID: 56079 RVA: 0x004E6C3D File Offset: 0x004E4E3D
		public Node RootNode
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Node
		{
			Attributes = NodeAttributes.Directory
		};

		// Token: 0x0600DB10 RID: 56080 RVA: 0x004E6C48 File Offset: 0x004E4E48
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

		// Token: 0x0600DB11 RID: 56081 RVA: 0x004E6CD8 File Offset: 0x004E4ED8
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

		// Token: 0x0600DB12 RID: 56082 RVA: 0x004E6D81 File Offset: 0x004E4F81
		public void Dispose()
		{
			Node rootNode = this.RootNode;
			if (rootNode != null)
			{
				rootNode.Dispose();
			}
			this.RootNode = null;
		}

		// Token: 0x0400A664 RID: 42596
		public const ushort VERSION = 6;
	}
}
