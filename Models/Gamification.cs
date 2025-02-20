namespace ClockInProject.Models
{
    public static class Gamification
    {
        private const int HAIR_LEVEL = 15;
        private const int SHIRT_LEVEL = 10;
        private const int BACKGROUND_LEVEL = 5;

        public static bool IsHairEnabled(int userLevel)
        {
            return userLevel >= HAIR_LEVEL;
        }

        public static bool IsShirtEnabled(int userLevel)
        {
            return userLevel >= SHIRT_LEVEL;
        }

        public static bool IsBackgroundEnabled(int userLevel)
        {
            return userLevel >= BACKGROUND_LEVEL;
        }

        public static string GetUnlockMessage(int userLevel)
        {
            if (userLevel == HAIR_LEVEL)
                return "Hair customization unlocked!";
            if (userLevel == SHIRT_LEVEL)
                return "Shirt customization unlocked!";
            if (userLevel == BACKGROUND_LEVEL)
                return "Background customization unlocked!";
            
            return string.Empty;
        }

        public static string GetReachedCustomization(int userLevel)
        {
            switch (userLevel)
            {
                case HAIR_LEVEL:
                    return "Hair";
                case SHIRT_LEVEL:
                    return "Shirt";
                case BACKGROUND_LEVEL:
                    return "Background";
                default:
                    return string.Empty;
            }
        }

        public static bool HasReachedCustomizationLevel(int userLevel)
        {
            return userLevel == HAIR_LEVEL || 
                   userLevel == SHIRT_LEVEL || 
                   userLevel == BACKGROUND_LEVEL;
        }
    }
} 