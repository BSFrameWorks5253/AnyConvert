using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → MIFF.</summary>
public sealed class JpgToMiffLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to MIFF";
}
