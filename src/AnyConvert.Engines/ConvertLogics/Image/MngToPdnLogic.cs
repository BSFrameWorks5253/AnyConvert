using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → Paint.NET (PDN).</summary>
public sealed class MngToPdnLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to Paint.NET (PDN)";
}
