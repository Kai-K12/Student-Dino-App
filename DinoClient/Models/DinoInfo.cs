namespace DinoClient.Models
{
    
    // This is basically a copy of the model from the API. 
    // The client uses this to understand the shape of the JSON data 
    // it receives so it can turn it back into C# objects.
    public class DinoInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Period { get; set; }
        public string Diet { get; set; }
    }
}