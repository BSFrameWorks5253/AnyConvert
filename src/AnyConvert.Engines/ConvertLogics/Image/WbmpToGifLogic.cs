using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → GIF.</summary>
public sealed class WbmpToGifLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to GIF";
}
