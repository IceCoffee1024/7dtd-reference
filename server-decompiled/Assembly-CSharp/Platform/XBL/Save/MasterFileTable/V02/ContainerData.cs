using System;

namespace Platform.XBL.Save.MasterFileTable.V02
{
	// Token: 0x02001CE7 RID: 7399
	public sealed class ContainerData : IDisposable, IMigratable
	{
		// Token: 0x17001BC5 RID: 7109
		// (get) Token: 0x0600DAD1 RID: 56017 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		public ushort Version
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17001BC6 RID: 7110
		// (get) Token: 0x0600DAD2 RID: 56018 RVA: 0x004E5D6A File Offset: 0x004E3F6A
		// (set) Token: 0x0600DAD3 RID: 56019 RVA: 0x004E5D72 File Offset: 0x004E3F72
		public Node RootNode
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Node();

		// Token: 0x0600DAD4 RID: 56020 RVA: 0x004E5D7B File Offset: 0x004E3F7B
		public void Write(PooledBinaryWriter writer)
		{
			writer.Write(2);
			this.RootNode.Write(writer);
		}

		// Token: 0x0600DAD5 RID: 56021 RVA: 0x004E5D90 File Offset: 0x004E3F90
		public void Read(PooledBinaryReader reader)
		{
			reader.ReadUInt16();
			this.RootNode.Read(reader);
		}

		// Token: 0x0600DAD6 RID: 56022 RVA: 0x004E5DA5 File Offset: 0x004E3FA5
		public void Dispose()
		{
			Node rootNode = this.RootNode;
			if (rootNode != null)
			{
				rootNode.Dispose();
			}
			this.RootNode = null;
		}

		// Token: 0x0400A64B RID: 42571
		public const ushort VERSION = 2;
	}
}
