using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → MNG.</summary>
public sealed class QoiToMngLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to MNG";
}
