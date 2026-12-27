using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MKA.</summary>
public sealed class ThreegpToMkaLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MKA";
}
