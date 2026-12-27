using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → POTM.</summary>
public sealed class KeyToPotmLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to POTM";
}
