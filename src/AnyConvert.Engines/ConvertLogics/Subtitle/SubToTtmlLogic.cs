using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for MicroDVD → TTML.</summary>
public sealed class SubToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "sub";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "MicroDVD to TTML";
}
