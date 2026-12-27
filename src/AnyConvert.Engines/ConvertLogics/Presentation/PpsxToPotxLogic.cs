using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → POTX.</summary>
public sealed class PpsxToPotxLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to POTX";
}
