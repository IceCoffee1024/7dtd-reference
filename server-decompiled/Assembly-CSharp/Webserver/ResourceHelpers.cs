using System;
using System.IO;
using System.Reflection;

namespace Webserver
{
	// Token: 0x02001B2F RID: 6959
	public static class ResourceHelpers
	{
		// Token: 0x0600D143 RID: 53571 RVA: 0x004BD968 File Offset: 0x004BBB68
		public static Stream OpenManifestResource(Assembly _assembly, string _name, bool _ignoreCase = false)
		{
			foreach (string text in _assembly.GetManifestResourceNames())
			{
				if (text.EndsWith(_name, _ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
				{
					return _assembly.GetManifestResourceStream(text);
				}
			}
			return null;
		}

		// Token: 0x0600D144 RID: 53572 RVA: 0x004BD9A8 File Offset: 0x004BBBA8
		public static string GetManifestResourceText(Assembly _assembly, string _name, bool _ignoreCase = false)
		{
			string text;
			using (Stream stream = ResourceHelpers.OpenManifestResource(_assembly, _name, _ignoreCase))
			{
				if (stream == null)
				{
					text = null;
				}
				else
				{
					using (TextReader textReader = new StreamReader(stream))
					{
						text = textReader.ReadToEnd();
					}
				}
			}
			return text;
		}
	}
}
