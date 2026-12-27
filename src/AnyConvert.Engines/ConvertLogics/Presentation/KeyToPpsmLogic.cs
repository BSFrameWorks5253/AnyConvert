using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → PPSM.</summary>
public sealed class KeyToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to PPSM";
}
