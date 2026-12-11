using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Authored advanced puzzles. Dependencies document visible geometry for validation only;
    /// screw access is always decided by colliders, never these tables.</summary>
    public sealed class WorkshopChallengeLayout
    {
        public readonly int Number, RequiredRackSpaces;
        public readonly int[] Colors, Solution;
        public readonly int[][] Dependencies, Guards;
        public readonly int[][] ScrewDependencies;
        public readonly ScrewColorId[] Trays;
        public readonly string Instructions;
        private WorkshopChallengeLayout(int number,int demand,int[] colors,int[] solution,int[][] dependencies,int[][] guards,int[] trays,string instructions,int[][] screwDependencies=null)
        {
            Number=number;RequiredRackSpaces=demand;Colors=colors;Solution=solution;
            Dependencies=dependencies;Guards=guards;Trays=System.Array.ConvertAll(trays,c=>(ScrewColorId)c);Instructions=instructions;
            ScrewDependencies=screwDependencies;
        }
        public int[] CoversForScrew(int index)=>ScrewDependencies==null?Dependencies[index/3]:ScrewDependencies[index];
        public static WorkshopChallengeLayout ForLevel(int number)
        {
            switch(number)
            {
                case 7: return new WorkshopChallengeLayout(7,3,new[]{2,2,2,0,0,1,0,1,1,2,2,2,0,0,1,0,1,1},
                    new[]{0,1,2,3,4,5,6,7,8,12,13,14,9,10,11,15,16,17},
                    new int[][]{new int[0],new[]{0},new[]{1},new int[0],new[]{0,2},new[]{4,3}},
                    new int[][]{new[]{0,1},new[]{1,2},new[]{2,4},new[]{3,5}},new[]{0,1,2,0,1,2},
                    "Follow the turquoise braces from the face to the side panels\nThe exposed right screws can use up your waiting space\nClear trays before opening the circuit");
                case 8: return new WorkshopChallengeLayout(8,4,new[]{2,2,2,0,0,2,2,2,2,2,2,0,1,1,1},
                    new[]{0,1,2,3,4,5,11,9,10,6,7,8,12,13,14},
                    new int[][]{new int[0],new[]{0},new int[0],new[]{1},new[]{1,3,2}},
                    new int[][]{new[]{3,4},new[]{2,4}},new[]{0,1,2,2,2},
                    "Trace the nose and rear braces to the motor\nKeep room for the bonnet screws before stripping the rear\nFour waiting screws leave only one rack hole");
                case 9: return new WorkshopChallengeLayout(9,4,new[]{2,2,0,2,2,1,0,2,1,2,2,2,0,0,1,0,0,2},
                    new[]{2,0,1,5,3,4,12,13,14,6,7,8,9,10,11,15,16,17},
                    new int[][]{new int[0],new[]{0},new[]{0,1},new int[0],new[]{0,1},new[]{4,2,3}},
                    new int[][]{new[]{1,2},new[]{1,4},new[]{2,5},new[]{3,5}},new[]{0,1,2,0,2,2},
                    "Release the back and shoulder frames before the core\nThe spare arm can wait until its color tray opens\nPlan the motor and core releases together");
                case 10: return new WorkshopChallengeLayout(10,4,new[]{0,2,1,1,2,2,1,1,0,2,2,2,2,1,2,0,0,1,0,1,0,0,2,1,0,0,1},
                    new[]{0,2,1,3,6,4,5,8,12,13,14,7,15,16,17,18,20,9,19,21,23,22,10,11,24,25,26},
                    new int[][]{new int[0],new[]{0},new[]{0},new int[0],new[]{0,1},new[]{4,2},new[]{5},new[]{6},new[]{7,3}},
                    new int[][]{new[]{1,4},new[]{2,5},new[]{3,8}},new[]{0,1,2,0,1,2,0,1,2},
                    "Follow both the tender and boiler braces into the cab\nKeep the nose screws for a useful tray change\nSave rack space as you work toward the chassis");
                case 11: return new WorkshopChallengeLayout(11,4,new[]{1,2,2,0,2,0,2,2,2,2,1,1,1,1,2,0,1,1,2,0,0,1,0,0,0,1,0},
                    new[]{0,1,2,3,5,4,10,11,9,12,13,14,15,16,6,17,19,20,18,22,21,23,7,8,24,25,26},
                    new int[][]{new int[0],new[]{0},new int[0],new[]{1},new[]{1,3},new[]{4},new[]{5},new[]{6},new[]{7,2}},
                    new int[][]{new[]{3,4},new[]{2,8}},new[]{0,1,2,0,1,2,0,1,2},
                    "The nose brace must come off before the spring\nThe tail is a tempting detour: check the tray queue\nTurn underneath to trace the final chassis guard");
                case 12: return new WorkshopChallengeLayout(12,4,new[]{2,2,1,1,0,0,1,2,1,1,2,2,1,0,1,2,1,0,0,0,0,0,1,0,2,2,2},
                    new[]{2,0,1,3,4,5,6,7,8,9,10,11,13,12,24,14,17,15,16,18,19,20,25,26,21,22,23},
                    new int[][]{new int[0],new[]{0},new[]{1},new[]{2},new[]{2,3},new[]{2,4},new[]{2,5},new[]{6,8},new int[0]},
                    new int[][]{new[]{3,4},new[]{4,5},new[]{5,6},new[]{8,7}},new[]{0,1,2,0,1,2,0,1,2},
                    "Follow the candy braces through all three gumballs\nTime the base screws to open the dispenser safely\nKeep a rack hole free while uncovering the next color");
                case 13: return new WorkshopChallengeLayout(13,4,new[]{2,2,0,2,2,1,0,0,1,0,1,1,0,0,1,0,2,1,0,0,2,2,2,2},
                    new[]{2,0,1,5,3,4,6,7,8,9,10,11,12,13,14,16,17,15,21,22,23,18,19,20},
                    new int[][]{new int[0],new[]{0},new[]{0,1},new[]{1},new[]{2,3},new[]{4},new[]{5,7},new int[0]},
                    new int[][]{new[]{0,1},new[]{0,2},new[]{1,2},new[]{1,3},new[]{2,4},new[]{3,4},new[]{4,5},new[]{5,6},new[]{7,6}},new[]{0,1,2,0,1,2,0,2},
                    "Follow the outer braces to uncover the spring cage\nKeep rack space for the screws that open the panels\nThe base can wait until its color tray opens");
                case 14: return new WorkshopChallengeLayout(14,4,new[]{2,2,0,2,2,1,0,0,1,0,0,1,1,1,0,1,0,1,0,1,2,2,1,0,2,2,2},
                    new[]{2,0,1,5,3,4,6,7,8,12,13,14,9,10,11,15,16,24,25,17,18,19,20,26,22,21,23},
                    new int[][]{new int[0],new[]{0},new[]{1},new[]{1},new[]{2},new[]{4,3},new[]{5},new[]{6,8},new int[0]},
                    new int[0][],new[]{0,1,2,0,1,2,0,1,2},
                    "Remove the receiver handle, then inspect the cradle\nReceiver cups uncover the dial and bell cover\nSave rack space before taking the underside base screws");
                case 15: return new WorkshopChallengeLayout(15,4,new[]{2,2,0,2,2,1,0,0,1,2,2,2,1,0,1,0,0,2,0,2,1,1,0,0,2,2,2},
                    new[]{2,5,0,1,6,3,4,7,9,10,11,8,12,13,14,15,16,17,19,18,20,24,25,26,21,22,23},
                    new int[][]{new int[0],new int[0],new[]{0,1,3},new int[0],new[]{2},new[]{4},new[]{5},new[]{6,8},new int[0]},
                    new int[0][],new[]{0,1,2,0,2,1,2,0,2},
                    "Remove the wings and inspect the body fasteners\nUncover the winding key and clockwork beneath the shell\nChoose when the tail and feet can use rack space",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new[]{1},new[]{3},new int[0],new int[0],new int[0],new[]{2},new[]{2},new[]{2},new[]{4},new[]{4},new[]{4},new[]{5},new[]{5},new[]{5},new[]{6,8},new[]{6,8},new[]{6,8},new int[0],new int[0],new int[0]});
                case 16: return new WorkshopChallengeLayout(16,4,new[]{2,2,0,1,2,0,2,2,1,1,0,0,2,2,2,1,0,1,0,0,1,0,0,1,2,1,1,2,2,2},
                    new[]{2,8,0,1,18,6,7,19,12,13,14,20,21,22,23,3,5,9,10,11,25,26,15,16,4,24,17,27,28,29},
                    new int[][]{new int[0],new[]{6},new int[0],new[]{6},new int[0],new[]{6},new[]{0,2,4},new[]{6},new[]{7},new int[0]},
                    new int[0][],new[]{0,1,2,0,2,1,0,1,2,2},
                    "Choose which passenger cars uncover the hub bolts\nRemove the wheel rim to reach the remaining car mounts\nKeep rack space before opening the axle and motor",
                    new int[][]{new int[0],new int[0],new int[0],new[]{6},new[]{6},new[]{6},new int[0],new int[0],new int[0],new[]{6},new[]{6},new[]{6},new int[0],new int[0],new int[0],new[]{6},new[]{6},new[]{6},new[]{0},new[]{2},new[]{4},new[]{6},new[]{6},new[]{6},new[]{7},new[]{7},new[]{7},new int[0],new int[0],new int[0]});
                case 17: return new WorkshopChallengeLayout(17,4,new[]{2,2,0,0,2,2,2,2,1,2,0,0,2,1,2,1,0,0,1,0,1,0,0,1,1,1,1,2,2,2},
                    new[]{2,8,13,0,1,18,6,7,19,12,14,20,3,10,11,15,16,17,21,22,23,4,5,9,24,25,26,27,28,29},
                    new int[][]{new int[0],new[]{6},new int[0],new[]{6},new int[0],new[]{6},new[]{0,2,4},new[]{6},new[]{7},new int[0]},
                    new int[0][],new[]{0,1,2,0,2,1,0,1,2,2},
                    "The nose and fins each cover a different shell bolt\nOpen the fuselage to reveal the cockpit and clockwork\nSave rack space before taking the launch-base screws",
                    new int[][]{new int[0],new int[0],new int[0],new[]{6},new[]{6},new[]{6},new int[0],new int[0],new int[0],new[]{6},new[]{6},new[]{6},new int[0],new int[0],new int[0],new[]{6},new[]{6},new[]{6},new[]{0},new[]{2},new[]{4},new[]{6},new[]{6},new[]{6},new[]{7},new[]{7},new[]{7},new int[0],new int[0],new int[0]});
                case 18: return new WorkshopChallengeLayout(18,4,new[]{1,1,0,2,1,1,0,1,2,0,2,2,0,0,1,1,2,2,0,0,0,1,2,2,2,1,0,1,1,1},
                    new[]{2,24,26,0,1,3,4,5,6,8,7,9,12,13,10,11,14,16,15,25,27,17,18,19,20,21,22,23,28,29},
                    new int[][]{new int[0],new[]{0},new[]{1},new[]{1},new[]{1},new[]{2,3,4},new[]{5},new[]{6},new int[0],new int[0]},
                    new int[0][],new[]{0,2,1,0,1,2,0,1,2,1},
                    "Remove the crown and canopy to reach the horse mounts\nEach horse uncovers one turntable bolt above the music box\nTime the winding key and base screws to keep rack space",
                    new int[][]{new int[0],new int[0],new int[0],new[]{0},new[]{0},new[]{0},new[]{1},new[]{1},new[]{1},new[]{1},new[]{1},new[]{1},new[]{1},new[]{1},new[]{1},new[]{2},new[]{3},new[]{4},new[]{5},new[]{5},new[]{5},new[]{6},new[]{6},new[]{6},new int[0],new int[0],new int[0],new int[0],new int[0],new int[0]});
                case 19: return new WorkshopChallengeLayout(19,2,new[]{2,2,0,1,0,1,1,0,1,1,0,0,2,1,0,1,1,0,0,1,0,2,2,2},
                    new[]{2,3,5,0,1,4,6,7,17,21,8,15,16,10,11,18,20,22,23,9,12,13,14,19},
                    new int[][]{new int[0],new[]{0},new[]{1},new[]{5},new[]{3},new[]{1},new[]{5},new int[0]},
                    new int[0][],new[]{0,1,2,0,1,2,0,1},
                    "The lever covers one front-shell bolt; the other two are free\nOpen the front casing to reach the chrome cap mounts\nSave rack space before taking the yellow crumb-tray screws",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new[]{0},new int[0],new[]{1},new[]{1},new[]{1},new[]{5},new[]{5},new[]{5},new[]{3},new[]{3},new[]{3},new[]{1},new[]{1},new[]{1},new[]{5},new[]{5},new[]{5},new int[0],new int[0],new int[0]});
                case 20: return new WorkshopChallengeLayout(20,3,new[]{2,2,0,2,0,0,2,2,0,1,1,1,0,1,0,1,2,1,0,1,1,1,0,0,2,2,2},
                    new[]{2,15,17,0,1,4,5,6,7,16,8,9,10,11,12,13,3,14,18,23,24,25,26,19,20,21,22},
                    new int[][]{new int[0],new[]{0},new[]{5},new[]{2},new[]{2},new int[0],new[]{2},new[]{1,2,5,6},new int[0]},
                    new int[0][],new[]{0,1,2,1,0,2,0,2,1},
                    "The cup hides its cradle; the speed dial covers one shell bolt\nOpen the motor housing to uncover the rotor and coupling\nPlan the drip tray and underside screws around the rack",
                    new int[][]{new int[0],new int[0],new int[0],new[]{0},new[]{0},new[]{0},new int[0],new int[0],new[]{5},new[]{2},new[]{2},new[]{2},new[]{2},new[]{2},new[]{2},new int[0],new int[0],new int[0],new[]{2},new[]{2},new[]{2},new[]{1,2,5},new[]{1,2,5,6},new[]{1,2,5},new int[0],new int[0],new int[0]});
                case 21: return new WorkshopChallengeLayout(21,1,new[]{0,0,0,3,3,3,1,1,1,2,0,1,1,0,2,1,1,1,2,0,0,0,0,1,2,2,2},
                    new[]{0,1,2,3,4,5,6,7,8,9,10,21,22,11,14,15,16,24,13,25,26,17,18,12,19,20,23},
                    new int[][]{new int[0],new int[0],new[]{1},new int[0],new[]{1,3},new[]{0,2},new[]{5},new[]{2},new int[0]},
                    new int[0][],new[]{0,1,3,2,0,1,2,0,1},
                    "NEW COLOR: GREEN — three screws fill a matching tray\nClear the red tank screws to open the green tray\nLift the basket and carafe to uncover their mounts",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{1},new int[0],new int[0],new int[0],new int[0],new[]{1,3},new[]{1,3},new[]{1,3},new[]{0,2},new[]{0,2},new[]{0,2},new[]{5},new[]{5},new[]{5},new int[0],new[]{2},new[]{2},new int[0],new int[0],new int[0]});
                case 22: return new WorkshopChallengeLayout(22,2,new[]{3,3,0,2,1,0,1,1,0,2,0,0,3,1,3,1,1,0,2,0,0,1,1,1,3,0,3,2,2,2},
                    new[]{2,4,5,6,8,0,1,7,3,9,27,10,11,12,14,17,15,16,21,18,28,29,19,20,22,23,24,25,13,26},
                    new int[][]{new int[0],new int[0],new[]{0},new[]{2},new[]{3},new int[0],new[]{5},new[]{1},new[]{7},new int[0]},
                    new int[0][],new[]{0,1,3,2,0,3,1,2,0,1},
                    "The drawer pull covers one front bolt; the other two are free\nGreen screws return inside the coin tray and rear gears\nTime the keyboard and receipt releases around the tray queue",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new int[0],new[]{2},new[]{2},new[]{2},new[]{3},new[]{3},new[]{3},new int[0],new int[0],new int[0],new[]{5},new[]{5},new[]{5},new[]{1},new[]{1},new[]{1},new[]{7},new[]{7},new[]{7},new int[0],new int[0],new int[0]});
                case 23: return new WorkshopChallengeLayout(23,3,new[]{3,3,0,2,1,0,1,1,0,2,0,0,3,1,3,1,1,0,2,0,0,1,1,1,3,0,3,2,2,2},
                    new[]{2,6,8,15,17,0,1,7,3,9,27,10,11,12,14,28,29,16,18,4,13,5,19,20,21,22,23,24,25,26},
                    new int[][]{new int[0],new int[0],new[]{0},new[]{2},new[]{3},new int[0],new[]{5},new[]{1},new[]{7},new int[0]},
                    new int[0][],new[]{0,1,3,2,3,2,1,0,0,1},
                    "The coin slot covers one grille bolt; the outer two are free\nGreen screws return in the amplifier and record motor\nPlan the record window and crown around your waiting rack",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new int[0],new[]{2},new[]{2},new[]{2},new[]{3},new[]{3},new[]{3},new int[0],new int[0],new int[0],new[]{5},new[]{5},new[]{5},new[]{1},new[]{1},new[]{1},new[]{7},new[]{7},new[]{7},new int[0],new int[0],new int[0]});
                case 24: return new WorkshopChallengeLayout(24,3,new[]{3,0,0,0,1,2,1,0,1,3,3,0,1,1,0,2,1,0,1,0,2,3,1,3,0,1,3,2,2,2},
                    new[]{1,2,3,4,6,8,16,17,5,22,15,18,19,0,7,9,10,20,27,28,29,11,12,13,14,21,23,24,25,26},
                    new int[][]{new int[0],new int[0],new[]{0},new[]{2},new[]{3},new int[0],new[]{5},new[]{1},new[]{7},new int[0]},
                    new int[0][],new[]{0,1,1,0,1,3,2,2,0,3},
                    "The center tap badge covers one fascia bolt; the outer two are free\nOpen the syrup manifold and rear pump around the tray queue\nIvory mounts help each screw stand out from the cherry casing",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new int[0],new[]{2},new[]{2},new[]{2},new[]{3},new[]{3},new[]{3},new int[0],new int[0],new int[0],new[]{5},new[]{5},new[]{5},new[]{1},new[]{1},new[]{1},new[]{7},new[]{7},new[]{7},new int[0],new int[0],new int[0]});
                case 25: return new WorkshopChallengeLayout(25,3,new[]{0,2,1,3,0,0,1,2,0,1,0,3,1,1,0,3,1,2,0,3,2,1,0,1,3,0,3,2,2,1},
                    new[]{0,2,4,5,3,6,15,16,21,23,29,1,7,8,9,11,10,12,13,14,22,24,25,26,17,18,19,20,27,28},
                    new int[][]{new int[0],new int[0],new[]{0},new[]{2},new[]{3},new int[0],new[]{5},new[]{1},new[]{7},new int[0]},
                    new int[0][],new[]{0,1,3,1,1,0,3,0,2,2},
                    "The lockbar badge covers one coin-door bolt; the outer two are free\nLift the playfield to reveal the bumper solenoids\nPlan the score hood and ball return around the rack",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new int[0],new[]{2},new[]{2},new[]{2},new[]{3},new[]{3},new[]{3},new int[0],new int[0],new int[0],new[]{5},new[]{5},new[]{5},new[]{1},new[]{1},new[]{1},new[]{7},new[]{7},new[]{7},new int[0],new int[0],new int[0]});
                case 26: return new WorkshopChallengeLayout(26,4,new[]{1,4,2,3,4,0,0,2,2,4,2,1,3,0,3,3,3,1,3,1,0,4,2,1,2,2,4,3,1,1,1,3,4,1,0,4,2,0,4,4,0,3,0,2,0},
                    new[]{0,5,6,11,13,1,4,9,2,7,8,17,23,3,19,21,10,26,15,16,30,32,20,12,18,34,35,22,37,14,38,24,25,39,28,29,33,27,31,40,41,36,42,43,44},
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new[]{1},new[]{2},new[]{3},new[]{4},new[]{5},new[]{6},new[]{7},new[]{8},new[]{9}},new int[0][],new[]{0,1,4,2,1,4,4,3,0,3,0,1,3,2,2},
                    "Turn the cabinet to find screws on the sides, back and top\nEach face has three removable layers\nKeep room for the next color",
                    new int[][]{new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new int[0],new[]{0},new[]{0},new[]{0},new[]{1},new[]{1},new[]{1},new[]{2},new[]{2},new[]{2},new[]{3},new[]{3},new[]{3},new[]{4},new[]{4},new[]{4},new[]{5},new[]{5},new[]{5},new[]{6},new[]{6},new[]{6},new[]{7},new[]{7},new[]{7},new[]{8},new[]{8},new[]{8},new[]{9},new[]{9},new[]{9}});
                default:return null;
            }
        }
    }
}

