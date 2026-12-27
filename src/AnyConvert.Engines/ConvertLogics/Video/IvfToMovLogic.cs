using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MOV.</summary>
public sealed class IvfToMovLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MOV";
}
