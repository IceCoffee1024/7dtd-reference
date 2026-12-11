using System;

// Token: 0x0200091A RID: 2330
public class PowerConsumerSingle : PowerItem
{
	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x060042D0 RID: 17104 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.ConsumerToggle;
		}
	}

	// Token: 0x060042D1 RID: 17105 RVA: 0x001A3FAC File Offset: 0x001A21AC
	public override void HandlePowerUpdate(bool isOn)
	{
		bool isPowered = this.isPowered;
		if (isPowered && this.lastActivate != isPowered && this.TileEntity != null)
		{
			this.TileEntity.ActivateOnce();
		}
		this.lastActivate = isPowered;
		if (this.PowerChildren())
		{
			for (int i = 0; i < this.Children.Count; i++)
			{
				this.Children[i].HandlePowerUpdate(isOn);
			}
		}
	}

	// Token: 0x060042D2 RID: 17106 RVA: 0x001A4018 File Offset: 0x001A2218
	public override void SetValuesFromBlock()
	{
		base.SetValuesFromBlock();
		Block block = Block.list[(int)this.BlockID];
		if (block.Properties.Values.ContainsKey("RequiredPower"))
		{
			this.RequiredPower = ushort.Parse(block.Properties.Values["RequiredPower"]);
		}
	}

	// Token: 0x0400364C RID: 13900
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastActivate;
}
