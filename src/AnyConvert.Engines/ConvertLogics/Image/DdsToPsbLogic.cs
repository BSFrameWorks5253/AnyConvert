using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PSB.</summary>
public sealed class DdsToPsbLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PSB";
}
