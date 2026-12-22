using System.Linq;
using NUnit.Framework;

namespace SukuKataCeria
{
    public sealed class WordBuilderGeneratorEditModeTests
    {
        const string Csv = 
            "word,first,rest,susun\n" +
            "Balon,BA,lon,true\n" +
            "Biji,BI,ji,true\n" +
            "Coklat,CO,klat,false\n" +
            "Bebek,BE,bek,true";

        [Test]
        public void Generator_IncludesOnlySusunTrueWords()
        {
            var generator = WordBuilderGenerator.FromCsv(Csv);

            Assert.That(generator.Words.Count, Is.EqualTo(3));
            Assert.That(
                generator.Words.All(word => word.CanArrange),
                Is.True);
        }

        [Test]
        public void Generator_ReturnsWordsMatchingLevelFirstSyllable()
        {
            var cards = CardRepository.FromCsv(
                "syllable,word,code\n" +
                "A,Apel,VK-01\n" +
                "I,Ikan,VK-02\n" +
                "U,Ular,VK-03\n" +
                "E,Ember,VK-04\n" +
                "O,Obat,VK-05\n" +
                "BA,Balon,B-01\n" +
                "BI,Biji,B-02\n" +
                "BU,Buku,B-03\n" +
                "BE,Bebek,B-04\n" +
                "BO,Bola,B-05");
            var repository = new CardRepository(cards.Cards);
            var generator = WordBuilderGenerator.FromCsv(Csv);

            var words = generator.Generate(2, 10, repository);

            Assert.That(words.Count, Is.GreaterThan(0));
            Assert.That(
                words.All(word =>
                    word.First == "BA" ||
                    word.First == "BI" ||
                    word.First == "BU" ||
                    word.First == "BE" ||
                    word.First == "BO"),
                Is.True);
        }
    }
}
