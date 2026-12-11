using System;
using System.Threading;
using System.Windows.Forms;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x020002D6 RID: 726
public class WinFormInstance : IConsoleServer
{
	// Token: 0x060014DE RID: 5342 RVA: 0x0007E4B8 File Offset: 0x0007C6B8
	public WinFormInstance()
	{
		try
		{
			this.windowThread = new Thread(new ThreadStart(this.windowThreadMain))
			{
				Name = "WinFormInstance"
			};
			this.windowThread.SetApartmentState(ApartmentState.STA);
			this.windowThread.Start();
			Thread.Sleep(250);
			Log.Out("Started Terminal Window");
		}
		catch (Exception ex)
		{
			string text = "Error in WinFormInstance.ctor: ";
			Exception ex2 = ex;
			Log.Out(text + ((ex2 != null) ? ex2.ToString() : null));
		}
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x0007E54C File Offset: 0x0007C74C
	[PublicizedFrom(EAccessModifier.Private)]
	public void windowThreadMain()
	{
		this.form = new WinFormConnection(this);
		Log.Out("WinThread started");
		global::System.Windows.Forms.Application.ThreadException += this.ApplicationOnThreadException;
		global::System.Windows.Forms.Application.Run(this.form);
		Profiler.EndThreadProfiling();
		this.form = null;
		Log.Out("WinThread ended");
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x0007E5A1 File Offset: 0x0007C7A1
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplicationOnThreadException(object _sender, ThreadExceptionEventArgs _threadExceptionEventArgs)
	{
		Log.Exception(_threadExceptionEventArgs.Exception, "TerminalWindow Exception:", "CommandConsole", new SdtdErrorCodes?(SdtdErrorCodes.ThreadException));
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x0007E5C2 File Offset: 0x0007C7C2
	public void Disconnect()
	{
		if (this.form == null)
		{
			return;
		}
		Log.Out("Closing Terminal Window");
		WinFormConnection winFormConnection = this.form;
		this.form = null;
		winFormConnection.CloseTerminal();
		this.windowThread.Join();
		Log.Out("Ended Terminal Window");
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x0007E5FE File Offset: 0x0007C7FE
	public void SendLine(string _line)
	{
		if (_line != null && this.form != null)
		{
			this.form.SendLine(_line);
		}
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x0007E617 File Offset: 0x0007C817
	public void SendLog(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime)
	{
		if (_formattedMessage != null && this.form != null)
		{
			this.form.SendLog(_formattedMessage, _plainMessage, _trace, _type, _timestamp, _uptime);
		}
	}

	// Token: 0x04000DD2 RID: 3538
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Thread windowThread;

	// Token: 0x04000DD3 RID: 3539
	[PublicizedFrom(EAccessModifier.Private)]
	public bool stopThread;

	// Token: 0x04000DD4 RID: 3540
	[PublicizedFrom(EAccessModifier.Private)]
	public WinFormConnection form;
}
