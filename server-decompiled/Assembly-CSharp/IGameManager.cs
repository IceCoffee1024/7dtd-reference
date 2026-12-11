using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020011D3 RID: 4563
public interface IGameManager
{
	// Token: 0x06009147 RID: 37191
	void SetBlocksRPC(List<BlockChangeInfo> _changes, PlatformUserIdentifierAbs _persistentPlayerId = null);

	// Token: 0x06009148 RID: 37192
	void SetPropsRPC(List<PropChangeInfo> _changes, PlatformUserIdentifierAbs _persistentPlayerId = null);

	// Token: 0x06009149 RID: 37193
	void SimpleRPC(int _entityId, SimpleRPCType _rpcType, bool _bExeLocal, bool _bOnlyLocal);

	// Token: 0x0600914A RID: 37194
	void SpawnBlockParticleEffect(Vector3i _blockPos, ParticleEffect _pe);

	// Token: 0x0600914B RID: 37195
	bool HasBlockParticleEffect(Vector3i _blockPos);

	// Token: 0x0600914C RID: 37196
	Transform GetBlockParticleEffect(Vector3i _blockPos);

	// Token: 0x0600914D RID: 37197
	void RemoveBlockParticleEffect(Vector3i _blockPos);

	// Token: 0x0600914E RID: 37198
	ChunkManager.ChunkObserver AddChunkObserver(Vector3 _initialPosition, bool _bBuildVisualMeshAround, int _viewDim, int _entityIdToSendChunksTo);

	// Token: 0x0600914F RID: 37199
	void RemoveChunkObserver(ChunkManager.ChunkObserver _observer);

	// Token: 0x06009150 RID: 37200
	PersistentPlayerList GetPersistentPlayerList();

	// Token: 0x06009151 RID: 37201
	PersistentPlayerData GetPersistentLocalPlayer();

	// Token: 0x06009152 RID: 37202
	void HandlePersistentPlayerDisconnected(int _entityId);

	// Token: 0x06009153 RID: 37203
	void ItemActionEffectsServer(int _entityId, int _slotIdx, int _itemActionIdx, int _firingState, Vector3 _startPos, Vector3 _direction, int _userData = 0);

	// Token: 0x06009154 RID: 37204
	void ItemActionEffectsClient(int _entityId, int _slotIdx, int _itemActionIdx, int _firingState, Vector3 _startPos, Vector3 _direction, int _userData = 0);

	// Token: 0x06009155 RID: 37205
	void SpawnParticleEffectServer(ParticleEffect _pe, int _entityIdThatCausedIt, bool _forceCreation = false, bool _worldSpawn = false);

	// Token: 0x06009156 RID: 37206
	void SpawnParticleEffectClient(ParticleEffect _pe, int _entityIdThatCausedIt, bool _forceCreation = false, bool _worldSpawn = false);

	// Token: 0x06009157 RID: 37207
	Transform SpawnParticleEffectClientForceCreation(ParticleEffect _pe, int _entityIdThatCausedIt, bool worldSpawn);

	// Token: 0x06009158 RID: 37208
	void ExplosionServer(Vector3 _worldPos, Vector3i _blockPos, Quaternion _rotation, ExplosionData _explosionData, int _playerIdx, float _delay, bool _bRemoveBlockAtExplPosition, ItemValue _itemValueExplosive = null);

	// Token: 0x06009159 RID: 37209
	GameObject ExplosionClient(Vector3 _center, Quaternion _rotation, int _index, int _blastPower, float _blastRadius, float _blockDamage, int _entityId, List<BlockChangeInfo> _explosionChanges);

	// Token: 0x0600915A RID: 37210
	void ItemReloadServer(int _entityId);

	// Token: 0x0600915B RID: 37211
	void ItemReloadClient(int _entityId);

	// Token: 0x0600915C RID: 37212
	void ItemDropServer(ItemStack _itemStack, Vector3 _dropPos, Vector3 _randomPosAdd, int _entityId = -1, float _lifetime = 60f, bool _bDropPosIsRelativeToHead = false);

	// Token: 0x0600915D RID: 37213
	void ItemDropServer(ItemStack _itemStack, Vector3 _dropPos, Vector3 _randomPosAdd, Vector3 _initialMotion, int _entityId = -1, float _lifetime = 60f, bool _bDropPosIsRelativeToHead = false, int _clientInstanceId = 0);

	// Token: 0x0600915E RID: 37214
	void RequestToSpawnEntityServer(EntityCreationData _ecd);

	// Token: 0x0600915F RID: 37215
	void DropContentOfLootContainerServer(BlockValue _bvOld, Vector3i _worldPos, TEFeatureStorage _teOld = null);

	// Token: 0x06009160 RID: 37216
	void DropContentInLootContainerServer(int _droppedByID, string _containerEntity, Vector3 _pos, ItemStack[] items, bool _skipIfEmpty = false, Vector3? increment = null);

	// Token: 0x06009161 RID: 37217
	void PickupBlockServer(Vector3i _blockPos, BlockValue _blockValue, int _playerId, PlatformUserIdentifierAbs persistentPlayerId = null);

	// Token: 0x06009162 RID: 37218
	void PickupBlockClient(Vector3i _blockPos, BlockValue _blockValue, int _playerId);

	// Token: 0x06009163 RID: 37219
	void PlaySoundAtPositionServer(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, float _volumeScale = 1f);

	// Token: 0x06009164 RID: 37220
	void PlaySoundAtPositionServer(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, int _entityId, float _volumeScale = 1f);

	// Token: 0x06009165 RID: 37221
	void PlaySoundAtPositionClient(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, float _volumeScale);

	// Token: 0x06009166 RID: 37222
	void SetWorldTime(ulong _worldTime);

	// Token: 0x06009167 RID: 37223
	void AddVelocityToEntityServer(int _entityId, Vector3 _velToAdd);

	// Token: 0x06009168 RID: 37224
	void AddExpServer(int _entityId, string _skill, int _experience);

	// Token: 0x06009169 RID: 37225
	void AddScoreServer(int _entityId, int _zombieKills, int _playerKills, int _otherTeamnumber, int _conditions);
}
