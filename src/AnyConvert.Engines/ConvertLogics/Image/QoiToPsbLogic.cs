using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PSB.</summary>
public sealed class QoiToPsbLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PSB";
}
