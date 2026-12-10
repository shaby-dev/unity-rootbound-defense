using System;

namespace RootboundDefense
{
    public sealed class Defense
    {
        private readonly int[] towers = new int[5];
        private readonly int[] threats = new int[5];
        public int Nutrients { get; private set; } = 6;
        public int Health { get; private set; } = 5;
        public int Round { get; private set; }
        public bool Lost => Health == 0;
        public bool Won => Round >= 8 && !Lost && Array.TrueForAll(threats, threat => threat == 0);
        public bool BonusAvailable => Round >= 4 && !Lost && !Won && !bonusClaimed;
        private bool bonusClaimed;
        private bool adBonusClaimed;
        public bool AdBonusAvailable => Round >= 4 && !Lost && !Won && !adBonusClaimed;

        public bool ClaimAdBonus()
        {
            if (!AdBonusAvailable) return false;
            adBonusClaimed = true;
            Nutrients += 3;
            return true;
        }

        public bool ClaimBonus(bool repair)
        {
            if (!BonusAvailable) return false;
            bonusClaimed = true;
            if (repair) Health = Math.Min(5, Health + 2);
            else Nutrients += 3;
            return true;
        }

        public bool Plant(int plot)
        {
            if (Lost || Won || plot < 0 || plot >= towers.Length || Nutrients < 2 || towers[plot] >= 2) return false;
            towers[plot]++;
            Nutrients -= 2;
            return true;
        }

        public void Advance()
        {
            if (Lost || Won) return;
            Round++;
            if (Round <= 8) threats[0] += Round < 4 ? 1 : 2;
            for (int i = 0; i < threats.Length; i++)
            {
                int defeated = Math.Min(threats[i], towers[i]);
                threats[i] -= defeated;
                Nutrients += defeated;
            }
            Health = Math.Max(0, Health - threats[4]);
            for (int i = threats.Length - 1; i > 0; i--) threats[i] = threats[i - 1];
            threats[0] = 0;
            Nutrients++;
        }

        public int ThreatsAt(int plot) => threats[plot];
        public int RootsAt(int plot) => towers[plot];
    }
}
