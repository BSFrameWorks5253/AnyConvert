using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → DPX.</summary>
public sealed class PsbToDpxLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to DPX";
}
