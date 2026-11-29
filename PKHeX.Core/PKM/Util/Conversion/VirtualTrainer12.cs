namespace PKHeX.Core;

public sealed record VirtualTrainer12 : IVersion, ITrainerID16ReadOnly
{
    public string OriginalTrainerName { get; set; } = "";
    public GameVersion Version { get; set; }
    public int Language { get; set; }
    public ushort TID16 { get; set; }
}
