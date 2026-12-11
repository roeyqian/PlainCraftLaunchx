using System.Runtime.CompilerServices;
using System.Windows.Markup;

[assembly: XmlnsDefinition("urn:plain-craft-launchx:core:ui:animation", "PCL.Core.UI.Animation")]
[assembly: XmlnsDefinition("urn:plain-craft-launchx:core:ui:animation", "PCL.Core.UI.Animation.Core")]
[assembly: XmlnsDefinition("urn:plain-craft-launchx:core:ui:animation", "PCL.Core.UI.Animation.Easings")]
[assembly: XmlnsPrefix("urn:plain-craft-launchx:core:ui:animation", "ani")]

[assembly:XmlnsDefinition("urn:plain-craft-launchx:core:utils:validate", "PCL.Core.Utils.Validate")]
[assembly:XmlnsPrefix("urn:plain-craft-launchx:core:utils:validate", "val")]

[assembly: DisableRuntimeMarshalling]
[assembly: InternalsVisibleTo("PCL.Core.Test")]
