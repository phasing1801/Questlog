using Questlog.Models;
namespace Questlog.Tests

{
    public class GameTests
    {
        [Theory]
        [InlineData(50, true, 50)]
        [InlineData(0, true, 0)]
        [InlineData(-30, false, 100)]
        [InlineData(double.NaN, false, 100)]
        [InlineData(double.PositiveInfinity, false, 100)]
        public void SetHours_Test(double value, bool expectedResult, double expectedHours)
        {
            Game game = new Game("Dota 2", "MOBA", 100);

            bool result = game.SetHours(value);

            Assert.Equal(expectedResult, result);
            Assert.Equal(expectedHours, game.Hours);
        }


        [Theory]
        [InlineData(50, 150)]
        [InlineData(0, 100)]
        [InlineData(-30, 100)]
        [InlineData(double.NaN, 100)]
        [InlineData(double.PositiveInfinity, 100)]
        public void AddHours_Test(double value, double expected)
        {
            Game game = new Game("Dota 2", "MOBA", 100);

            game.AddHours(value);

            Assert.Equal(expected, game.Hours);
        }
        [Fact]
        public void AddHours_SumInfinite()
        {
            Game game = new Game("Dota 2", "MOBA", double.MaxValue);
            
            game.AddHours(double.MaxValue);

            Assert.Equal(double.MaxValue, game.Hours);
        }
    }
}
