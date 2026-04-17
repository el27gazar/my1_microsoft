using my1_microsoft.Models;

namespace my1_microsoft.Services
{
    public static class PizzaServices
    {
        public static List<Pizzaa> pizzaas {get;}
        public static int nextId = 3;
        static PizzaServices()
        {
            pizzaas = new List<Pizzaa>
            {
                new Pizzaa{Id=1, Name="Pepperoni", IsGlutenFree=false},
                new Pizzaa{Id=2, Name="Veggie", IsGlutenFree=true},
                new Pizzaa{Id=3, Name="Margherita", IsGlutenFree=false}
            };
        }
        public static List<Pizzaa> GetAll() => pizzaas;
        public static Pizzaa? GetById(int id) => pizzaas.FirstOrDefault(p => p.Id == id);
        public static void Add(Pizzaa pizzaa)        {
            pizzaa.Id = nextId++;
            pizzaas.Add(pizzaa);
        }
        public static void Delete(int id)
        {
            var pizzaa = GetById(id);
            if (pizzaa is null)
                return;
            pizzaas.Remove(pizzaa);
        }
        public static void Update(Pizzaa pizzaa)
        {
            var index = pizzaas.FindIndex(p => p.Id == pizzaa.Id);
            if (index == -1)//not found or pizzaa is null
                return;
            pizzaas[index] = pizzaa;
        }
    }
}