using System.Text.Json.Serialization;

namespace WordTrainer
{
    [JsonDerivedType(typeof(SimpleWord), typeDiscriminator: "simple")]
    [JsonDerivedType(typeof(VerbWord), typeDiscriminator: "verb")]
    [JsonDerivedType(typeof(PhraseWord), typeDiscriminator: "phrase")]
    public abstract class AbstractWord
    {
        public string ForeignWord { get; set; } = "New Word";
        public string Translation { get; set; } = "Translation";
        public string Category { get; set; } = "General";
        public int Difficulty { get; set; } = 1;
        public int TimesShown { get; set; } = 0;
        public int TimesCorrect { get; set; } = 0;

        [JsonIgnore]
        public double SuccessRate => TimesShown > 0 ? (double)TimesCorrect / TimesShown * 100 : 0;

        [JsonIgnore]
        public string TypeName => GetType().Name.Replace("Word", "");

        public AbstractWord() { }

        public virtual string GetHint() => "";

        public void RecordAnswer(bool isCorrect)
        {
            TimesShown++;
            if (isCorrect) TimesCorrect++;
        }
    }
}