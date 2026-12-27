using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → Paint.NET (PDN).</summary>
public sealed class GifToPdnLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to Paint.NET (PDN)";
}
