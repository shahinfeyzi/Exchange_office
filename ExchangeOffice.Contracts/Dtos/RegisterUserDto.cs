namespace ExchangeOffice.Contracts.Dtos
{
    public class RegisterUserRequest
    {
        public string Username { get; set; }
    }

    public class RegisterUserResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; }
    }
}
