using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → MNG.</summary>
public sealed class GifToMngLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to MNG";
}
