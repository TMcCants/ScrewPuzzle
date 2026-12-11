namespace ScrewPuzzle
{
    public static class WorkshopPlatformFeatures
    {
        // First iOS beta: gameplay and device saves, without store or account flows.
        public static bool LocalOnlyBeta
        {
            get
            {
#if UNITY_IOS
                return true;
#else
                return false;
#endif
            }
        }
    }
}
