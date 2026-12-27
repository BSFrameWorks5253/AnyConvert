using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → ICO.</summary>
public sealed class PcdToIcoLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to ICO";
}
