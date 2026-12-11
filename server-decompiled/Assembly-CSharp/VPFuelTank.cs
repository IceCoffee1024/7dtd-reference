using System;
using UnityEngine.Scripting;

// Token: 0x02000CBB RID: 3259
[Preserve]
public class VPFuelTank : VehiclePart
{
	// Token: 0x06006360 RID: 25440 RVA: 0x00275040 File Offset: 0x00273240
	public VPFuelTank()
	{
		this.fuelLevel = 0f;
	}

	// Token: 0x06006361 RID: 25441 RVA: 0x00275054 File Offset: 0x00273254
	public override void SetProperties(DynamicProperties _properties)
	{
		base.SetProperties(_properties);
		StringParsers.TryParseFloat(base.GetProperty("capacity"), out this.fuelCapacity);
		if (this.fuelCapacity < 1f)
		{
			this.fuelCapacity = 1f;
		}
		this.fuelLevel = this.fuelCapacity;
	}

	// Token: 0x06006362 RID: 25442 RVA: 0x002750A3 File Offset: 0x002732A3
	public override void HandleEvent(VehiclePart.Event _event, VehiclePart _part, float _amount)
	{
		if (_event == VehiclePart.Event.FuelRemove)
		{
			this.AddFuel(-_amount);
		}
	}

	// Token: 0x06006363 RID: 25443 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsBroken()
	{
		return false;
	}

	// Token: 0x06006364 RID: 25444 RVA: 0x002750B1 File Offset: 0x002732B1
	public float GetFuelLevel()
	{
		if (this.IsBroken())
		{
			return 0f;
		}
		return this.fuelLevel;
	}

	// Token: 0x06006365 RID: 25445 RVA: 0x002750C7 File Offset: 0x002732C7
	public float GetMaxFuelLevel()
	{
		if (this.IsBroken())
		{
			return 0f;
		}
		return this.fuelCapacity * this.vehicle.EffectFuelMaxPer;
	}

	// Token: 0x06006366 RID: 25446 RVA: 0x002750EC File Offset: 0x002732EC
	public float GetFuelLevelPercent()
	{
		if (this.IsBroken())
		{
			return 0f;
		}
		float num = this.fuelLevel / (this.fuelCapacity * this.vehicle.EffectFuelMaxPer);
		if (num > 1f)
		{
			num = 1f;
		}
		return num;
	}

	// Token: 0x06006367 RID: 25447 RVA: 0x00275130 File Offset: 0x00273330
	public void SetFuelLevel(float _fuelLevel)
	{
		if (_fuelLevel <= 0f)
		{
			this.fuelLevel = 0f;
			if (EntityVehicle.VehicleFuelUsageModifier > 0f)
			{
				this.vehicle.FireEvent(VehiclePart.Event.FuelEmpty, this, 0f);
				return;
			}
		}
		else
		{
			float num = this.fuelCapacity * this.vehicle.EffectFuelMaxPer;
			if (_fuelLevel > num)
			{
				_fuelLevel = num;
			}
			this.fuelLevel = _fuelLevel;
		}
	}

	// Token: 0x06006368 RID: 25448 RVA: 0x00275190 File Offset: 0x00273390
	public void AddFuel(float _amount)
	{
		this.SetFuelLevel(this.fuelLevel + _amount);
	}

	// Token: 0x04004D85 RID: 19845
	[PublicizedFrom(EAccessModifier.Private)]
	public float fuelCapacity;

	// Token: 0x04004D86 RID: 19846
	[PublicizedFrom(EAccessModifier.Private)]
	public float fuelLevel;
}
