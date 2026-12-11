using System;

namespace Platform.XBL.Save.MasterFileTable.V04
{
	// Token: 0x02001CE1 RID: 7393
	public sealed class ContainerData : IDisposable, IMigratable
	{
		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x0600DA97 RID: 55959 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public ushort Version
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17001BBC RID: 7100
		// (get) Token: 0x0600DA98 RID: 55960 RVA: 0x004E4B71 File Offset: 0x004E2D71
		// (set) Token: 0x0600DA99 RID: 55961 RVA: 0x004E4B79 File Offset: 0x004E2D79
		public Node RootNode
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Node
		{
			Attributes = NodeAttributes.Directory
		};

		// Token: 0x0600DA9A RID: 55962 RVA: 0x004E4B82 File Offset: 0x004E2D82
		public void Write(PooledBinaryWriter writer)
		{
			this.RootNode.Attributes = NodeAttributes.Directory;
			writer.Write(4);
			this.RootNode.Write(writer);
		}

		// Token: 0x0600DA9B RID: 55963 RVA: 0x004E4BA3 File Offset: 0x004E2DA3
		public void Read(PooledBinaryReader reader)
		{
			reader.ReadUInt16();
			this.RootNode.Read(reader);
			this.RootNode.Attributes = NodeAttributes.Directory;
		}

		// Token: 0x0600DA9C RID: 55964 RVA: 0x004E4BC4 File Offset: 0x004E2DC4
		public void Dispose()
		{
			Node rootNode = this.RootNode;
			if (rootNode != null)
			{
				rootNode.Dispose();
			}
			this.RootNode = null;
		}

		// Token: 0x0400A62F RID: 42543
		public const ushort VERSION = 4;
	}
}
