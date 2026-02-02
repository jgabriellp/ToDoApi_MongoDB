namespace ApiMongoDBToDo.Entity.Dto.ResponseDto
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; }
    }
}
