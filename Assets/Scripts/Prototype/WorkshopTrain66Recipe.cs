namespace ScrewPuzzle
{
    // Cab clearance is needed to release the boiler shell. Its waiting screws and
    // the shell's waiting screws together use four overflow holes before green/purple
    // matches beneath the shell can finish the initial orders. Two free trays suffice.
    internal sealed class WorkshopTrain66Recipe
    {
        internal readonly int[][] Colors=new[]{new[]{3,4,1,0,2,4,3,4,3},new[]{3,2,2,1,2,4,0,4,2},new[]{1,0,1,2,0,1},new[]{0,1,0,1,1,2},new[]{4,2,3,4,3,0,4,3,1},new[]{4,0,2,3,3,3,4,1,4},new[]{4,3,0,3,4,3},new[]{2,0,0,2,4,2},new[]{3,4,0,1,3,1}};
        internal readonly int[] Orders={3,4,3,4,3,4,2,1,2,0,2,2,1,4,0,3,4,1,0,3,0,1};
        internal readonly string[] Solution={"Cab 0","Cab 1","Cab 3","Cab 4","Cab 5","Engine 0","Engine 1","Engine 5","Engine 7","Engine 8","Far 0","Far 5","Far 7","Wheels 4","Cab 2","Engine 6","Engine 2","Engine 3","Engine 4","Boiler 0","Boiler 1","Boiler 2","Boiler 4","Boiler 8","Far 1","Far 2","Far 3","Boiler 5","Far 4","Far 8","Tender 3","Nose 5","Wheels 0","Wheels 3","Tender 0","Tender 2","Tender 5","Boiler 3","Boiler 6","Wheels 5","Boiler 7","Drive 0","Far 6","Tender 1","Tender 4","Drive 2","Drive 3","Drive 4","Nose 1","Nose 3","Nose 4","Nose 0","Nose 2","Wheels 1","Drive 5","Drive 6","Drive 8","Wheels 2","Chassis 4","Drive 1","Drive 7","Chassis 0","Chassis 1","Chassis 2","Chassis 3","Chassis 5"};
    }
}

