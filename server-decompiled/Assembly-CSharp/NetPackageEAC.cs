using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020007D8 RID: 2008
[Preserve]
public class NetPackageEAC : NetPackage
{
	// Token: 0x1700064F RID: 1615
	// (get) Token: 0x06003B8B RID: 15243 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003B8C RID: 15244 RVA: 0x001801DD File Offset: 0x0017E3DD
	public NetPackageEAC Setup(int _size, byte[] _data)
	{
		this.data = new byte[_size];
		Array.Copy(_data, this.data, _size);
		return this;
	}

	// Token: 0x06003B8D RID: 15245 RVA: 0x001801FC File Offset: 0x0017E3FC
	public override void read(PooledBinaryReader _reader)
	{
		int num = _reader.ReadInt32();
		this.data = new byte[num];
		for (int i = 0; i < this.data.Length; i++)
		{
			this.data[i] = _reader.ReadByte();
		}
	}

	// Token: 0x06003B8E RID: 15246 RVA: 0x00180240 File Offset: 0x0017E440
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.data.Length);
		for (int i = 0; i < this.data.Length; i++)
		{
			_writer.Write(this.data[i]);
		}
	}

	// Token: 0x06003B8F RID: 15247 RVA: 0x00180284 File Offset: 0x0017E484
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			IAntiCheatServer antiCheatServer = PlatformManager.MultiPlatform.AntiCheatServer;
			if (antiCheatServer == null)
			{
				return;
			}
			antiCheatServer.HandleMessageFromClient(base.Sender, this.data);
			return;
		}
		else
		{
			IAntiCheatClient antiCheatClient = PlatformManager.MultiPlatform.AntiCheatClient;
			if (antiCheatClient == null)
			{
				return;
			}
			antiCheatClient.HandleMessageFromServer(this.data);
			return;
		}
	}

	// Token: 0x04003073 RID: 12403
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] data;
}
