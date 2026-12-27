using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → PCX.</summary>
public sealed class PsbToPcxLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to PCX";
}
