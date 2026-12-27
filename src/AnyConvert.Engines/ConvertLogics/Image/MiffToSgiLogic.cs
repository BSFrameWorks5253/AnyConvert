using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → SGI.</summary>
public sealed class MiffToSgiLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to SGI";
}
