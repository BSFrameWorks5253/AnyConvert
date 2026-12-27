using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → WEBP.</summary>
public sealed class CurToWebpLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to WEBP";
}
