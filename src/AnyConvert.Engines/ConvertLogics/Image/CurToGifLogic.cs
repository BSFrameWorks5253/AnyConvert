using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → GIF.</summary>
public sealed class CurToGifLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to GIF";
}
