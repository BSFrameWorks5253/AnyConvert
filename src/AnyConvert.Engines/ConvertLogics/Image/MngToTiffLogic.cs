using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → TIFF.</summary>
public sealed class MngToTiffLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to TIFF";
}
