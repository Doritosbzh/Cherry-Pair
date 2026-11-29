// Totaux conservés d'un niveau à l'autre.
public static class GameStats
{
    public static float Time;
    public static int Credits, CreditsPossible, Falls;

    public static void Reset()
    {
        Time = 0f;
        Credits = CreditsPossible = Falls = 0;
    }
}
