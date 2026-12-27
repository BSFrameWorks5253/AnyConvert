using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → DDS.</summary>
public sealed class JxrToDdsLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to DDS";
}
