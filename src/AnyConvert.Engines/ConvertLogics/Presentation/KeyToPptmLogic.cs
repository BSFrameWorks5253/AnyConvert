using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → PPTM.</summary>
public sealed class KeyToPptmLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to PPTM";
}
