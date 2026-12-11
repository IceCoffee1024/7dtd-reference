using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

// Token: 0x020002D0 RID: 720
public class SdtdConsole : SingletonMonoBehaviour<SdtdConsole>
{
	// Token: 0x17000241 RID: 577
	// (get) Token: 0x060014AF RID: 5295 RVA: 0x0007CF10 File Offset: 0x0007B110
	public int HideCommandExecutionLog
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (this.hideCommandExecutionLog < 0)
			{
				this.hideCommandExecutionLog = GamePrefs.GetInt(EnumGamePrefs.HideCommandExecutionLog);
			}
			return this.hideCommandExecutionLog;
		}
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x0007CF31 File Offset: 0x0007B131
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void singletonAwake()
	{
		Log.LogCallbacksExtendedData += new Log.LogCallbackExtendedDataDelegate(this.LogCallback);
		this.m_CommandsReadOnly = new ReadOnlyCollection<IConsoleCommand>(this.m_Commands);
		PreserveCheckPatch.Enable();
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x0007CF5C File Offset: 0x0007B15C
	[PublicizedFrom(EAccessModifier.Private)]
	public void LogCallback(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime, in LoggerData data = null)
	{
		if (GameManager.IsDedicatedServer)
		{
			for (int i = 0; i < this.m_Servers.Count; i++)
			{
				IConsoleServer consoleServer = this.m_Servers[i];
				try
				{
					consoleServer.SendLog(_formattedMessage, _plainMessage, _trace, _type, _timestamp, _uptime);
				}
				catch (Exception ex)
				{
					Log.Exception(ex, "Error sending to console server:", "SdtdConsole", new SdtdErrorCodes?(SdtdErrorCodes.NetworkSendError));
				}
			}
		}
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x0007CFD0 File Offset: 0x0007B1D0
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Update()
	{
		if (this.m_commandsToExecuteAsync.Count > 0)
		{
			List<SdtdConsole.CommandInstance> commandsToExecuteAsync = this.m_commandsToExecuteAsync;
			lock (commandsToExecuteAsync)
			{
				try
				{
					CommandSenderInfo commandSenderInfo = new CommandSenderInfo
					{
						IsLocalGame = false,
						RemoteClientInfo = null,
						NetworkConnection = this.m_commandsToExecuteAsync[0].sender
					};
					List<string> list = this.executeCommand(this.m_commandsToExecuteAsync[0].command, commandSenderInfo);
					this.m_commandsToExecuteAsync[0].sender.SendLines(list);
				}
				catch (Exception ex)
				{
					Log.Exception(ex, "Error processing commands:", "SdtdConsole", new SdtdErrorCodes?(SdtdErrorCodes.ThreadException));
				}
				this.m_commandsToExecuteAsync.RemoveAt(0);
			}
		}
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x0007D0B4 File Offset: 0x0007B2B4
	public void Output(string _line)
	{
		List<string> currentCommandOutputList = this.m_currentCommandOutputList;
		if (currentCommandOutputList == null)
		{
			return;
		}
		currentCommandOutputList.Add(_line);
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x0007D0C7 File Offset: 0x0007B2C7
	public void Output(string _format, params object[] _args)
	{
		this.Output(string.Format(_format, _args));
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x0007D0D8 File Offset: 0x0007B2D8
	[PublicizedFrom(EAccessModifier.Private)]
	public void RegisterCommand(SortedList<string, IConsoleCommand> _commandsList, string _className, IConsoleCommand _command)
	{
		string[] commands = _command.GetCommands();
		string text = commands[0];
		if (_commandsList.ContainsKey(text))
		{
			Log.Warning("Command with name \"" + text + "\" already loaded, not loading from class " + _className);
			return;
		}
		_commandsList.Add(text, _command);
		if (GameManager.Instance.adminTools == null)
		{
			return;
		}
		if (!GameManager.Instance.adminTools.Commands.IsPermissionDefined(commands) && _command.DefaultPermissionLevel != 0)
		{
			Log.Out("Command \"{0}\" has no explicit permission level, but a default permission of {1}, adding to permission list", new object[] { text, _command.DefaultPermissionLevel });
			GameManager.Instance.adminTools.Commands.AddCommand(text, _command.DefaultPermissionLevel, false);
		}
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x0007D184 File Offset: 0x0007B384
	public void RegisterCommands()
	{
		SortedList<string, IConsoleCommand> commandsList = new SortedList<string, IConsoleCommand>();
		ReflectionHelpers.FindTypesImplementingBase(typeof(IConsoleCommand), delegate(Type _type)
		{
			IConsoleCommand consoleCommand3 = ReflectionHelpers.Instantiate<IConsoleCommand>(_type);
			if (consoleCommand3 != null)
			{
				this.RegisterCommand(commandsList, _type.Name, consoleCommand3);
			}
		}, false);
		try
		{
			foreach (IConsoleCommand consoleCommand in commandsList.Values)
			{
				this.m_Commands.Add(consoleCommand);
				for (int i = 0; i < consoleCommand.GetCommands().Length; i++)
				{
					string text = consoleCommand.GetCommands()[i];
					if (!string.IsNullOrEmpty(text))
					{
						IConsoleCommand consoleCommand2;
						if (this.m_CommandsAllVariants.TryGetValue(text, out consoleCommand2))
						{
							Log.Warning(string.Concat(new string[]
							{
								"Command with alias \"",
								text,
								"\" already registered from ",
								consoleCommand2.GetType().Name,
								", not registering for class ",
								consoleCommand.GetType().Name
							}));
						}
						else
						{
							this.m_CommandsAllVariants.Add(text, consoleCommand);
						}
					}
				}
			}
			ConsoleCmdHelp.ValidateNoCommandOverlap();
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Error registering commands", "SdtdConsole", new SdtdErrorCodes?(SdtdErrorCodes.GenericError));
		}
		AdminTools adminTools = GameManager.Instance.adminTools;
		if (adminTools == null)
		{
			return;
		}
		adminTools.Save();
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x0007D2F0 File Offset: 0x0007B4F0
	public void RegisterServer(IConsoleServer _server)
	{
		if (_server != null)
		{
			this.m_Servers.Add(_server);
		}
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x0007D304 File Offset: 0x0007B504
	public void Cleanup()
	{
		for (int i = 0; i < this.m_Servers.Count; i++)
		{
			IConsoleServer consoleServer = this.m_Servers[i];
			try
			{
				consoleServer.Disconnect();
			}
			catch (Exception ex)
			{
				Log.Exception(ex, "Error sending to console server", "SdtdConsole", new SdtdErrorCodes?(SdtdErrorCodes.NetworkSendError));
			}
		}
		this.m_Servers.Clear();
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x0007D374 File Offset: 0x0007B574
	public IConsoleCommand GetCommand(string _command, bool _alreadyTokenized = false)
	{
		if (!_alreadyTokenized)
		{
			int num = _command.IndexOf(' ');
			if (num >= 0)
			{
				_command = _command.Substring(0, num);
			}
		}
		IConsoleCommand consoleCommand;
		if (this.m_CommandsAllVariants.TryGetValue(_command, out consoleCommand))
		{
			return consoleCommand;
		}
		return null;
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x0007D3AE File Offset: 0x0007B5AE
	public IList<IConsoleCommand> GetCommands()
	{
		return this.m_CommandsReadOnly;
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x0007D3B8 File Offset: 0x0007B5B8
	public void ExecuteAsync(string _command, IConsoleConnection _sender)
	{
		SdtdConsole.CommandInstance commandInstance = new SdtdConsole.CommandInstance(_command, _sender);
		List<SdtdConsole.CommandInstance> commandsToExecuteAsync = this.m_commandsToExecuteAsync;
		lock (commandsToExecuteAsync)
		{
			this.m_commandsToExecuteAsync.Add(commandInstance);
		}
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x0007D408 File Offset: 0x0007B608
	public List<string> ExecuteSync(string _command, ClientInfo _cInfo)
	{
		CommandSenderInfo commandSenderInfo = new CommandSenderInfo
		{
			IsLocalGame = (_cInfo == null),
			RemoteClientInfo = _cInfo,
			NetworkConnection = null
		};
		return this.executeCommand(_command, commandSenderInfo);
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x0007D444 File Offset: 0x0007B644
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> executeCommand(string _command, CommandSenderInfo _senderInfo)
	{
		if (string.IsNullOrEmpty(_command))
		{
			return null;
		}
		this.m_currentCommandOutputList.Clear();
		List<string> list = this.tokenizeCommand(_command);
		if (list != null)
		{
			if (list[0] == string.Empty)
			{
				return null;
			}
			IConsoleCommand command = this.GetCommand(list[0], true);
			if (command != null)
			{
				if (!command.CanExecuteForDevice)
				{
					this.m_currentCommandOutputList.Add("*** ERROR: Command '" + list[0] + "' can not be executed on this device type.");
					return this.m_currentCommandOutputList;
				}
				if (GameManager.Instance.World == null && !command.AllowedInMainMenu)
				{
					this.m_currentCommandOutputList.Add("*** ERROR: Command '" + list[0] + "' can only be executed when a game is started.");
					return this.m_currentCommandOutputList;
				}
				if (_senderInfo.IsLocalGame)
				{
					if (this.HideCommandExecutionLog < 3)
					{
						Log.Out("Executing command '" + _command + "'");
					}
				}
				else if (_senderInfo.RemoteClientInfo != null)
				{
					if (this.HideCommandExecutionLog < 2)
					{
						string text = "Executing command '";
						string text2 = "' from client ";
						ClientInfo remoteClientInfo = _senderInfo.RemoteClientInfo;
						Log.Out(text + _command + text2 + ((remoteClientInfo != null) ? remoteClientInfo.ToString() : null));
					}
				}
				else if (this.HideCommandExecutionLog < 1)
				{
					Log.Out("Executing command '" + _command + "' by " + _senderInfo.NetworkConnection.GetDescription());
				}
				try
				{
					command.Execute(list.GetRange(1, list.Count - 1), _senderInfo);
					goto IL_01D3;
				}
				catch (Exception ex)
				{
					this.m_currentCommandOutputList.Add("*** ERROR: Executing command '" + list[0] + "' failed: " + ex.Message);
					Log.Exception(ex, "Error Executiong command " + list[0] + " failed:", "SdtdConsole", new SdtdErrorCodes?(SdtdErrorCodes.CommandExecutionError));
					goto IL_01D3;
				}
			}
			this.m_currentCommandOutputList.Add("*** ERROR: unknown command '" + list[0] + "'");
		}
		IL_01D3:
		return this.m_currentCommandOutputList;
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x0007D63C File Offset: 0x0007B83C
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> tokenizeCommand(string _command)
	{
		List<string> list = this.tokenizedCommandList;
		list.Clear();
		bool flag = false;
		int num = 0;
		for (int i = 0; i < _command.Length; i++)
		{
			if (!flag)
			{
				if (_command[i] == '"')
				{
					if (i - num > 0)
					{
						list.Add(_command.Substring(num, i - num));
					}
					num = i + 1;
					flag = true;
				}
				else if (_command[i] == ' ' || _command[i] == '\t')
				{
					if (i - num > 0)
					{
						list.Add(_command.Substring(num, i - num));
					}
					num = i + 1;
				}
			}
			else if (_command[i] == '"')
			{
				if (i + 1 < _command.Length && _command[i + 1] == '"')
				{
					i++;
				}
				else
				{
					string text = _command.Substring(num, i - num);
					text = text.Replace("\"\"", "\"");
					list.Add(text);
					num = i + 1;
					flag = false;
				}
			}
		}
		if (flag)
		{
			this.m_currentCommandOutputList.Add("*** ERROR: Quotation started at position " + num.ToString() + " was not closed");
			return null;
		}
		if (num < _command.Length)
		{
			list.Add(_command.Substring(num, _command.Length - num));
		}
		return list;
	}

	// Token: 0x04000DAE RID: 3502
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly List<IConsoleCommand> m_Commands = new List<IConsoleCommand>();

	// Token: 0x04000DAF RID: 3503
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly Dictionary<string, IConsoleCommand> m_CommandsAllVariants = new CaseInsensitiveStringDictionary<IConsoleCommand>();

	// Token: 0x04000DB0 RID: 3504
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public ReadOnlyCollection<IConsoleCommand> m_CommandsReadOnly;

	// Token: 0x04000DB1 RID: 3505
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly List<IConsoleServer> m_Servers = new List<IConsoleServer>();

	// Token: 0x04000DB2 RID: 3506
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly List<SdtdConsole.CommandInstance> m_commandsToExecuteAsync = new List<SdtdConsole.CommandInstance>();

	// Token: 0x04000DB3 RID: 3507
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly List<string> m_currentCommandOutputList = new List<string>();

	// Token: 0x04000DB4 RID: 3508
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int hideCommandExecutionLog = -1;

	// Token: 0x04000DB5 RID: 3509
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public readonly List<string> tokenizedCommandList = new List<string>(16);

	// Token: 0x020002D1 RID: 721
	[PublicizedFrom(EAccessModifier.Private)]
	public class CommandInstance
	{
		// Token: 0x060014C0 RID: 5312 RVA: 0x0007D7CE File Offset: 0x0007B9CE
		public CommandInstance(string _command, IConsoleConnection _sender)
		{
			this.command = _command;
			this.sender = _sender;
		}

		// Token: 0x04000DB6 RID: 3510
		public readonly string command;

		// Token: 0x04000DB7 RID: 3511
		public readonly IConsoleConnection sender;
	}
}
