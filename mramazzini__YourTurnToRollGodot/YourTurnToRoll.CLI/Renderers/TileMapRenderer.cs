using YourTurnToRoll.Core.Interfaces.Instances;
using YourTurnToRoll.Core.Interfaces.UI;

namespace YourTurnToRoll.CLI.Renderers;

public class TileMapRenderer : IRenderer<ITileInstance>
{
    public void Render(ITileInstance renderable)
    {
        Console.WriteLine(renderable.ToString());
    }
}