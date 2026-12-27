using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Hwp;

/// <summary>Conversion logic script for HWP → HWPX.</summary>
public sealed class HwpToHwpxLogic : ConversionPairLogicBase
{
    public override string From => "hwp";
    public override string To => "hwpx";
    public override FormatCategory Category => FormatCategory.Hwp;
    public override string DisplayName => "HWP to HWPX";
}
