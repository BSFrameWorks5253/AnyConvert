using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → MNG.</summary>
public sealed class DdsToMngLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to MNG";
}
