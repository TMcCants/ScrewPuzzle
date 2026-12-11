namespace ScrewPuzzle
{
    // Each group of three fastens one assembly. Covers records the authored assembly order;
    // runtime access follows physical geometry rather than this ordering.
    public static class GumballScrewLayout
    {
        // Four yellow screws in the door/crank must wait before red can complete.
        // The exposed yellow base is optional: emptying it early spends needed rack space.
        public static readonly int[] Colors = { 2,2,0, 2,2,1, 0,0,1, 1,2,0, 2,0,0, 0,1,1, 0,1,1, 0,1,1, 2,2,2 };
        public static readonly int[] Covers = { -1,0,1,2,3,4,5,6,7 };
        public static readonly ScrewColorId[] Trays = { ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,
            ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,
            ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow };
    }
}
