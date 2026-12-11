using System;

namespace Platform.XBL.Save.MasterFileTable.V01
{
	// Token: 0x02001CE9 RID: 7401
	public sealed class ContainerData : IDisposable, IMigratable
	{
		// Token: 0x17001BC8 RID: 7112
		// (get) Token: 0x0600DAE6 RID: 56038 RVA: 0x0001FF61 File Offset: 0x0001E161
		public ushort Version
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17001BC9 RID: 7113
		// (get) Token: 0x0600DAE7 RID: 56039 RVA: 0x004E63E4 File Offset: 0x004E45E4
		// (set) Token: 0x0600DAE8 RID: 56040 RVA: 0x004E63EC File Offset: 0x004E45EC
		public Node RootNode
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Node();

		// Token: 0x0600DAE9 RID: 56041 RVA: 0x004E63F5 File Offset: 0x004E45F5
		public void Write(PooledBinaryWriter writer)
		{
			writer.Write(1);
			this.RootNode.Write(writer);
		}

		// Token: 0x0600DAEA RID: 56042 RVA: 0x004E640A File Offset: 0x004E460A
		public void Read(PooledBinaryReader reader)
		{
			reader.ReadUInt16();
			this.RootNode.Read(reader);
		}

		// Token: 0x0600DAEB RID: 56043 RVA: 0x004E641F File Offset: 0x004E461F
		public void Dispose()
		{
			Node rootNode = this.RootNode;
			if (rootNode != null)
			{
				rootNode.Dispose();
			}
			this.RootNode = null;
		}

		// Token: 0x0400A654 RID: 42580
		public const ushort VERSION = 1;
	}
}
