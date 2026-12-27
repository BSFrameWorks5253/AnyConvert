using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → MIFF.</summary>
public sealed class ExrToMiffLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to MIFF";
}
