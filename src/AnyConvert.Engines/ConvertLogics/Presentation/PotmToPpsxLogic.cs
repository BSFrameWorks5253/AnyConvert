using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → PPSX.</summary>
public sealed class PotmToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to PPSX";
}
