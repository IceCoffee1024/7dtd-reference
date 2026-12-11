using System;
using Unity.Burst;
using Unity.Collections;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001782 RID: 6018
	[BurstCompile(CompileSynchronously = true)]
	public struct PathNodePool
	{
		// Token: 0x0600BADE RID: 47838 RVA: 0x0044FE98 File Offset: 0x0044E098
		public PathNodePool(int _size)
		{
			this.pool = new NativeList<PathNode>(_size, Allocator.Persistent);
			PathNode pathNode = default(PathNode);
			this.pool.AddReplicate(in pathNode, _size);
			this.free = 0;
		}

		// Token: 0x0600BADF RID: 47839 RVA: 0x0044FED4 File Offset: 0x0044E0D4
		public void Init(int _size)
		{
			this.pool = new NativeList<PathNode>(_size, Allocator.Persistent);
			PathNode pathNode = default(PathNode);
			this.pool.AddReplicate(in pathNode, _size);
			this.free = 0;
		}

		// Token: 0x0600BAE0 RID: 47840 RVA: 0x0044FF10 File Offset: 0x0044E110
		public int Alloc()
		{
			int length = this.pool.Length;
			if (this.free >= length)
			{
				this.pool.ResizeUninitialized(length + 10000);
			}
			int num = this.free;
			this.free = num + 1;
			return num;
		}

		// Token: 0x0600BAE1 RID: 47841 RVA: 0x0044FF55 File Offset: 0x0044E155
		public void ReturnAll()
		{
			this.free = 0;
		}

		// Token: 0x0600BAE2 RID: 47842 RVA: 0x0044FF5E File Offset: 0x0044E15E
		public void Node(int _index, out PathNode _node)
		{
			_node = this.pool[_index];
		}

		// Token: 0x0600BAE3 RID: 47843 RVA: 0x0044FF72 File Offset: 0x0044E172
		public ref PathNode Node(int _index)
		{
			return this.pool.ElementAt(_index);
		}

		// Token: 0x0600BAE4 RID: 47844 RVA: 0x0044FF80 File Offset: 0x0044E180
		public void Cleanup()
		{
			this.pool.Dispose();
		}

		// Token: 0x0600BAE5 RID: 47845 RVA: 0x0044FF8D File Offset: 0x0044E18D
		public void LogStats()
		{
			Log.Out(string.Format("PathNodePool: Capacity={0}, Allocated={1}, Free={2}", this.pool.Capacity, this.pool.Length, this.free));
		}

		// Token: 0x04008B91 RID: 35729
		[PublicizedFrom(EAccessModifier.Private)]
		public NativeList<PathNode> pool;

		// Token: 0x04008B92 RID: 35730
		[PublicizedFrom(EAccessModifier.Private)]
		public int free;
	}
}
