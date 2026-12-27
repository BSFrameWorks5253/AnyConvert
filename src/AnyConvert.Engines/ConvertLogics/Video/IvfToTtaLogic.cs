using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → TTA.</summary>
public sealed class IvfToTtaLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to TTA";
}
