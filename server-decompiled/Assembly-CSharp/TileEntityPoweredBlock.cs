using System;

// Token: 0x02000C8E RID: 3214
public class TileEntityPoweredBlock : TileEntityPowered
{
	// Token: 0x060061AA RID: 25002 RVA: 0x0026D3DA File Offset: 0x0026B5DA
	public TileEntityPoweredBlock(Chunk _chunk)
		: base(_chunk)
	{
	}

	// Token: 0x17000A0A RID: 2570
	// (get) Token: 0x060061AB RID: 25003 RVA: 0x0026D3EA File Offset: 0x0026B5EA
	// (set) Token: 0x060061AC RID: 25004 RVA: 0x0026D41C File Offset: 0x0026B61C
	public bool IsToggled
	{
		get
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && this.PowerItem is PowerConsumerToggle)
			{
				return (this.PowerItem as PowerConsumerToggle).IsToggled;
			}
			return this.isToggled;
		}
		set
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				if (this.PowerItem is PowerConsumerToggle)
				{
					(this.PowerItem as PowerConsumerToggle).IsToggled = value;
				}
				this.isToggled = value;
				base.SetModified();
				return;
			}
			this.isToggled = value;
			base.SetModified();
		}
	}

	// Token: 0x17000A0B RID: 2571
	// (get) Token: 0x060061AD RID: 25005 RVA: 0x0026D46E File Offset: 0x0026B66E
	public override int PowerUsed
	{
		get
		{
			if (this.IsToggled)
			{
				return base.PowerUsed;
			}
			return 0;
		}
	}

	// Token: 0x060061AE RID: 25006 RVA: 0x0026D480 File Offset: 0x0026B680
	public override void UpdateTick(World world)
	{
		base.UpdateTick(world);
	}

	// Token: 0x060061AF RID: 25007 RVA: 0x0026D48C File Offset: 0x0026B68C
	public override bool Activate(bool activated)
	{
		World world = GameManager.Instance.World;
		BlockValue block = this.chunk.GetBlock(base.localChunkPos);
		return block.Block.ActivateBlock(world, base.ToWorldPos(), block, activated, activated);
	}

	// Token: 0x060061B0 RID: 25008 RVA: 0x0026D4CC File Offset: 0x0026B6CC
	public override bool ActivateOnce()
	{
		World world = GameManager.Instance.World;
		BlockValue block = this.chunk.GetBlock(base.localChunkPos);
		return block.Block.ActivateBlockOnce(world, base.ToWorldPos(), block);
	}

	// Token: 0x060061B1 RID: 25009 RVA: 0x0026D50A File Offset: 0x0026B70A
	public override void OnRemove(World world)
	{
		base.OnRemove(world);
		PowerManager.Instance.SetTileEntityUpdate(this, false);
	}

	// Token: 0x060061B2 RID: 25010 RVA: 0x0026D51F File Offset: 0x0026B71F
	public override void OnUnload(World world)
	{
		base.OnUnload(world);
		PowerManager.Instance.SetTileEntityUpdate(this, false);
	}

	// Token: 0x060061B3 RID: 25011 RVA: 0x0026D534 File Offset: 0x0026B734
	public override void OnSetLocalChunkPosition()
	{
		base.OnSetLocalChunkPosition();
		if (GameManager.Instance == null)
		{
			return;
		}
		World world = GameManager.Instance.World;
		if (this.chunk != null)
		{
			BlockValue block = this.chunk.GetBlock(base.localChunkPos);
			Block block2 = block.Block;
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				block2.ActivateBlock(world, base.ToWorldPos(), block, base.IsPowered, base.IsPowered);
			}
		}
	}

	// Token: 0x060061B4 RID: 25012 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ClientUpdate()
	{
	}

	// Token: 0x060061B5 RID: 25013 RVA: 0x0026D5AC File Offset: 0x0026B7AC
	public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.read(_br, _eStreamMode);
		if (_eStreamMode == StreamModeRead.Persistency)
		{
			if (base.UseLocalVersioning())
			{
				_br.ReadUInt16();
			}
			else
			{
				base.GetLegacyForkVersion();
			}
		}
		if (_eStreamMode != StreamModeRead.Persistency)
		{
			if (_eStreamMode == StreamModeRead.FromClient)
			{
				this.isToggled = _br.ReadBoolean();
				if (this.PowerItem is PowerConsumerToggle)
				{
					(this.PowerItem as PowerConsumerToggle).IsToggled = this.isToggled;
					return;
				}
			}
			else
			{
				this.isToggled = _br.ReadBoolean();
			}
		}
	}

	// Token: 0x060061B6 RID: 25014 RVA: 0x0026D61F File Offset: 0x0026B81F
	public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		base.write(_bw, _eStreamMode);
		if (_eStreamMode == StreamModeWrite.Persistency)
		{
			_bw.Write(18);
		}
		if (_eStreamMode != StreamModeWrite.Persistency)
		{
			_bw.Write(this.IsToggled);
		}
	}

	// Token: 0x04004C9C RID: 19612
	[PublicizedFrom(EAccessModifier.Private)]
	public new const int Version = 18;

	// Token: 0x04004C9D RID: 19613
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isToggled = true;

	// Token: 0x04004C9E RID: 19614
	public float DelayTime;

	// Token: 0x04004C9F RID: 19615
	[PublicizedFrom(EAccessModifier.Protected)]
	public float updateTime;
}
