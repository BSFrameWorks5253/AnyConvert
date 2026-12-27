using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → CUR.</summary>
public sealed class HeicToCurLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to CUR";
}
