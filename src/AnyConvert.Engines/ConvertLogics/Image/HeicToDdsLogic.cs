using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → DDS.</summary>
public sealed class HeicToDdsLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to DDS";
}
