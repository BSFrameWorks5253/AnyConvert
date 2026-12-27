using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → POTX.</summary>
public sealed class KeyToPotxLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to POTX";
}
