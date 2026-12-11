using System;
using System.Threading;
using UnityEngine.Scripting;

// Token: 0x020007A9 RID: 1961
[Preserve]
public abstract class NetPackage
{
	// Token: 0x1700061D RID: 1565
	// (get) Token: 0x06003A6F RID: 14959 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual int Channel
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x06003A70 RID: 14960 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool Compress
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x06003A71 RID: 14961 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool FlushQueue
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x06003A72 RID: 14962 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.Both;
		}
	}

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x06003A73 RID: 14963 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool AllowedBeforeAuth
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x06003A74 RID: 14964 RVA: 0x0017CAD1 File Offset: 0x0017ACD1
	public int PackageId
	{
		get
		{
			return NetPackageManager.GetPackageId(base.GetType());
		}
	}

	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x06003A75 RID: 14965 RVA: 0x0017CADE File Offset: 0x0017ACDE
	// (set) Token: 0x06003A76 RID: 14966 RVA: 0x0017CAE6 File Offset: 0x0017ACE6
	public ClientInfo Sender { get; set; }

	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x06003A77 RID: 14967 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool ReliableDelivery
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003A78 RID: 14968
	public abstract void read(PooledBinaryReader _reader);

	// Token: 0x06003A79 RID: 14969 RVA: 0x0017CAEF File Offset: 0x0017ACEF
	public virtual void write(PooledBinaryWriter _writer)
	{
		_writer.Write((ushort)this.PackageId);
	}

	// Token: 0x06003A7A RID: 14970 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool ShouldProcess(World _world, GameManager _callbacks)
	{
		return true;
	}

	// Token: 0x06003A7B RID: 14971
	public abstract void ProcessPackage(World _world, GameManager _callbacks);

	// Token: 0x06003A7C RID: 14972 RVA: 0x0017CAFE File Offset: 0x0017ACFE
	public virtual void HandleSkipped(World _world, GameManager _callbacks)
	{
		NetPackageManager.FreePackage(this);
	}

	// Token: 0x06003A7D RID: 14973 RVA: 0x0017CB08 File Offset: 0x0017AD08
	public override string ToString()
	{
		string text;
		if ((text = this.classnameCached) == null)
		{
			text = (this.classnameCached = base.GetType().Name);
		}
		return text;
	}

	// Token: 0x06003A7E RID: 14974 RVA: 0x0017CB33 File Offset: 0x0017AD33
	public void RegisterSendQueue()
	{
		Interlocked.Increment(ref this.inSendQueuesCount);
	}

	// Token: 0x06003A7F RID: 14975 RVA: 0x0017CB41 File Offset: 0x0017AD41
	public void SendQueueHandled()
	{
		if (Interlocked.Decrement(ref this.inSendQueuesCount) == 0)
		{
			NetPackageManager.FreePackage(this);
		}
	}

	// Token: 0x06003A80 RID: 14976 RVA: 0x0017CB58 File Offset: 0x0017AD58
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool ValidEntityIdForSender(int _entityId, bool _allowAttachedToEntity = false)
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return true;
		}
		if (_entityId == this.Sender.entityId)
		{
			return true;
		}
		if (_allowAttachedToEntity)
		{
			EntityPlayer entityPlayer = GameManager.Instance.World.GetEntity(this.Sender.entityId) as EntityPlayer;
			if (entityPlayer != null && entityPlayer.AttachedToEntity != null && entityPlayer.AttachedToEntity.entityId == _entityId)
			{
				return true;
			}
		}
		Log.Warning(string.Format("Received {0} with invalid entityId {1} from {2}", this.ToString(), _entityId, this.Sender));
		return false;
	}

	// Token: 0x06003A81 RID: 14977 RVA: 0x0017CBF0 File Offset: 0x0017ADF0
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool ValidUserIdForSender(PlatformUserIdentifierAbs _userId)
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return true;
		}
		if (object.Equals(_userId, this.Sender.PlatformId) || object.Equals(_userId, this.Sender.CrossplatformId))
		{
			return true;
		}
		Log.Warning(string.Format("Received {0} with invalid userId {1} from {2}", this.ToString(), _userId, this.Sender));
		return false;
	}

	// Token: 0x06003A82 RID: 14978 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public NetPackage()
	{
	}

	// Token: 0x04002FCB RID: 12235
	[PublicizedFrom(EAccessModifier.Private)]
	public int inSendQueuesCount;

	// Token: 0x04002FCC RID: 12236
	[PublicizedFrom(EAccessModifier.Private)]
	public string classnameCached;
}
