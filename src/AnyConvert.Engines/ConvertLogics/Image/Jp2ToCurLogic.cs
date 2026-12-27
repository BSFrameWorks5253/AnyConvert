using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG 2000 → CUR.</summary>
public sealed class Jp2ToCurLogic : ConversionPairLogicBase
{
    public override string From => "jp2";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG 2000 to CUR";
}
