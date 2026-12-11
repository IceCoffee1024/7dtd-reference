using System;
using System.Text;
using LiteNetLib;

// Token: 0x02000897 RID: 2199
public static class NetworkCommonLiteNetLib
{
	// Token: 0x06003F79 RID: 16249 RVA: 0x001901FD File Offset: 0x0018E3FD
	public static bool InitConfig(NetManager _manager)
	{
		_manager.UnsyncedEvents = true;
		_manager.UnsyncedDeliveryEvent = true;
		_manager.UnsyncedReceiveEvent = true;
		_manager.AutoRecycle = true;
		_manager.DisconnectOnUnreachable = true;
		if (GameManager.IsDedicatedServer)
		{
			_manager.UseNativeSockets = true;
		}
		return true;
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x00190234 File Offset: 0x0018E434
	public static byte[] CreateRejectMessage(string _customText)
	{
		int byteCount = Encoding.UTF8.GetByteCount(_customText);
		byte[] array = new byte[2 + byteCount];
		array[0] = byte.MaxValue;
		array[1] = (byte)Encoding.UTF8.GetBytes(_customText, 0, _customText.Length, array, 2);
		return array;
	}

	// Token: 0x0400336C RID: 13164
	public const int PORT_OFFSET = 2;

	// Token: 0x0400336D RID: 13165
	public const int MTU_OVERRIDE = 1024;

	// Token: 0x0400336E RID: 13166
	public const byte ChallengePackageChannelId = 202;

	// Token: 0x02000898 RID: 2200
	public enum EAdditionalDisconnectCause : byte
	{
		// Token: 0x04003370 RID: 13168
		InvalidPassword,
		// Token: 0x04003371 RID: 13169
		RateLimit,
		// Token: 0x04003372 RID: 13170
		PendingConnection,
		// Token: 0x04003373 RID: 13171
		ServerShutdown,
		// Token: 0x04003374 RID: 13172
		ClientSideDisconnect,
		// Token: 0x04003375 RID: 13173
		Other = 255
	}
}
