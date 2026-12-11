using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Platform
{
	// Token: 0x02001C44 RID: 7236
	public class PlatformConfiguration
	{
		// Token: 0x17001B3C RID: 6972
		// (get) Token: 0x0600D6DC RID: 55004 RVA: 0x004D3E89 File Offset: 0x004D2089
		// (set) Token: 0x0600D6DD RID: 55005 RVA: 0x004D3EB2 File Offset: 0x004D20B2
		public EPlatformIdentifier NativePlatform
		{
			get
			{
				if (this.nativePlatform != EPlatformIdentifier.Count)
				{
					return this.nativePlatform;
				}
				Log.Warning(string.Format("[Platform] Platform config file has no valid entry for platform, defaulting to {0}", EPlatformIdentifier.Local));
				return EPlatformIdentifier.Local;
			}
			set
			{
				this.nativePlatform = value;
			}
		}

		// Token: 0x17001B3D RID: 6973
		// (get) Token: 0x0600D6DE RID: 55006 RVA: 0x004D3EBB File Offset: 0x004D20BB
		// (set) Token: 0x0600D6DF RID: 55007 RVA: 0x004D3EE4 File Offset: 0x004D20E4
		public EPlatformIdentifier CrossPlatform
		{
			get
			{
				if (this.crossPlatform != EPlatformIdentifier.Count)
				{
					return this.crossPlatform;
				}
				Log.Warning(string.Format("[Platform] Platform config file has no valid entry for cross platform, defaulting to {0}", EPlatformIdentifier.None));
				return EPlatformIdentifier.None;
			}
			set
			{
				this.crossPlatform = value;
			}
		}

		// Token: 0x17001B3E RID: 6974
		// (get) Token: 0x0600D6E0 RID: 55008 RVA: 0x004D3EED File Offset: 0x004D20ED
		// (set) Token: 0x0600D6E1 RID: 55009 RVA: 0x004D3F16 File Offset: 0x004D2116
		public EPlatformIdentifier BackendPlatform
		{
			get
			{
				if (this.backendPlatform != EPlatformIdentifier.Count)
				{
					return this.backendPlatform;
				}
				Log.Warning(string.Format("[Platform] Platform config file has no valid entry for backend platform, defaulting to {0}", EPlatformIdentifier.None));
				return EPlatformIdentifier.None;
			}
			set
			{
				this.backendPlatform = value;
			}
		}

		// Token: 0x0600D6E2 RID: 55010 RVA: 0x004D3F20 File Offset: 0x004D2120
		public bool ParsePlatform(string _platformGroup, string _value)
		{
			if (string.IsNullOrEmpty(_platformGroup))
			{
				return false;
			}
			if (string.IsNullOrEmpty(_value))
			{
				return false;
			}
			_value = _value.Trim();
			if (_platformGroup == "platform")
			{
				EPlatformIdentifier eplatformIdentifier;
				if (!PlatformManager.TryPlatformIdentifierFromString(_value, out eplatformIdentifier))
				{
					Log.Warning("[Platform] Can not parse platform name '" + _value + "'");
				}
				else
				{
					this.nativePlatform = eplatformIdentifier;
				}
				return true;
			}
			if (_platformGroup == "crossplatform")
			{
				EPlatformIdentifier eplatformIdentifier;
				if (!PlatformManager.TryPlatformIdentifierFromString(_value, out eplatformIdentifier))
				{
					Log.Warning("[Platform] Can not parse cross platform name '" + _value + "'");
				}
				else
				{
					this.crossPlatform = eplatformIdentifier;
				}
				return true;
			}
			if (_platformGroup == "backendplatform")
			{
				EPlatformIdentifier eplatformIdentifier;
				if (!PlatformManager.TryPlatformIdentifierFromString(_value, out eplatformIdentifier))
				{
					Log.Warning("[Platform] Can not parse backend platform name '" + _value + "'");
				}
				else if (!eplatformIdentifier.IsBackend())
				{
					Log.Warning("[Platform] Unsupported platform for backend operations '" + _value + "'");
				}
				else
				{
					this.backendPlatform = eplatformIdentifier;
				}
				return true;
			}
			if (!(_platformGroup == "serverplatforms"))
			{
				Log.Warning("[Platform] Unsupported platform group specifier '" + _platformGroup + "'");
				return false;
			}
			this.ServerPlatforms.Clear();
			string[] array = _value.Split(',', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					EPlatformIdentifier eplatformIdentifier;
					if (!PlatformManager.TryPlatformIdentifierFromString(text, out eplatformIdentifier))
					{
						Log.Warning("[Platform] Can not parse server platform name '" + text + "'");
					}
					else if (eplatformIdentifier == EPlatformIdentifier.Count || eplatformIdentifier == EPlatformIdentifier.None)
					{
						Log.Warning("[Platform] Unsupported platform for server operations '" + text + "'");
					}
					else
					{
						this.ServerPlatforms.Add(eplatformIdentifier);
					}
				}
			}
			return true;
		}

		// Token: 0x0600D6E3 RID: 55011 RVA: 0x004D40BC File Offset: 0x004D22BC
		public string WriteString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("platform=");
			stringBuilder.AppendLine(PlatformManager.PlatformStringFromEnum(this.NativePlatform));
			stringBuilder.Append("crossplatform=");
			stringBuilder.AppendLine(PlatformManager.PlatformStringFromEnum(this.CrossPlatform));
			stringBuilder.Append("backendplatform=");
			stringBuilder.AppendLine(PlatformManager.PlatformStringFromEnum(this.BackendPlatform));
			stringBuilder.Append("serverplatforms=");
			foreach (EPlatformIdentifier eplatformIdentifier in this.ServerPlatforms)
			{
				stringBuilder.Append(PlatformManager.PlatformStringFromEnum(eplatformIdentifier));
				stringBuilder.Append(",");
			}
			stringBuilder.AppendLine();
			return stringBuilder.ToString();
		}

		// Token: 0x0600D6E4 RID: 55012 RVA: 0x004D419C File Offset: 0x004D239C
		public void WriteFile(string _configFilename = null)
		{
			if (_configFilename == null)
			{
				_configFilename = GameIO.GetApplicationPath() + "/platform.cfg";
			}
			string text = this.WriteString();
			File.WriteAllText(_configFilename, text);
		}

		// Token: 0x0600D6E5 RID: 55013 RVA: 0x004D41CC File Offset: 0x004D23CC
		public static bool ReadString(ref PlatformConfiguration _result, string _config)
		{
			if (_result == null)
			{
				_result = new PlatformConfiguration();
			}
			using (StringReader stringReader = new StringReader(_config))
			{
				PlatformConfiguration.Parse(ref _result, stringReader);
			}
			return true;
		}

		// Token: 0x0600D6E6 RID: 55014 RVA: 0x004D4210 File Offset: 0x004D2410
		public static bool ReadFile(ref PlatformConfiguration _result, string _configFilename = null)
		{
			if (_result == null)
			{
				_result = new PlatformConfiguration();
			}
			if (_configFilename == null)
			{
				_configFilename = GameIO.GetApplicationPath() + "/platform.cfg";
			}
			if (!File.Exists(_configFilename))
			{
				return false;
			}
			using (StreamReader streamReader = File.OpenText(_configFilename))
			{
				PlatformConfiguration.Parse(ref _result, streamReader);
			}
			return true;
		}

		// Token: 0x0600D6E7 RID: 55015 RVA: 0x004D4274 File Offset: 0x004D2474
		[PublicizedFrom(EAccessModifier.Private)]
		public static void Parse(ref PlatformConfiguration _result, TextReader _stream)
		{
			while (_stream.Peek() >= 0)
			{
				string[] array = _stream.ReadLine().Split('=', StringSplitOptions.None);
				if (array.Length == 2)
				{
					_result.ParsePlatform(array[0], array[1]);
				}
			}
		}

		// Token: 0x0400A36E RID: 41838
		[PublicizedFrom(EAccessModifier.Private)]
		public const EPlatformIdentifier defaultNativePlatform = EPlatformIdentifier.Local;

		// Token: 0x0400A36F RID: 41839
		[PublicizedFrom(EAccessModifier.Private)]
		public const EPlatformIdentifier defaultCrossPlatform = EPlatformIdentifier.None;

		// Token: 0x0400A370 RID: 41840
		[PublicizedFrom(EAccessModifier.Private)]
		public const EPlatformIdentifier defaultBackendPlatform = EPlatformIdentifier.None;

		// Token: 0x0400A371 RID: 41841
		[PublicizedFrom(EAccessModifier.Private)]
		public EPlatformIdentifier nativePlatform = EPlatformIdentifier.Count;

		// Token: 0x0400A372 RID: 41842
		[PublicizedFrom(EAccessModifier.Private)]
		public EPlatformIdentifier crossPlatform = EPlatformIdentifier.Count;

		// Token: 0x0400A373 RID: 41843
		[PublicizedFrom(EAccessModifier.Private)]
		public EPlatformIdentifier backendPlatform = EPlatformIdentifier.Count;

		// Token: 0x0400A374 RID: 41844
		public readonly List<EPlatformIdentifier> ServerPlatforms = new List<EPlatformIdentifier>();
	}
}
