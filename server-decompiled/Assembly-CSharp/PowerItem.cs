using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200091D RID: 2333
public class PowerItem
{
	// Token: 0x1700073C RID: 1852
	// (get) Token: 0x060042E5 RID: 17125 RVA: 0x001A4361 File Offset: 0x001A2561
	public virtual bool IsPowered
	{
		get
		{
			return this.isPowered;
		}
	}

	// Token: 0x060042E6 RID: 17126 RVA: 0x001A4369 File Offset: 0x001A2569
	public PowerItem()
	{
		this.Children = new List<PowerItem>();
	}

	// Token: 0x060042E7 RID: 17127 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CanParent(PowerItem newParent)
	{
		return true;
	}

	// Token: 0x1700073D RID: 1853
	// (get) Token: 0x060042E8 RID: 17128 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual int InputCount
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700073E RID: 1854
	// (get) Token: 0x060042E9 RID: 17129 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.Consumer;
		}
	}

	// Token: 0x060042EA RID: 17130 RVA: 0x001A438E File Offset: 0x001A258E
	public virtual void AddTileEntity(TileEntityPowered tileEntityPowered)
	{
		if (this.TileEntity == null)
		{
			this.TileEntity = tileEntityPowered;
			this.TileEntity.CreateWireDataFromPowerItem();
		}
		this.TileEntity.MarkWireDirty();
	}

	// Token: 0x060042EB RID: 17131 RVA: 0x001A43B5 File Offset: 0x001A25B5
	public void RemoveTileEntity(TileEntityPowered tileEntityPowered)
	{
		if (this.TileEntity == tileEntityPowered)
		{
			this.TileEntity = null;
		}
	}

	// Token: 0x060042EC RID: 17132 RVA: 0x001A43C7 File Offset: 0x001A25C7
	public virtual PowerItem GetRoot()
	{
		if (this.Parent != null)
		{
			return this.Parent.GetRoot();
		}
		return this;
	}

	// Token: 0x060042ED RID: 17133 RVA: 0x001A43E0 File Offset: 0x001A25E0
	public virtual void read(PooledBinaryReader _br, byte _version)
	{
		this.BlockID = _br.ReadUInt16();
		this.SetValuesFromBlock();
		this.Position = StreamUtils.ReadVector3i(_br);
		if (_br.ReadBoolean())
		{
			PowerManager.Instance.SetParent(this, PowerManager.Instance.GetPowerItemByWorldPos(StreamUtils.ReadVector3i(_br)));
		}
		int num = (int)_br.ReadByte();
		this.Children.Clear();
		for (int i = 0; i < num; i++)
		{
			PowerItem powerItem = PowerItem.CreateItem((PowerItem.PowerItemTypes)_br.ReadByte());
			powerItem.read(_br, _version);
			PowerManager.Instance.AddPowerNode(powerItem, this);
		}
	}

	// Token: 0x060042EE RID: 17134 RVA: 0x001A446C File Offset: 0x001A266C
	public void RemoveSelfFromParent()
	{
		PowerManager.Instance.RemoveParent(this);
	}

	// Token: 0x060042EF RID: 17135 RVA: 0x001A447C File Offset: 0x001A267C
	public virtual void write(PooledBinaryWriter _bw)
	{
		_bw.Write(this.BlockID);
		StreamUtils.Write(_bw, this.Position);
		_bw.Write(this.Parent != null);
		if (this.Parent != null)
		{
			StreamUtils.Write(_bw, this.Parent.Position);
		}
		_bw.Write((byte)this.Children.Count);
		for (int i = 0; i < this.Children.Count; i++)
		{
			_bw.Write((byte)this.Children[i].PowerItemType);
			this.Children[i].write(_bw);
		}
	}

	// Token: 0x060042F0 RID: 17136 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool PowerChildren()
	{
		return true;
	}

	// Token: 0x060042F1 RID: 17137 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void IsPoweredChanged(bool newPowered)
	{
	}

	// Token: 0x060042F2 RID: 17138 RVA: 0x001A451C File Offset: 0x001A271C
	public virtual void HandlePowerReceived(ref ushort power)
	{
		ushort num = (ushort)Mathf.Min((int)this.RequiredPower, (int)power);
		bool flag = num == this.RequiredPower;
		if (flag != this.isPowered)
		{
			this.isPowered = flag;
			this.IsPoweredChanged(flag);
			if (this.TileEntity != null)
			{
				this.TileEntity.SetModified();
			}
		}
		power -= num;
		if (power <= 0)
		{
			return;
		}
		if (this.PowerChildren())
		{
			for (int i = 0; i < this.Children.Count; i++)
			{
				this.Children[i].HandlePowerReceived(ref power);
				if (power <= 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x060042F3 RID: 17139 RVA: 0x001A45B0 File Offset: 0x001A27B0
	[PublicizedFrom(EAccessModifier.Internal)]
	public PowerItem GetChild(Vector3 childPosition)
	{
		Vector3i vector3i = new Vector3i(childPosition);
		for (int i = 0; i < this.Children.Count; i++)
		{
			if (this.Children[i].Position == vector3i)
			{
				return this.Children[i];
			}
		}
		return null;
	}

	// Token: 0x060042F4 RID: 17140 RVA: 0x001A4604 File Offset: 0x001A2804
	[PublicizedFrom(EAccessModifier.Internal)]
	public bool HasChild(Vector3 child)
	{
		Vector3i vector3i = new Vector3i(child);
		for (int i = 0; i < this.Children.Count; i++)
		{
			if (this.Children[i].Position == vector3i)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060042F5 RID: 17141 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void HandlePowerUpdate(bool isOn)
	{
	}

	// Token: 0x060042F6 RID: 17142 RVA: 0x001A464C File Offset: 0x001A284C
	public virtual void HandleDisconnect()
	{
		if (this.isPowered)
		{
			this.IsPoweredChanged(false);
		}
		this.isPowered = false;
		this.HandlePowerUpdate(false);
		for (int i = 0; i < this.Children.Count; i++)
		{
			this.Children[i].HandleDisconnect();
		}
	}

	// Token: 0x060042F7 RID: 17143 RVA: 0x001A46A0 File Offset: 0x001A28A0
	public static PowerItem CreateItem(PowerItem.PowerItemTypes itemType)
	{
		switch (itemType)
		{
		case PowerItem.PowerItemTypes.Consumer:
			return new PowerConsumer();
		case PowerItem.PowerItemTypes.ConsumerToggle:
			return new PowerConsumerToggle();
		case PowerItem.PowerItemTypes.Trigger:
			return new PowerTrigger();
		case PowerItem.PowerItemTypes.Timer:
			return new PowerTimerRelay();
		case PowerItem.PowerItemTypes.Generator:
			return new PowerGenerator();
		case PowerItem.PowerItemTypes.SolarPanel:
			return new PowerSolarPanel();
		case PowerItem.PowerItemTypes.BatteryBank:
			return new PowerBatteryBank();
		case PowerItem.PowerItemTypes.RangedTrap:
			return new PowerRangedTrap();
		case PowerItem.PowerItemTypes.ElectricWireRelay:
			return new PowerElectricWireRelay();
		case PowerItem.PowerItemTypes.TripWireRelay:
			return new PowerTripWireRelay();
		case PowerItem.PowerItemTypes.PressurePlate:
			return new PowerPressurePlate();
		default:
			return new PowerItem();
		}
	}

	// Token: 0x060042F8 RID: 17144 RVA: 0x001A472C File Offset: 0x001A292C
	public virtual void SetValuesFromBlock()
	{
		Block block = Block.list[(int)this.BlockID];
		if (block.Properties.Values.ContainsKey("RequiredPower"))
		{
			this.RequiredPower = ushort.Parse(block.Properties.Values["RequiredPower"]);
		}
	}

	// Token: 0x060042F9 RID: 17145 RVA: 0x001A4780 File Offset: 0x001A2980
	public void ClearChildren()
	{
		for (int i = 0; i < this.Children.Count; i++)
		{
			PowerManager.Instance.RemoveChild(this.Children[i]);
		}
		if (this.TileEntity != null)
		{
			this.TileEntity.DrawWires();
		}
	}

	// Token: 0x060042FA RID: 17146 RVA: 0x001A47CC File Offset: 0x001A29CC
	public void SendHasLocalChangesToRoot()
	{
		this.hasChangesLocal = true;
		for (PowerItem powerItem = this.Parent; powerItem != null; powerItem = powerItem.Parent)
		{
			powerItem.hasChangesLocal = true;
		}
	}

	// Token: 0x04003651 RID: 13905
	public PowerItem Parent;

	// Token: 0x04003652 RID: 13906
	public Vector3i Position;

	// Token: 0x04003653 RID: 13907
	public PowerItem Root;

	// Token: 0x04003654 RID: 13908
	public ushort Depth = ushort.MaxValue;

	// Token: 0x04003655 RID: 13909
	public ushort BlockID;

	// Token: 0x04003656 RID: 13910
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool hasChangesLocal;

	// Token: 0x04003657 RID: 13911
	public ushort RequiredPower = 5;

	// Token: 0x04003658 RID: 13912
	public List<PowerItem> Children;

	// Token: 0x04003659 RID: 13913
	public TileEntityPowered TileEntity;

	// Token: 0x0400365A RID: 13914
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isPowered;

	// Token: 0x0200091E RID: 2334
	public enum PowerItemTypes
	{
		// Token: 0x0400365C RID: 13916
		None,
		// Token: 0x0400365D RID: 13917
		Consumer,
		// Token: 0x0400365E RID: 13918
		ConsumerToggle,
		// Token: 0x0400365F RID: 13919
		Trigger,
		// Token: 0x04003660 RID: 13920
		Timer,
		// Token: 0x04003661 RID: 13921
		Generator,
		// Token: 0x04003662 RID: 13922
		SolarPanel,
		// Token: 0x04003663 RID: 13923
		BatteryBank,
		// Token: 0x04003664 RID: 13924
		RangedTrap,
		// Token: 0x04003665 RID: 13925
		ElectricWireRelay,
		// Token: 0x04003666 RID: 13926
		TripWireRelay,
		// Token: 0x04003667 RID: 13927
		PressurePlate
	}
}
