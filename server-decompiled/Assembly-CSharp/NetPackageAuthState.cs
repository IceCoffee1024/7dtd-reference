using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x020007B9 RID: 1977
[Preserve]
public class NetPackageAuthState : NetPackage
{
	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06003ADE RID: 15070 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool FlushQueue
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x06003ADF RID: 15071 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedBeforeAuth
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003AE1 RID: 15073 RVA: 0x0017DB5C File Offset: 0x0017BD5C
	public NetPackageAuthState Setup(string _authStateKey)
	{
		this.stateKey = _authStateKey ?? "";
		return this;
	}

	// Token: 0x06003AE2 RID: 15074 RVA: 0x0017DB6F File Offset: 0x0017BD6F
	public override void read(PooledBinaryReader _reader)
	{
		this.stateKey = _reader.ReadString();
	}

	// Token: 0x06003AE3 RID: 15075 RVA: 0x0017DB7D File Offset: 0x0017BD7D
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.stateKey);
	}

	// Token: 0x06003AE4 RID: 15076 RVA: 0x0017DB94 File Offset: 0x0017BD94
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsConnected)
		{
			Log.Out("Login: " + this.stateKey);
			if (!string.IsNullOrEmpty(this.stateKey))
			{
				string text = Localization.Get(this.stateKey, false, null);
				string text2 = text;
				object platformDisplayName = PlatformManager.NativePlatform.PlatformDisplayName;
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				text = string.Format(text2, platformDisplayName, (crossplatformPlatform != null) ? crossplatformPlatform.PlatformDisplayName : null);
				XUiC_ProgressWindow.SetText(LocalPlayerUI.primaryUI, text, true);
			}
		}
	}

	// Token: 0x04002FF9 RID: 12281
	[PublicizedFrom(EAccessModifier.Private)]
	public string stateKey;
}
