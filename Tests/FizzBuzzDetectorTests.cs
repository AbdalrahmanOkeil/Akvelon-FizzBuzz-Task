using FizzBuzz;

namespace Tests
{
    internal class FizzBuzzDetectorTests
    {
        private FizzBuzzDetector _detector;

        [SetUp]
        public void Setup()
        {
            _detector = new FizzBuzzDetector();
        }

        [Test]
        public void ThirdWord_ShouldBeReplacedWithFizz()
        {
            string input = "One two three four";

            var result = _detector.GetOverlappings(input);

            Assert.That(result.Output, Is.EqualTo("One two Fizz four"));
        }

        [Test]
        public void FifthWord_ShouldBeReplacedWithBuzz()
        {
            string input = "One two three four five";


            var result = _detector.GetOverlappings(input);


            Assert.That(result.Output, Is.EqualTo("One two Fizz four Buzz"));
        }

        [Test]
        public void FifteenthWord_ShouldBeReplacedWithFizzBuzz()
        {
            string input = "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

            var result = _detector.GetOverlappings(input);

            Assert.That(result.Output, Does.Contain("FizzBuzz"));
        }

        [Test]
        public void ShouldReturnCorrectCount()
        {
            string input = "one two three four five six";

            var result = _detector.GetOverlappings(input);

            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void Symbols_ShouldBeIgnored()
        {
            string input = "one, two three";

            var result = _detector.GetOverlappings(input);

            Assert.That(result.Output, Is.EqualTo("one, two Fizz"));
        }
    }
}
