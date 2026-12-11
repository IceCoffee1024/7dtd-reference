using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Platform.MultiPlatform;
using UnityEngine;

namespace Platform
{
	// Token: 0x02001C47 RID: 7239
	public static class PlatformManager
	{
		// Token: 0x17001B3F RID: 6975
		// (get) Token: 0x0600D6EF RID: 55023 RVA: 0x004D4370 File Offset: 0x004D2570
		// (set) Token: 0x0600D6F0 RID: 55024 RVA: 0x004D4377 File Offset: 0x004D2577
		public static EDeviceType DeviceType
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001B40 RID: 6976
		// (get) Token: 0x0600D6F1 RID: 55025 RVA: 0x004D437F File Offset: 0x004D257F
		// (set) Token: 0x0600D6F2 RID: 55026 RVA: 0x004D4386 File Offset: 0x004D2586
		public static IPlatform MultiPlatform
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001B41 RID: 6977
		// (get) Token: 0x0600D6F3 RID: 55027 RVA: 0x004D438E File Offset: 0x004D258E
		// (set) Token: 0x0600D6F4 RID: 55028 RVA: 0x004D4395 File Offset: 0x004D2595
		public static IPlatform NativePlatform
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001B42 RID: 6978
		// (get) Token: 0x0600D6F5 RID: 55029 RVA: 0x004D439D File Offset: 0x004D259D
		// (set) Token: 0x0600D6F6 RID: 55030 RVA: 0x004D43A4 File Offset: 0x004D25A4
		public static IPlatform CrossplatformPlatform
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001B43 RID: 6979
		// (get) Token: 0x0600D6F7 RID: 55031 RVA: 0x004D43AC File Offset: 0x004D25AC
		// (set) Token: 0x0600D6F8 RID: 55032 RVA: 0x004D43B3 File Offset: 0x004D25B3
		public static IPlatform BackendPlatform
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001B44 RID: 6980
		// (get) Token: 0x0600D6F9 RID: 55033 RVA: 0x004D43BB File Offset: 0x004D25BB
		// (set) Token: 0x0600D6FA RID: 55034 RVA: 0x004D43C2 File Offset: 0x004D25C2
		public static ClientLobbyManager ClientLobbyManager
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001B45 RID: 6981
		// (get) Token: 0x0600D6FB RID: 55035 RVA: 0x004D43CA File Offset: 0x004D25CA
		public static PlatformUserIdentifierAbs InternalLocalUserIdentifier
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				PlatformUserIdentifierAbs platformUserIdentifierAbs;
				if (crossplatformPlatform == null)
				{
					platformUserIdentifierAbs = null;
				}
				else
				{
					IUserClient user = crossplatformPlatform.User;
					platformUserIdentifierAbs = ((user != null) ? user.PlatformUserId : null);
				}
				return platformUserIdentifierAbs ?? PlatformManager.NativePlatform.User.PlatformUserId;
			}
		}

		// Token: 0x0600D6FC RID: 55036 RVA: 0x004D43FC File Offset: 0x004D25FC
		public static bool Init()
		{
			if (PlatformManager.initialized)
			{
				return true;
			}
			PlatformManager.DeviceType = EDeviceType.PC;
			try
			{
				PlatformManager.initialized = true;
				Log.Out("[Platform] Init");
				PlatformManager.FindSupportedPlatforms();
				PlatformConfiguration platformConfiguration = PlatformManager.DetectPlatform();
				PlatformManager.GetCommandLineOverrides(platformConfiguration);
				IPlatform platform;
				PlatformManager.initPlatformFromIdentifier(platformConfiguration.NativePlatform, "Native", out platform);
				PlatformManager.NativePlatform = platform;
				if (platformConfiguration.CrossPlatform != EPlatformIdentifier.None)
				{
					PlatformManager.initPlatformFromIdentifier(platformConfiguration.CrossPlatform, "Cross", out platform);
					platform.IsCrossplatform = true;
					PlatformManager.CrossplatformPlatform = platform;
				}
				EPlatformIdentifier backendPlatform = platformConfiguration.BackendPlatform;
				if (backendPlatform != EPlatformIdentifier.None)
				{
					if (PlatformManager.NativePlatform.PlatformIdentifier == EPlatformIdentifier.Local)
					{
						Log.Warning(string.Concat(new string[]
						{
							"[Platform] Backend platform ",
							backendPlatform.ToStringCached<EPlatformIdentifier>(),
							" is not supported with native platform ",
							EPlatformIdentifier.Local.ToStringCached<EPlatformIdentifier>(),
							", skipping backend platform"
						}));
					}
					else
					{
						PlatformManager.initBackendPlatformFromIdentifier(backendPlatform, out platform);
						PlatformManager.BackendPlatform = platform;
					}
				}
				PlatformManager.MultiPlatform = new Factory();
				using (List<EPlatformIdentifier>.Enumerator enumerator = platformConfiguration.ServerPlatforms.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (PlatformManager.initPlatformFromIdentifier(enumerator.Current, "Server", out platform))
						{
							platform.AsServerOnly = true;
						}
					}
				}
				PlatformManager.ClientLobbyManager = new ClientLobbyManager();
				PlatformManager.NativePlatform.CreateInstances();
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				if (crossplatformPlatform != null)
				{
					crossplatformPlatform.CreateInstances();
				}
				IPlatform backendPlatform2 = PlatformManager.BackendPlatform;
				if (backendPlatform2 != null)
				{
					backendPlatform2.CreateInstances();
				}
				PlatformManager.MultiPlatform.CreateInstances();
				List<EPlatformIdentifier> list = new List<EPlatformIdentifier>();
				foreach (KeyValuePair<EPlatformIdentifier, IPlatform> keyValuePair in PlatformManager.serverPlatforms)
				{
					if (keyValuePair.Value.AsServerOnly)
					{
						try
						{
							keyValuePair.Value.CreateInstances();
						}
						catch (NotSupportedException ex)
						{
							Log.Error(string.Format("[Platform] Platform {0} Errored on init, removing from the list of server platforms. Error: {1}.", keyValuePair.Key, ex.Message));
							list.Add(keyValuePair.Key);
						}
					}
				}
				foreach (EPlatformIdentifier eplatformIdentifier in list)
				{
					IPlatform platform2;
					if (PlatformManager.serverPlatforms.TryGetValue(eplatformIdentifier, out platform2))
					{
						platformConfiguration.ServerPlatforms.Remove(eplatformIdentifier);
						platform2.Destroy();
						PlatformManager.serverPlatforms.Remove(eplatformIdentifier);
					}
				}
				list.Clear();
				PlatformManager.NativePlatform.Init();
				IPlatform crossplatformPlatform2 = PlatformManager.CrossplatformPlatform;
				if (crossplatformPlatform2 != null)
				{
					crossplatformPlatform2.Init();
				}
				IPlatform backendPlatform3 = PlatformManager.BackendPlatform;
				if (backendPlatform3 != null)
				{
					backendPlatform3.Init();
				}
				PlatformManager.MultiPlatform.Init();
				foreach (KeyValuePair<EPlatformIdentifier, IPlatform> keyValuePair2 in PlatformManager.serverPlatforms)
				{
					if (keyValuePair2.Value.AsServerOnly)
					{
						keyValuePair2.Value.Init();
					}
				}
				PlatformUserManager.Init();
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2, "Error while initializing platform code, shutting down.", "Platform", new SdtdErrorCodes?(SdtdErrorCodes.InitializationError));
				Application.Quit(1);
				return false;
			}
			return true;
		}

		// Token: 0x0600D6FD RID: 55037 RVA: 0x004D4794 File Offset: 0x004D2994
		public static void Update()
		{
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			if (nativePlatform != null)
			{
				nativePlatform.Update();
			}
			IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
			if (crossplatformPlatform != null)
			{
				crossplatformPlatform.Update();
			}
			IPlatform multiPlatform = PlatformManager.MultiPlatform;
			if (multiPlatform != null)
			{
				multiPlatform.Update();
			}
			foreach (KeyValuePair<EPlatformIdentifier, IPlatform> keyValuePair in PlatformManager.serverPlatforms)
			{
				if (keyValuePair.Value.AsServerOnly)
				{
					keyValuePair.Value.Update();
				}
			}
			PlatformUserManager.Update();
		}

		// Token: 0x0600D6FE RID: 55038 RVA: 0x004D4830 File Offset: 0x004D2A30
		public static void LateUpdate()
		{
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			if (nativePlatform != null)
			{
				nativePlatform.LateUpdate();
			}
			IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
			if (crossplatformPlatform != null)
			{
				crossplatformPlatform.LateUpdate();
			}
			IPlatform multiPlatform = PlatformManager.MultiPlatform;
			if (multiPlatform != null)
			{
				multiPlatform.LateUpdate();
			}
			foreach (KeyValuePair<EPlatformIdentifier, IPlatform> keyValuePair in PlatformManager.serverPlatforms)
			{
				if (keyValuePair.Value.AsServerOnly)
				{
					keyValuePair.Value.LateUpdate();
				}
			}
		}

		// Token: 0x0600D6FF RID: 55039 RVA: 0x004D48C8 File Offset: 0x004D2AC8
		public static void Destroy()
		{
			PlatformUserManager.Destroy();
			foreach (KeyValuePair<EPlatformIdentifier, IPlatform> keyValuePair in PlatformManager.serverPlatforms)
			{
				if (keyValuePair.Value.AsServerOnly)
				{
					keyValuePair.Value.Destroy();
				}
			}
			IPlatform multiPlatform = PlatformManager.MultiPlatform;
			if (multiPlatform != null)
			{
				multiPlatform.Destroy();
			}
			IPlatform backendPlatform = PlatformManager.BackendPlatform;
			if (backendPlatform != null)
			{
				backendPlatform.Destroy();
			}
			IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
			if (crossplatformPlatform != null)
			{
				crossplatformPlatform.Destroy();
			}
			IPlatform nativePlatform = PlatformManager.NativePlatform;
			if (nativePlatform != null)
			{
				nativePlatform.Destroy();
			}
			PlatformManager.serverPlatforms.Clear();
			PlatformManager.MultiPlatform = null;
			PlatformManager.BackendPlatform = null;
			PlatformManager.CrossplatformPlatform = null;
			PlatformManager.NativePlatform = null;
		}

		// Token: 0x0600D700 RID: 55040 RVA: 0x004D4994 File Offset: 0x004D2B94
		public static string PlatformStringFromEnum(EPlatformIdentifier _platformIdentifier)
		{
			return _platformIdentifier.ToStringCached<EPlatformIdentifier>();
		}

		// Token: 0x0600D701 RID: 55041 RVA: 0x004D499C File Offset: 0x004D2B9C
		public static bool TryPlatformIdentifierFromString(string _platformName, out EPlatformIdentifier _platformIdentifier)
		{
			return EnumUtils.TryParse<EPlatformIdentifier>(_platformName, out _platformIdentifier, true);
		}

		// Token: 0x0600D702 RID: 55042 RVA: 0x004D49A8 File Offset: 0x004D2BA8
		public static IPlatform InstanceForPlatformIdentifier(EPlatformIdentifier _platformIdentifier)
		{
			IPlatform platform;
			if (!PlatformManager.serverPlatforms.TryGetValue(_platformIdentifier, out platform))
			{
				return null;
			}
			return platform;
		}

		// Token: 0x0600D703 RID: 55043 RVA: 0x004D49C7 File Offset: 0x004D2BC7
		public static bool IsPlatformLoaded(EPlatformIdentifier _platformIdentifier)
		{
			return PlatformManager.serverPlatforms.ContainsKey(_platformIdentifier);
		}

		// Token: 0x0600D704 RID: 55044 RVA: 0x004D49D4 File Offset: 0x004D2BD4
		public static string GetPlatformDisplayName(EPlatformIdentifier _platformIdentifier)
		{
			return Localization.Get("platformName" + _platformIdentifier.ToStringCached<EPlatformIdentifier>(), false, null);
		}

		// Token: 0x0600D705 RID: 55045 RVA: 0x004D49F0 File Offset: 0x004D2BF0
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool initPlatformFromIdentifier(EPlatformIdentifier _platformIdentifier, string _logName, out IPlatform _target)
		{
			Type type;
			if (!PlatformManager.supportedPlatforms.TryGetValue(_platformIdentifier, out type))
			{
				throw new NotSupportedException(string.Concat(new string[]
				{
					"[Platform] ",
					_logName,
					" platform ",
					_platformIdentifier.ToStringCached<EPlatformIdentifier>(),
					" not supported. Supported: ",
					PlatformManager.supportedPlatformsString
				}));
			}
			Log.Out("[Platform] Using " + _logName.ToLowerInvariant() + " platform: " + _platformIdentifier.ToStringCached<EPlatformIdentifier>());
			if (PlatformManager.serverPlatforms.ContainsKey(_platformIdentifier))
			{
				_target = null;
				return false;
			}
			_target = ReflectionHelpers.Instantiate<IPlatform>(type);
			PlatformManager.serverPlatforms.Add(_target.PlatformIdentifier, _target);
			return true;
		}

		// Token: 0x0600D706 RID: 55046 RVA: 0x004D4A98 File Offset: 0x004D2C98
		[PublicizedFrom(EAccessModifier.Private)]
		public static void initBackendPlatformFromIdentifier(EPlatformIdentifier _platformIdentifier, out IPlatform _target)
		{
			Type type;
			if (!PlatformManager.supportedPlatforms.TryGetValue(_platformIdentifier, out type))
			{
				throw new NotSupportedException("[Platform] Backend platform " + _platformIdentifier.ToStringCached<EPlatformIdentifier>() + " not supported. Supported: " + PlatformManager.supportedPlatformsString);
			}
			Log.Out("[Platform] Using backend platform: " + _platformIdentifier.ToStringCached<EPlatformIdentifier>());
			_target = ReflectionHelpers.Instantiate<IPlatform>(type);
		}

		// Token: 0x0600D707 RID: 55047 RVA: 0x004D4AF4 File Offset: 0x004D2CF4
		[PublicizedFrom(EAccessModifier.Private)]
		public static void FindSupportedPlatforms()
		{
			PlatformManager.supportedPlatforms.Clear();
			PlatformManager.supportedPlatformsString = "";
			Type typeFromHandle = typeof(IPlatform);
			Type attrType = typeof(PlatformFactoryAttribute);
			ReflectionHelpers.FindTypesImplementingBase(typeFromHandle, delegate(Type _type)
			{
				object[] customAttributes = _type.GetCustomAttributes(attrType, false);
				if (customAttributes.Length != 1)
				{
					return;
				}
				PlatformFactoryAttribute platformFactoryAttribute = (PlatformFactoryAttribute)customAttributes[0];
				Type type;
				if (PlatformManager.supportedPlatforms.TryGetValue(platformFactoryAttribute.TargetPlatform, out type))
				{
					Log.Error(string.Concat(new string[]
					{
						"[Platform] Multiple platform providers for platform ",
						platformFactoryAttribute.TargetPlatform.ToStringCached<EPlatformIdentifier>(),
						": Loaded '",
						type.FullName,
						"', found '",
						_type.FullName,
						"'"
					}));
					return;
				}
				PlatformManager.supportedPlatforms.Add(platformFactoryAttribute.TargetPlatform, _type);
				if (PlatformManager.supportedPlatformsString.Length > 0)
				{
					PlatformManager.supportedPlatformsString += ", ";
				}
				PlatformManager.supportedPlatformsString += platformFactoryAttribute.TargetPlatform.ToStringCached<EPlatformIdentifier>();
			}, false);
			PlatformManager.UserIdentifierFactories.Clear();
			Type typeFromHandle2 = typeof(AbsUserIdentifierFactory);
			Type attrType2 = typeof(UserIdentifierFactoryAttribute);
			ReflectionHelpers.FindTypesImplementingBase(typeFromHandle2, delegate(Type _type)
			{
				object[] customAttributes2 = _type.GetCustomAttributes(attrType2, false);
				if (customAttributes2.Length != 1)
				{
					return;
				}
				UserIdentifierFactoryAttribute userIdentifierFactoryAttribute = (UserIdentifierFactoryAttribute)customAttributes2[0];
				AbsUserIdentifierFactory absUserIdentifierFactory;
				if (PlatformManager.UserIdentifierFactories.TryGetValue(userIdentifierFactoryAttribute.TargetPlatform, out absUserIdentifierFactory))
				{
					Log.Error(string.Concat(new string[]
					{
						"[Platform] Multiple user identifier factories for platform ",
						userIdentifierFactoryAttribute.TargetPlatform.ToStringCached<EPlatformIdentifier>(),
						": Loaded '",
						absUserIdentifierFactory.GetType().FullName,
						"', found '",
						_type.FullName,
						"'"
					}));
					return;
				}
				AbsUserIdentifierFactory absUserIdentifierFactory2 = ReflectionHelpers.Instantiate<AbsUserIdentifierFactory>(_type);
				if (absUserIdentifierFactory2 == null)
				{
					return;
				}
				PlatformManager.UserIdentifierFactories.Add(userIdentifierFactoryAttribute.TargetPlatform, absUserIdentifierFactory2);
			}, false);
		}

		// Token: 0x0600D708 RID: 55048 RVA: 0x004D4B80 File Offset: 0x004D2D80
		[PublicizedFrom(EAccessModifier.Private)]
		public static void GetCommandLineOverrides(PlatformConfiguration _platforms)
		{
			string text = GameUtils.GetLaunchArgument("platform");
			if (!string.IsNullOrEmpty(text))
			{
				_platforms.ParsePlatform("platform", text);
			}
			text = GameUtils.GetLaunchArgument("crossplatform");
			if (!string.IsNullOrEmpty(text))
			{
				_platforms.ParsePlatform("crossplatform", text);
			}
			text = GameUtils.GetLaunchArgument("backendplatform");
			if (!string.IsNullOrEmpty(text))
			{
				_platforms.ParsePlatform("backendplatform", text);
			}
			text = GameUtils.GetLaunchArgument("serverplatforms");
			if (!string.IsNullOrEmpty(text))
			{
				_platforms.ParsePlatform("serverplatforms", text);
			}
		}

		// Token: 0x0600D709 RID: 55049 RVA: 0x004D4C10 File Offset: 0x004D2E10
		[PublicizedFrom(EAccessModifier.Private)]
		public static PlatformConfiguration DetectPlatform()
		{
			PlatformConfiguration platformConfiguration = null;
			if (PlatformConfiguration.ReadFile(ref platformConfiguration, null))
			{
				return platformConfiguration;
			}
			PlatformConfiguration platformConfiguration2 = new PlatformConfiguration();
			Log.Warning(string.Format("[Platform] No platform config file ({0}) found, defaulting to {1} / {2} / {3} without additional server platforms.", new object[] { "platform.cfg", platformConfiguration2.NativePlatform, platformConfiguration2.CrossPlatform, platformConfiguration2.BackendPlatform }));
			return platformConfiguration2;
		}

		// Token: 0x0400A379 RID: 41849
		public const string PlatformConfigFileName = "platform.cfg";

		// Token: 0x0400A380 RID: 41856
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Dictionary<EPlatformIdentifier, IPlatform> serverPlatforms = new EnumDictionary<EPlatformIdentifier, IPlatform>();

		// Token: 0x0400A381 RID: 41857
		public static readonly ReadOnlyDictionary<EPlatformIdentifier, IPlatform> ServerPlatforms = new ReadOnlyDictionary<EPlatformIdentifier, IPlatform>(PlatformManager.serverPlatforms);

		// Token: 0x0400A382 RID: 41858
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool initialized;

		// Token: 0x0400A383 RID: 41859
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly Dictionary<EPlatformIdentifier, Type> supportedPlatforms = new EnumDictionary<EPlatformIdentifier, Type>();

		// Token: 0x0400A384 RID: 41860
		[PublicizedFrom(EAccessModifier.Private)]
		public static string supportedPlatformsString;

		// Token: 0x0400A385 RID: 41861
		public static readonly Dictionary<EPlatformIdentifier, AbsUserIdentifierFactory> UserIdentifierFactories = new EnumDictionary<EPlatformIdentifier, AbsUserIdentifierFactory>();
	}
}
