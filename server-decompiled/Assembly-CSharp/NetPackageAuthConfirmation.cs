using System;
using UnityEngine.Scripting;

// Token: 0x020007B8 RID: 1976
[Preserve]
public class NetPackageAuthConfirmation : NetPackage
{
	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06003AD7 RID: 15063 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool FlushQueue
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x06003AD8 RID: 15064 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003AD9 RID: 15065 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackageAuthConfirmation Setup()
	{
		return this;
	}

	// Token: 0x06003ADA RID: 15066 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _reader)
	{
	}

	// Token: 0x06003ADB RID: 15067 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
	}

	// Token: 0x06003ADC RID: 15068 RVA: 0x0017DB1C File Offset: 0x0017BD1C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			AuthFinalizer.Instance.ReplyReceived(base.Sender);
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsConnected)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageAuthConfirmation>().Setup(), false);
		}
	}
}
