using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → POTX.</summary>
public sealed class PotmToPotxLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to POTX";
}
