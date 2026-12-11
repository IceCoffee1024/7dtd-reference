using System;
using UnityEngine.Scripting;

// Token: 0x02000853 RID: 2131
[Preserve]
public class NetPackageSetBlockResponse : NetPackage
{
	// Token: 0x06003DFE RID: 15870 RVA: 0x0018A6FB File Offset: 0x001888FB
	public NetPackageSetBlockResponse Setup(eSetBlockResponse _response)
	{
		this.response = _response;
		return this;
	}

	// Token: 0x06003DFF RID: 15871 RVA: 0x0018A705 File Offset: 0x00188905
	public override void read(PooledBinaryReader _reader)
	{
		this.response = (eSetBlockResponse)_reader.ReadUInt16();
	}

	// Token: 0x06003E00 RID: 15872 RVA: 0x0018A713 File Offset: 0x00188913
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((ushort)this.response);
	}

	// Token: 0x06003E01 RID: 15873 RVA: 0x0018A72C File Offset: 0x0018892C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		eSetBlockResponse eSetBlockResponse = this.response;
		if (eSetBlockResponse == eSetBlockResponse.PowerBlockLimitExceeded)
		{
			GameManager.ShowTooltip(GameManager.Instance.World.GetPrimaryPlayer(), "uicannotaddpowerblock", false, false, 0f);
			return;
		}
		if (eSetBlockResponse != eSetBlockResponse.StorageBlockLimitExceeded)
		{
			return;
		}
		GameManager.ShowTooltip(GameManager.Instance.World.GetPrimaryPlayer(), "uicannotaddstorageblock", false, false, 0f);
	}

	// Token: 0x0400327A RID: 12922
	public eSetBlockResponse response;
}
