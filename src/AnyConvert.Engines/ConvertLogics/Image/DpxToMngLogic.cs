using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → MNG.</summary>
public sealed class DpxToMngLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to MNG";
}
