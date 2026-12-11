using System;
using UnityEngine.Networking;

// Token: 0x02000892 RID: 2194
public interface INetworkServer
{
	// Token: 0x06003F4E RID: 16206
	void Update();

	// Token: 0x06003F4F RID: 16207
	void LateUpdate();

	// Token: 0x06003F50 RID: 16208
	NetworkConnectionError StartServer(int _basePort, string _password);

	// Token: 0x06003F51 RID: 16209
	void SetServerPassword(string _password);

	// Token: 0x06003F52 RID: 16210
	void StopServer();

	// Token: 0x06003F53 RID: 16211
	void DropClient(ClientInfo _clientInfo, bool _clientDisconnect);

	// Token: 0x06003F54 RID: 16212
	NetworkError SendData(ClientInfo _clientInfo, int _channel, ArrayListMP<byte> _data, bool reliableDelivery = true);

	// Token: 0x06003F55 RID: 16213
	string GetIP(ClientInfo _cInfo);

	// Token: 0x06003F56 RID: 16214
	int GetPing(ClientInfo _cInfo);

	// Token: 0x06003F57 RID: 16215
	string GetServerPorts(int _basePort);

	// Token: 0x06003F58 RID: 16216
	void SetLatencySimulation(bool _enable, int _min, int _max);

	// Token: 0x06003F59 RID: 16217
	void SetPacketLossSimulation(bool _enable, int _chance);

	// Token: 0x06003F5A RID: 16218
	void EnableStatistics();

	// Token: 0x06003F5B RID: 16219
	void DisableStatistics();

	// Token: 0x06003F5C RID: 16220
	string PrintNetworkStatistics();

	// Token: 0x06003F5D RID: 16221
	void ResetNetworkStatistics();

	// Token: 0x06003F5E RID: 16222
	int GetMaximumPacketSize(ClientInfo _cInfo, bool reliable = false);

	// Token: 0x06003F5F RID: 16223
	int GetBadPacketCount(ClientInfo _cInfo);
}
