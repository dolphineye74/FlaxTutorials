using Flax.Build;

public class GameTarget : GameProjectTarget
{
    public override void Init()
    {
        base.Init();

        // Reference the modules for game
        Modules.Add("Game");
    }
}
