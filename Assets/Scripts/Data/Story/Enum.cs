namespace Story
{
    public struct Enum
    {
        public enum Position
        {
            LEFT = 0,
            CENTER = 1,
            RIGHT = 2,
            MAX = 3
        }

        public enum NarratorState
        {
            None = 0,
            Normal = 1,
            Dark = 2
        }

        public enum MainType
        {
            None = 0,
            Prologue = 1,
            Intro = 2,
            Dialogue = 3,
            GameEnter = 4,
            GameLeave = 5,
            RankCondition = 6,
            GameLeave_Dialogue = 7,
            GameLeave_Small = 8,
            Quest = 10,
            Round1_Leave = 12,
            Round2_Enter = 13,
            Round2_Leave = 14,
            Round3_Enter = 15,
            Book = 50,
            ChapterStory = 60,
            GameLeave_Movie = 100
        }

        public enum EmotionType
        {
            None = 0,
            Normal = 1,
            Angry = 2,
            Happy = 3,
            Sad = 4,
            Max = 5
        }
    }
}