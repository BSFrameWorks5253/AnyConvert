using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → PPSX.</summary>
public sealed class KeyToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to PPSX";
}
