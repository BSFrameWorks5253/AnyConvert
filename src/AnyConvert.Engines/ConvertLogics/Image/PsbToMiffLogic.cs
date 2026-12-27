using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → MIFF.</summary>
public sealed class PsbToMiffLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to MIFF";
}
