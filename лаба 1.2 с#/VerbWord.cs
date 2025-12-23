namespace WordTrainer
{
    public class VerbWord : AbstractWord
    {
        public string PastTense { get; set; } = "";
        public string PastParticiple { get; set; } = "";

        public VerbWord() : base()
        {
            Category = "Verbs";
        }

        public override string GetHint() => $"Past: {PastTense}, Past Participle: {PastParticiple}";
    }
}