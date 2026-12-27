using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → PPSM.</summary>
public sealed class PotxToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to PPSM";
}
