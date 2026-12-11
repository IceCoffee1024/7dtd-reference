using System;
using UnityEngine.Networking;

// Token: 0x02000891 RID: 2193
public interface INetworkClient
{
	// Token: 0x06003F43 RID: 16195
	void Update();

	// Token: 0x06003F44 RID: 16196
	void LateUpdate();

	// Token: 0x06003F45 RID: 16197
	void Connect(GameServerInfo _gsi);

	// Token: 0x06003F46 RID: 16198
	void Disconnect();

	// Token: 0x06003F47 RID: 16199
	NetworkError SendData(int _channel, ArrayListMP<byte> _data);

	// Token: 0x06003F48 RID: 16200
	void SetLatencySimulation(bool _enable, int _min, int _max);

	// Token: 0x06003F49 RID: 16201
	void SetPacketLossSimulation(bool _enable, int _chance);

	// Token: 0x06003F4A RID: 16202
	void EnableStatistics();

	// Token: 0x06003F4B RID: 16203
	void DisableStatistics();

	// Token: 0x06003F4C RID: 16204
	string PrintNetworkStatistics();

	// Token: 0x06003F4D RID: 16205
	void ResetNetworkStatistics();
}
