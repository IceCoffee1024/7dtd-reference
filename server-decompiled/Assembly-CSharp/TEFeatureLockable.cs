using System;
using System.Collections.Generic;
using Audio;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200017F RID: 383
[Preserve]
public class TEFeatureLockable : TEFeatureAbs, ILockable, IFeatureTriggerCapability
{
	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000B54 RID: 2900 RVA: 0x0001FF61 File Offset: 0x0001E161
	public IFeatureTriggerCapability.ETriggerRole TriggerRole
	{
		get
		{
			return IFeatureTriggerCapability.ETriggerRole.TriggeredBy;
		}
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x00046720 File Offset: 0x00044920
	public override void Init(TileEntityComposite _parent, TileEntityFeatureData _featureData)
	{
		base.Init(_parent, _featureData);
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x00048568 File Offset: 0x00046768
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyFromInternal(TileEntityComposite _other)
	{
		TEFeatureLockable tefeatureLockable;
		if (_other.TryGetSelfOrFeature<TEFeatureLockable>(out tefeatureLockable))
		{
			this.locked = tefeatureLockable.IsLocked();
			this.allowedUserIds.AddRange(tefeatureLockable.GetUsers());
			this.passwordHash = tefeatureLockable.GetPasswordHash();
		}
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x000485A8 File Offset: 0x000467A8
	public override void UpgradeDowngradeFrom(TileEntityComposite _other)
	{
		base.UpgradeDowngradeFrom(_other);
		TEFeatureLockable feature = _other.GetFeature<TEFeatureLockable>();
		if (feature != null)
		{
			this.locked = feature.IsLocked();
			this.allowedUserIds.AddRange(feature.GetUsers());
			this.passwordHash = feature.GetPasswordHash();
		}
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x000485EF File Offset: 0x000467EF
	public bool IsLocked()
	{
		return this.locked;
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x000485F7 File Offset: 0x000467F7
	public void SetLocked(bool _isLocked)
	{
		this.locked = _isLocked;
		base.SetModified();
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x00048606 File Offset: 0x00046806
	public void OnBlockTriggered(EntityPlayer _player, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges, BlockTrigger _triggeredBy)
	{
		if (_triggeredBy == null)
		{
			return;
		}
		if (_triggeredBy.Unlock)
		{
			this.SetLocked(false);
		}
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x0004861D File Offset: 0x0004681D
	public PlatformUserIdentifierAbs GetOwner()
	{
		return base.Parent.Owner;
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x0004862A File Offset: 0x0004682A
	public void SetOwner(PlatformUserIdentifierAbs _userIdentifier)
	{
		base.Parent.SetOwner(_userIdentifier);
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x00048638 File Offset: 0x00046838
	public bool IsUserAllowed(PlatformUserIdentifierAbs _userIdentifier)
	{
		TEFeatureDoor tefeatureDoor;
		return this.IsOwner(_userIdentifier) || this.allowedUserIds.Contains(_userIdentifier) || (_userIdentifier.Equals(PlatformManager.InternalLocalUserIdentifier) && (!base.Parent.TryGetSelfOrFeature<TEFeatureDoor>(out tefeatureDoor) && GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled)));
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x00048688 File Offset: 0x00046888
	public List<PlatformUserIdentifierAbs> GetUsers()
	{
		return this.allowedUserIds;
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x00048690 File Offset: 0x00046890
	public bool LocalPlayerIsOwner()
	{
		return this.IsOwner(PlatformManager.InternalLocalUserIdentifier);
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x0004869D File Offset: 0x0004689D
	public bool IsOwner(PlatformUserIdentifierAbs _userIdentifier)
	{
		return _userIdentifier != null && _userIdentifier.Equals(base.Parent.Owner);
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x000486B5 File Offset: 0x000468B5
	public bool HasPassword()
	{
		return !string.IsNullOrEmpty(this.passwordHash);
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x000486C5 File Offset: 0x000468C5
	public bool SetPasswordHash(string _passwordHash, PlatformUserIdentifierAbs _userIdentifier)
	{
		if (this.IsOwner(_userIdentifier) && _passwordHash != this.passwordHash)
		{
			this.passwordHash = _passwordHash;
			this.allowedUserIds.Clear();
			base.SetModified();
			return true;
		}
		return false;
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x000486F9 File Offset: 0x000468F9
	public bool CheckPasswordHash(string _passwordHash, PlatformUserIdentifierAbs _userIdentifier)
	{
		if (this.IsOwner(_userIdentifier) || !this.HasPassword())
		{
			return true;
		}
		if (_passwordHash == this.passwordHash)
		{
			this.allowedUserIds.Add(_userIdentifier);
			base.SetModified();
			return true;
		}
		return false;
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x00048731 File Offset: 0x00046931
	public string GetPasswordHash()
	{
		return this.passwordHash;
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x0004873C File Offset: 0x0004693C
	public override string GetActivationText(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing, string _activateHotkeyMarkup, string _focusedTileEntityName)
	{
		base.GetActivationText(_world, _blockPos, _blockValue, _entityFocusing, _activateHotkeyMarkup, _focusedTileEntityName);
		if (!this.IsLocked())
		{
			return string.Format(Localization.Get("tooltipUnlocked", false, null), _activateHotkeyMarkup, _focusedTileEntityName);
		}
		if (!this.IsUserAllowed(PlatformManager.InternalLocalUserIdentifier))
		{
			return string.Format(Localization.Get("tooltipJammed", false, null), _activateHotkeyMarkup, _focusedTileEntityName);
		}
		return string.Format(Localization.Get("tooltipLocked", false, null), _activateHotkeyMarkup, _focusedTileEntityName);
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x000487B0 File Offset: 0x000469B0
	public override void InitBlockActivationCommands(Action<BlockActivationCommand, TileEntityComposite.EBlockCommandOrder, TileEntityFeatureData> _addCallback)
	{
		base.InitBlockActivationCommands(_addCallback);
		_addCallback(new BlockActivationCommand("lock", "lock", false, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
		_addCallback(new BlockActivationCommand("unlock", "unlock", false, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
		_addCallback(new BlockActivationCommand("keypad", "keypad", false, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x00048824 File Offset: 0x00046A24
	public override bool AllowBlockActivationCommand(ITileEntityFeature _module, ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing)
	{
		if (!base.AllowBlockActivationCommand(_module, _commandName, _world, _blockPos, _blockValue, _entityFocusing))
		{
			return false;
		}
		if (!this.Equals(_module))
		{
			return true;
		}
		PlatformUserIdentifierAbs internalLocalUserIdentifier = PlatformManager.InternalLocalUserIdentifier;
		bool flag = !this.LocalPlayerIsOwner() && GameManager.Instance.persistentPlayers.Allies.IsAlly(base.Parent.Owner, internalLocalUserIdentifier);
		if (base.CommandIs(_commandName, "lock"))
		{
			return !this.IsLocked() && (this.LocalPlayerIsOwner() || flag || _world.IsEditor());
		}
		if (base.CommandIs(_commandName, "unlock"))
		{
			return this.IsLocked() && (this.LocalPlayerIsOwner() || _world.IsEditor());
		}
		return !base.CommandIs(_commandName, "keypad") || (!this.IsUserAllowed(internalLocalUserIdentifier) && this.HasPassword() && this.IsLocked()) || this.LocalPlayerIsOwner();
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00048908 File Offset: 0x00046B08
	public override bool OnBlockActivated(ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)
	{
		base.OnBlockActivated(_commandName, _world, _blockPos, _blockValue, _player);
		if (base.CommandIs(_commandName, "lock"))
		{
			this.SetLocked(true);
			Manager.BroadcastPlayByLocalPlayer(_blockPos.ToVector3() + Vector3.one * 0.5f, "Misc/locking");
			GameManager.ShowTooltip(_player, "containerLocked", false, false, 0f);
			return true;
		}
		if (base.CommandIs(_commandName, "unlock"))
		{
			this.SetLocked(false);
			Manager.BroadcastPlayByLocalPlayer(_blockPos.ToVector3() + Vector3.one * 0.5f, "Misc/unlocking");
			GameManager.ShowTooltip(_player, "containerUnlocked", false, false, 0f);
			return true;
		}
		if (base.CommandIs(_commandName, "keypad"))
		{
			LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(_player);
			if (uiforPlayer != null)
			{
				XUiC_KeypadWindow.Open(uiforPlayer, this, null, null);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x000489EC File Offset: 0x00046BEC
	public override void Read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.Read(_br, _eStreamMode);
		if (_eStreamMode == StreamModeRead.Persistency)
		{
			if (base.Parent.UseLocalVersioning())
			{
				_br.ReadUInt16();
			}
			else
			{
				base.Parent.GetLegacyForkVersion();
			}
		}
		this.locked = _br.ReadBoolean();
		int num = _br.ReadInt32();
		this.allowedUserIds.Clear();
		for (int i = 0; i < num; i++)
		{
			this.allowedUserIds.Add(PlatformUserIdentifierAbs.FromStream(_br, false, false));
		}
		this.passwordHash = _br.ReadString();
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x00048A70 File Offset: 0x00046C70
	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.Write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		_bw.Write(this.locked);
		_bw.Write(this.allowedUserIds.Count);
		for (int i = 0; i < this.allowedUserIds.Count; i++)
		{
			this.allowedUserIds[i].ToStream(_bw, false);
		}
		_bw.Write(this.passwordHash);
	}

	// Token: 0x04000A88 RID: 2696
	[PublicizedFrom(EAccessModifier.Private)]
	public const int Version = 18;

	// Token: 0x04000A89 RID: 2697
	[PublicizedFrom(EAccessModifier.Private)]
	public bool locked;

	// Token: 0x04000A8A RID: 2698
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<PlatformUserIdentifierAbs> allowedUserIds = new List<PlatformUserIdentifierAbs>();

	// Token: 0x04000A8B RID: 2699
	[PublicizedFrom(EAccessModifier.Private)]
	public string passwordHash = "";
}
