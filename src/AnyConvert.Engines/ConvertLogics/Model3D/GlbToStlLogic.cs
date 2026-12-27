using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for GLB → STL.</summary>
public sealed class GlbToStlLogic : ConversionPairLogicBase
{
    public override string From => "glb";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "GLB to STL";
}
