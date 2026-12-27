using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → CUR.</summary>
public sealed class DpxToCurLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to CUR";
}
