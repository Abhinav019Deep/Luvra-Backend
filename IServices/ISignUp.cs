using Luvra.Model;

namespace Luvra.IServices
{
    public interface ISignUp
    {
        public Boolean CheckUser(string username, string email);
        public string CreateUser(SignUpDetails signUp);

        public string SendOtpToUser(SignUpDetails signUp);
    }
}
