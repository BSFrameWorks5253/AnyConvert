using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → AVIF.</summary>
public sealed class MngToAvifLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to AVIF";
}
