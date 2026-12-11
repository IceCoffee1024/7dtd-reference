using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio;
using UnityEngine;

// Token: 0x02000C84 RID: 3204
public class TileEntityCollector : TileEntity, IInventory
{
	// Token: 0x170009F9 RID: 2553
	// (get) Token: 0x060060F9 RID: 24825 RVA: 0x00268578 File Offset: 0x00266778
	// (set) Token: 0x060060FA RID: 24826 RVA: 0x0026859D File Offset: 0x0026679D
	public Vector2i containerSize
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			this.containerSizeInternal.x = 3;
			this.containerSizeInternal.y = this.OutputWindowHeight;
			return this.containerSizeInternal;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.containerSizeInternal = value;
		}
	}

	// Token: 0x170009FA RID: 2554
	// (get) Token: 0x060060FB RID: 24827 RVA: 0x002685A8 File Offset: 0x002667A8
	public BlockCollector collector
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return base.blockValue.Block as BlockCollector;
		}
	}

	// Token: 0x060060FC RID: 24828 RVA: 0x002685C8 File Offset: 0x002667C8
	public string[] GetFuelTypes()
	{
		List<string> list = new List<string>();
		foreach (string text in this.collector.Outputs)
		{
			BlockCollector.OutputType outputType = this.collector.GetOutputType(text);
			foreach (string text2 in this.collector.GetFuelType(outputType.Fuel).Items)
			{
				list.Add(text2);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060060FD RID: 24829 RVA: 0x00268648 File Offset: 0x00266848
	public string[] GetCatalystTypes()
	{
		return this.collector.CatalystTypes;
	}

	// Token: 0x060060FE RID: 24830 RVA: 0x00268655 File Offset: 0x00266855
	[PublicizedFrom(EAccessModifier.Private)]
	public int getFuelCost(BlockCollector.OutputType outputType)
	{
		return this.collector.GetSandboxModifiedFuelNeeded(outputType.FuelCost);
	}

	// Token: 0x060060FF RID: 24831 RVA: 0x00268668 File Offset: 0x00266868
	[PublicizedFrom(EAccessModifier.Private)]
	public int getAdditionalFuelCost(BlockCollector.OutputType outputType)
	{
		return outputType.AdditionalFuelCost;
	}

	// Token: 0x06006100 RID: 24832 RVA: 0x00268670 File Offset: 0x00266870
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong getCurrentConvertSpeed(BlockCollector.OutputType outputType)
	{
		return (ulong)((long)(this.HasModSpeed ? outputType.ModdedConvertSpeedMultiplier : 1));
	}

	// Token: 0x06006101 RID: 24833 RVA: 0x00268684 File Offset: 0x00266884
	[PublicizedFrom(EAccessModifier.Private)]
	public int getCurrentConvertCount(BlockCollector.OutputType outputType)
	{
		int num = 0;
		int catalystCount = this.getCatalystCount();
		int num2;
		if (!this.collector.CatalystRequirements.TryGetValue(outputType.Name, out num2))
		{
			num2 = 0;
		}
		if (catalystCount >= num2)
		{
			int num3;
			if (!this.collector.CatalystMultipliers.TryGetValue(outputType.Name, out num3))
			{
				num3 = 1;
			}
			if (this.collector.UsesCatalyst() && num3 > 0)
			{
				num = this.getCatalystCount() * num3;
			}
			else
			{
				num = (this.HasModCount ? outputType.ModdedConvertCountMultiplier : 1);
			}
		}
		return this.collector.GetSandboxModifiedOutput(num);
	}

	// Token: 0x06006102 RID: 24834 RVA: 0x00268710 File Offset: 0x00266910
	[PublicizedFrom(EAccessModifier.Private)]
	public int getCatalystCount()
	{
		int num = 0;
		for (int i = 0; i < this.CatalystSlots.Length; i++)
		{
			ItemStack itemStack = this.CatalystSlots[i];
			if (!itemStack.IsEmpty())
			{
				string name = itemStack.itemValue.ItemClass.Name;
				string[] catalystTypes = this.collector.CatalystTypes;
				for (int j = 0; j < catalystTypes.Length; j++)
				{
					if (catalystTypes[j] == name)
					{
						num++;
						break;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x06006103 RID: 24835 RVA: 0x00268788 File Offset: 0x00266988
	public bool IsSlotDisabled(int _slot)
	{
		BlockCollector.OutputType outputType = this.collector.GetOutputType(this.collector.Outputs[_slot]);
		return this.isDisabled(outputType);
	}

	// Token: 0x06006104 RID: 24836 RVA: 0x002687B5 File Offset: 0x002669B5
	public BlockCollector.OutputType GetSlotOutputType(int slot)
	{
		return this.collector.GetOutputType(this.collector.Outputs[slot]);
	}

	// Token: 0x06006105 RID: 24837 RVA: 0x002687D0 File Offset: 0x002669D0
	[PublicizedFrom(EAccessModifier.Private)]
	public bool anyEnabled()
	{
		bool flag = false;
		foreach (string text in this.collector.Outputs)
		{
			BlockCollector.OutputType outputType = this.collector.GetOutputType(text);
			flag |= !this.isDisabled(outputType);
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	// Token: 0x06006106 RID: 24838 RVA: 0x0026881D File Offset: 0x00266A1D
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDisabled(BlockCollector.OutputType _outputType)
	{
		return this.isBlocked || this.outputTypeIsOutOfFuel(_outputType) || this.isUnderwater || this.outputTypeIsFull(_outputType);
	}

	// Token: 0x06006107 RID: 24839 RVA: 0x00268844 File Offset: 0x00266A44
	[PublicizedFrom(EAccessModifier.Private)]
	public bool outputTypeIsFull(BlockCollector.OutputType outputType)
	{
		bool flag;
		if (!this.isFull.TryGetValue(outputType.Name, out flag))
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06006108 RID: 24840 RVA: 0x0026886C File Offset: 0x00266A6C
	[PublicizedFrom(EAccessModifier.Private)]
	public bool outputTypeIsOutOfFuel(BlockCollector.OutputType outputType)
	{
		bool flag;
		if (!this.outOfFuel.TryGetValue(outputType.Name, out flag))
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06006109 RID: 24841 RVA: 0x00268894 File Offset: 0x00266A94
	[PublicizedFrom(EAccessModifier.Private)]
	public void safeIstackArrayCopy(ItemStack[] inArray, ItemStack[] outArray)
	{
		int i;
		for (i = 0; i < inArray.Length; i++)
		{
			if (i >= outArray.Length)
			{
				break;
			}
			outArray[i] = inArray[i].Clone();
		}
		while (i < outArray.Length)
		{
			outArray[i] = ItemStack.Empty;
			i++;
		}
	}

	// Token: 0x0600610A RID: 24842 RVA: 0x002688D4 File Offset: 0x00266AD4
	[PublicizedFrom(EAccessModifier.Private)]
	public void safeFillArrayCopy(float[] inArray, float[] outArray)
	{
		int i;
		for (i = 0; i < inArray.Length; i++)
		{
			if (i >= outArray.Length)
			{
				break;
			}
			outArray[i] = inArray[i];
		}
		while (i < outArray.Length)
		{
			outArray[i] = -1f;
			i++;
		}
	}

	// Token: 0x0600610B RID: 24843 RVA: 0x00268910 File Offset: 0x00266B10
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] safeItemStackArray(int count)
	{
		ItemStack[] array = new ItemStack[count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ItemStack.Empty;
		}
		return array;
	}

	// Token: 0x170009FB RID: 2555
	// (get) Token: 0x0600610C RID: 24844 RVA: 0x0026893B File Offset: 0x00266B3B
	// (set) Token: 0x0600610D RID: 24845 RVA: 0x0026896E File Offset: 0x00266B6E
	public ItemStack[] Items
	{
		get
		{
			if (this.itemsInternal == null)
			{
				this.itemsInternal = this.safeItemStackArray(this.containerSize.x * this.containerSize.y);
			}
			return this.itemsInternal;
		}
		set
		{
			this.safeIstackArrayCopy(value, this.Items);
		}
	}

	// Token: 0x170009FC RID: 2556
	// (get) Token: 0x0600610E RID: 24846 RVA: 0x0026897D File Offset: 0x00266B7D
	public ItemStack[] ModSlots
	{
		get
		{
			if (this.modSlotsInternal == null)
			{
				this.modSlotsInternal = this.safeItemStackArray(3);
			}
			return this.modSlotsInternal;
		}
	}

	// Token: 0x0600610F RID: 24847 RVA: 0x0026899A File Offset: 0x00266B9A
	public void SetModSlots(ItemStack[] value, bool fromRead = false)
	{
		this.safeIstackArrayCopy(value, this.ModSlots);
		this.visibleChanged = true;
		this.modsChanged = true;
		this.HandleModChanged(fromRead);
	}

	// Token: 0x170009FD RID: 2557
	// (get) Token: 0x06006110 RID: 24848 RVA: 0x002689BE File Offset: 0x00266BBE
	// (set) Token: 0x06006111 RID: 24849 RVA: 0x002689E0 File Offset: 0x00266BE0
	public ItemStack[] FuelSlots
	{
		get
		{
			if (this.fuelSlotsInternal == null)
			{
				this.fuelSlotsInternal = this.safeItemStackArray(this.FuelGridLength);
			}
			return this.fuelSlotsInternal;
		}
		set
		{
			this.safeIstackArrayCopy(value, this.FuelSlots);
			this.visibleChanged = true;
		}
	}

	// Token: 0x170009FE RID: 2558
	// (get) Token: 0x06006112 RID: 24850 RVA: 0x002689F6 File Offset: 0x00266BF6
	public int FuelGridHeight
	{
		get
		{
			return this.collector.FuelGridInitialHeight;
		}
	}

	// Token: 0x170009FF RID: 2559
	// (get) Token: 0x06006113 RID: 24851 RVA: 0x00268A03 File Offset: 0x00266C03
	public int FuelGridLength
	{
		get
		{
			return this.FuelGridHeight * 3;
		}
	}

	// Token: 0x17000A00 RID: 2560
	// (get) Token: 0x06006114 RID: 24852 RVA: 0x00268A0D File Offset: 0x00266C0D
	public int CatalystGridHeight
	{
		get
		{
			return this.collector.CatalystGridInitialHeight + (this.HasModExpand ? 1 : 0);
		}
	}

	// Token: 0x17000A01 RID: 2561
	// (get) Token: 0x06006115 RID: 24853 RVA: 0x00268A27 File Offset: 0x00266C27
	public int OutputWindowHeight
	{
		get
		{
			return this.collector.OutputGridInitialHeight + (this.HasModExpand ? 1 : 0);
		}
	}

	// Token: 0x17000A02 RID: 2562
	// (get) Token: 0x06006116 RID: 24854 RVA: 0x00268A41 File Offset: 0x00266C41
	public int CatalystGridLength
	{
		get
		{
			return this.CatalystGridHeight * 3;
		}
	}

	// Token: 0x17000A03 RID: 2563
	// (get) Token: 0x06006117 RID: 24855 RVA: 0x00268A4B File Offset: 0x00266C4B
	// (set) Token: 0x06006118 RID: 24856 RVA: 0x00268A6D File Offset: 0x00266C6D
	public ItemStack[] CatalystSlots
	{
		get
		{
			if (this.catalystSlotsInternal == null)
			{
				this.catalystSlotsInternal = this.safeItemStackArray(this.CatalystGridLength);
			}
			return this.catalystSlotsInternal;
		}
		set
		{
			this.safeIstackArrayCopy(value, this.CatalystSlots);
			this.visibleChanged = true;
		}
	}

	// Token: 0x06006119 RID: 24857 RVA: 0x00268A84 File Offset: 0x00266C84
	public TileEntityCollector(Chunk _chunk)
		: base(_chunk)
	{
	}

	// Token: 0x0600611A RID: 24858 RVA: 0x00268AFC File Offset: 0x00266CFC
	[PublicizedFrom(EAccessModifier.Private)]
	public TileEntityCollector(TileEntityCollector _other)
		: base(null)
	{
		this.containerSize = _other.containerSize;
		this.Items = _other.Items;
		this.FuelSlots = _other.FuelSlots;
		this.CatalystSlots = _other.CatalystSlots;
		this.SetModSlots(_other.ModSlots, false);
		this.worldTimeTouched = _other.worldTimeTouched;
		this.bUserAccessing = _other.bUserAccessing;
	}

	// Token: 0x0600611B RID: 24859 RVA: 0x00268BCC File Offset: 0x00266DCC
	public void SetupModMeshes()
	{
		BlockEntityData blockEntity = base.GetChunk().GetBlockEntity(base.ToWorldPos());
		if (blockEntity != null && blockEntity.transform != null)
		{
			int num = this.collector.ModTransformEnableNames.Length;
			this.modEnableRenderers = new GameObject[num];
			this.modDisableRenderers = new GameObject[num];
			List<Transform> list = new List<Transform>();
			blockEntity.transform.GetComponentsInChildren<Transform>(true, list);
			for (int i = 0; i < num; i++)
			{
				this.modEnableRenderers[i] = null;
				if (!string.IsNullOrEmpty(this.collector.ModTransformEnableNames[i]))
				{
					foreach (Transform transform in list)
					{
						if (transform.name == this.collector.ModTransformEnableNames[i])
						{
							this.modEnableRenderers[i] = transform.gameObject;
							break;
						}
					}
				}
				this.modDisableRenderers[i] = null;
				if (!string.IsNullOrEmpty(this.collector.ModTransformDisableNames[i]))
				{
					foreach (Transform transform2 in list)
					{
						if (transform2.name == this.collector.ModTransformDisableNames[i])
						{
							this.modDisableRenderers[i] = transform2.gameObject;
							break;
						}
					}
				}
			}
			this.modMeshesSetup = true;
		}
	}

	// Token: 0x0600611C RID: 24860 RVA: 0x00268D5C File Offset: 0x00266F5C
	public override void OnDestroy()
	{
		if (this.collector != null)
		{
			Manager.BroadcastStop(base.ToWorldPos(), this.collector.RunningSound);
		}
		base.OnDestroy();
	}

	// Token: 0x0600611D RID: 24861 RVA: 0x00268D87 File Offset: 0x00266F87
	public override TileEntity Clone()
	{
		return new TileEntityCollector(this);
	}

	// Token: 0x0600611E RID: 24862 RVA: 0x00268D90 File Offset: 0x00266F90
	public override void UpdateTick(World world)
	{
		base.UpdateTick(world);
		this.HandleUpdate(world);
		Vector3? vector = new Vector3?(base.ToWorldCenterPos());
		if (vector.Value == Vector3.zero)
		{
			vector = null;
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageTileEntity>().Setup(this, StreamModeWrite.ToClient), true, -1, -1, -1, vector, 192, false);
	}

	// Token: 0x0600611F RID: 24863 RVA: 0x00268DF4 File Offset: 0x00266FF4
	public void HandleUpdate(World world)
	{
		this.HandleModChanged(false);
		this.isUnderwater = base.blockValue.Block.IsUnderwater(GameManager.Instance.World, base.ToWorldPos(), base.blockValue);
		if (this.countdownBlockedCheck.HasPassed())
		{
			this.isBlocked = this.HandleSkyCheck();
			this.countdownBlockedCheck.ResetAndRestart();
		}
		bool flag = false;
		foreach (KeyValuePair<BlockCollector.OutputType, List<int>> keyValuePair in this.collector.OrderedSlotOutputs)
		{
			flag |= this.handleUpdateForOutputType(world, keyValuePair.Key, keyValuePair.Value);
		}
		if (flag)
		{
			base.NotifyListeners();
			base.emitHeatMapEvent(world, EnumAIDirectorChunkEvent.Campfire);
			this.setModified();
		}
		int num = (this.anyEnabled() ? 1 : 0);
		if (this.productionEnabled < 1 && num == 1)
		{
			if (this.productionEnabled > -1)
			{
				Manager.BroadcastPlay(base.ToWorldPos(), this.collector.ActivateSound, 0f);
			}
			Manager.BroadcastPlay(base.ToWorldPos(), this.collector.RunningSound, 0f);
		}
		else if (this.productionEnabled == 1 && num < 1)
		{
			Manager.BroadcastStop(base.ToWorldPos(), this.collector.RunningSound);
		}
		this.productionEnabled = num;
	}

	// Token: 0x06006120 RID: 24864 RVA: 0x00268F68 File Offset: 0x00267168
	[PublicizedFrom(EAccessModifier.Private)]
	public int getFirstFreeIndex(List<int> _slotIndices)
	{
		int num = -1;
		foreach (int num2 in _slotIndices)
		{
			if (num2 < this.Items.Length)
			{
				ItemStack itemStack = this.Items[num2];
				if (itemStack == null || itemStack.IsEmpty())
				{
					num = num2;
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06006121 RID: 24865 RVA: 0x00268FD8 File Offset: 0x002671D8
	[PublicizedFrom(EAccessModifier.Private)]
	public bool handleUpdateForOutputType(World world, BlockCollector.OutputType _outputType, List<int> _slotIndicess)
	{
		bool flag = false;
		BlockCollector.FuelType fuelType = this.collector.GetFuelType(_outputType.Fuel);
		this.outOfFuel[_outputType.Name] = this.getMaxProductionCount(_outputType, fuelType) <= 0;
		int num = this.getFirstFreeIndex(_slotIndicess);
		this.isFull[_outputType.Name] = num < 0;
		bool flag2 = this.isDisabled(_outputType);
		bool flag3 = this.wasDisabled < 0 || this.wasDisabled != (flag2 ? 1 : 0);
		this.wasDisabled = (flag2 ? 1 : 0);
		if (flag2)
		{
			this.resetTimeValues(_outputType);
		}
		if (flag3)
		{
			this.setModified();
		}
		this.worldTimeTouched = world.worldTime;
		ulong worldTime = world.worldTime;
		ulong num2;
		if (!this.lastWorldTimes.TryGetValue(_outputType.Name, out num2))
		{
			num2 = worldTime;
			this.lastWorldTimes[_outputType.Name] = worldTime;
		}
		ulong num3 = worldTime - num2;
		int num4 = (int)((num2 != 0UL) ? (num3 * this.getCurrentConvertSpeed(_outputType)) : 0UL);
		int sandboxModifiedTime = this.collector.GetSandboxModifiedTime(num4);
		bool flag4 = false;
		if (sandboxModifiedTime >= 0)
		{
			num4 = sandboxModifiedTime;
		}
		else
		{
			flag4 = true;
		}
		this.lastWorldTimes[_outputType.Name] = world.worldTime;
		while (!flag2 && (num4 > 0 || flag4))
		{
			TileEntityCollector.FillData fillData;
			if (!this.fillDataLookup.TryGetValue(_outputType.Name, out fillData))
			{
				int num5 = GameManager.Instance.World.GetGameRandom().RandomRange(_outputType.MinConvertTime, _outputType.MaxConvertTime);
				fillData = new TileEntityCollector.FillData(num, num5, num5);
				this.fillDataLookup.Add(_outputType.Name, fillData);
			}
			if (fillData.fillTimeLeft <= num4 || flag4)
			{
				num4 -= fillData.fillTimeLeft;
				this.Items[fillData.slot] = this.newItem(_outputType, fuelType);
				this.fillDataLookup.Remove(_outputType.Name);
				num = this.getFirstFreeIndex(_slotIndicess);
				this.isFull[_outputType.Name] = num < 0;
				this.outOfFuel[_outputType.Name] = this.getMaxProductionCount(_outputType, fuelType) <= 0;
				flag2 = this.isDisabled(_outputType);
			}
			else
			{
				fillData.fillTimeLeft -= num4;
				num4 = 0;
			}
		}
		return flag;
	}

	// Token: 0x06006122 RID: 24866 RVA: 0x0026921C File Offset: 0x0026741C
	public TileEntityCollector.FillData GetSlotFillData(int _slot)
	{
		TileEntityCollector.FillData fillData = null;
		foreach (TileEntityCollector.FillData fillData2 in this.fillDataLookup.Values)
		{
			if (fillData2.slot == _slot)
			{
				fillData = fillData2;
				break;
			}
		}
		return fillData;
	}

	// Token: 0x06006123 RID: 24867 RVA: 0x00269280 File Offset: 0x00267480
	public bool IsCurrentStack(int _slot)
	{
		bool flag = false;
		using (Dictionary<string, TileEntityCollector.FillData>.ValueCollection.Enumerator enumerator = this.fillDataLookup.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.slot == _slot)
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	// Token: 0x06006124 RID: 24868 RVA: 0x002692E0 File Offset: 0x002674E0
	[PublicizedFrom(EAccessModifier.Private)]
	public int getFuelSlotFuelCount(ItemStack itemStack, BlockCollector.FuelType fuelType)
	{
		int num = 0;
		string[] items = fuelType.Items;
		for (int i = 0; i < items.Length; i++)
		{
			if (!itemStack.IsEmpty() && items[i] == itemStack.itemValue.ItemClass.Name)
			{
				num = itemStack.count;
				break;
			}
		}
		return num;
	}

	// Token: 0x06006125 RID: 24869 RVA: 0x00269330 File Offset: 0x00267530
	[PublicizedFrom(EAccessModifier.Private)]
	public int getFuelCount(BlockCollector.FuelType fuelType)
	{
		int num = 0;
		foreach (ItemStack itemStack in this.FuelSlots)
		{
			num += this.getFuelSlotFuelCount(itemStack, fuelType);
		}
		return num;
	}

	// Token: 0x06006126 RID: 24870 RVA: 0x00269364 File Offset: 0x00267564
	[PublicizedFrom(EAccessModifier.Private)]
	public int fuelCost(BlockCollector.OutputType outputType, int itemsToCreate)
	{
		int num = 1;
		if (this.HasModCost)
		{
			num = outputType.DiscountedFuelDivisor;
		}
		return (this.getFuelCost(outputType) + this.getAdditionalFuelCost(outputType) * (itemsToCreate - 1) + num - 1) / num;
	}

	// Token: 0x06006127 RID: 24871 RVA: 0x0026939C File Offset: 0x0026759C
	[PublicizedFrom(EAccessModifier.Private)]
	public int getMaxProductionCount(BlockCollector.OutputType outputType, BlockCollector.FuelType fuelType)
	{
		int num = this.getCurrentConvertCount(outputType);
		int fuelCount = this.getFuelCount(fuelType);
		if (!this.collector.UsesFuel())
		{
			return num;
		}
		while (num > 0 && this.fuelCost(outputType, num) > fuelCount)
		{
			num--;
		}
		return num;
	}

	// Token: 0x06006128 RID: 24872 RVA: 0x002693DC File Offset: 0x002675DC
	[PublicizedFrom(EAccessModifier.Private)]
	public void removeFuel(int itemCount, BlockCollector.OutputType outputType, BlockCollector.FuelType fuelType)
	{
		int num = this.fuelCost(outputType, itemCount);
		num = this.collector.GetSandboxModifiedFuelNeeded(num);
		if (num == 0)
		{
			return;
		}
		ItemStack[] fuelSlots = this.FuelSlots;
		for (int i = 0; i < fuelSlots.Length; i++)
		{
			ItemStack itemStack = fuelSlots[i];
			int fuelSlotFuelCount = this.getFuelSlotFuelCount(itemStack, fuelType);
			if (fuelSlotFuelCount > 0)
			{
				if (fuelSlotFuelCount >= num)
				{
					itemStack.count -= num;
					return;
				}
				num -= itemStack.count;
				itemStack.count = 0;
				if (itemStack.count < 1)
				{
					fuelSlots[i] = ItemStack.Empty;
				}
			}
		}
	}

	// Token: 0x06006129 RID: 24873 RVA: 0x00269460 File Offset: 0x00267660
	[PublicizedFrom(EAccessModifier.Private)]
	public void resetTimeValues(BlockCollector.OutputType _outputType)
	{
		this.lastWorldTimes[_outputType.Name] = GameManager.Instance.World.worldTime;
	}

	// Token: 0x0600612A RID: 24874 RVA: 0x00269484 File Offset: 0x00267684
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleModChanged(bool fromRead = false)
	{
		if (this.modsChanged)
		{
			if (!this.modMeshesSetup)
			{
				this.SetupModMeshes();
			}
			this.modsChanged = !this.modMeshesSetup;
			this.HasModConvert = false;
			this.HasModModify = false;
			this.HasModCount = false;
			this.HasModSpeed = false;
			this.HasModCost = false;
			this.HasModExpand = false;
			ItemStack[] modSlots = this.ModSlots;
			for (int i = 0; i < modSlots.Length; i++)
			{
				bool flag = modSlots[i].IsEmpty();
				if (!flag)
				{
					switch (this.collector.ModTypes[i])
					{
					case BlockCollector.ModEffectTypes.Type:
						this.HasModConvert = true;
						break;
					case BlockCollector.ModEffectTypes.Speed:
						this.HasModSpeed = true;
						break;
					case BlockCollector.ModEffectTypes.Count:
						this.HasModCount = true;
						break;
					case BlockCollector.ModEffectTypes.Modify:
						this.HasModModify = true;
						break;
					case BlockCollector.ModEffectTypes.Expand:
						this.HasModExpand = true;
						break;
					case BlockCollector.ModEffectTypes.Cost:
						this.HasModCost = true;
						break;
					}
				}
				if (this.modMeshesSetup)
				{
					if (this.modEnableRenderers[i] != null)
					{
						this.modEnableRenderers[i].gameObject.SetActive(!flag);
					}
					if (this.modDisableRenderers[i] != null)
					{
						this.modDisableRenderers[i].gameObject.SetActive(flag);
					}
				}
			}
			List<ItemStack> list = new List<ItemStack>();
			int num = this.CatalystGridLength;
			int num2 = this.CatalystSlots.Length;
			if (num2 != num)
			{
				ItemStack[] array = this.safeItemStackArray(num);
				this.safeIstackArrayCopy(this.CatalystSlots, array);
				if (!fromRead && num2 > num)
				{
					for (int j = num; j < this.CatalystSlots.Length; j++)
					{
						list.Add(this.CatalystSlots[j]);
					}
				}
				this.catalystSlotsInternal = null;
				this.CatalystSlots = array;
			}
			num = this.containerSize.x * this.containerSize.y;
			num2 = this.Items.Length;
			if (num2 != num)
			{
				ItemStack[] array2 = this.safeItemStackArray(num);
				this.safeIstackArrayCopy(this.itemsInternal, array2);
				if (!fromRead && num2 > num)
				{
					for (int k = num; k < this.itemsInternal.Length; k++)
					{
						list.Add(this.itemsInternal[k]);
					}
				}
				this.itemsInternal = null;
				this.Items = array2;
			}
			this.dropItems(list);
		}
		base.NotifyListeners();
	}

	// Token: 0x0600612B RID: 24875 RVA: 0x002696C4 File Offset: 0x002678C4
	[PublicizedFrom(EAccessModifier.Private)]
	public bool HandleSkyCheck()
	{
		Vector3i localChunkPos = base.localChunkPos;
		for (int i = 0; i < 7; i++)
		{
			localChunkPos.y++;
			if (localChunkPos.y >= 256)
			{
				break;
			}
			BlockValue block = this.chunk.GetBlock(localChunkPos);
			if (block.Block != base.blockValue.Block && block.Block.IsCollideArrows)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600612C RID: 24876 RVA: 0x00269734 File Offset: 0x00267934
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack newItem(BlockCollector.OutputType outputType, BlockCollector.FuelType fuelType)
	{
		ItemStack itemStack = null;
		int maxProductionCount = this.getMaxProductionCount(outputType, fuelType);
		if (maxProductionCount > 0)
		{
			this.removeFuel(maxProductionCount, outputType, fuelType);
			itemStack = new ItemStack(new ItemValue(this.HasModConvert ? ItemClass.GetItemClass(outputType.OutputItemModded, false).Id : ItemClass.GetItemClass(outputType.OutputItem, false).Id, false), maxProductionCount);
		}
		return itemStack;
	}

	// Token: 0x0600612D RID: 24877 RVA: 0x00269794 File Offset: 0x00267994
	public void SetWorldTime()
	{
		ulong worldTime = GameManager.Instance.World.worldTime;
		foreach (string text in this.collector.Outputs)
		{
			this.lastWorldTimes[text] = worldTime;
		}
	}

	// Token: 0x0600612E RID: 24878 RVA: 0x002697DC File Offset: 0x002679DC
	public Vector2i GetContainerSize()
	{
		return this.containerSize;
	}

	// Token: 0x0600612F RID: 24879 RVA: 0x002697E4 File Offset: 0x002679E4
	[PublicizedFrom(EAccessModifier.Private)]
	public void dropOutOfRangeFillData()
	{
		List<string> list = null;
		foreach (KeyValuePair<string, TileEntityCollector.FillData> keyValuePair in this.fillDataLookup)
		{
			string text;
			TileEntityCollector.FillData fillData;
			keyValuePair.Deconstruct(out text, out fillData);
			string text2 = text;
			TileEntityCollector.FillData fillData2 = fillData;
			if (fillData2 == null || fillData2.slot < 0 || fillData2.slot >= this.Items.Length)
			{
				if (list == null)
				{
					list = new List<string>();
				}
				list.Add(text2);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (string text3 in list)
		{
			TileEntityCollector.FillData fillData3 = this.fillDataLookup[text3];
			Log.Warning(string.Format("TileEntityCollector {0}: dropping out of range fill slot {1} for output '{2}'", base.ToWorldPos(), (fillData3 != null) ? fillData3.slot : (-1), text3));
			this.fillDataLookup.Remove(text3);
		}
	}

	// Token: 0x06006130 RID: 24880 RVA: 0x002698F8 File Offset: 0x00267AF8
	public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.read(_br, _eStreamMode);
		BlockCollector.OutputType outputType = this.collector.OrderedSlotOutputs.Keys.ElementAt<BlockCollector.OutputType>(0);
		IEnumerable<BlockCollector.OutputType> enumerable = this.collector.OrderedSlotOutputs.Keys.Skip<BlockCollector.OutputType>(1);
		int num;
		if (_eStreamMode != StreamModeRead.Persistency)
		{
			num = 21;
		}
		else if (base.UseLocalVersioning())
		{
			num = (int)_br.ReadUInt16();
		}
		else
		{
			num = base.GetLegacyForkVersion();
		}
		if (num < 20)
		{
			Vector2i vector2i = default(Vector2i);
			vector2i.x = (int)_br.ReadUInt16();
			vector2i.y = (int)_br.ReadUInt16();
		}
		int num2;
		if (num >= 20)
		{
			num2 = (int)_br.ReadUInt16();
			if (base.bWaitingForServerResponse)
			{
				for (int i = 0; i < num2; i++)
				{
					_br.ReadString();
					_br.ReadUInt64();
				}
			}
			else
			{
				for (int j = 0; j < num2; j++)
				{
					string text = _br.ReadString();
					ulong num3 = _br.ReadUInt64();
					if (!string.IsNullOrEmpty(text))
					{
						this.lastWorldTimes[text] = num3;
					}
				}
			}
		}
		else if (base.bWaitingForServerResponse)
		{
			_br.ReadUInt64();
		}
		else
		{
			this.lastWorldTimes[outputType.Name] = _br.ReadUInt64();
			ulong worldTime = GameManager.Instance.World.worldTime;
			foreach (BlockCollector.OutputType outputType2 in enumerable)
			{
				this.lastWorldTimes[outputType2.Name] = worldTime;
			}
		}
		float num4 = 0f;
		if (num < 20)
		{
			num4 = _br.ReadSingle();
			_br.ReadInt16();
			_br.ReadSingle();
		}
		if (num >= 20)
		{
			num2 = (int)_br.ReadUInt16();
			this.fillDataLookup.Clear();
			while (num2 != 0)
			{
				if (base.bWaitingForServerResponse)
				{
					_br.ReadString();
					_br.ReadUInt32();
					_br.ReadUInt32();
					_br.ReadUInt32();
				}
				else
				{
					string text2 = _br.ReadString();
					int num5 = (int)_br.ReadUInt32();
					int num6 = (int)_br.ReadUInt32();
					int num7 = (int)_br.ReadUInt32();
					this.fillDataLookup[text2] = new TileEntityCollector.FillData(num5, num6, num7);
				}
				num2--;
			}
		}
		if (num >= 15)
		{
			if (base.bWaitingForServerResponse)
			{
				_br.ReadBoolean();
				_br.ReadBoolean();
				if (num >= 16)
				{
					if (num >= 20)
					{
						num2 = (int)_br.ReadUInt16();
						for (int k = 0; k < num2; k++)
						{
							_br.ReadString();
							_br.ReadByte();
						}
					}
					else
					{
						_br.ReadBoolean();
					}
				}
				if (num >= 16)
				{
					if (num >= 20)
					{
						num2 = (int)_br.ReadUInt16();
						for (int l = 0; l < num2; l++)
						{
							_br.ReadString();
							_br.ReadByte();
						}
					}
					else
					{
						_br.ReadBoolean();
					}
				}
			}
			else
			{
				this.isUnderwater = _br.ReadBoolean();
				this.isBlocked = _br.ReadBoolean();
				if (num >= 21)
				{
					num2 = (int)_br.ReadUInt16();
					for (int m = 0; m < num2; m++)
					{
						string text3 = _br.ReadString();
						bool flag = _br.ReadByte() > 0;
						this.outOfFuel[text3] = flag;
					}
				}
				else
				{
					bool flag2 = _br.ReadByte() > 0;
					this.outOfFuel[outputType.Name] = flag2;
					foreach (BlockCollector.OutputType outputType3 in enumerable)
					{
						this.outOfFuel[outputType3.Name] = true;
					}
				}
				if (num >= 16)
				{
					this.isFull.Clear();
					if (num >= 20)
					{
						num2 = (int)_br.ReadUInt16();
						for (int n = 0; n < num2; n++)
						{
							string text4 = _br.ReadString();
							bool flag3 = _br.ReadByte() > 0;
							this.isFull[text4] = flag3;
						}
					}
					else
					{
						bool flag4 = _br.ReadBoolean();
						this.isFull[outputType.Name] = flag4;
						foreach (BlockCollector.OutputType outputType4 in enumerable)
						{
							this.isFull[outputType4.Name] = true;
						}
					}
				}
			}
		}
		num2 = (int)_br.ReadInt16();
		ItemStack[] array = this.safeItemStackArray(num2);
		for (int num8 = 0; num8 < num2; num8++)
		{
			array[num8].Read(_br);
		}
		if (num < 20)
		{
			float[] array2 = new float[num2];
			for (int num9 = 0; num9 < num2; num9++)
			{
				array2[num9] = _br.ReadSingle();
			}
			if (!base.bWaitingForServerResponse)
			{
				this.fillDataLookup.Clear();
				for (int num10 = 0; num10 < num2; num10++)
				{
					if (array2[num10] >= 0f)
					{
						this.fillDataLookup[outputType.Name] = new TileEntityCollector.FillData(num10, (int)array2[num10], (int)num4);
						break;
					}
				}
			}
		}
		if (num >= 11)
		{
			int num11 = (int)_br.ReadInt16();
			ItemStack[] array3 = this.safeItemStackArray(num11);
			for (int num12 = 0; num12 < num11; num12++)
			{
				array3[num12].Read(_br);
			}
			if (!base.bWaitingForServerResponse)
			{
				this.modsChanged = true;
				this.SetModSlots(array3, true);
			}
		}
		if (!base.bWaitingForServerResponse)
		{
			this.Items = array;
			this.dropOutOfRangeFillData();
		}
		if (num >= 14)
		{
			int num13 = (int)_br.ReadInt16();
			ItemStack[] array4 = this.safeItemStackArray(num13);
			for (int num14 = 0; num14 < num13; num14++)
			{
				array4[num14].Read(_br);
			}
			if (!base.bWaitingForServerResponse)
			{
				this.FuelSlots = array4;
			}
		}
		if (num >= 19)
		{
			int num15 = (int)_br.ReadInt16();
			ItemStack[] array5 = this.safeItemStackArray(num15);
			for (int num16 = 0; num16 < num15; num16++)
			{
				array5[num16].Read(_br);
			}
			if (!base.bWaitingForServerResponse)
			{
				this.CatalystSlots = array5;
			}
		}
		foreach (BlockCollector.OutputType outputType5 in this.collector.OrderedSlotOutputs.Keys)
		{
			if (this.isDisabled(outputType5))
			{
				this.resetTimeValues(outputType5);
			}
		}
	}

	// Token: 0x06006131 RID: 24881 RVA: 0x00269F18 File Offset: 0x00268118
	public override void write(PooledBinaryWriter stream, StreamModeWrite _eStreamMode)
	{
		base.write(stream, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			stream.Write(21);
		}
		stream.Write((ushort)this.lastWorldTimes.Count);
		foreach (KeyValuePair<string, ulong> keyValuePair in this.lastWorldTimes)
		{
			stream.Write(keyValuePair.Key);
			stream.Write(keyValuePair.Value);
		}
		stream.Write((ushort)this.fillDataLookup.Count);
		foreach (KeyValuePair<string, TileEntityCollector.FillData> keyValuePair2 in this.fillDataLookup)
		{
			stream.Write(keyValuePair2.Key);
			stream.Write((uint)keyValuePair2.Value.slot);
			stream.Write((uint)keyValuePair2.Value.fillTime);
			stream.Write((uint)keyValuePair2.Value.fillTimeLeft);
		}
		stream.Write(this.isUnderwater);
		stream.Write(this.isBlocked);
		stream.Write((ushort)this.outOfFuel.Count);
		foreach (KeyValuePair<string, bool> keyValuePair3 in this.outOfFuel)
		{
			stream.Write(keyValuePair3.Key);
			stream.Write(keyValuePair3.Value ? 1 : 0);
		}
		stream.Write((ushort)this.isFull.Count);
		foreach (KeyValuePair<string, bool> keyValuePair4 in this.isFull)
		{
			stream.Write(keyValuePair4.Key);
			stream.Write(keyValuePair4.Value ? 1 : 0);
		}
		stream.Write((short)this.Items.Length);
		foreach (ItemStack itemStack in this.Items)
		{
			if (itemStack == null)
			{
				itemStack = ItemStack.Empty;
			}
			itemStack.Clone().Write(stream);
		}
		ItemStack[] modSlots = this.ModSlots;
		stream.Write((short)modSlots.Length);
		ItemStack[] array = modSlots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clone().Write(stream);
		}
		stream.Write((short)this.FuelSlots.Length);
		array = this.FuelSlots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clone().Write(stream);
		}
		stream.Write((short)this.CatalystSlots.Length);
		array = this.CatalystSlots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clone().Write(stream);
		}
	}

	// Token: 0x06006132 RID: 24882 RVA: 0x0004700E File Offset: 0x0004520E
	public override TileEntityType GetTileEntityType()
	{
		return TileEntityType.Collector;
	}

	// Token: 0x06006133 RID: 24883 RVA: 0x0026A220 File Offset: 0x00268420
	public ItemStack[] GetItems()
	{
		return this.Items;
	}

	// Token: 0x06006134 RID: 24884 RVA: 0x0026A228 File Offset: 0x00268428
	public override void UpgradeDowngradeFrom(TileEntity _other)
	{
		base.UpgradeDowngradeFrom(_other);
		this.OnDestroy();
		if (_other is TileEntityCollector)
		{
			TileEntityCollector tileEntityCollector = _other as TileEntityCollector;
			this.worldTimeTouched = tileEntityCollector.worldTimeTouched;
			this.Items = ItemStack.Clone(tileEntityCollector.Items, 0, this.containerSize.x * this.containerSize.y);
			if (this.Items.Length != this.containerSize.x * this.containerSize.y)
			{
				Log.Error(string.Format("UpgradeDowngradeFrom: other.size={0}, other.length={1}, this.size={2}, this.length={3}", new object[]
				{
					tileEntityCollector.containerSize,
					tileEntityCollector.Items.Length,
					this.containerSize,
					this.Items.Length
				}));
			}
		}
	}

	// Token: 0x06006135 RID: 24885 RVA: 0x0026A2FC File Offset: 0x002684FC
	public override void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)
	{
		base.ReplacedBy(_bvOld, _bvNew, _teNew);
		TileEntityCollector tileEntityCollector;
		if (!_teNew.TryGetSelfOrFeature<TileEntityCollector>(out tileEntityCollector))
		{
			List<ItemStack> list = new List<ItemStack>();
			list.AddRange(this.Items);
			list.AddRange(this.ModSlots);
			list.AddRange(this.FuelSlots);
			list.AddRange(this.CatalystSlots);
			this.dropItems(list);
		}
	}

	// Token: 0x06006136 RID: 24886 RVA: 0x0026A35C File Offset: 0x0026855C
	[PublicizedFrom(EAccessModifier.Private)]
	public void dropItems(List<ItemStack> list)
	{
		Vector3 vector = base.ToWorldCenterPos();
		vector.y += 0.9f;
		GameManager.Instance.DropContentInLootContainerServer(-1, "DroppedLootContainer", vector, list.ToArray(), true, null);
	}

	// Token: 0x06006137 RID: 24887 RVA: 0x0026A3A1 File Offset: 0x002685A1
	public void UpdateSlot(int _idx, ItemStack _item)
	{
		if (_item == null)
		{
			this.Items[_idx] = ItemStack.Empty;
		}
		else
		{
			this.Items[_idx] = _item.Clone();
		}
		base.NotifyListeners();
	}

	// Token: 0x06006138 RID: 24888 RVA: 0x0026A3CC File Offset: 0x002685CC
	public bool IsWaterEmpty()
	{
		for (int i = 0; i < this.Items.Length; i++)
		{
			if (this.Items[i] != null && !this.Items[i].IsEmpty())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06006139 RID: 24889 RVA: 0x0026A408 File Offset: 0x00268608
	public bool IsEmpty()
	{
		for (int i = 0; i < this.Items.Length; i++)
		{
			if (this.Items[i] != null && !this.Items[i].IsEmpty())
			{
				return false;
			}
		}
		ItemStack[] modSlots = this.ModSlots;
		for (int j = 0; j < modSlots.Length; j++)
		{
			if (!modSlots[j].IsEmpty())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600613A RID: 24890 RVA: 0x0026A468 File Offset: 0x00268668
	public void SetEmpty()
	{
		for (int i = 0; i < this.Items.Length; i++)
		{
			this.Items[i].Clear();
		}
		this.fillDataLookup.Clear();
		base.NotifyListeners();
		this.setModified();
	}

	// Token: 0x0600613B RID: 24891 RVA: 0x0026A4AC File Offset: 0x002686AC
	[return: TupleElementNames(new string[] { "anyMoved", "allMoved" })]
	public ValueTuple<bool, bool> TryStackItem(int startIndex, ItemStack _itemStack)
	{
		if (!_itemStack.CanMoveTo(XUiC_ItemStack.StackLocationTypes.Collector, -1))
		{
			return new ValueTuple<bool, bool>(false, false);
		}
		int count = _itemStack.count;
		int num = 0;
		bool flag = false;
		for (int i = startIndex; i < this.Items.Length; i++)
		{
			num = _itemStack.count;
			if (_itemStack.itemValue.type == this.Items[i].itemValue.type && this.Items[i].CanStackPartly(ref num))
			{
				this.Items[i].count += num;
				_itemStack.count -= num;
				this.setModified();
				flag = true;
				if (_itemStack.count == 0)
				{
					base.NotifyListeners();
					return new ValueTuple<bool, bool>(true, true);
				}
			}
		}
		if (_itemStack.count != count)
		{
			flag = true;
			base.NotifyListeners();
		}
		return new ValueTuple<bool, bool>(flag, false);
	}

	// Token: 0x0600613C RID: 24892 RVA: 0x0026A580 File Offset: 0x00268780
	public bool AddItem(ItemStack _itemStack)
	{
		if (!_itemStack.CanMoveTo(XUiC_ItemStack.StackLocationTypes.Collector, -1))
		{
			return false;
		}
		for (int i = 0; i < this.Items.Length; i++)
		{
			if (this.Items[i] != null && this.Items[i].IsEmpty())
			{
				this.UpdateSlot(i, _itemStack);
				base.NotifyListeners();
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600613D RID: 24893 RVA: 0x0026A5D8 File Offset: 0x002687D8
	public bool HasItem(ItemValue _item)
	{
		for (int i = 0; i < this.Items.Length; i++)
		{
			if (this.Items[i] != null && this.Items[i].itemValue.ItemClass == _item.ItemClass)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600613E RID: 24894 RVA: 0x0026A620 File Offset: 0x00268820
	public void RemoveItem(ItemValue _item)
	{
		bool flag = false;
		for (int i = 0; i < this.Items.Length; i++)
		{
			if (this.Items[i] != null && this.Items[i].itemValue.ItemClass == _item.ItemClass)
			{
				this.UpdateSlot(i, ItemStack.Empty);
				flag = true;
			}
		}
		if (flag)
		{
			base.NotifyListeners();
		}
	}

	// Token: 0x0600613F RID: 24895 RVA: 0x0026A680 File Offset: 0x00268880
	public override bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)
	{
		this.UpdateTick(GameManager.Instance.World);
		LocalPlayerUI uiforPrimaryPlayer = LocalPlayerUI.GetUIForPrimaryPlayer();
		if (!_success)
		{
			GameManager.ShowTooltip(uiforPrimaryPlayer.entityPlayer, Localization.Get("ttNoInteractItem", false, null), string.Empty, "ui_denied", null, false, false, 0f);
			return false;
		}
		((XUiC_DewCollectorWindowGroup)((XUiWindowGroup)uiforPrimaryPlayer.windowManager.GetWindow("dewcollector")).Controller).SetTileEntity(this);
		uiforPrimaryPlayer.windowManager.Open("dewcollector", true);
		return true;
	}

	// Token: 0x06006140 RID: 24896 RVA: 0x0026A708 File Offset: 0x00268908
	public void UpdateVisible()
	{
		this.HandleModChanged(false);
	}

	// Token: 0x04004C3E RID: 19518
	[PublicizedFrom(EAccessModifier.Private)]
	public new const int Version = 21;

	// Token: 0x04004C3F RID: 19519
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i containerSizeInternal = new Vector2i(-1, -1);

	// Token: 0x04004C40 RID: 19520
	[PublicizedFrom(EAccessModifier.Private)]
	public GameObject[] modEnableRenderers;

	// Token: 0x04004C41 RID: 19521
	[PublicizedFrom(EAccessModifier.Private)]
	public GameObject[] modDisableRenderers;

	// Token: 0x04004C42 RID: 19522
	public bool HasModConvert;

	// Token: 0x04004C43 RID: 19523
	public bool HasModCount;

	// Token: 0x04004C44 RID: 19524
	public bool HasModSpeed;

	// Token: 0x04004C45 RID: 19525
	public bool HasModModify;

	// Token: 0x04004C46 RID: 19526
	public bool HasModCost;

	// Token: 0x04004C47 RID: 19527
	public bool HasModExpand;

	// Token: 0x04004C48 RID: 19528
	[PublicizedFrom(EAccessModifier.Private)]
	public static global::System.Random r = new global::System.Random();

	// Token: 0x04004C49 RID: 19529
	[PublicizedFrom(EAccessModifier.Private)]
	public CountdownTimer countdownBlockedCheck = new CountdownTimer(5f + (float)TileEntityCollector.r.NextDouble(), true);

	// Token: 0x04004C4A RID: 19530
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isBlocked;

	// Token: 0x04004C4B RID: 19531
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isUnderwater;

	// Token: 0x04004C4C RID: 19532
	public int wasDisabled = -1;

	// Token: 0x04004C4D RID: 19533
	[PublicizedFrom(EAccessModifier.Private)]
	public bool visibleChanged;

	// Token: 0x04004C4E RID: 19534
	[PublicizedFrom(EAccessModifier.Private)]
	public bool modsChanged;

	// Token: 0x04004C4F RID: 19535
	[PublicizedFrom(EAccessModifier.Private)]
	public int productionEnabled = -1;

	// Token: 0x04004C50 RID: 19536
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, bool> isFull = new Dictionary<string, bool>();

	// Token: 0x04004C51 RID: 19537
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, bool> outOfFuel = new Dictionary<string, bool>();

	// Token: 0x04004C52 RID: 19538
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, ulong> lastWorldTimes = new Dictionary<string, ulong>();

	// Token: 0x04004C53 RID: 19539
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, TileEntityCollector.FillData> fillDataLookup = new Dictionary<string, TileEntityCollector.FillData>();

	// Token: 0x04004C54 RID: 19540
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] itemsInternal;

	// Token: 0x04004C55 RID: 19541
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] modSlotsInternal;

	// Token: 0x04004C56 RID: 19542
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] fuelSlotsInternal;

	// Token: 0x04004C57 RID: 19543
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] catalystSlotsInternal;

	// Token: 0x04004C58 RID: 19544
	public ulong worldTimeTouched;

	// Token: 0x04004C59 RID: 19545
	[PublicizedFrom(EAccessModifier.Private)]
	public bool modMeshesSetup;

	// Token: 0x02000C85 RID: 3205
	public class FillData
	{
		// Token: 0x06006142 RID: 24898 RVA: 0x0026A71D File Offset: 0x0026891D
		public FillData(int _slot, int _fillTime, int _fillTimeLeft)
		{
			this.slot = _slot;
			this.fillTime = _fillTime;
			this.fillTimeLeft = _fillTimeLeft;
		}

		// Token: 0x04004C5A RID: 19546
		public int slot;

		// Token: 0x04004C5B RID: 19547
		public int fillTime;

		// Token: 0x04004C5C RID: 19548
		public int fillTimeLeft;
	}
}
