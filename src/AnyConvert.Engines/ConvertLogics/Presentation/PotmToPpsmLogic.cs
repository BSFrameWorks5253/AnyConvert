using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → PPSM.</summary>
public sealed class PotmToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to PPSM";
}
