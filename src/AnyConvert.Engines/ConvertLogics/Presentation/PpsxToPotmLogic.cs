using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → POTM.</summary>
public sealed class PpsxToPotmLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to POTM";
}
