public static class CharacterTypes
{
    public enum ObjectType
    {
        CanHit,
        NotHit
    }


    public enum PlayerType
    {
        Survivor,
        Pursuer,
    }

    public enum PursuerType
    {
        Nun,
        Shooter,
        Scarecrow
    }

    public enum SurvivorState
    {
        Normal,
        Injured,
        Exhausted,
        NearDeath
    }
}
