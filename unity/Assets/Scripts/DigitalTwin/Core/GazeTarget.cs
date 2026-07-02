namespace DigitalTwin.Core
{
    /// <summary>What the child's gaze is currently resolving to, as classified by a
    /// raycast (simulated head-forward ray, or a real eye-tracking ray) against scene objects.</summary>
    public enum GazeTarget
    {
        None,
        Shelf,
        Product,
        NPC,
        CashierFace,
        Exit,
        Floor
    }
}
