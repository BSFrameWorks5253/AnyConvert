using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PCX.</summary>
public sealed class IcoToPcxLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PCX";
}
