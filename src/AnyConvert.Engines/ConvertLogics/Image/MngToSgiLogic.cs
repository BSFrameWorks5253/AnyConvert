using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → SGI.</summary>
public sealed class MngToSgiLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to SGI";
}
