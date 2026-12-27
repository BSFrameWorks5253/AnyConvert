using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Hwp;

/// <summary>Conversion logic script for HWPX → HWP.</summary>
public sealed class HwpxToHwpLogic : ConversionPairLogicBase
{
    public override string From => "hwpx";
    public override string To => "hwp";
    public override FormatCategory Category => FormatCategory.Hwp;
    public override string DisplayName => "HWPX to HWP";
}
