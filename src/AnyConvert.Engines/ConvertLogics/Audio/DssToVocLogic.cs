using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → VOC.</summary>
public sealed class DssToVocLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to VOC";
}
