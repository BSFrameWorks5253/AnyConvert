using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → PCX.</summary>
public sealed class MiffToPcxLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to PCX";
}
