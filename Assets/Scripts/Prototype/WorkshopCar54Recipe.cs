namespace ScrewPuzzle
{
    // Authored against the corrected physical mounts; two free trays, no mandatory bonuses.
    public sealed class WorkshopCar54Recipe
    {
        public readonly int[][] Colors; public readonly int[] Orders; public readonly string[] Solution;
        public WorkshopCar54Recipe(int seed)
        {
            switch(seed)
            {
                case 200:
                    Colors=new[]{new[]{0,2,3,1,3,1},new[]{4,1,3,2,0,1},new[]{1,3,0},new[]{2,2,4},new[]{0,4,4,2,0,2},new[]{0,1,4},new[]{2,2,2,3,4,1},new[]{1,3,2},new[]{4,0,1},new[]{0,3,0},new[]{1,3,4},new[]{2,1,0,3,0,4},new[]{2,0,1}};
                    Orders=new[]{0,1,0,4,3,2,2,4,3,1,4,0,2,1,1,2,3,0};
                    Solution=new[]{"Near 0","Near 3","Near 5","Far 1","Far 4","Hood Service 2","Far 0","Hood Service 4","Hood Service 5","Near Front Wheel 0","Near 2","Near 4","Far 2","Near 1","Far 3","Hood Service 0","Near Front Wheel 1","Nose 0","Far Rear Wheel 0","Underbody 1","Underbody 2","Hood Service 3","Far Rear Wheel 1","Underbody 4","Inner 2","Inner 4","Far 5","Roof 1","Rear 0","Roof 2","Far Front Wheel 1","Roof 0","Far Rear Wheel 2","Inner 0","Inner 6","Inner 10","Far Front Wheel 2","Near Rear Wheel 2","Hood Service 1","Near Front Wheel 2","Nose 2","Underbody 5","Nose 1","Far Front Wheel 0","Near Rear Wheel 0","Rear Deck 0","Rear Deck 2","Near Rear Wheel 1","Inner 8","Rear Deck 1","Rear 1","Rear 2","Underbody 0","Underbody 3"};break;
                case 201:
                    Colors=new[]{new[]{0,3,3,2,0,0},new[]{0,1,3,1,3,2},new[]{2,4,2},new[]{4,2,0},new[]{4,0,2,4,2,1},new[]{3,1,1},new[]{4,0,1,1,1,3},new[]{1,2,2},new[]{2,4,2},new[]{0,0,2},new[]{3,1,0},new[]{0,0,3,4,3,4},new[]{1,4,1}};
                    Orders=new[]{3,4,3,2,1,0,0,1,2,2,1,0,0,1,4,4,2,3};
                    Solution=new[]{"Hood Service 2","Hood Service 3","Hood Service 4","Hood Service 5","Near 1","Near 2","Nose 0","Far Rear Wheel 2","Near 3","Rear 0","Far 1","Far 2","Far 3","Far 4","Hood Service 0","Hood Service 1","Far Rear Wheel 0","Far Rear Wheel 1","Near 0","Near 4","Underbody 2","Underbody 4","Far Front Wheel 1","Nose 1","Far 5","Near Front Wheel 0","Near Front Wheel 2","Near Rear Wheel 0","Near Rear Wheel 1","Near Rear Wheel 2","Near 5","Inner 2","Inner 10","Nose 2","Far 0","Roof 1","Roof 2","Underbody 1","Far Front Wheel 2","Inner 0","Inner 6","Near Front Wheel 1","Rear Deck 0","Rear Deck 1","Rear Deck 2","Rear 1","Inner 4","Inner 8","Roof 0","Rear 2","Underbody 0","Underbody 3","Underbody 5","Far Front Wheel 0"};break;
                case 202:
                    Colors=new[]{new[]{0,3,3,4,3,1},new[]{2,1,4,0,2,1},new[]{1,0,1},new[]{0,0,2},new[]{2,0,0,1,3,4},new[]{0,4,1},new[]{2,4,4,0,3,0},new[]{2,3,3},new[]{1,1,2},new[]{3,2,1},new[]{1,2,2},new[]{1,4,0,3,2,0},new[]{4,2,4}};
                    Orders=new[]{2,0,4,0,3,4,0,1,2,0,1,2,1,3,2,4,3,1};
                    Solution=new[]{"Rear Deck 1","Near Rear Wheel 0","Far Front Wheel 1","Rear Deck 0","Rear Deck 2","Near 0","Near 3","Nose 0","Rear 1","Hood Service 2","Near Rear Wheel 1","Near Rear Wheel 2","Near 1","Hood Service 1","Hood Service 5","Far 2","Far 3","Underbody 1","Far Front Wheel 0","Near 5","Rear 0","Far Front Wheel 2","Near Front Wheel 2","Hood Service 4","Underbody 5","Near 2","Near 4","Inner 2","Inner 4","Inner 6","Rear 2","Near Front Wheel 0","Inner 0","Far Rear Wheel 1","Far 0","Near Front Wheel 1","Hood Service 0","Far Rear Wheel 2","Inner 8","Far 4","Underbody 0","Underbody 3","Inner 10","Hood Service 3","Nose 1","Nose 2","Underbody 2","Far Rear Wheel 0","Far 1","Far 5","Roof 0","Underbody 4","Roof 1","Roof 2"};break;
                case 203:
                    Colors=new[]{new[]{4,0,1,2,1,0},new[]{0,1,1,4,3,3},new[]{0,2,0},new[]{4,0,3},new[]{0,4,3,1,0,3},new[]{2,2,4},new[]{0,4,1,4,2,2},new[]{0,2,1},new[]{1,4,2},new[]{1,3,4},new[]{2,2,1},new[]{0,3,2,1,0,2},new[]{3,3,1}};
                    Orders=new[]{1,3,2,2,0,0,4,3,2,0,1,2,1,3,0,1,4,4};
                    Solution=new[]{"Far 1","Far 2","Far 4","Far 5","Near Front Wheel 0","Near Front Wheel 2","Underbody 4","Underbody 5","Hood Service 1","Far 0","Hood Service 0","Hood Service 2","Hood Service 4","Hood Service 5","Near Rear Wheel 0","Near Rear Wheel 1","Far 3","Near Front Wheel 1","Underbody 1","Rear Deck 0","Rear Deck 1","Near 1","Near 5","Roof 0","Roof 1","Near 3","Far Rear Wheel 1","Underbody 2","Hood Service 3","Nose 1","Rear Deck 2","Far Front Wheel 0","Far Front Wheel 1","Rear 0","Rear 1","Near Rear Wheel 2","Near 2","Near 4","Nose 2","Rear 2","Underbody 0","Underbody 3","Nose 0","Roof 2","Near 0","Inner 0","Inner 4","Inner 8","Inner 6","Inner 10","Inner 2","Far Rear Wheel 0","Far Rear Wheel 2","Far Front Wheel 2"};break;
                default:throw new System.ArgumentOutOfRangeException(nameof(seed));
            }
        }
    }
}

