namespace WordTrainer
{
    public class PhraseWord : AbstractWord
    {
        public string ExampleUsage { get; set; } = "";

        public PhraseWord() : base()
        {
            Category = "Phrases";
        }

        public override string GetHint() => $"Example: {ExampleUsage}";
    }
}