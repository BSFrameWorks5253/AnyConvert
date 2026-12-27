using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → SGI.</summary>
public sealed class IcoToSgiLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to SGI";
}
