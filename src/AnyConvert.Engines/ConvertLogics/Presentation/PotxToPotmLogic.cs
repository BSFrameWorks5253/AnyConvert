using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → POTM.</summary>
public sealed class PotxToPotmLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to POTM";
}
