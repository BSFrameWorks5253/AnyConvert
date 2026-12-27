using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → Paint.NET (PDN).</summary>
public sealed class PcdToPdnLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to Paint.NET (PDN)";
}
