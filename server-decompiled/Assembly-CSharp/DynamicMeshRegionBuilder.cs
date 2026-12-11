using System;
using System.Threading;

// Token: 0x0200039D RID: 925
public class DynamicMeshRegionBuilder
{
	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000A35DB File Offset: 0x000A17DB
	public static World world
	{
		get
		{
			return GameManager.Instance.World;
		}
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x000A35E7 File Offset: 0x000A17E7
	public bool AddNewItem(DynamicMeshRegion region)
	{
		if (this.Status != DynamicMeshBuilderStatus.Ready)
		{
			Log.Warning("Builder thread tried to start when not ready. Current Status: " + this.Status.ToString());
			return false;
		}
		this.Region = region;
		this.Status = DynamicMeshBuilderStatus.StartingExport;
		return true;
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000A3624 File Offset: 0x000A1824
	public void RequestStop(bool forceStop = false)
	{
		this.StopRequested = true;
		if (forceStop)
		{
			try
			{
				Thread thread = this.thread;
				if (thread != null)
				{
					thread.Abort();
				}
			}
			catch (Exception)
			{
			}
			this.Status = DynamicMeshBuilderStatus.Stopped;
		}
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x000A3668 File Offset: 0x000A1868
	public void StartThread()
	{
		this.thread = new Thread(delegate
		{
			try
			{
				while (!this.StopRequested)
				{
					if (GameManager.Instance == null)
					{
						return;
					}
					if (GameManager.Instance.World == null)
					{
						return;
					}
					if (this.Status == DynamicMeshBuilderStatus.Ready || this.Status == DynamicMeshBuilderStatus.Complete)
					{
						Thread.Sleep(100);
					}
					else
					{
						if (this.Status != DynamicMeshBuilderStatus.StartingExport)
						{
							Log.Error("Builder thread and wrong state: " + this.Status.ToString());
							this.Status = DynamicMeshBuilderStatus.Error;
							return;
						}
						throw new NotImplementedException("No build method");
					}
				}
			}
			catch (Exception ex)
			{
				this.Error = "Builder error: " + ex.Message;
				Log.Error(this.Error);
			}
			this.Status = DynamicMeshBuilderStatus.Stopped;
		});
		this.thread.Start();
	}

	// Token: 0x040011BD RID: 4541
	public string Error;

	// Token: 0x040011BE RID: 4542
	public bool StopRequested;

	// Token: 0x040011BF RID: 4543
	public DynamicMeshBuilderStatus Status;

	// Token: 0x040011C0 RID: 4544
	public ExportMeshResult Result = ExportMeshResult.Missing;

	// Token: 0x040011C1 RID: 4545
	public DynamicMeshRegion Region;

	// Token: 0x040011C2 RID: 4546
	[PublicizedFrom(EAccessModifier.Private)]
	public Thread thread;
}
