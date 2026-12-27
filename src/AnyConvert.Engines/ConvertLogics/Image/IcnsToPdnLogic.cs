using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → Paint.NET (PDN).</summary>
public sealed class IcnsToPdnLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to Paint.NET (PDN)";
}
