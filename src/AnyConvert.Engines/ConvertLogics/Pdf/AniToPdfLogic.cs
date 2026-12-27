using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Animated cursor (ANI) → PDF.</summary>
public sealed class AniToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Animated cursor (ANI) to PDF";
}
