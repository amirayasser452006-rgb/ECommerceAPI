namespace Application.Services
{
    public class CreateUpdateCartItemDto
    {
        public int ProductId { get; internal set; }
        public int Quantity { get; internal set; }
        public int CartId { get; internal set; }
    }
}