using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → DPX.</summary>
public sealed class MiffToDpxLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to DPX";
}
