using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → Paint.NET (PDN).</summary>
public sealed class JpgToPdnLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to Paint.NET (PDN)";
}
