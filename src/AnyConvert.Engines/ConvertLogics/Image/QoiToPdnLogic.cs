using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → Paint.NET (PDN).</summary>
public sealed class QoiToPdnLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to Paint.NET (PDN)";
}
