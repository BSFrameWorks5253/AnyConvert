using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → AMR.</summary>
public sealed class IvfToAmrLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to AMR";
}
