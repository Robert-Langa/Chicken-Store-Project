namespace Midterm.Models
{
    // This is the Chicken Model class where the 4 properties namely ChickenId, Price, Breed and Quantity 
    // were stored so as they can be used in the other folders

    public class Chicken
    {
        public int ChickenId { get; set; }
        public int Price { get; set; }
        public string? Breed { get; set; }
        public int Quantity { get; set; }
    }
}
