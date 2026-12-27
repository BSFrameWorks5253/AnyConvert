using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → PSB.</summary>
public sealed class DpxToPsbLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to PSB";
}
