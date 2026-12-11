namespace ScrewPuzzle
{
    // Learning goals, not difficulty ratings: playtests determine the final balance.
    public static class WorkshopLearningGuide
    {
        public static string Focus(string board)
        {
            switch(board)
            {
                case ThreeDBoardProgress.Radio: return "MATCH COLORS";
                case ThreeDBoardProgress.ToyCar: return "EXPLORE";
                case ThreeDBoardProgress.ToyRobot: return "PLAN AHEAD";
                case ThreeDBoardProgress.ToyTrain: return "MAKE SPACE";
                case ThreeDBoardProgress.ToyPlane: return "PEEL LAYERS";
                case ThreeDBoardProgress.Gumball: return "RACK CHALLENGE";
                default: return "";
            }
        }
        public static string Instructions(string board)
        {
            switch(board)
            {
                case ThreeDBoardProgress.Radio:
                    return "Match three screws to an open color tray\nDrag to turn • Use zoom for a closer look\nRemove screws when nothing blocks their way out";
                case ThreeDBoardProgress.ToyCar:
                    return "Trace the side brace to the bonnet and motor guards\nSave rack space for screws that uncover the next part\nDrag to turn and tilt • Zoom in when you need to";
                case ThreeDBoardProgress.ToyRobot:
                    return "Explore the chest, arms, head and boot soles\nMatch five colors and save space for waiting screws\nRemove the chest to reach the motor and core";
                case ThreeDBoardProgress.ToyTrain:
                    return "Explore both sides, the cab roof and the wheels\nPlan five colors around the next tray orders\nRemove the boiler shell to reach the drive gears";
                case ThreeDBoardProgress.ToyPlane:
                    return "Explore the wings, fuselage, propeller and underside\nKeep rack space to uncover the spring and gearbox\nMatch five colors and plan the next part";
                default: return "Drag to turn and tilt • Tap a screw\nClear objects or screws blocking its way out\nOther colors wait in the five-hole rack";
            }
        }
    }
}
