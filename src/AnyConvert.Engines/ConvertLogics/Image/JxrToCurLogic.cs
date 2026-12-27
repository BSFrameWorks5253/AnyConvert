using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → CUR.</summary>
public sealed class JxrToCurLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to CUR";
}
