namespace Tofools
{
    /// <summary>The 5 levels. Edit freely - see Level.cs for what each call means.</summary>
    public static class Levels
    {
        public static Level[] Build()
        {
            return new Level[]
            {
                // 1 - gentle intro: small pits, one enemy type, one spike
                new Level("Tofu Meadow", 35f, 55f)
                    .Ground(0, 16).Walker(11, 0, 8, 15)
                    .Ground(19, 34).Plat(24, 27, 2).Spike(29, 30, 0)
                    .Ground(37, 52).Check(38, 0).Walker(44, 0, 40, 50)
                    .Ground(55, 70).Spike(60, 61, 0)
                    .SetGoal(68, 0),

                // 2 - steps, wider pits, first flyer
                new Level("Spicy Steps", 50f, 75f)
                    .Ground(0, 12).Walker(8, 0, 4, 11)
                    .Ground(12, 16, 1).Ground(16, 20, 2).Spike(17, 18, 2)
                    .Ground(20, 26, 0).Walker(23, 0, 21, 25)
                    .Ground(30, 40).Check(31, 0).Spike(34, 35, 0).Plat(36, 39, 2)
                    .Ground(43, 48).Flyer(45, 2.5f, 2)
                    .Ground(51, 56, 1).Ground(56, 60, 2)
                    .Ground(64, 78, 2).Check(65, 2).Walker(70, 2, 66, 76).Spike(72, 73, 2)
                    .SetGoal(76, 2),

                // 3 - big gaps: you will need the double jump
                new Level("Floating Noodles", 55f, 80f)
                    .Ground(0, 8).Walker(5, 0, 2, 7)
                    .Ground(13, 18).Check(14, 0)
                    .Plat(21, 23, 1.5f).Plat(26, 28, 2.5f).Plat(31, 33, 1.5f)
                    .Ground(36, 44).Spike(38, 39, 0).Flyer(41, 2.5f, 2.5f)
                    .Plat(46, 48, 3)
                    .Ground(50, 60).Check(51, 0).Walker(55, 0, 52, 59)
                    .Plat(63, 65, 1).Plat(68, 70, 2).Plat(73, 75, 3)
                    .Ground(78, 92, 3).Walker(85, 3, 80, 91).Spike(87, 88, 3)
                    .SetGoal(90, 3),

                // 4 - spike valley
                new Level("Spike Valley", 70f, 100f)
                    .Ground(0, 10).Walker(6, 0, 3, 9)
                    .Ground(10, 32, -3).Spike(10, 32, -3)
                    .Plat(12, 14, 1).Plat(17, 19, 1.5f).Plat(22, 24, 1).Plat(27, 29, 1.5f)
                    .Ground(32, 42).Check(33, 0).Walker(38, 0, 34, 41).Flyer(36, 3, 3)
                    .Plat(44, 45, 2)
                    .Ground(47, 60).Check(48, 0).Spike(50, 51, 0).Spike(54, 55, 0).Walker(57, 0, 52, 59)
                    .Ground(60, 63, 1).Ground(63, 66, 2).Spike(64, 65, 2).Ground(66, 69, 3)
                    .Ground(72, 86, 3).Flyer(78, 4.3f, 3).Walker(80, 3, 74, 85).Spike(82, 83, 3)
                    .SetGoal(84, 3),

                // 5 - the ramen fortress: everything at once
                new Level("Ramen Fortress", 100f, 140f)
                    .Ground(0, 10).Walker(7, 0, 3, 9)
                    .Ground(14, 22).Check(15, 0).Spike(18, 19, 0).Flyer(20, 3, 2.5f)
                    .Plat(25, 27, 2).Plat(30, 32, 3).Plat(35, 37, 2)
                    .Ground(40, 52).Check(41, 0).Walker(44, 0, 41, 51).Walker(49, 0, 41, 51).Spike(46, 47, 0)
                    .Plat(54, 56, 2.5f)
                    .Ground(58, 64, 1).Ground(64, 70, 2).Spike(66, 67, 2).Flyer(67, 4.5f, 3)
                    .Ground(75, 90, 2).Check(76, 2).Walker(80, 2, 77, 89).Walker(86, 2, 77, 89).Spike(83, 84, 2)
                    .Plat(92, 94, 3.5f).Plat(97, 99, 5).Plat(102, 104, 3.5f)
                    .Ground(107, 125, 2).Check(108, 2).Walker(113, 2, 109, 124).Flyer(118, 4.5f, 3)
                    .Spike(116, 117, 2).Spike(121, 122, 2)
                    .SetGoal(123, 2),
            };
        }
    }
}
