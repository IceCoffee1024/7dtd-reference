using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000179 RID: 377
[Preserve]
public class TEFeatureCanvas : TEFeatureAbs, IFeatureSavedInPrefab
{
	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06000AEE RID: 2798 RVA: 0x000466A9 File Offset: 0x000448A9
	// (set) Token: 0x06000AEF RID: 2799 RVA: 0x000466B1 File Offset: 0x000448B1
	public SignCanvas Canvas
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x000466BC File Offset: 0x000448BC
	public static CanvasRotationMode GetUprightRotation(byte blockRotation)
	{
		int num = (int)(blockRotation & 3);
		switch ((blockRotation >> 2) & 7)
		{
		case 0:
			return CanvasRotationMode.None;
		case 1:
			return CanvasRotationMode.Rot180;
		case 2:
		case 4:
			if ((num & 1) != 0)
			{
				return (CanvasRotationMode)num;
			}
			return CanvasRotationMode.None;
		case 3:
			if ((num & 1) != 1)
			{
				return (CanvasRotationMode)((num + 3) % 4);
			}
			return CanvasRotationMode.None;
		case 5:
			if ((num & 1) != 1)
			{
				return (CanvasRotationMode)((num + 1) % 4);
			}
			return CanvasRotationMode.None;
		default:
			return CanvasRotationMode.None;
		}
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x00046720 File Offset: 0x00044920
	public override void Init(TileEntityComposite _parent, TileEntityFeatureData _featureData)
	{
		base.Init(_parent, _featureData);
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0004672C File Offset: 0x0004492C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyFromInternal(TileEntityComposite _other)
	{
		TEFeatureCanvas tefeatureCanvas;
		if (!_other.TryGetSelfOrFeature<TEFeatureCanvas>(out tefeatureCanvas))
		{
			Log.Error("CopyFrom failed to get Canvas feature from other entity.");
			return;
		}
		SignCanvas.CanvasState canvasState2;
		if (!(tefeatureCanvas.Canvas != null))
		{
			SignCanvas.CanvasState canvasState = tefeatureCanvas.pendingCanvasState;
			canvasState2 = ((canvasState != null) ? canvasState.Clone() : null);
		}
		else
		{
			canvasState2 = tefeatureCanvas.Canvas.State.Clone();
		}
		this.pendingCanvasState = canvasState2;
		if (this.pendingCanvasState != null && PrefabEditModeManager.Instance != null && PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension != null)
		{
			string fileNameNoExtension = PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
			GlobalSignId globalSignId;
			if (this.pendingCanvasState.SignId.libraryId != "[D]" && this.pendingCanvasState.SignId.libraryId != fileNameNoExtension && SignDataManager.Instance.CopySignToLibrary(this.pendingCanvasState.SignId, fileNameNoExtension, out globalSignId))
			{
				this.pendingCanvasState.SignId = globalSignId;
			}
		}
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x00046814 File Offset: 0x00044A14
	public override void SetBlockEntityData(BlockEntityData _blockEntityData)
	{
		if (_blockEntityData == null || !_blockEntityData.bHasTransform)
		{
			return;
		}
		if (GameManager.IsDedicatedServer)
		{
			return;
		}
		this.Canvas = _blockEntityData.transform.GetComponentInChildren<SignCanvas>(true);
		if (this.Canvas == null)
		{
			Log.Error(string.Format("TEFeatureCanvas at {0} has no SignCanvas component in its block prefab.", base.ToWorldPos()));
			return;
		}
		this.Canvas.Initialize(null);
		this.Canvas.State = this.pendingCanvasState;
		LODGroup componentInChildren = _blockEntityData.transform.GetComponentInChildren<LODGroup>();
		if (componentInChildren)
		{
			LOD[] lods = componentInChildren.GetLODs();
			lods[lods.Length - 1].screenRelativeTransitionHeight = 0.003f;
			componentInChildren.SetLODs(lods);
		}
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x000468C4 File Offset: 0x00044AC4
	public override void OnAdded(Vector3i _blockPos, BlockValue _blockValue)
	{
		base.OnAdded(_blockPos, _blockValue);
		this.pendingCanvasState.CanvasRotation = TEFeatureCanvas.GetUprightRotation(_blockValue.rotation);
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x000468E8 File Offset: 0x00044AE8
	public bool TryReplaceSignReference(GlobalSignId from, GlobalSignId to)
	{
		SignCanvas.CanvasState canvasState = ((this.Canvas != null) ? this.Canvas.State : this.pendingCanvasState);
		if (canvasState == null || !canvasState.SignId.Equals(from))
		{
			return false;
		}
		if (this.Canvas != null)
		{
			this.Canvas.SignId = to;
		}
		else
		{
			this.pendingCanvasState.SignId = to;
		}
		return true;
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x00046954 File Offset: 0x00044B54
	public override void OnLoad()
	{
		base.OnLoad();
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return;
		}
		SignCanvas.CanvasState canvasState = ((this.Canvas != null) ? this.Canvas.State : this.pendingCanvasState);
		if (canvasState == null)
		{
			return;
		}
		GlobalSignId signId = canvasState.SignId;
		SignData signData;
		if (SignDataManager.Instance.TryGetSignData(signId, out signData))
		{
			return;
		}
		if (SignDataManager.Instance.IsKnownDeleted(signId))
		{
			this.TryReplaceSignReference(signId, SignData.defaultSignDataID);
			base.Parent.SetChunkModified();
			return;
		}
		Log.Error(string.Format("TEFeatureCanvas at {0} references sign '{1}', which has no data but is not recorded as ", base.ToWorldPos(), signId) + "deleted. The reference has been left intact in case the data can be restored.");
	}

	// Token: 0x06000AF7 RID: 2807 RVA: 0x00046A01 File Offset: 0x00044C01
	public override void OnDestroy()
	{
		base.OnDestroy();
		SignCanvas canvas = this.Canvas;
		if (canvas == null)
		{
			return;
		}
		canvas.Cleanup();
	}

	// Token: 0x06000AF8 RID: 2808 RVA: 0x00046A19 File Offset: 0x00044C19
	public override void OnUnload(World _world)
	{
		base.OnUnload(_world);
		SignCanvas canvas = this.Canvas;
		if (canvas == null)
		{
			return;
		}
		canvas.Cleanup();
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x00046A32 File Offset: 0x00044C32
	public override void OnRemove(World _world)
	{
		base.OnRemove(_world);
		SignCanvas canvas = this.Canvas;
		if (canvas == null)
		{
			return;
		}
		canvas.Cleanup();
	}

	// Token: 0x06000AFA RID: 2810 RVA: 0x00046A4B File Offset: 0x00044C4B
	public override bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)
	{
		this.ShowUI(_success);
		return true;
	}

	// Token: 0x06000AFB RID: 2811 RVA: 0x00046A55 File Offset: 0x00044C55
	public void ReleaseLock()
	{
		LockManager.Instance.UnlockRequestLocal();
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x00046A64 File Offset: 0x00044C64
	[PublicizedFrom(EAccessModifier.Private)]
	public void ShowUI(bool _lockGranted)
	{
		LocalPlayerUI uiforPrimaryPlayer = LocalPlayerUI.GetUIForPrimaryPlayer();
		if (!_lockGranted)
		{
			GameManager.ShowTooltip(uiforPrimaryPlayer.entityPlayer, Localization.Get("ttNoInteractItem", false, null), string.Empty, "ui_denied", null, false, false, 0f);
			return;
		}
		XUiC_SignGalleryWindow.Open(uiforPrimaryPlayer, this);
	}

	// Token: 0x06000AFD RID: 2813 RVA: 0x00046AAB File Offset: 0x00044CAB
	public override string GetActivationText(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing, string _activateHotkeyMarkup, string _focusedTileEntityName)
	{
		base.GetActivationText(_world, _blockPos, _blockValue, _entityFocusing, _activateHotkeyMarkup, _focusedTileEntityName);
		return Localization.Get("useWorkstation", false, null);
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x00046AC9 File Offset: 0x00044CC9
	public override void InitBlockActivationCommands(Action<BlockActivationCommand, TileEntityComposite.EBlockCommandOrder, TileEntityFeatureData> _addCallback)
	{
		base.InitBlockActivationCommands(_addCallback);
		_addCallback(new BlockActivationCommand("edit", "pen", true, false, null), TileEntityComposite.EBlockCommandOrder.Normal, base.FeatureData);
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x00046AF4 File Offset: 0x00044CF4
	public override bool AllowBlockActivationCommand(ITileEntityFeature _module, ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing)
	{
		if (!base.AllowBlockActivationCommand(_module, _commandName, _world, _blockPos, _blockValue, _entityFocusing))
		{
			return false;
		}
		EntityPlayerLocal entityPlayerLocal = _entityFocusing as EntityPlayerLocal;
		bool flag = entityPlayerLocal != null && GameManager.Instance.World.GetLandClaimOwnerInParty(entityPlayerLocal, entityPlayerLocal.persistentPlayerData);
		if (!_world.IsEditor() && !flag)
		{
			return false;
		}
		if (!this.Equals(_module))
		{
			return true;
		}
		if (base.CommandIs(_commandName, "edit"))
		{
			return true;
		}
		base.CommandIs(_commandName, "report");
		return true;
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x00046B70 File Offset: 0x00044D70
	public override bool OnBlockActivated(ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)
	{
		base.OnBlockActivated(_commandName, _world, _blockPos, _blockValue, _player);
		if (base.CommandIs(_commandName, "edit"))
		{
			if (_world.IsEditor())
			{
				if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
				{
					if (PrefabEditModeManager.Instance != null && PrefabEditModeManager.Instance.IsActive() && PrefabEditModeManager.Instance.LoadedPrefab.Type == PathAbstractions.EAbstractedLocationType.None)
					{
						XUiC_SaveDirtyPrefab.Show(_player.PlayerUI.xui, delegate(XUiC_SaveDirtyPrefab.ESelectedAction _action)
						{
							if (_action == XUiC_SaveDirtyPrefab.ESelectedAction.Save)
							{
								LockManager.Instance.LockRequestLocal(this, 0);
							}
						}, XUiC_SaveDirtyPrefab.EMode.ForceSave);
					}
					else
					{
						LockManager.Instance.LockRequestLocal(this, 0);
					}
				}
				else
				{
					GameManager.ShowTooltip(GameManager.Instance.World.GetPrimaryPlayer(), "Cannot edit signs as client", false, false, 0f);
				}
			}
			else if (GameManager.Instance.World.GetLandClaimOwnerInParty(_player, _player.persistentPlayerData))
			{
				LockManager.Instance.LockRequestLocal(this, 0);
			}
			return true;
		}
		return base.CommandIs(_commandName, "report");
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x00046C64 File Offset: 0x00044E64
	public override void Read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.Read(_br, _eStreamMode);
		int num;
		if (_eStreamMode != StreamModeRead.Persistency)
		{
			num = 21;
		}
		else if (base.Parent.UseLocalVersioning())
		{
			num = (int)_br.ReadUInt16();
		}
		else
		{
			num = base.Parent.GetLegacyForkVersion();
		}
		SignCanvas.CanvasState canvasState;
		if (num >= 21)
		{
			canvasState = SignCanvas.CanvasState.Read(_br);
		}
		else
		{
			canvasState = new SignCanvas.CanvasState();
			canvasState.SignId = GlobalSignId.FromStream(_br);
			if (num < 18)
			{
				_br.ReadByte();
			}
			if (num >= 19)
			{
				canvasState.BlendMode = (SignCanvas.SignBlendMode)_br.ReadByte();
			}
			if (num >= 20)
			{
				canvasState.CanvasRotation = (CanvasRotationMode)_br.ReadByte();
			}
		}
		SignData signData;
		if (_eStreamMode == StreamModeRead.FromClient && SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && !SignDataManager.Instance.TryGetSignData(canvasState.SignId, out signData) && SignDataManager.Instance.IsKnownDeleted(canvasState.SignId))
		{
			canvasState.SignId = SignData.defaultSignDataID;
		}
		if (this.Canvas != null)
		{
			this.Canvas.State = canvasState;
			return;
		}
		this.pendingCanvasState = canvasState;
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x00046D54 File Offset: 0x00044F54
	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.Write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(21);
		}
		((this.Canvas != null) ? this.Canvas.State : this.pendingCanvasState).Write(_bw);
	}

	// Token: 0x04000A58 RID: 2648
	[PublicizedFrom(EAccessModifier.Private)]
	public const int Version = 21;

	// Token: 0x04000A59 RID: 2649
	[PublicizedFrom(EAccessModifier.Private)]
	public SignCanvas.CanvasState pendingCanvasState = new SignCanvas.CanvasState();
}
