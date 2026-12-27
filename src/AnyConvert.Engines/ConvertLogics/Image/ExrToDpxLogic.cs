using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → DPX.</summary>
public sealed class ExrToDpxLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to DPX";
}
