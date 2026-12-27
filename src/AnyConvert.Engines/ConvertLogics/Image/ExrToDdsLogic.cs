using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → DDS.</summary>
public sealed class ExrToDdsLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to DDS";
}
