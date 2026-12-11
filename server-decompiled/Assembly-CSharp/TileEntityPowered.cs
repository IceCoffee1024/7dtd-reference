using System;
using System.Collections.Generic;
using Audio;
using UnityEngine;

// Token: 0x02000C8C RID: 3212
public class TileEntityPowered : TileEntity, IPowered
{
	// Token: 0x17000A04 RID: 2564
	// (get) Token: 0x06006173 RID: 24947 RVA: 0x0026C458 File Offset: 0x0026A658
	// (set) Token: 0x06006174 RID: 24948 RVA: 0x0026C4AC File Offset: 0x0026A6AC
	public int RequiredPower
	{
		get
		{
			if (this.needBlockData && !SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				ushort num = (ushort)GameManager.Instance.World.GetBlock(base.ToWorldPos()).type;
				this.SetValuesFromBlock(num);
				this.needBlockData = false;
			}
			return this.requiredPower;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.requiredPower = value;
		}
	}

	// Token: 0x17000A05 RID: 2565
	// (get) Token: 0x06006175 RID: 24949 RVA: 0x0026C4B5 File Offset: 0x0026A6B5
	public virtual int PowerUsed
	{
		get
		{
			return this.RequiredPower;
		}
	}

	// Token: 0x17000A06 RID: 2566
	// (get) Token: 0x06006176 RID: 24950 RVA: 0x0026C4BD File Offset: 0x0026A6BD
	public int ChildCount
	{
		get
		{
			return this.wireDataList.Count;
		}
	}

	// Token: 0x17000A07 RID: 2567
	// (get) Token: 0x06006177 RID: 24951 RVA: 0x0026C4CA File Offset: 0x0026A6CA
	// (set) Token: 0x06006178 RID: 24952 RVA: 0x0026C4D2 File Offset: 0x0026A6D2
	public bool IsPlayerPlaced
	{
		get
		{
			return this.isPlayerPlaced;
		}
		set
		{
			this.isPlayerPlaced = value;
			this.setModified();
		}
	}

	// Token: 0x17000A08 RID: 2568
	// (get) Token: 0x06006179 RID: 24953 RVA: 0x0026C4E1 File Offset: 0x0026A6E1
	public bool IsPowered
	{
		get
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				return this.PowerItem != null && this.PowerItem.IsPowered;
			}
			return this.isPowered;
		}
	}

	// Token: 0x17000A09 RID: 2569
	// (get) Token: 0x0600617A RID: 24954 RVA: 0x0026C50B File Offset: 0x0026A70B
	// (set) Token: 0x0600617B RID: 24955 RVA: 0x0026C514 File Offset: 0x0026A714
	public Transform BlockTransform
	{
		get
		{
			return this.blockTransform;
		}
		set
		{
			this.blockTransform = value;
			BlockValue block = GameManager.Instance.World.GetBlock(base.ToWorldPos());
			if (this.blockTransform != null)
			{
				Transform transform = this.blockTransform.Find("WireOffset");
				if (transform != null)
				{
					Vector3 vector = block.Block.shape.GetRotation(block) * transform.localPosition;
					this.WireOffset = vector;
					return;
				}
			}
			if (block.Block.Properties.Values.ContainsKey("WireOffset"))
			{
				Vector3 vector2 = block.Block.shape.GetRotation(block) * StringParsers.ParseVector3(block.Block.Properties.Values["WireOffset"], 0, -1);
				this.WireOffset = vector2;
			}
		}
	}

	// Token: 0x0600617C RID: 24956 RVA: 0x0026C5EC File Offset: 0x0026A7EC
	public TileEntityPowered(Chunk _chunk)
		: base(_chunk)
	{
	}

	// Token: 0x0600617D RID: 24957 RVA: 0x0026C64D File Offset: 0x0026A84D
	public Vector3i GetParent()
	{
		return this.parentPosition;
	}

	// Token: 0x0600617E RID: 24958 RVA: 0x0026C655 File Offset: 0x0026A855
	public bool HasParent()
	{
		return this.parentPosition.y != -9999;
	}

	// Token: 0x0600617F RID: 24959 RVA: 0x0026C66C File Offset: 0x0026A86C
	public PowerItem GetPowerItem()
	{
		return this.PowerItem;
	}

	// Token: 0x06006180 RID: 24960 RVA: 0x0026C674 File Offset: 0x0026A874
	public override void OnReadComplete()
	{
		base.OnReadComplete();
		this.InitializePowerData();
		this.CheckForNewWires();
	}

	// Token: 0x06006181 RID: 24961 RVA: 0x0026C688 File Offset: 0x0026A888
	public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.read(_br, _eStreamMode);
		int num = _br.ReadInt32();
		this.isPlayerPlaced = _br.ReadBoolean();
		this.PowerItemType = (PowerItem.PowerItemTypes)_br.ReadByte();
		this.needBlockData = true;
		int num2 = (int)_br.ReadByte();
		this.wireDataList.Clear();
		for (int i = 0; i < num2; i++)
		{
			Vector3i vector3i = StreamUtils.ReadVector3i(_br);
			this.wireDataList.Add(vector3i);
		}
		this.parentPosition = StreamUtils.ReadVector3i(_br);
		if (_eStreamMode == StreamModeRead.FromServer)
		{
			this.isPowered = _br.ReadBoolean();
		}
		this.activateDirty = true;
		this.wiresDirty = true;
		if (num > 0)
		{
			if (_eStreamMode == StreamModeRead.FromServer)
			{
				bool flag = false;
				GUIWindow guiwindow;
				if (LocalPlayerUI.GetUIForPrimaryPlayer().windowManager.TryGetWindow(XUiC_PowerCameraWindowGroup.ID, out guiwindow))
				{
					XUiC_PowerCameraWindowGroup xuiC_PowerCameraWindowGroup = (XUiC_PowerCameraWindowGroup)((XUiWindowGroup)guiwindow).Controller;
					flag = base.IsUserAccessing() && xuiC_PowerCameraWindowGroup != null && xuiC_PowerCameraWindowGroup.TileEntity == this;
				}
				if (!flag)
				{
					this.CenteredPitch = _br.ReadSingle();
					this.CenteredYaw = _br.ReadSingle();
					return;
				}
				_br.ReadSingle();
				_br.ReadSingle();
				return;
			}
			else
			{
				this.CenteredPitch = _br.ReadSingle();
				this.CenteredYaw = _br.ReadSingle();
			}
		}
	}

	// Token: 0x06006182 RID: 24962 RVA: 0x0026C7B8 File Offset: 0x0026A9B8
	public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.write(_bw, _eStreamMode);
		_bw.Write(1);
		_bw.Write(this.isPlayerPlaced);
		_bw.Write((byte)this.PowerItemType);
		_bw.Write((byte)this.wireDataList.Count);
		for (int i = 0; i < this.wireDataList.Count; i++)
		{
			StreamUtils.Write(_bw, this.wireDataList[i]);
		}
		StreamUtils.Write(_bw, this.parentPosition);
		if (_eStreamMode == StreamModeWrite.ToClient)
		{
			_bw.Write(this.IsPowered);
		}
		_bw.Write(this.CenteredPitch);
		_bw.Write(this.CenteredYaw);
	}

	// Token: 0x06006183 RID: 24963 RVA: 0x0026C85C File Offset: 0x0026AA5C
	public void CheckForNewWires()
	{
		if (GameManager.Instance == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			for (int i = 0; i < this.wireDataList.Count; i++)
			{
				Vector3 vector = this.wireDataList[i].ToVector3();
				if (this.PowerItem.GetChild(vector) == null)
				{
					PowerItem powerItemByWorldPos = PowerManager.Instance.GetPowerItemByWorldPos(this.wireDataList[i]);
					PowerManager.Instance.SetParent(powerItemByWorldPos, this.PowerItem);
				}
			}
		}
	}

	// Token: 0x06006184 RID: 24964 RVA: 0x0026C8E4 File Offset: 0x0026AAE4
	public void DrawWires()
	{
		if (this.BlockTransform == null)
		{
			this.wiresDirty = true;
			return;
		}
		WireManager instance = WireManager.Instance;
		bool flag = instance.ShowPulse;
		bool wiresShowing = instance.WiresShowing;
		if (this.wireDataList.Count > 0)
		{
			World world = GameManager.Instance.World;
			if (flag)
			{
				flag = world.CanPlaceBlockAt(base.ToWorldPos(), world.gameManager.GetPersistentLocalPlayer(), false);
			}
		}
		for (int i = 0; i < this.wireDataList.Count; i++)
		{
			Vector3i vector3i = this.wireDataList[i];
			if (GameManager.Instance.World.GetChunkFromWorldPos(vector3i) is Chunk)
			{
				TileEntityPowered tileEntityPowered = GameManager.Instance.World.GetTileEntity(vector3i) as TileEntityPowered;
				bool flag2 = false;
				if (tileEntityPowered != null && tileEntityPowered.BlockTransform != null)
				{
					flag2 = true;
				}
				if (!flag2)
				{
					this.wiresDirty = true;
					return;
				}
			}
		}
		int num = 0;
		for (int j = 0; j < this.wireDataList.Count; j++)
		{
			Vector3i vector3i2 = this.wireDataList[j];
			if (GameManager.Instance.World.GetChunkFromWorldPos(vector3i2) is Chunk)
			{
				TileEntityPowered tileEntityPowered2 = GameManager.Instance.World.GetTileEntity(vector3i2) as TileEntityPowered;
				if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer || !GameManager.IsDedicatedServer || tileEntityPowered2 == null || (this.PowerItemType == PowerItem.PowerItemTypes.TripWireRelay && tileEntityPowered2.PowerItemType == PowerItem.PowerItemTypes.TripWireRelay))
				{
					if (num >= this.currentWireNodes.Count)
					{
						IWireNode wireNodeFromPool = WireManager.Instance.GetWireNodeFromPool();
						this.currentWireNodes.Add(wireNodeFromPool);
					}
					this.currentWireNodes[num].SetStartPosition(this.BlockTransform.position + Origin.position);
					this.currentWireNodes[num].SetStartPositionOffset(this.WireOffset);
					if (tileEntityPowered2 != null)
					{
						if (this.PowerItemType == PowerItem.PowerItemTypes.ElectricWireRelay && tileEntityPowered2.PowerItemType == PowerItem.PowerItemTypes.ElectricWireRelay)
						{
							this.currentWireNodes[num].SetPulseColor(new Color32(0, 97, byte.MaxValue, byte.MaxValue));
							this.currentWireNodes[num].SetWireRadius(0.005f);
							this.currentWireNodes[num].SetWireDip(0f);
							ElectricWireController electricWireController = this.currentWireNodes[num].GetGameObject().GetComponent<ElectricWireController>();
							if (electricWireController == null)
							{
								electricWireController = this.currentWireNodes[num].GetGameObject().AddComponent<ElectricWireController>();
							}
							electricWireController.TileEntityParent = this as TileEntityPoweredMeleeTrap;
							electricWireController.TileEntityChild = tileEntityPowered2 as TileEntityPoweredMeleeTrap;
							electricWireController.WireNode = this.currentWireNodes[num];
							electricWireController.Init(this.chunk.GetBlock(base.localChunkPos).Block.Properties);
							electricWireController.WireNode.SetWireCanHide(false);
						}
						else if (this.PowerItemType == PowerItem.PowerItemTypes.TripWireRelay && tileEntityPowered2.PowerItemType == PowerItem.PowerItemTypes.TripWireRelay)
						{
							this.currentWireNodes[num].SetPulseColor(Color.magenta);
							this.currentWireNodes[num].SetWireRadius(0.0035f);
							this.currentWireNodes[num].SetWireDip(0f);
							TripWireController tripWireController = this.currentWireNodes[num].GetGameObject().GetComponent<TripWireController>();
							if (tripWireController == null)
							{
								tripWireController = this.currentWireNodes[num].GetGameObject().AddComponent<TripWireController>();
							}
							tripWireController.TileEntityParent = this as TileEntityPoweredTrigger;
							tripWireController.TileEntityChild = tileEntityPowered2 as TileEntityPoweredTrigger;
							tripWireController.WireNode = this.currentWireNodes[num];
							tripWireController.WireNode.SetWireCanHide(false);
						}
						else
						{
							global::UnityEngine.Object.Destroy(this.currentWireNodes[num].GetGameObject().GetComponent<ElectricWireController>());
							global::UnityEngine.Object.Destroy(this.currentWireNodes[num].GetGameObject().GetComponent<TripWireController>());
							this.currentWireNodes[num].SetWireCanHide(true);
						}
					}
					this.currentWireNodes[num].SetEndPosition(vector3i2.ToVector3());
					if (tileEntityPowered2 != null)
					{
						this.currentWireNodes[num].SetEndPositionOffset(tileEntityPowered2.WireOffset + new Vector3(0.5f, 0.5f, 0.5f));
					}
					this.currentWireNodes[num].BuildMesh();
					this.currentWireNodes[num].TogglePulse(flag);
					this.currentWireNodes[num].SetVisible(wiresShowing);
					num++;
				}
			}
		}
		for (int k = num; k < this.currentWireNodes.Count; k++)
		{
			IWireNode wireNode = this.currentWireNodes[num];
			WireManager.Instance.ReturnToPool(wireNode);
			this.currentWireNodes.Remove(wireNode);
		}
		this.wiresDirty = false;
	}

	// Token: 0x06006185 RID: 24965 RVA: 0x0026CDC7 File Offset: 0x0026AFC7
	public void AddWireData(Vector3i child)
	{
		this.wireDataList.Add(child);
		this.SendWireData();
	}

	// Token: 0x06006186 RID: 24966 RVA: 0x0026CDDC File Offset: 0x0026AFDC
	public void SendWireData()
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageWireActions>().Setup(NetPackageWireActions.WireActions.SendWires, base.ToWorldPos(), this.wireDataList, -1), false, -1, -1, -1, null, 192, false);
			return;
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageWireActions>().Setup(NetPackageWireActions.WireActions.SendWires, base.ToWorldPos(), this.wireDataList, -1), false);
	}

	// Token: 0x06006187 RID: 24967 RVA: 0x0026CE50 File Offset: 0x0026B050
	public void CreateWireDataFromPowerItem()
	{
		this.wireDataList.Clear();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			for (int i = 0; i < this.PowerItem.Children.Count; i++)
			{
				this.wireDataList.Add(this.PowerItem.Children[i].Position);
			}
		}
	}

	// Token: 0x06006188 RID: 24968 RVA: 0x0026CEB0 File Offset: 0x0026B0B0
	public void RemoveWires()
	{
		for (int i = 0; i < this.currentWireNodes.Count; i++)
		{
			WireManager.Instance.ReturnToPool(this.currentWireNodes[i]);
		}
		this.currentWireNodes.Clear();
	}

	// Token: 0x06006189 RID: 24969 RVA: 0x0026CEF4 File Offset: 0x0026B0F4
	public void MarkWireDirty()
	{
		this.wiresDirty = true;
	}

	// Token: 0x0600618A RID: 24970 RVA: 0x0026CEFD File Offset: 0x0026B0FD
	public void MarkChanged()
	{
		base.SetModified();
	}

	// Token: 0x0600618B RID: 24971 RVA: 0x0026CF08 File Offset: 0x0026B108
	public void InitializePowerData()
	{
		if (GameManager.Instance == null)
		{
			return;
		}
		ushort num = (ushort)GameManager.Instance.World.GetBlock(base.ToWorldPos()).type;
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			this.PowerItem = PowerManager.Instance.GetPowerItemByWorldPos(base.ToWorldPos());
			if (this.PowerItem == null)
			{
				this.CreatePowerItemForTileEntity(num);
			}
			else
			{
				num = this.PowerItem.BlockID;
			}
			this.PowerItem.AddTileEntity(this);
			base.SetModified();
			this.activateDirty = true;
		}
		this.SetValuesFromBlock(num);
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			this.DrawWires();
		}
	}

	// Token: 0x0600618C RID: 24972 RVA: 0x0026CFB4 File Offset: 0x0026B1B4
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SetValuesFromBlock(ushort blockID)
	{
		if (Block.list[(int)blockID].Properties.Values.ContainsKey("RequiredPower"))
		{
			this.RequiredPower = Convert.ToInt32(Block.list[(int)blockID].Properties.Values["RequiredPower"]);
			return;
		}
		this.RequiredPower = 5;
	}

	// Token: 0x0600618D RID: 24973 RVA: 0x0026D00C File Offset: 0x0026B20C
	public override void UpdateTick(World world)
	{
		base.UpdateTick(world);
		if (this.BlockTransform != null)
		{
			if (this.wiresDirty)
			{
				this.DrawWires();
			}
			if (this.activateDirty)
			{
				this.Activate(this.PowerItem.IsPowered);
				this.activateDirty = false;
			}
		}
	}

	// Token: 0x0600618E RID: 24974 RVA: 0x0026D060 File Offset: 0x0026B260
	public PowerItem CreatePowerItemForTileEntity(ushort blockID)
	{
		if (this.PowerItem == null)
		{
			this.PowerItem = this.CreatePowerItem();
			this.PowerItem.Position = base.ToWorldPos();
			this.PowerItem.BlockID = blockID;
			this.PowerItem.SetValuesFromBlock();
			PowerManager.Instance.AddPowerNode(this.PowerItem, null);
		}
		return this.PowerItem;
	}

	// Token: 0x0600618F RID: 24975 RVA: 0x0026D0C0 File Offset: 0x0026B2C0
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual PowerItem CreatePowerItem()
	{
		return PowerItem.CreateItem(this.PowerItemType);
	}

	// Token: 0x06006190 RID: 24976 RVA: 0x0026D0CD File Offset: 0x0026B2CD
	public override void OnUnload(World world)
	{
		base.OnUnload(world);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			this.PowerItem.RemoveTileEntity(this);
		}
		this.RemoveWires();
	}

	// Token: 0x06006191 RID: 24977 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool Activate(bool activated)
	{
		return false;
	}

	// Token: 0x06006192 RID: 24978 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool ActivateOnce()
	{
		return false;
	}

	// Token: 0x06006193 RID: 24979 RVA: 0x0026D0F4 File Offset: 0x0026B2F4
	public Vector3 GetWireOffset()
	{
		return this.WireOffset;
	}

	// Token: 0x06006194 RID: 24980 RVA: 0x0026C4B5 File Offset: 0x0026A6B5
	public int GetRequiredPower()
	{
		return this.RequiredPower;
	}

	// Token: 0x06006195 RID: 24981 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CanHaveParent(IPowered powered)
	{
		return true;
	}

	// Token: 0x06006196 RID: 24982 RVA: 0x0026D0FC File Offset: 0x0026B2FC
	public void SetParentWithWireTool(IPowered newParentTE, int wiringEntityID)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			PowerItem powerItem = newParentTE.GetPowerItem();
			PowerItem parent = this.PowerItem.Parent;
			PowerManager.Instance.SetParent(this.PowerItem, powerItem);
			if (parent != null && parent.TileEntity != null)
			{
				parent.TileEntity.CreateWireDataFromPowerItem();
				parent.TileEntity.SendWireData();
				parent.TileEntity.RemoveWires();
				parent.TileEntity.DrawWires();
			}
			newParentTE.CreateWireDataFromPowerItem();
			newParentTE.SendWireData();
			newParentTE.RemoveWires();
			newParentTE.DrawWires();
			Manager.BroadcastPlay(base.ToWorldPos().ToVector3(), powerItem.IsPowered ? "wire_live_connect" : "wire_dead_connect", 0f);
		}
		else
		{
			this.parentPosition = ((TileEntity)newParentTE).ToWorldPos();
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageWireActions>().Setup(NetPackageWireActions.WireActions.SetParent, base.ToWorldPos(), new List<Vector3i> { this.parentPosition }, wiringEntityID), false);
			Manager.BroadcastPlay(base.ToWorldPos().ToVector3(), this.IsPowered ? "wire_live_connect" : "wire_dead_connect", 0f);
		}
		base.SetModified();
	}

	// Token: 0x06006197 RID: 24983 RVA: 0x0026D22C File Offset: 0x0026B42C
	public void RemoveParentWithWiringTool(int wiringEntityID)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (this.PowerItem.Parent != null)
			{
				Vector3i position = this.PowerItem.Parent.Position;
				PowerItem parent = this.PowerItem.Parent;
				this.PowerItem.RemoveSelfFromParent();
				if (parent.TileEntity != null)
				{
					parent.TileEntity.CreateWireDataFromPowerItem();
					parent.TileEntity.SendWireData();
					parent.TileEntity.RemoveWires();
					parent.TileEntity.DrawWires();
				}
				Manager.BroadcastPlay(position.ToVector3(), this.PowerItem.IsPowered ? "wire_live_break" : "wire_dead_break", 0f);
			}
		}
		else
		{
			Vector3i vector3i = base.ToWorldPos();
			Vector3 vector = vector3i.ToVector3();
			this.parentPosition = new Vector3i(-9999, -9999, -9999);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageWireActions>().Setup(NetPackageWireActions.WireActions.RemoveParent, vector3i, new List<Vector3i>(), wiringEntityID), false);
			Manager.BroadcastPlay(vector, this.IsPowered ? "wire_live_break" : "wire_dead_break", 0f);
		}
		base.SetModified();
	}

	// Token: 0x06006198 RID: 24984 RVA: 0x0026D349 File Offset: 0x0026B549
	public void SetWireData(List<Vector3i> wireChildren)
	{
		this.wireDataList = wireChildren;
		this.RemoveWires();
		this.DrawWires();
	}

	// Token: 0x06006199 RID: 24985 RVA: 0x001B4338 File Offset: 0x001B2538
	public override TileEntityType GetTileEntityType()
	{
		return TileEntityType.Powered;
	}

	// Token: 0x0600619A RID: 24986 RVA: 0x0026D360 File Offset: 0x0026B560
	public override bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)
	{
		LocalPlayerUI uiforPrimaryPlayer = LocalPlayerUI.GetUIForPrimaryPlayer();
		if (!_success)
		{
			GameManager.ShowTooltip(uiforPrimaryPlayer.entityPlayer, Localization.Get("ttNoInteractItem", false, null), string.Empty, "ui_denied", null, false, false, 0f);
			return false;
		}
		((XUiC_PoweredGenericWindowGroup)((XUiWindowGroup)uiforPrimaryPlayer.windowManager.GetWindow(this.WindowGroupToOpen)).Controller).TileEntity = this;
		uiforPrimaryPlayer.windowManager.Open(this.WindowGroupToOpen, true);
		return true;
	}

	// Token: 0x04004C8B RID: 19595
	[PublicizedFrom(EAccessModifier.Protected)]
	public const int ver = 1;

	// Token: 0x04004C8C RID: 19596
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool wiresDirty;

	// Token: 0x04004C8D RID: 19597
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isPlayerPlaced;

	// Token: 0x04004C8E RID: 19598
	public PowerItem.PowerItemTypes PowerItemType = PowerItem.PowerItemTypes.Consumer;

	// Token: 0x04004C8F RID: 19599
	[PublicizedFrom(EAccessModifier.Protected)]
	public PowerItem PowerItem;

	// Token: 0x04004C90 RID: 19600
	public Vector3 WireOffset = Vector3.zero;

	// Token: 0x04004C91 RID: 19601
	public float CenteredPitch;

	// Token: 0x04004C92 RID: 19602
	public float CenteredYaw;

	// Token: 0x04004C93 RID: 19603
	public string WindowGroupToOpen = string.Empty;

	// Token: 0x04004C94 RID: 19604
	[PublicizedFrom(EAccessModifier.Private)]
	public bool needBlockData;

	// Token: 0x04004C95 RID: 19605
	[PublicizedFrom(EAccessModifier.Private)]
	public int requiredPower;

	// Token: 0x04004C96 RID: 19606
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isPowered;

	// Token: 0x04004C97 RID: 19607
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform blockTransform;

	// Token: 0x04004C98 RID: 19608
	[PublicizedFrom(EAccessModifier.Private)]
	public List<IWireNode> currentWireNodes = new List<IWireNode>();

	// Token: 0x04004C99 RID: 19609
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Vector3i> wireDataList = new List<Vector3i>();

	// Token: 0x04004C9A RID: 19610
	[PublicizedFrom(EAccessModifier.Private)]
	public bool activateDirty;

	// Token: 0x04004C9B RID: 19611
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i parentPosition = new Vector3i(-9999, -9999, -9999);
}
