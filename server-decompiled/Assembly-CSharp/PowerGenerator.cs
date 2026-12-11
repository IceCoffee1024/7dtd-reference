using System;
using System.Globalization;

// Token: 0x0200091C RID: 2332
public class PowerGenerator : PowerSource
{
	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x060042DC RID: 17116 RVA: 0x00080CE6 File Offset: 0x0007EEE6
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.Generator;
		}
	}

	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x060042DD RID: 17117 RVA: 0x001A41E5 File Offset: 0x001A23E5
	public override string OnSound
	{
		get
		{
			return "generator_start";
		}
	}

	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x060042DE RID: 17118 RVA: 0x001A41EC File Offset: 0x001A23EC
	public override string OffSound
	{
		get
		{
			return "generator_stop";
		}
	}

	// Token: 0x060042DF RID: 17119 RVA: 0x001A41F3 File Offset: 0x001A23F3
	public override void read(PooledBinaryReader _br, byte _version)
	{
		base.read(_br, _version);
		this.CurrentFuel = _br.ReadUInt16();
	}

	// Token: 0x060042E0 RID: 17120 RVA: 0x001A4209 File Offset: 0x001A2409
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.CurrentFuel);
	}

	// Token: 0x060042E1 RID: 17121 RVA: 0x001A421E File Offset: 0x001A241E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool ShouldAutoTurnOff()
	{
		return this.CurrentFuel <= 0;
	}

	// Token: 0x060042E2 RID: 17122 RVA: 0x001A422C File Offset: 0x001A242C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void TickPowerGeneration()
	{
		if ((float)(this.MaxPower - this.CurrentPower) >= this.OutputPerFuel && this.CurrentFuel > 0)
		{
			this.CurrentFuel -= 1;
			this.CurrentPower += (ushort)this.OutputPerFuel;
		}
	}

	// Token: 0x060042E3 RID: 17123 RVA: 0x001A427C File Offset: 0x001A247C
	public override void SetValuesFromBlock()
	{
		base.SetValuesFromBlock();
		Block block = Block.list[(int)this.BlockID];
		if (block.Properties.Values.ContainsKey("MaxPower"))
		{
			this.MaxPower = ushort.Parse(block.Properties.Values["MaxPower"]);
		}
		if (block.Properties.Values.ContainsKey("MaxFuel"))
		{
			this.MaxFuel = ushort.Parse(block.Properties.Values["MaxFuel"]);
		}
		else
		{
			this.MaxFuel = 1000;
		}
		if (block.Properties.Values.ContainsKey("OutputPerFuel"))
		{
			this.OutputPerFuel = StringParsers.ParseFloat(block.Properties.Values["OutputPerFuel"], 0, -1, NumberStyles.Any);
			return;
		}
		this.OutputPerFuel = 100f;
	}

	// Token: 0x0400364E RID: 13902
	public ushort CurrentFuel;

	// Token: 0x0400364F RID: 13903
	public ushort MaxFuel;

	// Token: 0x04003650 RID: 13904
	public float OutputPerFuel;
}
