using System;
using System.Collections.Generic;
using Audio;
using UnityEngine;

// Token: 0x02000C14 RID: 3092
public abstract class WorldBase : IBlockAccess, IChunkAccess
{
	// Token: 0x06005D8B RID: 23947
	public abstract IChunk GetChunkSync(int chunkX, int chunkZ);

	// Token: 0x06005D8C RID: 23948
	public abstract IChunk GetChunkSync(long chunkKey);

	// Token: 0x06005D8D RID: 23949 RVA: 0x001B2E4C File Offset: 0x001B104C
	public IChunk GetChunkSync(int chunkX, int chunkY, int chunkZ)
	{
		return IChunkAccess.DefaultGetChunkSync(this, chunkX, chunkY, chunkZ);
	}

	// Token: 0x06005D8E RID: 23950 RVA: 0x001B2E57 File Offset: 0x001B1057
	public IChunk GetChunkSync(Vector2i chunkPos)
	{
		return IChunkAccess.DefaultGetChunkSync(this, chunkPos);
	}

	// Token: 0x06005D8F RID: 23951 RVA: 0x001B2E60 File Offset: 0x001B1060
	public IChunk GetChunkSync(PropRef propRef)
	{
		return IChunkAccess.DefaultGetChunkSync(this, propRef);
	}

	// Token: 0x06005D90 RID: 23952 RVA: 0x001B2E69 File Offset: 0x001B1069
	public IChunk GetChunkSync(BlockValueRef bvRef)
	{
		return IChunkAccess.DefaultGetChunkSync(this, bvRef);
	}

	// Token: 0x06005D91 RID: 23953 RVA: 0x001B2E72 File Offset: 0x001B1072
	public IChunk GetChunkFromWorldPos(int x, int z)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, x, z);
	}

	// Token: 0x06005D92 RID: 23954 RVA: 0x001B2E7C File Offset: 0x001B107C
	public IChunk GetChunkFromWorldPos(int x, int y, int z)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, x, y, z);
	}

	// Token: 0x06005D93 RID: 23955 RVA: 0x001B2E87 File Offset: 0x001B1087
	public IChunk GetChunkFromWorldPos(Vector3i blockPos)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, blockPos);
	}

	// Token: 0x06005D94 RID: 23956 RVA: 0x001B2E90 File Offset: 0x001B1090
	public bool GetChunkFromWorldPos(int x, int z, ref IChunk chunk)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, x, z, ref chunk);
	}

	// Token: 0x06005D95 RID: 23957 RVA: 0x001B2E9B File Offset: 0x001B109B
	public bool GetChunkFromWorldPos(Vector3i blockPos, ref IChunk chunk)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, blockPos, ref chunk);
	}

	// Token: 0x06005D96 RID: 23958
	public abstract void AddFallingBlocks(IList<Vector3i> _list);

	// Token: 0x06005D97 RID: 23959
	public abstract byte GetStability(int worldX, int worldY, int worldZ);

	// Token: 0x06005D98 RID: 23960
	public abstract byte GetStability(Vector3i _pos);

	// Token: 0x06005D99 RID: 23961
	public abstract void SetStability(int worldX, int worldY, int worldZ, byte stab);

	// Token: 0x06005D9A RID: 23962
	public abstract void SetStability(Vector3i _pos, byte stab);

	// Token: 0x06005D9B RID: 23963
	public abstract byte GetHeight(int worldX, int worldZ);

	// Token: 0x06005D9C RID: 23964
	public abstract bool IsWater(int _x, int _y, int _z);

	// Token: 0x06005D9D RID: 23965
	public abstract bool IsWater(Vector3i _pos);

	// Token: 0x06005D9E RID: 23966
	public abstract bool IsWater(Vector3 _pos);

	// Token: 0x06005D9F RID: 23967
	public abstract bool IsAir(int _x, int _y, int _z);

	// Token: 0x06005DA0 RID: 23968
	public abstract IGameManager GetGameManager();

	// Token: 0x06005DA1 RID: 23969
	public abstract Manager GetAudioManager();

	// Token: 0x06005DA2 RID: 23970
	public abstract AIDirector GetAIDirector();

	// Token: 0x06005DA3 RID: 23971
	public abstract void SetBlocksRPC(List<BlockChangeInfo> _blockChangeInfo);

	// Token: 0x06005DA4 RID: 23972 RVA: 0x0024AC00 File Offset: 0x00248E00
	public void SetBlockRPC(BlockChangeInfo _info)
	{
		this.SetBlocksRPC(new List<BlockChangeInfo> { _info });
	}

	// Token: 0x06005DA5 RID: 23973 RVA: 0x0024AC14 File Offset: 0x00248E14
	public void SetBlockRPC(BlockValueRef _bvRef, BlockValue _blockValue)
	{
		this.SetBlockRPC(new BlockChangeInfo(_bvRef, _blockValue, true));
	}

	// Token: 0x06005DA6 RID: 23974 RVA: 0x0024AC24 File Offset: 0x00248E24
	public void SetBlockRPC(BlockValueRef _bvRef, BlockValue _blockValue, sbyte _density)
	{
		this.SetBlockRPC(new BlockChangeInfo(_bvRef, _blockValue, _density));
	}

	// Token: 0x06005DA7 RID: 23975 RVA: 0x0024AC34 File Offset: 0x00248E34
	public void SetBlockRPC(BlockValueRef _bvRef, sbyte _density)
	{
		this.SetBlockRPC(new BlockChangeInfo(_bvRef, _density, false));
	}

	// Token: 0x06005DA8 RID: 23976 RVA: 0x0024AC44 File Offset: 0x00248E44
	public void SetBlockRPC(BlockValueRef _bvRef, BlockValue _blockValue, sbyte _density, int _changingEntityId)
	{
		this.SetBlockRPC(new BlockChangeInfo(_bvRef, _blockValue, _density, _changingEntityId));
	}

	// Token: 0x06005DA9 RID: 23977 RVA: 0x0024AC56 File Offset: 0x00248E56
	public void SetBlockRPC(BlockValueRef _bvRef, BlockValue _blockValue, int _changingEntityId)
	{
		this.SetBlockRPC(new BlockChangeInfo(_bvRef, _blockValue, true, _changingEntityId));
	}

	// Token: 0x06005DAA RID: 23978
	public abstract void SetPropsRPC(List<PropChangeInfo> _propChangeInfo);

	// Token: 0x06005DAB RID: 23979 RVA: 0x0024AC67 File Offset: 0x00248E67
	public void SetPropRPC(PropChangeInfo _change)
	{
		this.SetPropsRPC(new List<PropChangeInfo> { _change });
	}

	// Token: 0x06005DAC RID: 23980
	public abstract BlockValue GetBlock(int _x, int _y, int _z);

	// Token: 0x06005DAD RID: 23981 RVA: 0x001B4190 File Offset: 0x001B2390
	public BlockValue GetBlock(Vector3i pos)
	{
		return IBlockAccess.DefaultGetBlock(this, pos);
	}

	// Token: 0x06005DAE RID: 23982 RVA: 0x001B4199 File Offset: 0x001B2399
	public BlockValue GetBlock(BlockValueRef bvRef)
	{
		return IBlockAccess.DefaultGetBlock(this, bvRef);
	}

	// Token: 0x06005DAF RID: 23983
	public abstract sbyte GetDensity(int _x, int _y, int _z);

	// Token: 0x06005DB0 RID: 23984 RVA: 0x0024AC7B File Offset: 0x00248E7B
	public sbyte GetDensity(Vector3i _blockPos)
	{
		return this.GetDensity(_blockPos.x, _blockPos.y, _blockPos.z);
	}

	// Token: 0x06005DB1 RID: 23985 RVA: 0x0024AC98 File Offset: 0x00248E98
	public sbyte GetDensity(BlockValueRef _bvRef)
	{
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			return 0;
		case BlockValueRefType.Block:
			return this.GetDensity(_bvRef.BlockPosition);
		case BlockValueRefType.Prop:
			return 0;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005DB2 RID: 23986
	public abstract PropValue GetProp(int chunkX, int chunkZ, int propId);

	// Token: 0x06005DB3 RID: 23987
	public abstract PropValue GetProp(long chunkKey, int propId);

	// Token: 0x06005DB4 RID: 23988 RVA: 0x001B4325 File Offset: 0x001B2525
	public PropValue GetProp(Vector2i chunkPos, int propId)
	{
		return IBlockAccess.DefaultGetProp(this, chunkPos, propId);
	}

	// Token: 0x06005DB5 RID: 23989 RVA: 0x001B432F File Offset: 0x001B252F
	public PropValue GetProp(PropRef propRef)
	{
		return IBlockAccess.DefaultGetProp(this, propRef);
	}

	// Token: 0x06005DB6 RID: 23990
	public abstract Entity GetEntity(int _entityId);

	// Token: 0x06005DB7 RID: 23991
	public abstract void ChangeClientEntityIdToServer(int _clientEntityId, int _serverEntityId);

	// Token: 0x06005DB8 RID: 23992
	public abstract bool IsRemote();

	// Token: 0x06005DB9 RID: 23993
	public abstract WorldBlockTicker GetWBT();

	// Token: 0x06005DBA RID: 23994
	public abstract bool IsOpenSkyAbove(int _x, int _y, int _z);

	// Token: 0x06005DBB RID: 23995
	public abstract int GetBlockLightValue(Vector3i blockPos);

	// Token: 0x06005DBC RID: 23996
	public abstract float GetLightBrightness(Vector3i blockPos);

	// Token: 0x06005DBD RID: 23997
	public abstract bool IsEditor();

	// Token: 0x06005DBE RID: 23998
	public abstract TileEntity GetTileEntity(Vector3i _blockPos);

	// Token: 0x06005DBF RID: 23999 RVA: 0x0024ACD8 File Offset: 0x00248ED8
	public TileEntity GetTileEntity(BlockValueRef _bvRef)
	{
		switch (_bvRef.Type)
		{
		case BlockValueRefType.None:
			return null;
		case BlockValueRefType.Block:
			return this.GetTileEntity(_bvRef.BlockPosition);
		case BlockValueRefType.Prop:
			return null;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06005DC0 RID: 24000
	public abstract List<EntityPlayer> GetPlayers();

	// Token: 0x06005DC1 RID: 24001
	public abstract EntityPlayerLocal GetPrimaryPlayer();

	// Token: 0x06005DC2 RID: 24002
	public abstract void AddLocalPlayer(EntityPlayerLocal _localPlayer);

	// Token: 0x06005DC3 RID: 24003
	public abstract void RemoveLocalPlayer(EntityPlayerLocal _localPlayer);

	// Token: 0x06005DC4 RID: 24004
	public abstract List<EntityPlayerLocal> GetLocalPlayers();

	// Token: 0x06005DC5 RID: 24005
	public abstract bool IsLocalPlayer(int _playerId);

	// Token: 0x06005DC6 RID: 24006
	public abstract EntityPlayerLocal GetLocalPlayerFromID(int _playerId);

	// Token: 0x06005DC7 RID: 24007
	public abstract EntityPlayerLocal GetClosestLocalPlayer(Vector3 _position);

	// Token: 0x06005DC8 RID: 24008
	public abstract Vector3 GetVectorToClosestLocalPlayer(Vector3 _position);

	// Token: 0x06005DC9 RID: 24009
	public abstract float GetSquaredDistanceToClosestLocalPlayer(Vector3 _position);

	// Token: 0x06005DCA RID: 24010
	public abstract float GetDistanceToClosestLocalPlayer(Vector3 _position);

	// Token: 0x06005DCB RID: 24011
	public abstract bool CanPlaceLandProtectionBlockAt(Vector3i blockPos, PersistentPlayerData lpRelative);

	// Token: 0x06005DCC RID: 24012
	public abstract bool CanPlaceBlockAt(Vector3i blockPos, PersistentPlayerData lpRelative, bool traderAllowed = false);

	// Token: 0x06005DCD RID: 24013
	public abstract bool CanPickupBlockAt(Vector3i blockPos, PersistentPlayerData lpRelative);

	// Token: 0x06005DCE RID: 24014
	public abstract float GetLandProtectionHardnessModifier(Vector3i blockPos, EntityAlive lpRelative, PersistentPlayerData ppData);

	// Token: 0x06005DCF RID: 24015
	public abstract bool IsMyLandProtectedBlock(Vector3i worldBlockPos, PersistentPlayerData lpRelative);

	// Token: 0x06005DD0 RID: 24016
	public abstract bool IsMyLandProtectedBlock(Vector3i worldBlockPos, PersistentPlayerData lpRelative, bool traderAllowed = false);

	// Token: 0x06005DD1 RID: 24017
	public abstract EnumLandClaimOwner GetLandClaimOwner(Vector3i worldBlockPos, PersistentPlayerData lpRelative);

	// Token: 0x06005DD2 RID: 24018
	public abstract ulong GetWorldTime();

	// Token: 0x06005DD3 RID: 24019
	public abstract WorldCreationData GetWorldCreationData();

	// Token: 0x06005DD4 RID: 24020
	public abstract void UnloadEntities(List<Entity> _entityList, bool _forceUnload = false);

	// Token: 0x06005DD5 RID: 24021
	public abstract Entity RemoveEntity(int _entityId, EnumRemoveEntityReason _reason);

	// Token: 0x06005DD6 RID: 24022
	public abstract int AddSleeperVolume(SleeperVolume _volume);

	// Token: 0x06005DD7 RID: 24023
	public abstract int FindSleeperVolume(Vector3i mins, Vector3i maxs);

	// Token: 0x06005DD8 RID: 24024
	public abstract void ResetSleeperVolumes(long chunkKey);

	// Token: 0x06005DD9 RID: 24025
	public abstract SleeperVolume GetSleeperVolume(int index);

	// Token: 0x06005DDA RID: 24026
	public abstract int AddTriggerVolume(TriggerVolume _volume);

	// Token: 0x06005DDB RID: 24027
	public abstract int FindTriggerVolume(Vector3i mins, Vector3i maxs);

	// Token: 0x06005DDC RID: 24028
	public abstract void ResetTriggerVolumes(long chunkKey);

	// Token: 0x06005DDD RID: 24029
	public abstract TriggerVolume GetTriggerVolume(int index);

	// Token: 0x06005DDE RID: 24030
	public abstract int AddWallVolume(WallVolume _volume);

	// Token: 0x06005DDF RID: 24031
	public abstract int FindWallVolume(Vector3i mins, Vector3i maxs);

	// Token: 0x06005DE0 RID: 24032
	public abstract List<ValueTuple<int, WallVolume>> GetAllWallVolumes();

	// Token: 0x06005DE1 RID: 24033
	public abstract WallVolume GetWallVolume(int index);

	// Token: 0x06005DE2 RID: 24034
	public abstract bool HasWallVolumes(List<int> _wallVolumeIds);

	// Token: 0x06005DE3 RID: 24035
	public abstract GameRandom GetGameRandom();

	// Token: 0x06005DE4 RID: 24036
	public abstract void AddPendingDowngradeBlock(BlockValueRef _bvRef);

	// Token: 0x06005DE5 RID: 24037
	public abstract bool TryRetrieveAndRemovePendingDowngradeBlock(BlockValueRef _bvRef);

	// Token: 0x06005DE6 RID: 24038 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public WorldBase()
	{
	}

	// Token: 0x040048A3 RID: 18595
	public ChunkCluster ChunkCache;
}
