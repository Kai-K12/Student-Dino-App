namespace DinoAPI.Models
{
    
    // This is the blueprint for our dinosaurs. 
    // Keeping it super simple with just the basics so I don't get confused later.
    public class Dino
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Period { get; set; } // e.g., Jurassic, Cretaceous
        public string Diet { get; set; }   // e.g., Carnivore, Herbivore
    }
}