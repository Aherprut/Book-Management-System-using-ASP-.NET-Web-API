namespace BookManagementSystem.DTO
{
    public class BookDTO
    //DTO is used to safely send only required data between
    //client and server without exposing database entities.
    {
        public string Name { get; set; }
        public string Author {  get; set; }
        public decimal Price {  get; set; }
    }
}
