using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → MNG.</summary>
public sealed class FitsToMngLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to MNG";
}
