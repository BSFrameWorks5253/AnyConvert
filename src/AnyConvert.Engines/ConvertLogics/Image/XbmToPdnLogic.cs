using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → Paint.NET (PDN).</summary>
public sealed class XbmToPdnLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to Paint.NET (PDN)";
}
