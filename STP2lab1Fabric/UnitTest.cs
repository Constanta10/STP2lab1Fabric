using Xunit;


namespace FactoryMethodPattern
{
    public class FlightTests
    {
        [Fact]
        // Проверяем, что конструктор BasicFlight правильно устанавливает значения цены билета и вместимости при создании объекта
        public void BasicFlight_Constructor_SetsCorrectValues()
        {
            var flight = new BasicFlight(1000.50, 60);

            Assert.Equal(1000.50, flight.TicketPrice);
            Assert.Equal(60, flight.Capacity);
        }

        [Fact]
        // Проверяем, что метод ExpectedRevenue() правильно считает ожидаемый доход
        public void BasicFlight_CalculatesCorrectly()
        {
            var flight = new BasicFlight(1000, 50);
            double expected = 1000 * 50; // 50000

            double result = flight.ExpectedRevenue();

            Assert.Equal(expected, result);
        }

        [Fact]
        // Проверяем, что свойство TicketPrice можно изменить после создания объекта
        public void BasicFlight_TicketPrice_CanBeChanged()
        {
            var flight = new BasicFlight(1000, 50);

            flight.TicketPrice = 1200;

            Assert.Equal(1200, flight.TicketPrice);
        }

        [Fact]
        // Проверяем, что конструктор BeddingFlight правильно устанавливает все значения: цену, вместимость и процент пассажиров с бельем
        public void BeddingFlight_Constructor_SetsCorrectValues()
        {
            var flight = new BeddingFlight(1500, 40, 25);

            Assert.Equal(1500, flight.TicketPrice);
            Assert.Equal(40, flight.Capacity);
            Assert.Equal(25, flight.BeddingPercentage);
        }

        [Fact]
        // Проверяем, что процент белья не может быть больше 100
        public void BeddingFlight_CannotExceed100()
        {
            var flight = new BeddingFlight(1000, 50, 100);

            flight.BeddingPercentage = 150;

            Assert.Equal(100, flight.BeddingPercentage);
        }

        [Fact]
        // Проверяем, что процент белья не может быть отрицательным
        public void BeddingFlight_CannotBeNegative()
        {
            var flight = new BeddingFlight(1000, 50, 0);

            flight.BeddingPercentage = -10;

            Assert.Equal(0, flight.BeddingPercentage);
        }

        [Fact]
        //Проверяем правильность расчета дохода для рейса с бельем
        public void BeddingFlight_CalculatesCorrectly()
        {
            var flight = new BeddingFlight(1000, 50, 30);
            double expected = 50750; 

            double result = flight.ExpectedRevenue();

            Assert.Equal(expected, result);
        }

        [Fact]
        // Проверяем, что при 0% белья доход считается как у базового рейса
        public void BeddingFlight_ExpectedRevenue()
        {
            var flight = new BeddingFlight(1000, 50, 0);
            double expected = 1000 * 50;

            double result = flight.ExpectedRevenue();

            Assert.Equal(expected, result);
        }

        [Fact]
        // Проверяем, что фабрика BasicFlightFactory создает объекты правильного типа (BasicFlight) с правильными значениями
        public void BasicFlightFactory_CreatesBasicFlight()
        {
            var factory = new BasicFlightFactory();

            var flight = factory.CreateFlight(2000, 30);

            Assert.IsType<BasicFlight>(flight);
            Assert.Equal(2000, flight.TicketPrice);
            Assert.Equal(30, flight.Capacity);
        }

        [Fact]
        // Проверяем, что фабрика BeddingFlightFactory создает объекты BeddingFlight с правильным процентом белья
        public void BeddingFlightFactory_CreatesBedding()
        {
            var factory = new BeddingFlightFactory();

            var flight = factory.CreateFlight(2000, 30, 45);

            var beddingFlight = Assert.IsType<BeddingFlight>(flight);
            Assert.Equal(2000, beddingFlight.TicketPrice);
            Assert.Equal(30, beddingFlight.Capacity);
            Assert.Equal(45, beddingFlight.BeddingPercentage);
        }

        [Fact]
        // Проверяем, что если не указать процент белья при создании, фабрика создает рейс с 0% белья (значение по умолчанию)
        public void BeddingFlightFactory_WithoutPercentage()
        {
            var factory = new BeddingFlightFactory();

            var flight = factory.CreateFlight(2000, 30);

            var beddingFlight = Assert.IsType<BeddingFlight>(flight);
            Assert.Equal(0, beddingFlight.BeddingPercentage);
        }
    }
}