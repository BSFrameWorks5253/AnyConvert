using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → ICO.</summary>
public sealed class MngToIcoLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to ICO";
}
