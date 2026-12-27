using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → TIFF.</summary>
public sealed class CurToTiffLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to TIFF";
}
