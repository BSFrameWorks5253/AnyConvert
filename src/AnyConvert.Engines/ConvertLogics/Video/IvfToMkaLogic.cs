using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MKA.</summary>
public sealed class IvfToMkaLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MKA";
}
