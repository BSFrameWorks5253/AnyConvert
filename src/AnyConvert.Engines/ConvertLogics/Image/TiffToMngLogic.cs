using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → MNG.</summary>
public sealed class TiffToMngLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to MNG";
}
