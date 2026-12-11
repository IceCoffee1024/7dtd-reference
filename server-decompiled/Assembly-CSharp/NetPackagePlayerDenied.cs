using System;
using UnityEngine.Scripting;

// Token: 0x0200082D RID: 2093
[Preserve]
public class NetPackagePlayerDenied : NetPackage
{
	// Token: 0x17000685 RID: 1669
	// (get) Token: 0x06003D39 RID: 15673 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool FlushQueue
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000686 RID: 1670
	// (get) Token: 0x06003D3A RID: 15674 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003D3B RID: 15675 RVA: 0x00186CC6 File Offset: 0x00184EC6
	public NetPackagePlayerDenied Setup(GameUtils.KickPlayerData _kickData)
	{
		this.kickData = _kickData;
		return this;
	}

	// Token: 0x06003D3C RID: 15676 RVA: 0x00186CD0 File Offset: 0x00184ED0
	public override void read(PooledBinaryReader _reader)
	{
		this.kickData.reason = (GameUtils.EKickReason)_reader.ReadInt32();
		this.kickData.apiResponseEnum = _reader.ReadInt32();
		this.kickData.banUntil = DateTime.FromBinary(_reader.ReadInt64());
		this.kickData.customReason = _reader.ReadString();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			ThreadManager.AddSingleTaskMainThread("PlayerDenied.ProcessPackage", delegate(object _taskInfo)
			{
				this.ProcessPackage(GameManager.Instance.World, GameManager.Instance);
			}, null);
		}
	}

	// Token: 0x06003D3D RID: 15677 RVA: 0x00186D4C File Offset: 0x00184F4C
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((int)this.kickData.reason);
		_writer.Write(this.kickData.apiResponseEnum);
		_writer.Write(this.kickData.banUntil.ToBinary());
		_writer.Write(this.kickData.customReason);
	}

	// Token: 0x06003D3E RID: 15678 RVA: 0x00186DA9 File Offset: 0x00184FA9
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!this.processed)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.Disconnect();
			_callbacks.ShowMessagePlayerDenied(this.kickData);
			this.processed = true;
		}
	}

	// Token: 0x17000687 RID: 1671
	// (get) Token: 0x06003D3F RID: 15679 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x040031D0 RID: 12752
	public GameUtils.KickPlayerData kickData;

	// Token: 0x040031D1 RID: 12753
	[PublicizedFrom(EAccessModifier.Private)]
	public bool processed;
}
