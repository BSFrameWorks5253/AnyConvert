using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → CUR.</summary>
public sealed class ExrToCurLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to CUR";
}
