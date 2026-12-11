using System;
using Audio;
using UnityEngine.Scripting;

// Token: 0x02000152 RID: 338
[Preserve]
public class BlockSpeaker : BlockPowered
{
	// Token: 0x06000953 RID: 2387 RVA: 0x00040B84 File Offset: 0x0003ED84
	public BlockSpeaker()
	{
		this.HasTileEntity = true;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x00040B9E File Offset: 0x0003ED9E
	public override void Init()
	{
		base.Init();
		if (base.Properties.Values.ContainsKey("PlaySound"))
		{
			this.playSound = base.Properties.Values["PlaySound"];
		}
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x00040BD8 File Offset: 0x0003EDD8
	public override bool ActivateBlock(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, bool isOn, bool isPowered)
	{
		byte b = (byte)(((int)_blockValue.meta & -3) | (isOn ? 2 : 0));
		if (_blockValue.meta != b)
		{
			_blockValue.meta = (byte)(((int)_blockValue.meta & -3) | (isOn ? 2 : 0));
			_world.SetBlockRPC(_blockPos, _blockValue);
			try
			{
				if (isOn)
				{
					Manager.BroadcastPlay(_blockPos.ToVector3(), this.playSound, 0f);
				}
				else
				{
					Manager.BroadcastStop(_blockPos.ToVector3(), this.playSound);
				}
			}
			catch (Exception)
			{
			}
		}
		return true;
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x00040C74 File Offset: 0x0003EE74
	public override void OnBlockUnloaded(WorldBase world, Vector3i blockPos, BlockValue blockValue)
	{
		base.OnBlockUnloaded(world, blockPos, blockValue);
		Manager.Stop(blockPos.ToVector3(), this.playSound);
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x00040C91 File Offset: 0x0003EE91
	public override void OnBlockRemoved(WorldBase world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue)
	{
		base.OnBlockRemoved(world, _chunk, _blockPos, _blockValue);
		Manager.Stop(_blockPos.ToVector3(), this.playSound);
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x00040CB0 File Offset: 0x0003EEB0
	public override void OnBlockLoaded(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)
	{
		base.OnBlockLoaded(_world, _blockPos, _blockValue);
		if ((TileEntityPoweredBlock)_world.GetTileEntity(_blockPos) != null)
		{
			if ((_blockValue.meta & 2) > 0)
			{
				Manager.Play(_blockPos.ToVector3(), this.playSound, -1, false, 1f);
				return;
			}
			Manager.Stop(_blockPos.ToVector3(), this.playSound);
		}
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x00040D0F File Offset: 0x0003EF0F
	public override TileEntityPowered CreateTileEntity(Chunk chunk)
	{
		return new TileEntityPoweredBlock(chunk)
		{
			PowerItemType = PowerItem.PowerItemTypes.Consumer
		};
	}

	// Token: 0x040009BC RID: 2492
	[PublicizedFrom(EAccessModifier.Private)]
	public string playSound;

	// Token: 0x040009BD RID: 2493
	[PublicizedFrom(EAccessModifier.Private)]
	public float soundDelay = 1f;
}
