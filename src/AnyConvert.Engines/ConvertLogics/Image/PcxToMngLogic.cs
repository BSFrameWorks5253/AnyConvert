using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → MNG.</summary>
public sealed class PcxToMngLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to MNG";
}
