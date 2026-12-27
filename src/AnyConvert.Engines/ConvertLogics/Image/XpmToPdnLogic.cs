using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → Paint.NET (PDN).</summary>
public sealed class XpmToPdnLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to Paint.NET (PDN)";
}
