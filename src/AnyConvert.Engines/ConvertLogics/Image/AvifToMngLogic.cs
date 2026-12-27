using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → MNG.</summary>
public sealed class AvifToMngLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to MNG";
}
