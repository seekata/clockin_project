namespace ClockInProject.Models
{
    public static class Gamification
    {
        /////////////////////////////// Constants ///////////////////////////////
        private const int HAIR_LEVEL = 15;
        private const int SHIRT_LEVEL = 10;
        private const int BACKGROUND_LEVEL = 5;
        private const int XP_PER_LEVEL = 1000;
        private const int XP_PER_MINUTE = 60;
        private const double STREAK_BONUS_MULTIPLIER = 0.1; // 10% bonus per 5 streaks

        /////////////////////////////// Customization Functions ///////////////////////////////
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

        /////////////////////////////// Notification Functions ///////////////////////////////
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

        /////////////////////////////// XP Calculations ///////////////////////////////
        public static User UpdateUserXP(User user, int gainedXP)
        {
            int currentXP = user.XP + gainedXP;

            // Level up if XP reaches 1000
            if (currentXP >= XP_PER_LEVEL)
            {
                user.Lvl++;  // Add 1 to level
                user.XP = currentXP - XP_PER_LEVEL;  // Reset XP to remainder
            }
            else
            {
                user.XP = currentXP;
            }

            return user;
        }

        public static int CalculateTimerXP(int seconds, int streak)
        {
            // Base XP from timer
            int baseXP = XP_PER_MINUTE * seconds / 60;

            // Calculate streak bonus (every 5 streaks adds 10% bonus)
            double streakMultiplier = 1 + (Math.Floor(streak / 5.0) * STREAK_BONUS_MULTIPLIER);
            
            // Apply streak bonus and round to nearest integer
            return (int)Math.Round(baseXP * streakMultiplier);
        }
    }
} 