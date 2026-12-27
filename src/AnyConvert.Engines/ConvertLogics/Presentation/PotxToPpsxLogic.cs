using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → PPSX.</summary>
public sealed class PotxToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to PPSX";
}
