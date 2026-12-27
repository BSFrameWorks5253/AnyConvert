using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → JPG.</summary>
public sealed class WbmpToJpgLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to JPG";
}
