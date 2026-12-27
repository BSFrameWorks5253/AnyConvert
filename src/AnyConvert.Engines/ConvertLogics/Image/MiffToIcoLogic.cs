using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → ICO.</summary>
public sealed class MiffToIcoLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to ICO";
}
