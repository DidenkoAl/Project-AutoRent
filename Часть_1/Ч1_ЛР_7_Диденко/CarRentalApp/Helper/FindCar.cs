using CarRentalApp.Model;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Предикат для поиска автомобиля по коду (аналог FindPerson).
    /// </summary>
    public class FindCar
    {
        int id;

        public FindCar(int id)
        {
            this.id = id;
        }

        public bool CarPredicate(Car car)
        {
            return car.Id == id;
        }
    }
}
