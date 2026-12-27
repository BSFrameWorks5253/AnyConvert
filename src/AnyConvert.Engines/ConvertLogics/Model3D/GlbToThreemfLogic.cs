using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for GLB → 3MF.</summary>
public sealed class GlbToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "glb";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "GLB to 3MF";
}
