using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200017E RID: 382
[Preserve]
public class TEFeatureLandClaim : TEFeatureAbs
{
	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00047E18 File Offset: 0x00046018
	// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00047E20 File Offset: 0x00046020
	public bool ShowBounds
	{
		get
		{
			return this.showBounds;
		}
		set
		{
			this.showBounds = value;
			base.SetModified();
		}
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x00047E30 File Offset: 0x00046030
	public override void Init(TileEntityComposite _parent, TileEntityFeatureData _featureData)
	{
		base.Init(_parent, _featureData);
		this.lockFeature = base.Parent.GetFeature<TEFeatureLockable>();
		this.lockpickFeature = base.Parent.GetFeature<TEFeatureLockPickable>();
		this.activePrompt = Localization.Get("activeBlockPrompt", false, null);
		this.inactivePrompt = Localization.Get("inactiveBlockPrompt", false, null);
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x00047E8C File Offset: 0x0004608C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyFromInternal(TileEntityComposite _other)
	{
		TEFeatureLandClaim tefeatureLandClaim;
		if (_other.TryGetSelfOrFeature<TEFeatureLandClaim>(out tefeatureLandClaim))
		{
			this.showBounds = tefeatureLandClaim.showBounds;
		}
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x00047EB0 File Offset: 0x000460B0
	public override string GetActivationText(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing, string _activateHotkeyMarkup, string _focusedTileEntityName)
	{
		base.GetActivationText(_world, _blockPos, _blockValue, _entityFocusing, _activateHotkeyMarkup, _focusedTileEntityName);
		if (this.lockpickFeature != null && this.lockpickFeature.NeedsLockpicking())
		{
			return string.Format(Localization.Get("tooltipLocked", false, null), _activateHotkeyMarkup, _focusedTileEntityName);
		}
		if (this.lockFeature != null && this.lockFeature.IsLocked() && !this.lockFeature.IsUserAllowed(PlatformManager.InternalLocalUserIdentifier))
		{
			return string.Format(Localization.Get("tooltipJammed", false, null), _activateHotkeyMarkup, _focusedTileEntityName);
		}
		if (this.IsPrimary())
		{
			string text = (base.Parent.LocalPlayerIsOwner ? ("\n" + Localization.Get("useWorkstation", false, null)) : "");
			return string.Format(this.activePrompt, _blockValue.Block.GetLocalizedBlockName()) + text;
		}
		return string.Format(this.inactivePrompt, _blockValue.Block.GetLocalizedBlockName());
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x00047FA0 File Offset: 0x000461A0
	public override void InitBlockActivationCommands(Action<BlockActivationCommand, TileEntityComposite.EBlockCommandOrder, TileEntityFeatureData> _addCallback)
	{
		base.InitBlockActivationCommands(_addCallback);
		_addCallback(new BlockActivationCommand("show_bounds", "frames", false, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
		_addCallback(new BlockActivationCommand("hide_bounds", "frames", false, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
		_addCallback(new BlockActivationCommand("remove", "x", false, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x00048014 File Offset: 0x00046214
	public override bool AllowBlockActivationCommand(ITileEntityFeature _module, ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing)
	{
		if (!base.AllowBlockActivationCommand(_module, _commandName, _world, _blockPos, _blockValue, _entityFocusing))
		{
			return false;
		}
		bool flag = base.Parent.LocalPlayerIsOwner && this.IsPrimary();
		if (!this.Equals(_module))
		{
			return true;
		}
		if (this.lockFeature != null && !GameManager.Instance.IsEditMode() && this.lockFeature.IsLocked() && !this.lockFeature.IsUserAllowed(PlatformManager.InternalLocalUserIdentifier))
		{
			return false;
		}
		if (base.CommandIs(_commandName, "show_bounds"))
		{
			return flag && !this.ShowBounds;
		}
		if (base.CommandIs(_commandName, "hide_bounds"))
		{
			return flag && this.ShowBounds;
		}
		base.CommandIs(_commandName, "remove");
		return flag;
	}

	// Token: 0x06000B47 RID: 2887 RVA: 0x000480D0 File Offset: 0x000462D0
	public override bool OnBlockActivated(ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)
	{
		base.OnBlockActivated(_commandName, _world, _blockPos, _blockValue, _player);
		if (base.CommandIs(_commandName, "show_bounds") || base.CommandIs(_commandName, "hide_bounds"))
		{
			this.ShowBounds = !this.ShowBounds;
			Transform boundsHelper = LandClaimBoundsHelper.GetBoundsHelper(base.ToWorldPos());
			if (boundsHelper != null)
			{
				this.BoundsHelper = boundsHelper;
				boundsHelper.gameObject.SetActive(this.ShowBounds);
			}
			return true;
		}
		if (base.CommandIs(_commandName, "remove"))
		{
			_world.SetBlockRPC(_blockPos, BlockValue.Air);
			_player.PlayOneShot("keystone_destroyed", false, false, false, null, 1f);
			return true;
		}
		return false;
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x00048184 File Offset: 0x00046384
	public override void OnAdded(Vector3i _blockPos, BlockValue _blockValue)
	{
		base.OnAdded(_blockPos, _blockValue);
		GameManager.Instance.persistentPlayers.PlaceLandProtectionBlock(base.ToWorldPos(), base.Parent.Owner);
		if (base.Parent.LocalPlayerIsOwner)
		{
			Transform boundsHelper = LandClaimBoundsHelper.GetBoundsHelper(base.ToWorldPos());
			if (boundsHelper != null)
			{
				this.BoundsHelper = boundsHelper;
				boundsHelper.gameObject.SetActive(this.ShowBounds);
			}
		}
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x000481F8 File Offset: 0x000463F8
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
		this.showBounds = _br.ReadBoolean();
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x00048233 File Offset: 0x00046433
	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.Write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		_bw.Write(this.showBounds);
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x00048254 File Offset: 0x00046454
	public override void UpdateTick(World world)
	{
		base.UpdateTick(world);
		if (this.BoundsHelper != null)
		{
			this.BoundsHelper.localPosition = base.ToWorldPos().ToVector3() - Origin.position + new Vector3(0.5f, 0.5f, 0.5f);
		}
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x000482B4 File Offset: 0x000464B4
	public override void OnLoad()
	{
		base.OnLoad();
		Vector3i vector3i = base.ToWorldPos();
		if (!this.IsPrimary())
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				TEFeatureLandClaim.HandleDeactivateLandClaim(vector3i);
			}
			NavObjectManager.Instance.UnRegisterNavObjectByPosition(vector3i, "land_claim");
			if (GameManager.Instance.persistentPlayers.m_lpBlockMap.ContainsKey(vector3i))
			{
				PersistentPlayerData persistentPlayerData = GameManager.Instance.persistentPlayers.m_lpBlockMap[vector3i];
				GameManager.Instance.persistentPlayers.m_lpBlockMap.Remove(vector3i);
				persistentPlayerData.LPBlocks.Remove(vector3i);
			}
			this.ShowBounds = false;
		}
		if (base.Parent.LocalPlayerIsOwner)
		{
			Transform boundsHelper = LandClaimBoundsHelper.GetBoundsHelper(vector3i);
			if (boundsHelper != null)
			{
				this.BoundsHelper = boundsHelper;
				boundsHelper.gameObject.SetActive(this.ShowBounds);
			}
		}
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x0004838C File Offset: 0x0004658C
	public override void OnUnload(World _world)
	{
		base.OnUnload(_world);
		LandClaimBoundsHelper.RemoveBoundsHelper(base.ToWorldPos());
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x000483A5 File Offset: 0x000465A5
	public override void OnRemove(World _world)
	{
		base.OnRemove(_world);
		LandClaimBoundsHelper.RemoveBoundsHelper(base.ToWorldPos());
	}

	// Token: 0x06000B4F RID: 2895 RVA: 0x000483C0 File Offset: 0x000465C0
	public override void OnDestroy()
	{
		base.OnDestroy();
		GameManager.Instance.persistentPlayers.RemoveLandProtectionBlock(base.ToWorldPos());
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageEntityMapMarkerRemove>().Setup(EnumMapObjectType.LandClaim, base.ToWorldPos()), false, -1, -1, -1, null, 192, false);
		}
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x00048428 File Offset: 0x00046628
	public override void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)
	{
		base.ReplacedBy(_bvOld, _bvNew, _teNew);
		if (!this.IsPrimary())
		{
			this.ShowBounds = false;
			Transform boundsHelper = LandClaimBoundsHelper.GetBoundsHelper(base.ToWorldPos());
			if (boundsHelper != null)
			{
				this.BoundsHelper = null;
				boundsHelper.gameObject.SetActive(false);
				LandClaimBoundsHelper.RemoveBoundsHelper(base.ToWorldPos());
			}
		}
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x0004848A File Offset: 0x0004668A
	public bool IsPrimary()
	{
		return GameManager.Instance.persistentPlayers.GetLandProtectionBlockOwner(base.ToWorldPos()) != null;
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x000484A4 File Offset: 0x000466A4
	public static void HandleDeactivateLandClaim(Vector3i _blockPos)
	{
		World world = GameManager.Instance.World;
		BlockValue block = world.GetBlock(_blockPos);
		if (!block.isair)
		{
			GameManager.Instance.persistentPlayers.m_lpBlockMap.Remove(_blockPos);
			NavObjectManager.Instance.UnRegisterNavObjectByPosition(_blockPos.ToVector3(), "land_claim");
			LandClaimBoundsHelper.RemoveBoundsHelper(_blockPos.ToVector3());
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				block.damage = block.Block.MaxDamage - 1;
				world.SetBlockRPC(_blockPos, block);
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageEntityMapMarkerRemove>().Setup(EnumMapObjectType.LandClaim, _blockPos), false, -1, -1, -1, null, 192, false);
			}
		}
	}

	// Token: 0x04000A81 RID: 2689
	[PublicizedFrom(EAccessModifier.Private)]
	public const int Version = 18;

	// Token: 0x04000A82 RID: 2690
	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureLockable lockFeature;

	// Token: 0x04000A83 RID: 2691
	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureLockPickable lockpickFeature;

	// Token: 0x04000A84 RID: 2692
	public Transform BoundsHelper;

	// Token: 0x04000A85 RID: 2693
	[PublicizedFrom(EAccessModifier.Private)]
	public bool showBounds;

	// Token: 0x04000A86 RID: 2694
	[PublicizedFrom(EAccessModifier.Private)]
	public string activePrompt;

	// Token: 0x04000A87 RID: 2695
	[PublicizedFrom(EAccessModifier.Private)]
	public string inactivePrompt;
}
