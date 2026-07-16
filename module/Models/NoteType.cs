namespace Maestro.Models
{
    public enum NoteType
    {
        Whole,      // 𝅝 - 4 beats
        Half,       // 𝅗𝅥 - 2 beats
        Quarter,    // ♩ - 1 beat
        Triplet,    // 1/3 beat (quarter-note triplet)
        Eighth,     // ♪ - 1/2 beat
        Sixteenth   // 𝅘𝅥𝅯 - 1/4 beat
    }

    public static class NoteTypeExtensions
    {
        public static int GetDurationMs(this NoteType noteType, int bpm)
        {
            double quarterNoteMs = 60000.0 / bpm;
            switch (noteType)
            {
                case NoteType.Whole:
                    return (int)(quarterNoteMs * 4);
                case NoteType.Half:
                    return (int)(quarterNoteMs * 2);
                case NoteType.Quarter:
                    return (int)quarterNoteMs;
                case NoteType.Triplet:
                    return (int)(quarterNoteMs / 3);
                case NoteType.Eighth:
                    return (int)(quarterNoteMs / 2);
                case NoteType.Sixteenth:
                    return (int)(quarterNoteMs / 4);
                default:
                    return (int)quarterNoteMs;
            }
        }

        public static string GetDisplayName(this NoteType noteType)
        {
            switch (noteType)
            {
                case NoteType.Whole:
                    return "Whole";
                case NoteType.Half:
                    return "Half";
                case NoteType.Quarter:
                    return "Quarter";
                case NoteType.Triplet:
                    return "Triplet";
                case NoteType.Eighth:
                    return "Eighth";
                case NoteType.Sixteenth:
                    return "16th";
                default:
                    return "Quarter";
            }
        }
    }
}
