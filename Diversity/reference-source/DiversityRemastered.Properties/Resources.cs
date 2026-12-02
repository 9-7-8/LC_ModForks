using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace DiversityRemastered.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				ResourceManager resourceManager = new ResourceManager("DiversityRemastered.Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static byte[] diversity
	{
		get
		{
			object obj = ResourceManager.GetObject("diversity", resourceCulture);
			return (byte[])obj;
		}
	}

	internal static byte[] diversity_extra
	{
		get
		{
			object obj = ResourceManager.GetObject("diversity_extra", resourceCulture);
			return (byte[])obj;
		}
	}

	internal static byte[] diversity_scenes
	{
		get
		{
			object obj = ResourceManager.GetObject("diversity_scenes", resourceCulture);
			return (byte[])obj;
		}
	}

	internal Resources()
	{
	}
}
