namespace WordTrainer
{
    public class SimpleWord : AbstractWord
    {
        public string PartOfSpeech { get; set; } = "Noun";

        public SimpleWord() : base()
        {
            Category = "Simple";
        }

        public override string GetHint() => $"({PartOfSpeech})";
    }
}