using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using LiteNetLib;
using UnityEngine.Networking;

// Token: 0x02000899 RID: 2201
public class NetworkServerLiteNetLib : INetworkServer
{
	// Token: 0x06003F7B RID: 16251 RVA: 0x00190277 File Offset: 0x0018E477
	public NetworkServerLiteNetLib(IProtocolManagerProtocolInterface _protoManager)
	{
		this.protoManager = _protoManager;
	}

	// Token: 0x06003F7C RID: 16252 RVA: 0x0019029C File Offset: 0x0018E49C
	public void Update()
	{
		ClientInfo clientInfo;
		do
		{
			clientInfo = null;
			List<ClientInfo> list = this.dropClientsQueue;
			lock (list)
			{
				int num = this.dropClientsQueue.Count - 1;
				if (num >= 0)
				{
					clientInfo = this.dropClientsQueue[num];
					this.dropClientsQueue.RemoveAt(num);
				}
			}
			if (clientInfo != null)
			{
				this.DropClient(clientInfo, false);
			}
		}
		while (clientInfo != null);
		NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer liteNetLibAuthWrapperServer = this.authWrapper;
		if (liteNetLibAuthWrapperServer == null)
		{
			return;
		}
		liteNetLibAuthWrapperServer.Update();
	}

	// Token: 0x06003F7D RID: 16253 RVA: 0x000027FC File Offset: 0x000009FC
	public void LateUpdate()
	{
	}

	// Token: 0x06003F7E RID: 16254 RVA: 0x00190324 File Offset: 0x0018E524
	public NetworkConnectionError StartServer(int _basePort, string _password)
	{
		this.serverPassword = (string.IsNullOrEmpty(_password) ? "" : _password);
		EventBasedNetListener eventBasedNetListener = new EventBasedNetListener();
		this.server = new NetManager(eventBasedNetListener, null, true);
		this.authWrapper = new NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer(this);
		NetworkCommonLiteNetLib.InitConfig(this.server);
		eventBasedNetListener.ConnectionRequestEvent += this.authWrapper.ConnectionRequestCheck;
		eventBasedNetListener.PeerConnectedEvent += this.authWrapper.OnPeerConnectedEvent;
		eventBasedNetListener.PeerDisconnectedEvent += this.authWrapper.OnPeerDisconnectedEvent;
		eventBasedNetListener.NetworkReceiveEvent += this.authWrapper.OnNetworkReceiveEvent;
		eventBasedNetListener.NetworkErrorEvent += delegate(IPEndPoint _endpoint, SocketError _code)
		{
			Log.Error(string.Format("NET: LiteNetLib: Network error: {0}", _code));
		};
		if (this.server.Start(_basePort + 2))
		{
			Log.Out("NET: LiteNetLib server started");
			return NetworkConnectionError.NoError;
		}
		Log.Out("NET: LiteNetLib server could not be started");
		return NetworkConnectionError.CreateSocketOrThreadFailure;
	}

	// Token: 0x06003F7F RID: 16255 RVA: 0x0019041C File Offset: 0x0018E61C
	public void SetServerPassword(string _password)
	{
		this.serverPassword = _password ?? "";
	}

	// Token: 0x06003F80 RID: 16256 RVA: 0x00190430 File Offset: 0x0018E630
	public void StopServer()
	{
		NetManager netManager = this.server;
		if (netManager != null && netManager.IsRunning)
		{
			List<NetPeer> list = new List<NetPeer>();
			this.server.GetPeersNonAlloc(list, ConnectionState.Any);
			for (int i = 0; i < list.Count; i++)
			{
				this.server.DisconnectPeer(list[i], NetworkServerLiteNetLib.disconnectServerShutdown);
			}
			this.server.Stop();
			this.server = null;
			this.authWrapper = null;
		}
		Log.Out("NET: LiteNetLib server stopped");
	}

	// Token: 0x06003F81 RID: 16257 RVA: 0x001904B0 File Offset: 0x0018E6B0
	public void DropClient(ClientInfo _clientInfo, bool _clientDisconnect)
	{
		this.OnPlayerDisconnected(_clientInfo.litenetPeerConnectId);
		NetPeer peerByConnectId = this.GetPeerByConnectId(_clientInfo.litenetPeerConnectId);
		if (peerByConnectId != null)
		{
			this.server.DisconnectPeer(peerByConnectId, NetworkServerLiteNetLib.disconnectFromClientSide);
		}
	}

	// Token: 0x06003F82 RID: 16258 RVA: 0x001904EC File Offset: 0x0018E6EC
	public NetworkError SendData(ClientInfo _cInfo, int _channel, ArrayListMP<byte> _data, bool _reliableDelivery = true)
	{
		NetPeer peerByConnectId = this.GetPeerByConnectId(_cInfo.litenetPeerConnectId);
		if (peerByConnectId == null)
		{
			Log.Warning("NET: LiteNetLib: SendData requested for unknown client {0}", new object[] { _cInfo.ToString() });
			List<ClientInfo> list = this.dropClientsQueue;
			lock (list)
			{
				if (!this.dropClientsQueue.Contains(_cInfo))
				{
					this.dropClientsQueue.Add(_cInfo);
				}
			}
			return NetworkError.WrongConnection;
		}
		_data[0] = (byte)_channel;
		if (ConnectionManager.VerboseNetLogging)
		{
			Log.Out("Sending data to peer {2}: ch={0}, size={1}", new object[]
			{
				_channel,
				_data.Count,
				_cInfo.InternalId.CombinedString
			});
		}
		peerByConnectId.Send(_data.Items, 0, _data.Count, _reliableDelivery ? DeliveryMethod.ReliableOrdered : DeliveryMethod.Unreliable);
		return NetworkError.Ok;
	}

	// Token: 0x06003F83 RID: 16259 RVA: 0x001905CC File Offset: 0x0018E7CC
	[PublicizedFrom(EAccessModifier.Private)]
	public void PeerConnectedEvent(NetPeer _peer)
	{
		Log.Out(string.Format("NET: LiteNetLib: Connect from: {0} / {1}", _peer, _peer.Id));
		ClientInfo clientInfo = new ClientInfo
		{
			litenetPeerConnectId = (long)_peer.Id,
			network = this,
			netConnection = new INetConnection[2]
		};
		for (int i = 0; i < 2; i++)
		{
			clientInfo.netConnection[i] = new NetConnectionSimple(i, clientInfo, null, _peer.Id.ToString(), 1, 0);
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.AddClient(clientInfo);
		SingletonMonoBehaviour<ConnectionManager>.Instance.Net_PlayerConnected(clientInfo);
	}

	// Token: 0x06003F84 RID: 16260 RVA: 0x0019065C File Offset: 0x0018E85C
	[PublicizedFrom(EAccessModifier.Private)]
	public void PeerDisconnectedEvent(NetPeer _peer, DisconnectInfo _info)
	{
		Log.Out(string.Format("NET: LiteNetLib: Client disconnect from: {0} / {1} ({2})", _peer, _peer.Id, _info.Reason.ToStringCached<DisconnectReason>()));
		if (_info.Reason == DisconnectReason.Timeout)
		{
			Log.Out(string.Format("NET: LiteNetLib: TimeSinceLastPacket: {0}", _peer.TimeSinceLastPacket));
		}
		ThreadManager.AddSingleTaskMainThread("PlayerDisconnectLiteNetLib", delegate(object _)
		{
			Log.Out(string.Format("NET: LiteNetLib: MT: Client disconnect from: {0} / {1} ({2})", _peer, _peer.Id, _info.Reason.ToStringCached<DisconnectReason>()));
			this.OnPlayerDisconnected((long)_peer.Id);
		}, null);
	}

	// Token: 0x06003F85 RID: 16261 RVA: 0x00190700 File Offset: 0x0018E900
	[PublicizedFrom(EAccessModifier.Private)]
	public void NetworkReceiveEvent(NetPeer _peer, NetPacketReader _reader, DeliveryMethod _deliveryMethod)
	{
		ClientInfo clientInfo = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForLiteNetPeer((long)_peer.Id);
		if (clientInfo == null)
		{
			Log.Out("NET: LiteNetLib: Received package from an unknown client: " + ((_peer != null) ? _peer.ToString() : null));
			return;
		}
		if (_reader.AvailableBytes == 0)
		{
			string text = "NET: LiteNetLib: Received package with zero size from: ";
			ClientInfo clientInfo2 = clientInfo;
			Log.Out(text + ((clientInfo2 != null) ? clientInfo2.ToString() : null));
			return;
		}
		int availableBytes = _reader.AvailableBytes;
		byte[] array = MemoryPools.poolByte.Alloc(availableBytes);
		_reader.GetBytes(array, availableBytes);
		if (ConnectionManager.VerboseNetLogging)
		{
			Log.Out("Received data from peer {2}: ch={0}, size={1}", new object[]
			{
				array[0],
				availableBytes,
				clientInfo.InternalId.CombinedString
			});
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.Net_DataReceivedServer(clientInfo, (int)array[0], array, availableBytes);
	}

	// Token: 0x06003F86 RID: 16262 RVA: 0x001907D0 File Offset: 0x0018E9D0
	public string GetIP(ClientInfo _cInfo)
	{
		NetPeer peerByConnectId = this.GetPeerByConnectId(_cInfo.litenetPeerConnectId);
		if (peerByConnectId == null)
		{
			Log.Warning("NET: LiteNetLib: IP requested for unknown client {0}", new object[] { _cInfo.ToString() });
			return string.Empty;
		}
		return peerByConnectId.Address.ToString();
	}

	// Token: 0x06003F87 RID: 16263 RVA: 0x00190818 File Offset: 0x0018EA18
	public int GetPing(ClientInfo _cInfo)
	{
		NetPeer peerByConnectId = this.GetPeerByConnectId(_cInfo.litenetPeerConnectId);
		if (peerByConnectId == null)
		{
			Log.Warning("NET: LiteNetLib: Ping requested for unknown client {0}", new object[] { _cInfo.ToString() });
			return -1;
		}
		return peerByConnectId.Ping;
	}

	// Token: 0x06003F88 RID: 16264 RVA: 0x00190858 File Offset: 0x0018EA58
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPlayerDisconnected(long _peerConnectId)
	{
		ClientInfo clientInfo = SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.ForLiteNetPeer(_peerConnectId);
		if (clientInfo != null)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.Net_PlayerDisconnected(clientInfo);
		}
	}

	// Token: 0x06003F89 RID: 16265 RVA: 0x00190884 File Offset: 0x0018EA84
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPeer GetPeerByConnectId(long _connectId)
	{
		if (this.server == null)
		{
			return null;
		}
		List<NetPeer> list = this.getPeersList;
		lock (list)
		{
			this.server.GetPeersNonAlloc(this.getPeersList, ConnectionState.Any);
			for (int i = 0; i < this.getPeersList.Count; i++)
			{
				if ((long)this.getPeersList[i].Id == _connectId)
				{
					return this.getPeersList[i];
				}
			}
		}
		return null;
	}

	// Token: 0x06003F8A RID: 16266 RVA: 0x00190918 File Offset: 0x0018EB18
	public int GetBadPacketCount(ClientInfo _cInfo)
	{
		NetPeer peerByConnectId = this.GetPeerByConnectId(_cInfo.litenetPeerConnectId);
		if (peerByConnectId != null)
		{
			return peerByConnectId.badPacketCount;
		}
		return 0;
	}

	// Token: 0x06003F8B RID: 16267 RVA: 0x00190940 File Offset: 0x0018EB40
	public string GetServerPorts(int _basePort)
	{
		return (_basePort + 2).ToString() + "/UDP";
	}

	// Token: 0x06003F8C RID: 16268 RVA: 0x00190962 File Offset: 0x0018EB62
	public void SetLatencySimulation(bool _enable, int _minLatency, int _maxLatency)
	{
		if (this.server != null)
		{
			this.server.SimulateLatency = _enable;
			this.server.SimulationMinLatency = _minLatency;
			this.server.SimulationMaxLatency = _maxLatency;
		}
	}

	// Token: 0x06003F8D RID: 16269 RVA: 0x00190990 File Offset: 0x0018EB90
	public void SetPacketLossSimulation(bool _enable, int _chance)
	{
		if (this.server != null)
		{
			this.server.SimulatePacketLoss = _enable;
			this.server.SimulationPacketLossChance = _chance;
		}
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x001909B2 File Offset: 0x0018EBB2
	public void EnableStatistics()
	{
		if (this.server != null)
		{
			this.server.EnableStatistics = true;
		}
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x001909C8 File Offset: 0x0018EBC8
	public void DisableStatistics()
	{
		if (this.server != null)
		{
			this.server.EnableStatistics = false;
		}
	}

	// Token: 0x06003F90 RID: 16272 RVA: 0x001909DE File Offset: 0x0018EBDE
	public string PrintNetworkStatistics()
	{
		if (this.server != null)
		{
			return this.server.Statistics.ToString();
		}
		return "no server!";
	}

	// Token: 0x06003F91 RID: 16273 RVA: 0x001909FE File Offset: 0x0018EBFE
	public void ResetNetworkStatistics()
	{
		if (this.server != null)
		{
			this.server.Statistics.Reset();
		}
	}

	// Token: 0x06003F92 RID: 16274 RVA: 0x00190A18 File Offset: 0x0018EC18
	public int GetMaximumPacketSize(ClientInfo _cInfo, bool _reliable = false)
	{
		int num = -1;
		NetPeer peerByConnectId = this.GetPeerByConnectId(_cInfo.litenetPeerConnectId);
		if (peerByConnectId != null)
		{
			num = peerByConnectId.GetMaxSinglePacketSize(_reliable ? DeliveryMethod.ReliableOrdered : DeliveryMethod.Unreliable);
		}
		return num;
	}

	// Token: 0x06003F93 RID: 16275 RVA: 0x00190A48 File Offset: 0x0018EC48
	// Note: this type is marked as 'beforefieldinit'.
	[PublicizedFrom(EAccessModifier.Private)]
	static NetworkServerLiteNetLib()
	{
		byte[] array = new byte[2];
		array[0] = 1;
		NetworkServerLiteNetLib.rejectRateLimit = array;
		byte[] array2 = new byte[2];
		array2[0] = 2;
		NetworkServerLiteNetLib.rejectPendingConnection = array2;
		byte[] array3 = new byte[2];
		array3[0] = 3;
		NetworkServerLiteNetLib.disconnectServerShutdown = array3;
		byte[] array4 = new byte[2];
		array4[0] = 4;
		NetworkServerLiteNetLib.disconnectFromClientSide = array4;
	}

	// Token: 0x04003376 RID: 13174
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] rejectInvalidPassword = new byte[2];

	// Token: 0x04003377 RID: 13175
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] rejectRateLimit;

	// Token: 0x04003378 RID: 13176
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] rejectPendingConnection;

	// Token: 0x04003379 RID: 13177
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] disconnectServerShutdown;

	// Token: 0x0400337A RID: 13178
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] disconnectFromClientSide;

	// Token: 0x0400337B RID: 13179
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IProtocolManagerProtocolInterface protoManager;

	// Token: 0x0400337C RID: 13180
	[PublicizedFrom(EAccessModifier.Private)]
	public string serverPassword;

	// Token: 0x0400337D RID: 13181
	[PublicizedFrom(EAccessModifier.Private)]
	public NetManager server;

	// Token: 0x0400337E RID: 13182
	[PublicizedFrom(EAccessModifier.Private)]
	public NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer authWrapper;

	// Token: 0x0400337F RID: 13183
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<ClientInfo> dropClientsQueue = new List<ClientInfo>();

	// Token: 0x04003380 RID: 13184
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<NetPeer> getPeersList = new List<NetPeer>();

	// Token: 0x0200089A RID: 2202
	[PublicizedFrom(EAccessModifier.Private)]
	public class LiteNetLibAuthWrapperServer
	{
		// Token: 0x06003F94 RID: 16276 RVA: 0x00190A9C File Offset: 0x0018EC9C
		public LiteNetLibAuthWrapperServer(NetworkServerLiteNetLib _owner)
		{
			this.owner = _owner;
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x00190ACC File Offset: 0x0018ECCC
		public void Update()
		{
			DateTime now = DateTime.Now;
			if (now < this.nextStateChecksRun)
			{
				return;
			}
			this.nextStateChecksRun = now + NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.ConnectionStateCheckInterval;
			Dictionary<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState> dictionary = this.authStates;
			lock (dictionary)
			{
				this.clearList.Clear();
				foreach (KeyValuePair<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState> keyValuePair in this.authStates)
				{
					int num;
					NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState lnlauthConnectionState;
					keyValuePair.Deconstruct(out num, out lnlauthConnectionState);
					int num2 = num;
					NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState lnlauthConnectionState2 = lnlauthConnectionState;
					if (lnlauthConnectionState2.State == NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState.EState.Authenticating && !(lnlauthConnectionState2.Age <= NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.MaxDurationInAuthState))
					{
						this.clearList.Add(num2);
					}
				}
				foreach (int num3 in this.clearList)
				{
					this.authStates.Remove(num3);
				}
			}
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x00190BF8 File Offset: 0x0018EDF8
		public void ConnectionRequestCheck(ConnectionRequest _request)
		{
			string text = _request.RemoteEndPoint.Address.ToString();
			DateTime now = DateTime.Now;
			DateTime dateTime;
			this.lastConnectAttemptTimes.TryGetValue(text, out dateTime);
			TimeSpan timeSpan = now - dateTime;
			this.lastConnectAttemptTimes[text] = now;
			if (timeSpan.TotalMilliseconds < 500.0)
			{
				Log.Out("NET: Rejecting connection request from " + text + ": Limiting connect rate from that IP!");
				_request.Reject(NetworkServerLiteNetLib.rejectRateLimit);
				return;
			}
			foreach (ClientInfo clientInfo in SingletonMonoBehaviour<ConnectionManager>.Instance.Clients.List)
			{
				if (!clientInfo.loginDone && clientInfo.ip == text)
				{
					Log.Out("NET: Rejecting connection request from " + text + ": A connection attempt from that IP is currently being processed!");
					_request.Reject(NetworkServerLiteNetLib.rejectPendingConnection);
					return;
				}
			}
			if (_request.Data.GetString() != this.owner.serverPassword)
			{
				_request.Reject(NetworkServerLiteNetLib.rejectInvalidPassword);
				return;
			}
			_request.Accept();
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x00190D28 File Offset: 0x0018EF28
		public void OnPeerConnectedEvent(NetPeer _peer)
		{
			Dictionary<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState> dictionary = this.authStates;
			NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState lnlauthConnectionState;
			lock (dictionary)
			{
				if (this.authStates.TryGetValue(_peer.Id, out lnlauthConnectionState) && ConnectionManager.VerboseNetLogging)
				{
					Log.Out(string.Format("NET: LiteNetLib: New peer {0} with previously used peer id {1}", _peer, _peer.Id));
				}
				lnlauthConnectionState = new NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState();
				this.authStates[_peer.Id] = lnlauthConnectionState;
			}
			byte[] array = new byte[17];
			array[0] = 202;
			lnlauthConnectionState.Challenge.WriteToBuffer(array, 1);
			if (ConnectionManager.VerboseNetLogging)
			{
				Log.Out(string.Format("NET: LiteNetLib: Sending challenge {0} to new peer {1} / {2}", lnlauthConnectionState.Challenge, _peer, _peer.Id));
			}
			_peer.Send(array, 0, array.Length, DeliveryMethod.ReliableOrdered);
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x00190E08 File Offset: 0x0018F008
		public void OnPeerDisconnectedEvent(NetPeer _peer, DisconnectInfo _disconnectInfo)
		{
			Dictionary<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState> dictionary = this.authStates;
			NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState lnlauthConnectionState;
			lock (dictionary)
			{
				if (!this.authStates.TryGetValue(_peer.Id, out lnlauthConnectionState))
				{
					return;
				}
			}
			dictionary = this.authStates;
			lock (dictionary)
			{
				this.authStates.Remove(_peer.Id);
			}
			if (lnlauthConnectionState.State == NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState.EState.Authenticating)
			{
				Log.Out(string.Format("NET: LiteNetLib: Peer disconnected in auth state: {0} / {1}", _peer, _peer.Id));
				return;
			}
			this.owner.PeerDisconnectedEvent(_peer, _disconnectInfo);
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x00190EC8 File Offset: 0x0018F0C8
		public void OnNetworkReceiveEvent(NetPeer _peer, NetPacketReader _reader, byte _channel, DeliveryMethod _deliveryMethod)
		{
			Dictionary<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState> dictionary = this.authStates;
			NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState lnlauthConnectionState;
			lock (dictionary)
			{
				if (!this.authStates.TryGetValue(_peer.Id, out lnlauthConnectionState))
				{
					return;
				}
			}
			if (lnlauthConnectionState.State == NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState.EState.Authenticating)
			{
				int availableBytes = _reader.AvailableBytes;
				if (availableBytes != 17)
				{
					Log.Out(string.Format("NET: LiteNetLib: Received invalid package (length={0}) from an client in auth state: {1} / {2}", availableBytes, _peer, _peer.Id));
					_peer.Disconnect();
					return;
				}
				byte[] array = MemoryPools.poolByte.Alloc(availableBytes);
				_reader.GetBytes(array, availableBytes);
				if (array[0] != 202)
				{
					Log.Out(string.Format("NET: LiteNetLib: Received invalid package (channel={0}) from an client in auth state: {1} / {2}", array[0], _peer, _peer.Id));
					_peer.Disconnect();
					MemoryPools.poolByte.Free(array);
					return;
				}
				byte[] array2 = new byte[16];
				Array.Copy(array, 1, array2, 0, 16);
				Guid guid = new Guid(array2);
				if (guid != lnlauthConnectionState.Challenge)
				{
					Log.Out(string.Format("NET: LiteNetLib: Received invalid challenge {0} from an client in auth state: {1} / {2}", guid, _peer, _peer.Id));
					_peer.Disconnect();
					MemoryPools.poolByte.Free(array);
					return;
				}
				if (ConnectionManager.VerboseNetLogging)
				{
					Log.Out(string.Format("NET: LiteNetLib: Received correct challenge {0} from new peer {1} / {2}, accepting", guid, _peer, _peer.Id));
				}
				lnlauthConnectionState.State = NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState.EState.Connected;
				this.owner.PeerConnectedEvent(_peer);
				MemoryPools.poolByte.Free(array);
				return;
			}
			else
			{
				this.owner.NetworkReceiveEvent(_peer, _reader, _deliveryMethod);
			}
		}

		// Token: 0x04003381 RID: 13185
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly TimeSpan ConnectionStateCheckInterval = TimeSpan.FromSeconds(10.0);

		// Token: 0x04003382 RID: 13186
		[PublicizedFrom(EAccessModifier.Private)]
		public const int ConnectionRateLimitMilliseconds = 500;

		// Token: 0x04003383 RID: 13187
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly TimeSpan MaxDurationInAuthState = new TimeSpan(0, 0, 0, 10);

		// Token: 0x04003384 RID: 13188
		[PublicizedFrom(EAccessModifier.Private)]
		public const int ChallengePackageSize = 17;

		// Token: 0x04003385 RID: 13189
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly NetworkServerLiteNetLib owner;

		// Token: 0x04003386 RID: 13190
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<string, DateTime> lastConnectAttemptTimes = new Dictionary<string, DateTime>();

		// Token: 0x04003387 RID: 13191
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState> authStates = new Dictionary<int, NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState>();

		// Token: 0x04003388 RID: 13192
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<int> clearList = new List<int>();

		// Token: 0x04003389 RID: 13193
		[PublicizedFrom(EAccessModifier.Private)]
		public DateTime nextStateChecksRun;

		// Token: 0x0200089B RID: 2203
		[PublicizedFrom(EAccessModifier.Private)]
		public class LNLAuthConnectionState
		{
			// Token: 0x170006C0 RID: 1728
			// (get) Token: 0x06003F9B RID: 16283 RVA: 0x00191094 File Offset: 0x0018F294
			public TimeSpan Age
			{
				get
				{
					return DateTime.Now - this.StartTime;
				}
			}

			// Token: 0x0400338A RID: 13194
			public NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState.EState State;

			// Token: 0x0400338B RID: 13195
			public readonly Guid Challenge = Guid.NewGuid();

			// Token: 0x0400338C RID: 13196
			public readonly DateTime StartTime = DateTime.Now;

			// Token: 0x0200089C RID: 2204
			public enum EState
			{
				// Token: 0x0400338E RID: 13198
				Authenticating,
				// Token: 0x0400338F RID: 13199
				Connected
			}
		}
	}
}
