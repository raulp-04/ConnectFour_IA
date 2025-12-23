namespace SimpleCheckers
{
    /// <summary>
    /// Reprezinta alegerea unei coloane in Connect Four
    /// </summary>
    public class Move
    {
        public int Column { get; set; }

        public Move(int col)
        {
            Column = col;
        }
    }
}