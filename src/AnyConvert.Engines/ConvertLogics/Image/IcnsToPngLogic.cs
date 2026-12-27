using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → PNG.</summary>
public sealed class IcnsToPngLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to PNG";
}
