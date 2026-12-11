using System;

namespace Platform.XBL.Save.MasterFileTable.V03
{
	// Token: 0x02001CE4 RID: 7396
	public sealed class ContainerData : IDisposable, IMigratable
	{
		// Token: 0x17001BC0 RID: 7104
		// (get) Token: 0x0600DAB4 RID: 55988 RVA: 0x0004700E File Offset: 0x0004520E
		public ushort Version
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x0600DAB5 RID: 55989 RVA: 0x004E5462 File Offset: 0x004E3662
		// (set) Token: 0x0600DAB6 RID: 55990 RVA: 0x004E546A File Offset: 0x004E366A
		public Node RootNode
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Node
		{
			Attributes = NodeAttributes.Directory
		};

		// Token: 0x0600DAB7 RID: 55991 RVA: 0x004E5473 File Offset: 0x004E3673
		public void Write(PooledBinaryWriter writer)
		{
			this.RootNode.Attributes = NodeAttributes.Directory;
			writer.Write(3);
			this.RootNode.Write(writer);
		}

		// Token: 0x0600DAB8 RID: 55992 RVA: 0x004E5494 File Offset: 0x004E3694
		public void Read(PooledBinaryReader reader)
		{
			reader.ReadUInt16();
			this.RootNode.Read(reader);
			this.RootNode.Attributes = NodeAttributes.Directory;
		}

		// Token: 0x0600DAB9 RID: 55993 RVA: 0x004E54B5 File Offset: 0x004E36B5
		public void Dispose()
		{
			Node rootNode = this.RootNode;
			if (rootNode != null)
			{
				rootNode.Dispose();
			}
			this.RootNode = null;
		}

		// Token: 0x0400A63D RID: 42557
		public const ushort VERSION = 3;
	}
}
