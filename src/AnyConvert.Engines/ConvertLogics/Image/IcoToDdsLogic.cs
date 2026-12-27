using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → DDS.</summary>
public sealed class IcoToDdsLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to DDS";
}
