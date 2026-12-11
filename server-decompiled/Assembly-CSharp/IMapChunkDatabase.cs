using System;
using System.Collections.Generic;
using System.ComponentModel;
using Platform;

// Token: 0x02000B6A RID: 2922
public interface IMapChunkDatabase
{
	// Token: 0x0600581E RID: 22558
	void Clear();

	// Token: 0x0600581F RID: 22559
	ushort[] GetMapColors(long _chunkKey);

	// Token: 0x06005820 RID: 22560 RVA: 0x0021DFEC File Offset: 0x0021C1EC
	void Add(Vector3i _chunkPos, World _world)
	{
		int num = (_world.IsEditor() ? 7 : 4);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				Chunk chunk = (Chunk)_world.GetChunkSync(_chunkPos.x + i, _chunkPos.z + j);
				if (chunk != null && !chunk.NeedsDecoration)
				{
					this.Add(_chunkPos.x + i, _chunkPos.z + j, chunk.GetMapColors());
				}
			}
		}
	}

	// Token: 0x06005821 RID: 22561
	void Add(int _chunkX, int _chunkZ, ushort[] _mapColors);

	// Token: 0x06005822 RID: 22562
	void Add(List<int> _chunks, List<ushort[]> _mapPieces);

	// Token: 0x06005823 RID: 22563
	bool Contains(long _chunkKey);

	// Token: 0x06005824 RID: 22564
	bool IsNetworkDataAvail();

	// Token: 0x06005825 RID: 22565
	void ResetNetworkDataAvail();

	// Token: 0x06005826 RID: 22566
	NetPackage GetMapChunkPackagesToSend();

	// Token: 0x06005827 RID: 22567
	void LoadAsync(ThreadManager.TaskInfo _taskInfo);

	// Token: 0x06005828 RID: 22568
	void SaveAsync(ThreadManager.TaskInfo _taskInfo);

	// Token: 0x06005829 RID: 22569
	void SetClientMapMiddlePosition(Vector2i _pos);

	// Token: 0x0600582A RID: 22570 RVA: 0x0021E068 File Offset: 0x0021C268
	public static bool TryCreateOrLoad(int _entityId, out IMapChunkDatabase _mapDatabase, Func<IMapChunkDatabase.DirectoryPlayerId> _parameterSupplier)
	{
		if ((DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5).IsCurrent())
		{
			bool flag;
			if (_entityId != -1 && GameManager.Instance)
			{
				World world = GameManager.Instance.World;
				if (world == null)
				{
					flag = false;
				}
				else
				{
					EntityPlayerLocal primaryPlayer = world.GetPrimaryPlayer();
					int? num = ((primaryPlayer != null) ? new int?(primaryPlayer.entityId) : null);
					flag = (num.GetValueOrDefault() == _entityId) & (num != null);
				}
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				_mapDatabase = null;
				return false;
			}
		}
		MapChunkDatabaseType value = LaunchPrefs.MapChunkDatabase.Value;
		IMapChunkDatabase mapChunkDatabase;
		if (value != MapChunkDatabaseType.Fixed)
		{
			if (value != MapChunkDatabaseType.Region)
			{
				throw new InvalidEnumArgumentException(string.Format("Unknown {0}: {1}", "MapChunkDatabaseType", LaunchPrefs.MapChunkDatabase.Value));
			}
			mapChunkDatabase = new MapChunkDatabaseByRegion(_entityId);
		}
		else
		{
			mapChunkDatabase = new MapChunkDatabase(_entityId);
		}
		IMapChunkDatabase mapChunkDatabase2 = mapChunkDatabase;
		IMapChunkDatabase.DirectoryPlayerId directoryPlayerId = _parameterSupplier();
		ThreadManager.AddSingleTask(new ThreadManager.TaskFunctionDelegate(mapChunkDatabase2.LoadAsync), directoryPlayerId, null, true);
		_mapDatabase = mapChunkDatabase2;
		return true;
	}

	// Token: 0x0600582B RID: 22571 RVA: 0x0021E150 File Offset: 0x0021C350
	public static int ToChunkDBKey(long _worldChunkKey)
	{
		return IMapChunkDatabase.ToChunkDBKey(WorldChunkCache.extractX(_worldChunkKey), WorldChunkCache.extractZ(_worldChunkKey));
	}

	// Token: 0x0600582C RID: 22572 RVA: 0x0021E163 File Offset: 0x0021C363
	public static int ToChunkDBKey(int _chunkX, int _chunkZ)
	{
		return ((_chunkZ & 65535) << 16) | (_chunkX & 65535);
	}

	// Token: 0x0600582D RID: 22573 RVA: 0x0021E177 File Offset: 0x0021C377
	public static void FromChunkDBKey(int _chunkDBKey, out int _chunkX, out int _chunkZ)
	{
		_chunkX = _chunkDBKey & 65535;
		if (_chunkX > 32767)
		{
			_chunkX |= -65536;
		}
		_chunkZ = (_chunkDBKey >> 16) & 65535;
		if (_chunkZ > 32767)
		{
			_chunkZ |= -65536;
		}
	}

	// Token: 0x02000B6B RID: 2923
	public class DirectoryPlayerId
	{
		// Token: 0x0600582E RID: 22574 RVA: 0x0021E1B4 File Offset: 0x0021C3B4
		public DirectoryPlayerId(string _dir, string _file)
		{
			this.file = _file;
			this.dir = _dir;
		}

		// Token: 0x0400443C RID: 17468
		public string file;

		// Token: 0x0400443D RID: 17469
		public string dir;
	}
}
