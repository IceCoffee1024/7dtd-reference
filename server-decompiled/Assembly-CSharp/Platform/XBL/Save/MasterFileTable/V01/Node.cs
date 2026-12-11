using System;
using System.Collections.Generic;
using System.Linq;

namespace Platform.XBL.Save.MasterFileTable.V01
{
	// Token: 0x02001CEA RID: 7402
	public sealed class Node : IDisposable
	{
		// Token: 0x17001BCA RID: 7114
		// (get) Token: 0x0600DAED RID: 56045 RVA: 0x004E644C File Offset: 0x004E464C
		// (set) Token: 0x0600DAEE RID: 56046 RVA: 0x004E6454 File Offset: 0x004E4654
		public string Name
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600DAEF RID: 56047 RVA: 0x004E645D File Offset: 0x004E465D
		public Node()
		{
			this.Name = string.Empty;
			this.BlobIds = new List<ulong>();
			this.Children = new SortedDictionary<string, Node>();
			this.Parent = null;
		}

		// Token: 0x0600DAF0 RID: 56048 RVA: 0x004E6490 File Offset: 0x004E4690
		public override string ToString()
		{
			return string.Format("{0}[{1}=\"{2}\", {3}=[{4}], #{5}={6}]", new object[]
			{
				"Node",
				"Name",
				this.Name,
				"BlobIds",
				string.Join(", ", this.BlobIds.Select<ulong, string>(new Func<ulong, string>(SaveContainer.IdToString))),
				"Children",
				this.Children.Count
			});
		}

		// Token: 0x0600DAF1 RID: 56049 RVA: 0x004E6510 File Offset: 0x004E4710
		public void Write(PooledBinaryWriter writer)
		{
			writer.Write(this.Name);
			ushort num = (ushort)this.BlobIds.Count;
			writer.Write(num);
			foreach (ulong num2 in this.BlobIds)
			{
				writer.Write(num2);
			}
			ushort num3 = (ushort)this.Children.Count;
			writer.Write(num3);
			foreach (Node node in this.Children.Values)
			{
				node.Write(writer);
			}
		}

		// Token: 0x0600DAF2 RID: 56050 RVA: 0x004E65E0 File Offset: 0x004E47E0
		public void Read(PooledBinaryReader reader)
		{
			this.Name = reader.ReadString();
			ushort num = reader.ReadUInt16();
			for (int i = 0; i < (int)num; i++)
			{
				ulong num2 = reader.ReadUInt64();
				this.BlobIds.Add(num2);
			}
			ushort num3 = reader.ReadUInt16();
			for (int j = 0; j < (int)num3; j++)
			{
				Node node = new Node();
				node.Read(reader);
				this.Children.Add(node.Name, node);
				node.Parent = this;
			}
		}

		// Token: 0x0600DAF3 RID: 56051 RVA: 0x004E6664 File Offset: 0x004E4864
		public void Dispose()
		{
			foreach (Node node in this.Children.Values)
			{
				node.Dispose();
			}
			this.Children.Clear();
			this.Parent = null;
			this.BlobIds.Clear();
			this.Name = string.Empty;
		}

		// Token: 0x0600DAF4 RID: 56052 RVA: 0x004E66E4 File Offset: 0x004E48E4
		public bool IsDirectory()
		{
			return this.BlobIds.Count == 0;
		}

		// Token: 0x0600DAF5 RID: 56053 RVA: 0x004E66F4 File Offset: 0x004E48F4
		public bool IsFile()
		{
			return this.Children.Count == 0;
		}

		// Token: 0x0600DAF6 RID: 56054 RVA: 0x004E6704 File Offset: 0x004E4904
		public Node GetChildNode(string name)
		{
			Node node;
			if (!this.Children.TryGetValue(name, out node))
			{
				return null;
			}
			return node;
		}

		// Token: 0x0600DAF7 RID: 56055 RVA: 0x004E6724 File Offset: 0x004E4924
		public Node GetOrCreateChildNode(string name)
		{
			Node node;
			if (!this.Children.TryGetValue(name, out node))
			{
				node = new Node
				{
					Name = name
				};
				node.Parent = this;
				this.Children.Add(name, node);
			}
			return node;
		}

		// Token: 0x0400A657 RID: 42583
		public readonly List<ulong> BlobIds;

		// Token: 0x0400A658 RID: 42584
		public readonly SortedDictionary<string, Node> Children;

		// Token: 0x0400A659 RID: 42585
		public Node Parent;
	}
}
