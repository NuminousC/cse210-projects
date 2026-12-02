using System;

public class Program
{
    public static void Main(string[] args)
    {
        /*
         * CREATIVE ENHANCEMENT: LEVELS AND RANKS
         * In addition to the required goal tracking, the program rewards long-term
         * progress with levels and ranks. Every 500 points advances the player one
         * level. The displayed rank changes as the player advances: Apprentice,
         * Pathfinder, Champion, and Quest Master. This gives the user an extra
         * milestone to work toward. The level and rank are calculated from the
         * saved score, so they remain correct after loading a saved game.
         */
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
