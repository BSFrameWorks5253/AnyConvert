using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → Paint.NET (PDN).</summary>
public sealed class DdsToPdnLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to Paint.NET (PDN)";
}
